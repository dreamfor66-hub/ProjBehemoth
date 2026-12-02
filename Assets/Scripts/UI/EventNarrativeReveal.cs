using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DungeonSlash
{
    /// <summary>Reveal the already laid-out story from its beginning. Choices stay visible and usable.</summary>
    public sealed class EventNarrativeReveal : MonoBehaviour, IPointerClickHandler
    {
        private TextMeshProUGUI text;
        private float visible;
        private void Awake() => text=GetComponent<TextMeshProUGUI>();
        public void Restart()
        {
            if(text==null)text=GetComponent<TextMeshProUGUI>();
            text.ForceMeshUpdate(); visible=0; text.maxVisibleCharacters=0;
        }
        private void Update()
        {
            if(text==null)return;
            visible+=Time.unscaledDeltaTime*90;
            text.maxVisibleCharacters=Mathf.FloorToInt(visible);
        }
        public void OnPointerClick(PointerEventData eventData) => Complete();
        public void Complete(){ visible=int.MaxValue/2; if(text!=null)text.maxVisibleCharacters=int.MaxValue; }
        private void OnDisable(){if(text!=null)text.maxVisibleCharacters=int.MaxValue;}
    }
}
