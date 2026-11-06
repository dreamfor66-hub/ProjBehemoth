using System;
using System.IO;
using System.Linq;
using DungeonSlash;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
internal static class AppliedColorVerification
{
    const string Folder="Docs/Production/AppliedColorDirection-2026-11-01/";
    const string Request="Temp/AppliedColor.request";
    static bool playReady;
    static AppliedColorVerification()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder+"HookLoaded.txt",DateTime.UtcNow.ToString("O")+"\ncompiling="+EditorApplication.isCompiling+" updating="+EditorApplication.isUpdating);
        EditorApplication.update+=Poll;
        EditorApplication.playModeStateChanged+=s=>playReady=s==PlayModeStateChange.EnteredPlayMode;
    }
    static void Poll()
    {
        if(File.Exists(Request)&&File.ReadAllText(Request).Trim()=="status")
        {
            File.Delete(Request);File.WriteAllText(Folder+"Status.txt","playing="+EditorApplication.isPlaying+" compiling="+EditorApplication.isCompiling+" updating="+EditorApplication.isUpdating+"\n"+DateTime.UtcNow.ToString("O"));return;
        }
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SessionState.GetBool("AppliedColor.ImportPending",false))
        {
            WorldRenewalPreparation.UpdateArtRevision();AssetDatabase.SaveAssets();
            SessionState.SetBool("AppliedColor.ImportPending",false);
            File.WriteAllText(Folder+"Imported.txt",DateTime.UtcNow.ToString("O"));return;
        }
        if(!EditorApplication.isPlayingOrWillChangePlaymode&&SessionState.GetBool("AppliedColor.ReturnMain",false))
        {SessionState.SetBool("AppliedColor.ReturnMain",false);EditorSceneManager.OpenScene("Assets/Scenes/MainGameScene.unity");return;}
        if(File.Exists(Request)&&!EditorApplication.isPlayingOrWillChangePlaymode)
        {
            var command=File.ReadAllText(Request).Trim();File.Delete(Request);
            try
            {
                Directory.CreateDirectory(Folder);
                if(command=="refresh")
                {
                    // Refresh may reload the domain. Acknowledge on the next idle
                    // Editor update, after the imported textures are available.
                    SessionState.SetBool("AppliedColor.ImportPending",true);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                }
                else if(command=="bind-backgrounds")
                {
                    var theme=AssetDatabase.LoadAssetAtPath<RoomThemeData>("Assets/Data/Presentation/RoomThemes/Data_RoomTheme_잊힌서약실.asset");
                    var paintings=new[]{"공용_서약실","B2_서약실","B3_서약실"};
                    for(var i=0;i<3;i++)
                    {
                        var path="Assets/Art/World/Angular/RoomThemes/T_UI_Room_"+paintings[i]+".png";
                        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                        if(sprite==null)throw new InvalidDataException(path);
                        theme.acts[i].walls=sprite;
                    }
                    theme.useFloorLighting=false;EditorUtility.SetDirty(theme);
                    WorldRenewalPreparation.UpdateArtRevision();AssetDatabase.SaveAssets();
                    File.WriteAllText(Folder+"BoundBackgrounds.txt",DateTime.UtcNow.ToString("O"));
                }
                else if(command=="bind-ui")BindUiArtwork();
                else if(command=="warrior-roster")
                {
                    var content=AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/Data_GameContent_게임_콘텐츠_목록.asset");
                    var warrior=content.characters.Single(c=>c.character==CharacterKind.Warrior);
                    content.playableCharacters.Clear();content.playableCharacters.Add(warrior);EditorUtility.SetDirty(content);AssetDatabase.SaveAssets();
                    File.WriteAllText(Folder+"WarriorRoster.txt",DateTime.UtcNow.ToString("O"));
                }
                else if(new[]{"backgrounds","actors","monsters","merchant-monster","outgame","outgame-start","objects","companion","world","npcs","npc-front","camp","ui","ui-shop","events","dd-background"}.Contains(command))
                {
                    var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                    if(scene.isDirty||scene.path!="Assets/Scenes/MainGameScene.unity")throw new InvalidOperationException("Capture requires saved MainGameScene; preserve edits.");
                    if(command.StartsWith("outgame")){EditorSceneManager.OpenScene("Assets/Scenes/OutGameScene.unity");SessionState.SetBool("AppliedColor.ReturnMain",true);}
                    SessionState.SetString("AppliedColor.Capture",command);EditorApplication.isPlaying=true;
                }
                else if(command=="status")File.WriteAllText(Folder+"Status.txt","playing="+EditorApplication.isPlaying+"\n"+DateTime.UtcNow.ToString("O"));
            }
            catch(Exception e){File.WriteAllText(Folder+"EditorError.txt",e.ToString());Debug.LogException(e);}
        }
        var capture=SessionState.GetString("AppliedColor.Capture","");
        var sceneReady=capture.StartsWith("outgame")?UnityEngine.Object.FindFirstObjectByType<OutGameMenuView>()!=null:UnityEngine.Object.FindFirstObjectByType<GameFlowController>()!=null;
        if(playReady&&EditorApplication.isPlaying&&capture!=""&&sceneReady)
        {
            SessionState.SetString("AppliedColor.Capture","");
            new GameObject("Applied color actual production captures").AddComponent<ExplorationDepthLiveProbe>().RunAppliedColor(capture);
        }
    }
    static void BindUiArtwork()
    {
        var content=AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/Data_GameContent_게임_콘텐츠_목록.asset");
        if(content==null||content.spells.Count!=16)throw new InvalidDataException("Expected active 16-spell catalog");
        var paths=content.spells.Select(s=>"Assets/Art/UI/Icons/Items/T_UI_Icon_"+s.id+".png").ToArray();
        // All paintings must be produced before any runtime binding changes.
        foreach(var path in paths)
        {
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(texture==null)throw new InvalidDataException("Missing produced spell PNG "+path);
            var source=new Texture2D(2,2);
            try {if(!source.LoadImage(File.ReadAllBytes(path))||source.width<512||source.height<512)throw new InvalidDataException("Unfinished spell artwork "+path);}
            finally {UnityEngine.Object.DestroyImmediate(source);}
        }
        var backup=Folder+"BeforeUiBindings/";Directory.CreateDirectory(backup);
        void Preserve(string path)
        {var target=backup+path;Directory.CreateDirectory(Path.GetDirectoryName(target));if(!File.Exists(target))File.Copy(path,target);}
        foreach(var spell in content.spells)Preserve(AssetDatabase.GetAssetPath(spell));
        foreach(var path in paths.Append("Assets/Art/Environments/AdventurerCamp.png"))
        {
            Preserve(path+".meta");var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(importer==null)throw new InvalidDataException("Expected editable PNG importer "+path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;
            importer.maxTextureSize=2048;importer.filterMode=FilterMode.Bilinear;importer.textureCompression=TextureImporterCompression.Uncompressed;
            foreach(var platform in new[]{"Standalone","Android","iPhone"})
            {var settings=importer.GetPlatformTextureSettings(platform);if(settings.overridden){settings.maxTextureSize=2048;settings.textureCompression=TextureImporterCompression.Uncompressed;importer.SetPlatformTextureSettings(settings);}}
            importer.SaveAndReimport();
        }
        var evidence=new System.Text.StringBuilder("Actual spell PNG identity bindings; effects and tuning unchanged.\n");
        for(var i=0;i<content.spells.Count;i++)
        {
            var spell=content.spells[i];var icon=AssetDatabase.LoadAssetAtPath<Sprite>(paths[i]);if(icon==null)throw new InvalidDataException(paths[i]);
            evidence.AppendLine(spell.id+": "+AssetDatabase.GetAssetPath(spell.icon)+" -> "+paths[i]);spell.icon=icon;EditorUtility.SetDirty(spell);
        }
        AssetDatabase.SaveAssets();WorldRenewalPreparation.UpdateArtRevision();AssetDatabase.SaveAssets();
        File.WriteAllText(Folder+"BoundUi.txt",DateTime.UtcNow.ToString("O")+"\n"+evidence);
    }
}
