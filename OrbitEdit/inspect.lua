p=resolve:GetProjectManager():GetCurrentProject()
mp=p:GetMediaPool()
clips=mp:GetRootFolder():GetClipList()
local f=io.open('D:/TowerFoundry/OrbitEdit/media.tsv','w')
for i,c in ipairs(clips) do
 local props=c:GetClipProperty()
 for k,v in pairs(props) do f:write(i,'\t',c:GetName(),'\t',k,'\t',tostring(v),'\n') end
end
f:close()
print('Metadata exported',#clips,p:GetTimelineCount())
