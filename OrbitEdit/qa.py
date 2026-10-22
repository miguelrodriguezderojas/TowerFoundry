import cv2,json
from PIL import Image,ImageDraw
from pathlib import Path
out=Path('D:/TowerFoundry/OrbitEdit');plan=json.loads((out/'plan.json').read_text());sheet=Image.new('RGB',(1000,14*165));d=ImageDraw.Draw(sheet)
for i,s in enumerate(plan):
 c=cv2.VideoCapture(f'D:/TowerFoundry/Recordings/TurretOrbiting/TurretOrbiting_Toma{s["take"]:03}.mp4')
 for j,f in enumerate([s['start'],s['end']-1]):
  c.set(cv2.CAP_PROP_POS_FRAMES,f);ok,b=c.read();im=Image.fromarray(cv2.cvtColor(b,cv2.COLOR_BGR2RGB));im.thumbnail((280,157));sheet.paste(im,(j*500,i*165));d.text((j*500+282,i*165+20),f'Fase {i+1}\nf{f}',fill='white')
 c.release()
sheet.save(out/'cuts.jpg')
