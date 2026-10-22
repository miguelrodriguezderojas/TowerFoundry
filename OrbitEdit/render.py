import subprocess,json,imageio_ffmpeg,cv2
from pathlib import Path
work=Path('D:/TowerFoundry/OrbitEdit');out=Path('D:/TowerFoundry/Recordings/TurretOrbiting/Edicion');out.mkdir(exist_ok=True);parts=out/'Fases';parts.mkdir(exist_ok=True)
ff=imageio_ffmpeg.get_ffmpeg_exe();plan=json.loads((work/'plan.json').read_text())
for s in plan:
 src=out.parent/f'TurretOrbiting_Toma{s["take"]:03}.mp4';dst=parts/f'Fase_{s["take"]:02}.mp4'
 cmd=[ff,'-y','-v','error','-ss',str(s['start']/60),'-i',str(src),'-vf',f'trim=end_frame={s["end"]-s["start"]},setpts=N/(30*TB)','-r','30','-an','-c:v','libx264','-preset','fast','-crf','16','-pix_fmt','yuv420p','-movflags','+faststart',str(dst)]
 subprocess.run(cmd,check=True);print(dst.name,flush=True)
files=sorted(parts.glob('*.mp4'));(out/'concat.txt').write_text('\n'.join("file '"+p.as_posix()+"'" for p in files))
final=out/'Torreta_Orbita_Construccion.mp4';subprocess.run([ff,'-y','-v','error','-f','concat','-safe','0','-i',str(out/'concat.txt'),'-c','copy','-movflags','+faststart',str(final)],check=True)
c=cv2.VideoCapture(str(final));print('FINAL',c.get(cv2.CAP_PROP_FRAME_COUNT),c.get(cv2.CAP_PROP_FPS),c.get(cv2.CAP_PROP_FRAME_WIDTH),c.get(cv2.CAP_PROP_FRAME_HEIGHT),flush=True)
