import concurrent.futures,json,urllib.request
from pathlib import Path
folder=Path(__file__).parent/'References';folder.mkdir(exist_ok=True)
entries=[('HolyFountain','Ruins/holy-fountain'),('HeirloomChest','All/heirloom-chest'),('Bookshelf','Ruins/bookshelf'),('HoodedShrew','Courtyard/hooded-shrew'),('DiscardedPack','All/discarded-pack'),('StackOfBooks','All/stack-of-books'),('TravellersTent','Weald/travellers-tent'),('SuitOfArmor','Ruins/suit-of-armor')]
def get(row):
    name,slug=row;url='https://darkestsidekick.github.io/Images/Curios/'+slug+'.png';data=urllib.request.urlopen(url,timeout=35).read();(folder/(name+'.png')).write_bytes(data);return {'name':name,'url':url,'page':'https://darkestsidekick.github.io/','copyright':'Actual Darkest Dungeon curio artwork, Red Hook Studios. Reference only.'}
with concurrent.futures.ThreadPoolExecutor(max_workers=4)as pool:
    results=[]
    for row in entries:
        try:results.append(pool.submit(get,row))
        except Exception as e:print(type(e).__name__)
    output=[]
    for f in results:
        try:output.append(f.result())
        except Exception as e:print(str(e)[:100])
(folder/'Sources.json').write_text(json.dumps(output,indent=2),encoding='utf-8');print(len(output),'actual DD curio references downloaded')
