from pathlib import Path
import json
O=Path(__file__).resolve().parent
g=json.loads((O/'Generation.json').read_text('utf-8'))
for key,name,side in [('Attack','exec-ad09d598-aab0-4aea-ad05-bfff0333efc7.png','image-left in rear view'),('Portrait','exec-7405d287-5d58-41c3-b7a1-332e8004de8d.png','image-right in front view')]:
 e=next(x for x in g if x['key']==key)
 e['beforeTailCorrection']=e['source']
 e['source']=str(Path('C:/Users/user/.codex/generated_images/01a19882-a259-79b2-86bd-b7d1cd5fb4be')/name)
 e['tailCorrection']='Move only the ochre scarf tail to character LEFT shoulder ('+side+'); preserve helmet direction, pose and equipment. Exact follow-up prompts are saved separately in Tail-Correction-Prompts.json.'
(O/'Generation.json').write_text(json.dumps(g,ensure_ascii=False,indent=2),encoding='utf-8')
