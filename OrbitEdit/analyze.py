import cv2
from PIL import Image,ImageDraw
from pathlib import Path
root=Path('D:/TowerFoundry/Recordings/TurretOrbiting')
out=Image.new('RGB',(1400,14*155))
d=ImageDraw.Draw(out)
for i,p in enumerate(sorted(root.glob('*.mp4'))):
 c=cv2.VideoCapture(str(p)); n=int(c.get(cv2.CAP_PROP_FRAME_COUNT))
 print(p.name,n,c.get(cv2.CAP_PROP_FPS),c.get(cv2.CAP_PROP_FRAME_WIDTH),c.get(cv2.CAP_PROP_FRAME_HEIGHT))
 for j,f in enumerate([0,60,120,240,360,480,n-1]):
  c.set(0 if False else cv2.CAP_PROP_POS_FRAMES,min(f,n-1));ok,b=c.read()
  if ok:
   im=Image.fromarray(cv2.cvtColor(b,cv2.COLOR_BGR2RGB));im.thumbnail((200,130));out.paste(im,(j*200,i*155));d.text((j*200,i*155+130),f'{i+1:02} f{f}',fill='white')
 c.release()
out.save('D:/TowerFoundry/OrbitEdit/contact.jpg')
