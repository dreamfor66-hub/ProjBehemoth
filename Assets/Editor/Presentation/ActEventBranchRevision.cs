using System.Linq;
using DungeonSlash;
using UnityEditor;

internal static partial class ActProgressionUXPreparation
{
    static void RewriteLongChoices()
    {
        void Group(RandomEventData story,int pageIndex,int[] indices,string title,string narrative)
        {
            var page=story.pages[pageIndex];
            var existing=page.options.FirstOrDefault(o=>o.title==title);
            if(existing!=null)
            {var target=story.pages[existing.nextPage];if(!target.options.Any(o=>o.nextPage==pageIndex))target.options.Add(new EventOption{title="이야기로 돌아간다.",nextPage=pageIndex});Sync(story);return;}
            if(indices.Any(i=>i>=page.options.Count))return;
            var choices=indices.Select(i=>page.options[i]).ToList();var destination=story.pages.Count;
            var bindings=All<NpcApproachData>().SelectMany(p=>p.eventResponses.Select(r=>(asset:p,route:r)))
                .Where(b=>b.route.story==story&&b.route.page==pageIndex&&b.route.option<page.options.Count)
                .Select(b=>(b.asset,b.route,option:page.options[b.route.option])).ToArray();
            story.pages.Add(new EventPage{narrative=narrative,options=choices});
            story.pages[destination].options.Add(new EventOption{title="이야기로 돌아간다.",nextPage=pageIndex});
            var position=indices.Min();page.options.RemoveAll(choices.Contains);
            page.options.Insert(position,new EventOption{title=title,description="효과와 필요한 대가를 확인합니다.",nextPage=destination});
            foreach(var b in bindings)
            {
                b.route.page=choices.Contains(b.option)?destination:pageIndex;
                b.route.option=(choices.Contains(b.option)?choices:page.options).IndexOf(b.option);EditorUtility.SetDirty(b.asset);
            }
            Sync(story);
        }
        foreach(var story in All<RandomEventData>().Where(s=>!s.excludedFromRandomPool&&s.pages.Count>0))
        {
            switch(story.id)
            {
                case "Tooth":Group(story,0,new[]{0,1},"펼친 물건과 거래 조건을 살핀다.","중개인은 장부를 가리고 금니 부적을 손가락에 건다.\n\n“살 물건이 있나? 약이 남았다면 그것도 받지. 값을 먼저 듣고 결정하게.”");break;
                case "Shelter":Group(story,0,new[]{0,2},"용병을 도울 방법을 살핀다.","용병은 칼에서 손을 떼지 않은 채 찢어진 옆구리를 보인다.\n\n붕대를 감는 동안 누군가는 통로를 지켜야 한다. 회수견이 있다면 경계를 맡길 수도 있다.");break;
                case "Pilgrim":Group(story,0,new[]{0,2},"순례자가 가야 할 길을 묻는다.","노인이 등에 진 돌을 내려놓자, 지워진 이름들이 드러난다.\n\n여비를 보태면 다음 쉼터까지 갈 수 있다. 회수견이 있다면 위험한 길을 피해 갈 냄새를 짚어 줄 수 있다.");break;
                case "Training":Group(story,0,new[]{0,1,2},"인형의 결박과 가동 단계를 살핀다.","바깥 끈 아래에는 철사와 사슬이 따로 걸려 있다. 하나를 풀 때마다 다른 관절이 깨어날 것이다.\n\n어디까지 풀 것인가? 가동할 상대와 보상을 확인하고 결정한다.");break;
                case "MagicTeacherReturn":if(story.pages.Count>1)Group(story,1,new[]{0,1,2},"직접 공격하는 주문을 배운다.","노마법사는 교본을 펼치고 불탄 종이와 그을린 쇠고리를 나란히 놓는다.\n\n“기초를 넓힐 수도, 불꽃을 터뜨리거나 번개를 이어 붙일 수도 있지. 네가 쓸 힘을 골라 보게.”");break;
                case "MagicTeacherAdvanced":Group(story,0,new[]{0,1,2,3},"지팡이 끝에 맺힌 네 가지 주문을 살핀다.","노마법사는 지팡이를 눕혀 네 개의 자국을 가리킨다.\n\n추락하는 불덩이, 회전하는 번개, 얼음의 비, 꺼지지 않는 화염. 각 수업에 필요한 준비와 실제 주문의 효과를 확인한다.");break;
            }
        }
    }
}
