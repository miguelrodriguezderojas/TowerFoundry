import cv2
from PIL import Image,ImageDraw
for k in [1,14]:
 c=cv2.VideoCapture(f'D:/TowerFoundry/Recordings/TurretOrbiting/TurretOrbiting_Toma{k:03}.mp4');n=int(c.get(cv2.CAP_PROP_FRAME_COUNT));frames=range(0,n,30)
 out=Image.new('RGB',(1600,((len(frames)+7)//8)*135));d=ImageDraw.Draw(out)
 for j,f in enumerate(frames):
  c.set(cv2.CAP_PROP_POS_FRAMES,f);ok,b=c.read()
  if ok:
   im=Image.fromarray(cv2.cvtColor(b,cv2.COLOR_BGR2RGB));im.thumbnail((200,112));out.paste(im,(j%8*200,j//8*135));d.text((j%8*200,j//8*135+113),str(f),fill='white')
 out.save(f'D:/TowerFoundry/OrbitEdit/shot{k}.jpg')
