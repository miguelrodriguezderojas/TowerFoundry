import cv2,numpy as np,json
from pathlib import Path
root=Path('D:/TowerFoundry/Recordings/TurretOrbiting');out=Path('D:/TowerFoundry/OrbitEdit')
# Compare only scenery; exclude the evolving turret, cursor, and debug gizmos.
mask=np.ones((90,160),bool);mask[28:,48:112]=False;mask[:8]=False;mask[65:]=False
allv=[]
for p in sorted(root.glob('*.mp4')):
 c=cv2.VideoCapture(str(p));v=[]
 while True:
  ok,b=c.read()
  if not ok:break
  b=cv2.resize(b,(160,90));v.append(cv2.cvtColor(b,cv2.COLOR_BGR2GRAY)[mask])
 allv.append(np.array(v,np.float32));print(p.name,len(v),flush=True)
np.savez_compressed(out/'features.npz',*allv)
ref=allv[-1];bounds=np.rint(np.linspace(84,420,15)).astype(int)
plan=[]
for i,v in enumerate(allv):
 a,b=bounds[i:i+2];ds=((v[:,None,:]-ref[np.arange(a,b+1)][None,:,:])**2).mean(axis=2)
 matches=ds.argmin(axis=0);start=int(matches[0]);end=int(matches[-1]);err=float(ds.min(axis=0).mean())
 plan.append({'take':i+1,'start':start,'end':end,'reference':[int(a),int(b)],'error':err})
 print(plan[-1],flush=True)
(out/'plan.json').write_text(json.dumps(plan,indent=2))
