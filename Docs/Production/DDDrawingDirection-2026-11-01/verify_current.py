from pathlib import Path
import time,datetime,json,os,sys
R=Path('E:/Github/Proj_Behemoth');F=R/'Docs/Production/AppliedColorDirection-2026-11-01';Q=R/'Temp/AppliedColor.request';O=Path(__file__).parent
def request(command):
 end=time.time()+180
 while Q.exists():
  if time.time()>end:raise TimeoutError('Previous command remains pending')
  time.sleep(.5)
 started=time.time();tmp=Q.with_suffix('.request.new');tmp.write_text(command,encoding='utf-8');os.replace(tmp,Q)
 return started
started=request('refresh');end=time.time()+240
while not (F/'Imported.txt').exists() or (F/'Imported.txt').stat().st_mtime<started:
 if time.time()>end:raise TimeoutError('Fresh Unity import acknowledgement')
 time.sleep(.5)
print('Fresh Unity imports acknowledged',flush=True)
results=json.loads((O/"FinalRuntimeChecks.json").read_text("utf-8")) if (O/"FinalRuntimeChecks.json").exists() else []
for mode in (sys.argv[1:] or ['npcs','merchant-monster','objects','backgrounds','events']):
 started=request(mode);folder='Backgrounds' if mode=='backgrounds' else mode;report=F/'Runtime'/folder/'AppliedReview.txt';end=time.time()+240
 while not report.exists() or report.stat().st_mtime<started:
  if time.time()>end:raise TimeoutError(mode+' did not finish')
  time.sleep(.5)
 text=report.read_text('utf-8-sig');summary=text.splitlines()[-1];entry=dict(mode=mode,report=str(report),summary=summary,finishedUtc=datetime.datetime.now(datetime.timezone.utc).isoformat());results=[r for r in results if r["mode"]!=mode];results.append(entry);print(mode+': '+summary,flush=True)
 (O/'FinalRuntimeChecks.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
 if '0 failures.' not in summary:raise RuntimeError('Runtime fixture failed: '+mode)
print('Scoped current-art runtime matrix complete',flush=True)
