import numpy as np,json,subprocess,imageio_ffmpeg
from PIL import Image,ImageDraw
from pathlib import Path
root=Path('D:/TowerFoundry/Recordings/OrbitingV2');out=Path('D:/TowerFoundry/OrbitEditV2');ff=imageio_ffmpeg.get_ffmpeg_exe()
mask=np.ones((90,160),bool);mask[16:,48:112]=False;mask[:8]=False;mask[65:]=False
allv=[];thumbs=[]
for p in sorted(root.glob('*.mp4')):
 r=subprocess.run([ff,'-v','error','-i',str(p),'-vf','scale=160:90,format=gray','-f','rawvideo','-'],capture_output=True,check=True)
 arr=np.frombuffer(r.stdout,np.uint8).reshape(-1,90,160);thumbs.append(arr);allv.append(arr[:,mask].astype(np.float32));print(p.name,len(arr),flush=True)
np.savez_compressed(out/'features.npz',*allv)
ref=allv[-1];bounds=np.rint(np.linspace(84,420,16)).astype(int);plan=[]
for i,v in enumerate(allv):
 a,b=bounds[i:i+2];q=ref[a:b+1];ds=(np.mean(v*v,axis=1)[:,None]+np.mean(q*q,axis=1)[None,:]-2*(v@q.T)/v.shape[1]);m=ds.argmin(axis=0)
 s={'take':i+1,'start':int(m[0]),'end':int(m[-1]),'reference':[int(a),int(b)],'error':float(ds.min(axis=0).mean())};plan.append(s);print(s,flush=True)
(out/'plan.json').write_text(json.dumps(plan,indent=2))
sheet=Image.new('RGB',(640,15*110));d=ImageDraw.Draw(sheet)
for i,s in enumerate(plan):
 for j,f in enumerate([s['start'],s['end']-1]):
  im=Image.fromarray(thumbs[i][f]).convert('RGB').resize((160,90));sheet.paste(im,(j*320,i*110));d.text((j*320+162,i*110+20),f'Fase {i+1}\nf{f}',fill='white')
sheet.save(out/'cuts.jpg')
