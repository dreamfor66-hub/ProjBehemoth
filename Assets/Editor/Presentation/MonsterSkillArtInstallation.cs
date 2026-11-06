using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Explicit production request. Slices reviewed paintings without rebuilding combat data.
// The redesign branch derives new framing while retaining existing asset GUIDs.
[InitializeOnLoad]
internal static class MonsterSkillArtInstallation
{
    internal const string Folder = "Docs/Production/MonsterSkills-2026-11-05/";
    const string Request = "Temp/MonsterSkillArt.request";
    static string productionFolder=Folder;
    [Serializable] internal sealed class Crop { public string state,source; public int x,y,width,height; }
    [Serializable] internal sealed class Row { public string species,monster,sheet,sourceHash; public Crop[] crops; }
    [Serializable] internal sealed class Manifest { public Row[] items; }
    static MonsterSkillArtInstallation() => EditorApplication.update += Poll;
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Request)) return;
        var command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        productionFolder=command.StartsWith("dd:",StringComparison.Ordinal)?"Docs/Production/MonsterDDRedesign-2026-11-06/":Folder;
        if(command.StartsWith("dd:",StringComparison.Ordinal))command=command.Substring(3);
        try
        {
            var rows = JsonUtility.FromJson<Manifest>(File.ReadAllText(productionFolder + "Install.json")).items;
            Directory.CreateDirectory(productionFolder+"Installed");
            foreach (var row in rows.Where(r => command == "all" || command.Split(',').Contains(r.species)))
            {
                var receipt=productionFolder+"Installed/"+row.species+".txt";
                if(!string.IsNullOrEmpty(row.sourceHash)&&File.Exists(receipt)&&File.ReadAllText(receipt)==row.sourceHash)continue;
                Install(row);File.WriteAllText(receipt,row.sourceHash??"");
            }
            File.AppendAllText(productionFolder + "Installation.txt", DateTime.UtcNow.ToString("O") + " installed: " + command + "\n");
        }
        catch (Exception error) { File.AppendAllText(productionFolder + "Installation.txt", "ERROR " + error + "\n"); Debug.LogException(error); }
    }
    static Texture2D Load(string path)
    {
        var texture = new Texture2D(2,2,TextureFormat.RGBA32,false);
        if (!texture.LoadImage(File.ReadAllBytes(path))) throw new InvalidDataException(path);
        return texture;
    }
    static RectInt InkBounds(Texture2D texture, RectInt region)
    {
        var pixels = texture.GetPixels32(); var min = new Vector2Int(region.xMax,region.yMax); var max = new Vector2Int(-1,-1);
        for(var y=region.yMin;y<region.yMax;y++) for(var x=region.xMin;x<region.xMax;x++)
            if(pixels[y*texture.width+x].a>12){min=Vector2Int.Min(min,new(x,y));max=Vector2Int.Max(max,new(x,y));}
        if(max.x<0)throw new InvalidDataException("An authored pose is empty.");
        return new RectInt(min.x,min.y,max.x-min.x+1,max.y-min.y+1);
    }
    static Sprite Frame(CombatSpriteAnimation library,string state) => state switch
    {"Idle"=>library.idle,"Ready"=>library.ready,"Attack"=>library.attack,"Stunned"=>library.stunned,"Dead"=>library.dead,_=>null};
    static void Assign(CombatSpriteAnimation library,string state,Sprite sprite)
    {switch(state){case "Idle":library.idle=sprite;break;case "Ready":library.ready=sprite;break;case "Attack":library.attack=sprite;break;case "Stunned":library.stunned=sprite;break;case "Dead":library.dead=sprite;break;}}
    static string Png(Sprite sprite)
    {
        var path = AssetDatabase.GetAssetPath(sprite);
        return path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)?path:Path.ChangeExtension(path,".png").Replace('\\','/');
    }
    static void Backup(string path)
    {
        if(!File.Exists(path))return;
        var target=productionFolder+"Before/"+path;Directory.CreateDirectory(Path.GetDirectoryName(target));
        if(!File.Exists(target))File.Copy(path,target);
    }
    static void WritePng(string path,byte[] bytes)
    {
        // Unity can memory-map the old PNG. Replace the directory entry atomically
        // instead of truncating that mapped file (Win32 ERROR_USER_MAPPED_FILE).
        var staging="Temp/MonsterArt-"+Guid.NewGuid().ToString("N")+".png";
        File.WriteAllBytes(staging,bytes);AssetDatabase.ReleaseCachedFileHandles();
        try{if(File.Exists(path))File.Replace(staging,path,null);else File.Move(staging,path);}
        finally{if(File.Exists(staging))File.Delete(staging);}
    }
    sealed class FramePlan
    {
        internal string state,path;
        internal Sprite sprite,template;
        internal Texture2D original,source;
        internal RectInt ink,capacity;
        internal float pixelsPerUnit;
        internal bool isNew;
    }
    static RectInt PixelCapacity(Rect rect,Texture2D texture)
    {
        var min=new Vector2Int(Mathf.Max(0,Mathf.CeilToInt(rect.xMin)),Mathf.Max(0,Mathf.CeilToInt(rect.yMin)));
        var max=new Vector2Int(Mathf.Min(texture.width,Mathf.FloorToInt(rect.xMax)),Mathf.Min(texture.height,Mathf.FloorToInt(rect.yMax)));
        if(max.x<=min.x||max.y<=min.y)throw new InvalidDataException("Sprite rect has no capacity inside its PNG.");
        return new RectInt(min,max-min);
    }
    static void PaintFrame(Texture2D sheet,RectInt ink,string path,Texture2D original,RectInt targetBounds)
    {
        // Preserve the original state's raster size and placement. Catalog
        // portrait crops use their own independent target rectangle.
        var scale=Mathf.Min((float)targetBounds.width/ink.width,(float)targetBounds.height/ink.height);
        PaintPixels(sheet,ink,path,original,Mathf.Max(1,Mathf.FloorToInt(ink.width*scale)),Mathf.Max(1,Mathf.FloorToInt(ink.height*scale)),
            targetBounds.x+(targetBounds.width-Mathf.Max(1,Mathf.FloorToInt(ink.width*scale)))/2,targetBounds.y);
    }
    static void PaintPixels(Texture2D sheet,RectInt ink,string path,Texture2D original,int width,int height,int left,int bottom)
    {
        var output=new Texture2D(original.width,original.height,TextureFormat.RGBA32,false);
        var destination=new Color32[output.width*output.height];var source=sheet.GetPixels32();
        Color32 Sample(float sx,float sy)
        {
            var x0=Mathf.Clamp(Mathf.FloorToInt(sx),ink.xMin,ink.xMax-1);var y0=Mathf.Clamp(Mathf.FloorToInt(sy),ink.yMin,ink.yMax-1);
            var x1=Mathf.Min(x0+1,ink.xMax-1);var y1=Mathf.Min(y0+1,ink.yMax-1);var fx=Mathf.Clamp01(sx-x0);var fy=Mathf.Clamp01(sy-y0);
            var a=source[y0*sheet.width+x0];var b=source[y0*sheet.width+x1];var c=source[y1*sheet.width+x0];var d=source[y1*sheet.width+x1];
            var wa=(1-fx)*(1-fy)*a.a;var wb=fx*(1-fy)*b.a;var wc=(1-fx)*fy*c.a;var wd=fx*fy*d.a;var alpha=wa+wb+wc+wd;
            if(alpha<.01f)return default;
            return new Color32((byte)((a.r*wa+b.r*wb+c.r*wc+d.r*wd)/alpha),(byte)((a.g*wa+b.g*wb+c.g*wc+d.g*wd)/alpha),
                (byte)((a.b*wa+b.b*wb+c.b*wc+d.b*wd)/alpha),(byte)Mathf.RoundToInt(alpha));
        }
        for(var y=0;y<height;y++)for(var x=0;x<width;x++)
            destination[(bottom+y)*output.width+left+x]=Sample(ink.x+(x+.5f)*ink.width/width-.5f,ink.y+(y+.5f)*ink.height/height-.5f);
        output.SetPixels32(destination);
        output.Apply();Backup(path);WritePng(path,output.EncodeToPNG());Object.DestroyImmediate(output);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
    }
    static void Install(Row row)
    {
        if(productionFolder.Contains("MonsterDDRedesign")){InstallRedesign(row);return;}
        var monster=AssetDatabase.LoadAssetAtPath<MonsterData>(row.monster);
        if(monster==null||monster.combatAnimation==null)throw new InvalidDataException(row.monster);
        var library=monster.combatAnimation;var sheet=Load(row.sheet);
        var states=new[]{"Idle","Ready","Attack","Stunned","Dead"};
        var frames=new List<FramePlan>();
        var additionalSources=new List<Texture2D>();
        var occupiedPaths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach(var state in states)
            {
                var index=Array.IndexOf(states,state);var crop=row.crops?.FirstOrDefault(c=>c.state==state);
                var source=sheet;
                if(!string.IsNullOrEmpty(crop?.source)){source=Load(crop.source);additionalSources.Add(source);}
                var region=crop!=null?new RectInt(crop.x,source.height-crop.y-crop.height,crop.width,crop.height)
                    :new RectInt(index%3*(source.width/3),source.height-(index/3+1)*(source.height/2),source.width/3,source.height/2);
                if(region.xMin<0||region.yMin<0||region.xMax>source.width||region.yMax>source.height||region.width<=0||region.height<=0)
                    throw new InvalidDataException(row.species+" "+state+": source crop is outside its sheet.");
                var sprite=Frame(library,state);
                // Some originals intentionally use Idle for Dead. Preserve that
                // original pose in a separate painting; never overwrite Idle
                // with a second cell while visiting the Dead state.
                var isNew=sprite==null||(sprite!=null&&occupiedPaths.Contains(Png(sprite)));
                var template=sprite!=null?sprite:library.idle;
                if(template==null)throw new InvalidDataException(row.species+": Idle painting is missing.");
                var path=isNew?Path.GetDirectoryName(Png(template)).Replace('\\','/')+"/T_Sprite_Monster_"+row.species+"_"+state+".png":Png(sprite);
                occupiedPaths.Add(path);
                var baseline=productionFolder+"Before/"+Png(template);var original=Load(File.Exists(baseline)?baseline:Png(template));
                var rect=isNew?new Rect(0,0,original.width,original.height):sprite.rect;
                frames.Add(new FramePlan{state=state,path=path,sprite=sprite,template=template,original=original,source=source,ink=InkBounds(source,region),
                    capacity=PixelCapacity(rect,original),pixelsPerUnit=template.pixelsPerUnit,isNew=isNew});
            }
            foreach(var frame in frames)
            {
                // New Stunned frames use Idle's canvas, pivot and PPU. Existing
                // native wrappers and all their sprite geometry remain untouched.
                if(frame.isNew)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(frame.path));Backup(frame.path);WritePng(frame.path,frame.original.EncodeToPNG());
                    AssetDatabase.ImportAsset(frame.path,ImportAssetOptions.ForceSynchronousImport);
                    var importer=(TextureImporter)AssetImporter.GetAtPath(frame.path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                    importer.spritePixelsPerUnit=frame.pixelsPerUnit;var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                    settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=frame.template.pivot/frame.template.rect.size;importer.SetTextureSettings(settings);
                    importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.SaveAndReimport();
                }
                // Preserve the species' on-screen size and original PPU while
                // containing a newly authored design without aspect distortion.
                // Sheet cells are independent paintings, not runtime motion.
                // This is a saved raster layout, never runtime pose scaling.
                PaintFrame(frame.source,frame.ink,frame.path,frame.original,InkBounds(frame.original,frame.capacity));
                if(frame.isNew){Assign(library,frame.state,AssetDatabase.LoadAssetAtPath<Sprite>(frame.path));EditorUtility.SetDirty(library);AssetDatabase.SaveAssetIfDirty(library);}
            }
        }
        finally
        {
            foreach(var frame in frames)if(frame.original!=null)Object.DestroyImmediate(frame.original);
            foreach(var source in additionalSources)Object.DestroyImmediate(source);
        }
        // Catalog crops remain independent, ordinary PNG files beside their wrappers.
        if(monster.portrait!=null&&Png(monster.portrait)!=Png(library.idle))
        {
            var path=Png(monster.portrait);if(File.Exists(path))
            {
                var original=Load(path);var idle=Load(Png(library.idle));var bounds=InkBounds(idle,new RectInt(0,0,idle.width,idle.height));
                // Preserve the existing upper-body crop intent, without generating another identity.
                var portrait=new RectInt(bounds.x,bounds.y+Mathf.RoundToInt(bounds.height*.38f),bounds.width,Mathf.RoundToInt(bounds.height*.62f));
                PaintFrame(idle,portrait,path,original,new RectInt(0,0,original.width,original.height));Object.DestroyImmediate(original);Object.DestroyImmediate(idle);
            }
        }
        Object.DestroyImmediate(sheet);
        File.AppendAllText(productionFolder+"Installation.txt",row.species+": five separate PNG poses; existing sprite geometry and combat values retained.\n");
    }

    [Serializable] sealed class RedesignBaseline
    {
        public float idleInkWorldHeight, groundWorldY;
    }

    // Redesign sheets author one physical scale across their cells. Fitting each
    // new pose into an unrelated old silhouette made standing Stunned actors
    // shrink. Derive one scale from the frozen Idle presence; keep that scale
    // for every painting and preserve the original ground line. All work is
    // saved PNG/Sprite geometry, never a runtime transform or pose tween.
    static void InstallRedesign(Row row)
    {
        var monster=AssetDatabase.LoadAssetAtPath<MonsterData>(row.monster);
        if(monster==null||monster.combatAnimation==null)throw new InvalidDataException(row.monster);
        var library=monster.combatAnimation;
        var sheet=Load(row.sheet);
        var states=new[]{"Idle","Ready","Attack","Stunned","Dead"};
        var sources=new List<Texture2D>();
        var baselinePath=productionFolder+"Before/"+row.species+"-DerivedBaseline.json";
        try
        {
            RectInt Region(string state,Texture2D source)
            {
                var index=Array.IndexOf(states,state);var crop=row.crops?.FirstOrDefault(c=>c.state==state);
                return crop!=null?new RectInt(crop.x,source.height-crop.y-crop.height,crop.width,crop.height)
                    :new RectInt(index%3*(source.width/3),source.height-(index/3+1)*(source.height/2),source.width/3,source.height/2);
            }
            var idle=library.idle;
            RedesignBaseline baseline;
            if(File.Exists(baselinePath))baseline=JsonUtility.FromJson<RedesignBaseline>(File.ReadAllText(baselinePath));
            else
            {
                var baselinePng=productionFolder+"Before/"+Png(idle);
                var texture=Load(File.Exists(baselinePng)?baselinePng:Png(idle));
                try
                {
                    var ink=InkBounds(texture,PixelCapacity(idle.rect,texture));
                    baseline=new RedesignBaseline{idleInkWorldHeight=ink.height/idle.pixelsPerUnit,
                        groundWorldY=(ink.yMin-idle.rect.yMin-idle.pivot.y)/idle.pixelsPerUnit};
                    Directory.CreateDirectory(Path.GetDirectoryName(baselinePath));File.WriteAllText(baselinePath,JsonUtility.ToJson(baseline,true));
                }
                finally{Object.DestroyImmediate(texture);}
            }
            var idleInk=InkBounds(sheet,Region("Idle",sheet));
            var worldPerSheetPixel=baseline.idleInkWorldHeight/idleInk.height;
            foreach(var state in states)
            {
                var sprite=Frame(library,state);if(sprite==null)throw new InvalidDataException(row.species+" "+state);
                var source=sheet;var crop=row.crops?.FirstOrDefault(c=>c.state==state);
                if(!string.IsNullOrEmpty(crop?.source)){source=Load(crop.source);sources.Add(source);}
                var region=Region(state,source);
                if(region.xMin<0||region.yMin<0||region.xMax>source.width||region.yMax>source.height)
                    throw new InvalidDataException(row.species+" "+state+": crop out of bounds");
                var ink=InkBounds(source,region);
                var normalization=source==sheet?1f:(sheet.width/3f)/source.width;
                var ppu=1f/(worldPerSheetPixel*normalization);
                var pivotY=2-baseline.groundWorldY*ppu;
                // A crop may extend past a sheet cell to retain a wing/weapon.
                // Its authored horizontal origin is still the original cell center.
                var centerX=source==sheet?(Array.IndexOf(states,state)%3+.5f)*(sheet.width/3f):source.width*.5f;
                var pivotX=(centerX-region.x)/region.width;
                var output=new Texture2D(region.width,Mathf.Max(ink.height+4,Mathf.CeilToInt(pivotY)+2),TextureFormat.RGBA32,false);
                try
                {
                    var pixels=new Color32[output.width*output.height];var original=source.GetPixels32();
                    for(var y=0;y<ink.height;y++)Array.Copy(original,(ink.y+y)*source.width+ink.x,pixels,(y+2)*output.width+ink.x-region.x,ink.width);
                    output.SetPixels32(pixels);output.Apply();
                    var path=Png(sprite);var assetPath=AssetDatabase.GetAssetPath(sprite);
                    Backup(path);Backup(assetPath);Backup(path+".meta");
                    WritePng(path,output.EncodeToPNG());AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                    var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                    importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                    importer.spritePixelsPerUnit=ppu;importer.npotScale=TextureImporterNPOTScale.None;
                    importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.maxTextureSize=4096;importer.alphaIsTransparency=true;
                    var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                    settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(pivotX,pivotY/output.height);settings.spriteMeshType=SpriteMeshType.FullRect;
                    importer.SetTextureSettings(settings);importer.SaveAndReimport();
                    if(assetPath.EndsWith(".asset",StringComparison.OrdinalIgnoreCase))
                    {
                        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                        var rebuilt=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),settings.spritePivot,ppu,0,SpriteMeshType.FullRect);
                        rebuilt.name=sprite.name;EditorUtility.CopySerialized(rebuilt,sprite);EditorUtility.SetDirty(sprite);AssetDatabase.SaveAssetIfDirty(sprite);Object.DestroyImmediate(rebuilt);
                        if(!Mathf.Approximately(sprite.pixelsPerUnit,ppu)||sprite.rect.width!=texture.width)
                            throw new InvalidDataException(row.species+" "+state+": rebuilt Sprite did not retain authored frame metrics");
                    }
                    else Assign(library,state,AssetDatabase.LoadAssetAtPath<Sprite>(path));
                }
                finally{Object.DestroyImmediate(output);}
            }
            EditorUtility.SetDirty(library);AssetDatabase.SaveAssetIfDirty(library);
            // The catalog portrait is a separate editable crop of the new Idle.
            if(monster.portrait!=null&&Png(monster.portrait)!=Png(library.idle))
            {
                var path=Png(monster.portrait);var original=Load(path);var painting=Load(Png(library.idle));
                try
                {
                    var b=InkBounds(painting,new RectInt(0,0,painting.width,painting.height));
                    PaintFrame(painting,new RectInt(b.x,b.y+Mathf.RoundToInt(b.height*.38f),b.width,Mathf.RoundToInt(b.height*.62f)),path,original,new RectInt(0,0,original.width,original.height));
                }
                finally{Object.DestroyImmediate(original);Object.DestroyImmediate(painting);}
            }
            File.AppendAllText(productionFolder+"Installation.txt",row.species+": five saved PNG poses; common derived physical scale and ground; existing GUIDs and combat values retained.\n");
        }
        finally{Object.DestroyImmediate(sheet);foreach(var source in sources)Object.DestroyImmediate(source);}
    }
}
