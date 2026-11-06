using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonSlash
{
    public sealed class SpellbookView : MonoBehaviour
    {
        public Button[] slots;
        public TextMeshProUGUI[] slotLabels;
        public Image[] slotIcons, slotFills;
        public Button[] knownButtons;
        public TextMeshProUGUI[] knownLabels;
        public TextMeshProUGUI heading, description, preparedName;
        public Button equip,close;
        public TextMeshProUGUI equipLabel;
        public ScrollRect knownScroll;
        public RunExpansionView owner;
        private RunState state;
        private int slotIndex;
        private SpellData selected;
        public SpellData Selected => selected;
        public SwipeDirection SelectedDirection => (SwipeDirection)slotIndex;

        private void Awake()
        {
            for(var i=0;i<slots.Length;i++){var index=i;slots[i].onClick.AddListener(()=>SelectSkillSlot(index));}
            close.onClick.AddListener(()=>owner.HideModal());
            equip.onClick.AddListener(()=>{if(state?.EquipKnownSkill(slotIndex,selected)==true){Render();owner.RefreshSpellbookHud();}});
        }
        public void Open(RunState value)
        {
            state=value;gameObject.SetActive(true);transform.parent.gameObject.SetActive(true);transform.parent.SetAsLastSibling();transform.SetAsLastSibling();
            EnsureSlots(); ConfigureLayout(state.SkillSlotCapacity); SelectSkillSlot(state.SelectedSkillIndex);
        }
        public void SelectSlot(SwipeDirection value)
        { SelectSkillSlot((int)value); }
        public void SelectSkillSlot(int index)
        {
            slotIndex=index;selected=state.SkillAt(index)??state.Spellbook.FirstOrDefault()?.Data;
            knownScroll.verticalNormalizedPosition=1;Render();
        }
        public void Preview(SpellData spell){selected=spell;Render();}
        private void Update(){if(Input.GetKeyDown(KeyCode.Escape))owner.HideModal();}
        private void Render()
        {
            for(var i=0;i<slots.Length;i++)
            {
                slots[i].gameObject.SetActive(i<state.SkillSlotCapacity);
                var spell=state.SkillAt(i);var runtime=spell!=null?state.RuntimeFor(spell):null;
                slotLabels[i].text=GameText.Format("ui.skill.slot",i+1)+"\n"+(spell?.displayName??GameText.Get("ui.skill.empty"));
                slotIcons[i].sprite=spell?.icon;slotIcons[i].enabled=spell?.icon!=null;
                slotLabels[i].color=spell==null?new Color32(113,107,117,255):spell.Color;
                slots[i].image.color=i==slotIndex?new Color32(75,74,96,255):new Color32(25,27,45,255);
                var amount=spell==null?0:runtime.Cooldown<=0?1:1-runtime.Cooldown/Mathf.Max(.01f,spell.cooldownSeconds*state.Player.SpellCooldownFor(spell));
                slotFills[i].rectTransform.anchorMax=new Vector2(Mathf.Clamp01(amount),1);slotFills[i].color=spell?.Color??Color.clear;
            }
            preparedName.text=GameText.Get("ui.skill.loadout.hint");
            heading.text=selected?.displayName??GameText.Get("ui.spellbook.empty");
            description.text=selected!=null?GameText.Format("ui.skill.metrics",selected.mpCost,selected.cooldownSeconds*state.Player.SpellCooldownFor(selected))+"\n\n"+selected.description:GameText.Get("ui.spellbook.empty.body");
            var list=state.Spellbook.Select(s=>s.Data).ToArray();
            for(var i=0;i<knownButtons.Length;i++)
            {
                knownButtons[i].gameObject.SetActive(i<list.Length);if(i>=list.Length)continue;
                var spell=list[i];knownLabels[i].text=spell.displayName;knownLabels[i].color=selected==spell?new Color32(216,187,98,255):new Color32(222,211,175,255);
                knownButtons[i].onClick.RemoveAllListeners();knownButtons[i].onClick.AddListener(()=>Preview(spell));
            }
            knownScroll.content.sizeDelta=new Vector2(knownScroll.content.sizeDelta.x,Mathf.Max(36,list.Length*20)*4);
            equip.interactable=selected!=null&&state.SkillAt(slotIndex)!=selected;
            equipLabel.text=GameText.Get(equip.interactable?"ui.spellbook.prepare":"ui.spellbook.prepared");
        }
        public void ConfigureLayout(int capacity)
        {
            for(var index=0;index<slots.Length;index++)
            {
                Place((RectTransform)slots[index].transform,new Vector2(-566+(index%2)*240,164-(index/2)*112),new Vector2(216,96));
                slots[index].gameObject.SetActive(index<capacity);
                Place(slotIcons[index].rectTransform,new Vector2(-72,0),new Vector2(48,48));
                Place(slotLabels[index].rectTransform,new Vector2(28,0),new Vector2(144,80));
                Style(slotLabels[index],28);slotLabels[index].alignment=TextAlignmentOptions.MidlineLeft;
            }
            Place(preparedName.rectTransform,new Vector2(-448,-172),new Vector2(448,176));Style(preparedName,28);
            preparedName.alignment=TextAlignmentOptions.TopLeft;
            Place(heading.rectTransform,new Vector2(248,240),new Vector2(816,80));Style(heading,40);
            Place(description.rectTransform,new Vector2(248,44),new Vector2(816,280));Style(description,28);description.alignment=TextAlignmentOptions.TopLeft;
            Place((RectTransform)knownScroll.transform,new Vector2(156,-296),new Vector2(632,176));
            Place((RectTransform)equip.transform,new Vector2(604,-296),new Vector2(216,176));Style(equipLabel,32);
            foreach(var label in knownLabels)Style(label,28);
            foreach(var binding in GetComponentsInChildren<GameTextBinding>(true))
                if(binding.key=="ui.spellbook.alternatives")
                {
                    var label=binding.GetComponent<TextMeshProUGUI>();binding.Refresh();
                    Place(label.rectTransform,new Vector2(156,-172),new Vector2(632,48));Style(label,28);
                }
        }
        static void Place(RectTransform rect,Vector2 position,Vector2 size)
        {
            rect.anchorMin=rect.anchorMax=Vector2.one*.5f;rect.pivot=Vector2.one*.5f;
            rect.anchoredPosition=position;rect.sizeDelta=size;
        }
        static void Style(TextMeshProUGUI label,float size)
        {
            label.fontSize=size;label.enableAutoSizing=true;label.fontSizeMin=size;label.fontSizeMax=size;
            label.overflowMode=TextOverflowModes.Ellipsis;
        }
        private void EnsureSlots()
        {
            while(slots.Length<state.SkillSlotCapacity)
            {
                var index=slots.Length;var clone=Instantiate(slots[0],slots[0].transform.parent);clone.name="SkillSlot_"+(index+1);
                var label=clone.GetComponentsInChildren<TextMeshProUGUI>(true).First();
                var icon=clone.GetComponentsInChildren<Image>(true).First(image=>image.name==slotIcons[0].name);
                var fill=clone.GetComponentsInChildren<Image>(true).First(image=>image.name==slotFills[0].name);
                System.Array.Resize(ref slots,index+1);System.Array.Resize(ref slotLabels,index+1);System.Array.Resize(ref slotIcons,index+1);System.Array.Resize(ref slotFills,index+1);
                slots[index]=clone;slotLabels[index]=label;slotIcons[index]=icon;slotFills[index]=fill;
                clone.onClick.RemoveAllListeners();clone.onClick.AddListener(()=>SelectSkillSlot(index));
                var rect=(RectTransform)clone.transform;var first=(RectTransform)slots[0].transform;var second=(RectTransform)slots[1].transform;
                rect.anchoredPosition=first.anchoredPosition+(second.anchoredPosition-first.anchoredPosition)*(index%6)+Vector2.down*(index/6)*112;
            }
        }
    }
}
