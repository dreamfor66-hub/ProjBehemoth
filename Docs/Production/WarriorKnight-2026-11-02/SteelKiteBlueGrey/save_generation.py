from pathlib import Path
import json
O=Path(__file__).resolve().parent
prompts=json.loads((O/'Prompts-Initial.json').read_text('utf-8'))+json.loads((O/'Prompts-Rollout.json').read_text('utf-8'))
sources={e['key']:e['source'] for e in json.loads((O/'Sources.json').read_text('utf-8'))}
for e in prompts:e['source']=sources[e['key']]
(O/'Generation.json').write_text(json.dumps(prompts,ensure_ascii=False,indent=2),encoding='utf-8')
print('Saved complete generation manifest:',len(prompts))
