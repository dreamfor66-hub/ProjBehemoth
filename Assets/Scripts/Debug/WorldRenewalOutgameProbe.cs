#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    public sealed partial class ExplorationDepthLiveProbe
    {
        public void RunOutgameRenewal()
        {outputFolder="Docs/Production/WorldRenewal-2026-11-01/";reportPrefix="OutgameRuntime";StartCoroutine(Guarded(OutgameRenewal()));}
        IEnumerator OutgameRenewal(bool startRun=false)
        {
            yield return Settle(.6f);var menu=FindFirstObjectByType<OutGameMenuView>();Require(menu!=null,"actual saved OutGameScene menu");
            Check(menu.Page==OutGamePage.Title,"title is the start state");yield return Shot("Outgame-Title");
            Click(menu.options);yield return Settle();Check(menu.Page==OutGamePage.Options,"actual options button opens options");
            Check(!FindObjectsByType<Image>(FindObjectsSortMode.None).Any(p=>p.gameObject.activeInHierarchy&&p.sprite!=null&&p.sprite.name=="TitleLabyrinth"),"options have no exposed legacy pixel background");
            yield return Shot("Outgame-Options");Click(menu.optionsBack);yield return Settle();Click(menu.newGame);yield return Settle();
            var content=menu.selection.content;var available=content.characters.Where(content.IsPlayable).ToArray();
            Require(available.Length==1&&available[0].character==CharacterKind.Warrior,"authored Warrior-only playable roster; original catalog retained");
            for(var i=0;i<menu.selection.characterButtons.Length;i++)
            {
                var playable=content.IsPlayable(content.characters[i]);
                Check(menu.selection.characterButtons[i].gameObject.activeInHierarchy==playable,"roster controls visible availability "+i);
                if(!playable){menu.selection.Select(i);Check(content.IsPlayable(content.characters[menu.selection.SelectedIndex]),"unavailable index cannot be selected "+i);continue;}
                Click(menu.selection.characterButtons[i]);yield return Settle();
                var character=menu.selection.content.characters[i];
                Check(menu.selection.SelectedIndex==i&&menu.detailHeading.text==character.displayName,"actual active character selection "+character.name);
                Check(menu.selection.selectionSplash.sprite==character.selectionIllustration,"actual authored selection painting "+character.name);
                yield return Shot("Outgame-"+character.name);
            }
            menu.selection.MoveSelection(-1);Check(content.characters[menu.selection.SelectedIndex]==available[0],"left navigation skips frozen classes");
            menu.selection.MoveSelection(1);Check(content.characters[menu.selection.SelectedIndex]==available[0],"right navigation skips frozen classes");
            if(startRun)
            {
                DontDestroyOnLoad(gameObject);Click(menu.selection.startButton);
                var deadline=Time.realtimeSinceStartup+15;
                while(Time.realtimeSinceStartup<deadline&&(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="MainGameScene"||FindFirstObjectByType<RunController>()?.State==null))yield return null;
                var startedRun=FindFirstObjectByType<RunController>();
                Require(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="MainGameScene"&&startedRun!=null&&startedRun.State!=null,"actual Start button enters saved playable scene");
                Check(RunSession.SelectedCharacter==available[0]&&Ref<PlayerCombatData>(startedRun,"playerData")==available[0],"actual new run uses Warrior");
                yield return Settle(.7f);yield return Shot("Outgame-Warrior-ActualStart");
                yield break;
            }
            Click(menu.back);yield return Settle();Check(menu.Page==OutGamePage.Title,"selection returns to title normally");
            log.AppendLine("Actual title/options/Warrior-only roster art and navigation review. Other character data preserved.");
        }
    }
}
#endif
