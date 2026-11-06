#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    public sealed partial class ExplorationDepthLiveProbe
    {
        public void RunExistingArtFoundation(bool candidate,bool firstOnly=false)
        {
            outputFolder="Docs/Production/ExistingArtMood-2026-11-01/Background/FoundationRuntime/";
            reportPrefix=firstOnly?"InstalledFirst":candidate?"Candidate":"Baseline";
            StartCoroutine(Guarded(ExistingArtFoundation(candidate,firstOnly)));
        }
        IEnumerator ExistingArtFoundation(bool candidate,bool firstOnly)
        {
            flow=FindFirstObjectByType<GameFlowController>();dungeon=FindFirstObjectByType<DungeonController>();run=FindFirstObjectByType<RunController>();
            combat=FindFirstObjectByType<CombatController>();world=FindFirstObjectByType<ExplorationView>();backdrop=FindFirstObjectByType<StageBackdropView>();expansion=FindFirstObjectByType<RunExpansionView>();
            yield return Settle(.9f);yield return CloseMessages();
            var themes=AssetDatabase.FindAssets("t:RoomThemeData").Select(g=>AssetDatabase.LoadAssetAtPath<RoomThemeData>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            for(var act=1;act<=(candidate||firstOnly?1:3);act++)
            {
                Require(flow.DebugJumpToChapter(act),"actual chapter B"+act);yield return Settle(.3f);
                Require(flow.DebugClearInspectionRoom(),"clear physical inspection room");
                var room=dungeon.State.Player.CurrentRoom;
                var fixture=ScriptableObject.CreateInstance<RandomEventData>();room.Story=fixture;room.StoryPrepared=true;
                var painting=backdrop.artwork[act-1].walls;
                Texture2D previewTexture=null;Sprite previewSprite=null;
                if(candidate)
                {
                    const string path="Docs/Production/ExistingArtMood-2026-11-01/Background/Foundation-B1-Candidate.png";
                    Require(File.Exists(path),"candidate exists outside production bindings");
                    previewTexture=new Texture2D(2,2,TextureFormat.RGBA32,false);previewTexture.LoadImage(File.ReadAllBytes(path));
                    previewSprite=Sprite.Create(previewTexture,new Rect(0,0,previewTexture.width,previewTexture.height),new Vector2(.5f,.5f),100);
                    previewSprite.name="Uninstalled B1 foundation candidate";painting=previewSprite;
                }
                fixture.roomInteriors=new Sprite[3];fixture.roomInteriors[act-1]=painting;
                Navigation();yield return Settle();
                Check(backdrop.background.sprite==painting&&backdrop.background.color==Color.white,"actual base painting, no duplicate tint B"+act);
                Check(backdrop.VisibleDoorMask==7,"real3 direction overlays B"+act);
                yield return Shot(reportPrefix+"-B"+act+"-Base-Player-Doors");
                var actor=FindFirstObjectByType<PlayerView>();var active=actor.gameObject.activeSelf;
                actor.gameObject.SetActive(false);yield return Shot(reportPrefix+"-B"+act+"-Base-Doors");actor.gameObject.SetActive(active);
                if(!candidate&&!firstOnly)
                {
                    fixture.roomInteriors=null;
                    foreach(var theme in themes)
                    {
                        fixture.roomTheme=theme;
                        dungeon.State.Player.Inspect(room,FacingDirection.North);Navigation();yield return Settle();
                        Check(backdrop.background.sprite==theme.Resolve(act,FacingDirection.North),"actual theme B"+act+" "+theme.name);
                        yield return Shot(reportPrefix+"-B"+act+"-"+theme.name);
                    }
                    room.Story=null;Destroy(fixture);
                    foreach(var type in new[]{RoomEncounterType.Camp,RoomEncounterType.Boss})
                    {
                        Require(flow.DebugClearInspectionRoom(),"new purpose room B"+act);
                        room=dungeon.State.Player.CurrentRoom;room.Type=type;
                        // Retain only the entry, as an actual closed purpose room.
                        foreach(var id in room.Connections.ToArray())
                        {
                            var neighbor=dungeon.State.Graph.Rooms.First(r=>r.RoomId==id);
                            if(neighbor.Position.Y>=room.Position.Y){room.Connections.Remove(id);neighbor.Connections.Remove(room.RoomId);}
                        }
                        Navigation();yield return Settle();
                        yield return Shot(reportPrefix+"-B"+act+"-"+type);
                    }
                }
                else
                {room.Story=null;Destroy(fixture);Destroy(previewSprite);Destroy(previewTexture);}
            }
            Require(flow.DebugJumpToChapter(1),"return to chapter1 start");yield return Settle();
            log.AppendLine("Background foundation only. Current actors are contextual diagnostics, not accepted redesigns. No gameplay/balance regression and no art installation.");
        }
    }
}
#endif
