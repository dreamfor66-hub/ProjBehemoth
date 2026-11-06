from pathlib import Path
import urllib.request, json
out = Path(__file__).parent
urls = {
 'NPC2-Back.jpg': 'https://cdn.renderhub.com/andryuha1981/npc-knight2/npc-knight2-09.jpg',
 'NPC2-Pose.jpg': 'https://cdn.renderhub.com/andryuha1981/npc-knight2/npc-knight2-34.jpg',
 'Lion-Back.jpg': 'https://cdn.renderhub.com/andryuha1981/knight-lion/knight-lion-25.jpg',
 'KnightShield-Back.jpg': 'https://assetstorev1-prd-cdn.unity3d.com/package-screenshot/59c85a02-88db-4b01-bd9b-127c4a81c208_scaled.jpg',
 'Stylized-Knight.png': 'https://cdn1.epicgames.com/ue/product/Screenshot/HighresScreenshot00005-1920x1080-c322cf77d1ab2a601031fd8c389c3fe4.png',
}
record = []
for name, url in urls.items():
    try:
        request = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        data = urllib.request.urlopen(request, timeout=20).read()
        (out/name).write_bytes(data)
        record.append(dict(file=name,url=url,bytes=len(data)))
        print(name,len(data))
    except Exception as e:
        record.append(dict(file=name,url=url,error=str(e)))
        print(name,str(e))
(out/'Sources.json').write_text(json.dumps(record,indent=2),encoding='utf-8')
