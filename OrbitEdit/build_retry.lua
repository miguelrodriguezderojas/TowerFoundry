local pm=resolve:GetProjectManager()
local p=pm:GetCurrentProject()
assert(p:GetName()=='TurretOrbiting','Unexpected project')

local mp=p:GetMediaPool()
local folder=mp:GetCurrentFolder()
assert(folder)
mp:SetCurrentFolder(folder)
print('Settings',p:SetSettings({timelineFrameRate='30',timelineResolutionWidth='2560',timelineResolutionHeight='1440'}))
local paths={}
for i=1,14 do paths[i]=string.format('D:/TowerFoundry/Recordings/TurretOrbiting/Edicion/Fases/Fase_%02d.mp4',i) end
local media=mp:ImportMedia(paths)
assert(#media==14,'Missing phases')
table.sort(media,function(a,b) return a:GetName()<b:GetName() end)
local info={}
for i,c in ipairs(media) do info[i]={mediaPoolItem=c} end
local tl=mp:CreateTimelineFromClips('Orbita - 14 fases (editable)',info)
assert(tl)
p:SetCurrentTimeline(tl)
print('Editable',tl:GetStartFrame(),tl:GetEndFrame(),#tl:GetItemListInTrack('video',1))
local final=mp:ImportMedia({'D:/TowerFoundry/Recordings/TurretOrbiting/Edicion/Torreta_Orbita_Construccion.mp4'})
assert(#final==1)
local master=mp:CreateTimelineFromClips('Torreta - Orbita continua FINAL',{{mediaPoolItem=final[1]}})
assert(master)
p:SetCurrentTimeline(master)
master:SetCurrentTimecode('01:00:05:00')
print('Final',master:GetStartFrame(),master:GetEndFrame(),#master:GetItemListInTrack('video',1))
print('Saved',pm:SaveProject())
print('Export',pm:ExportProject(p:GetName(),'D:/TowerFoundry/Recordings/TurretOrbiting/Edicion/TurretOrbiting_Editado.drp'))
resolve:OpenPage('edit')

