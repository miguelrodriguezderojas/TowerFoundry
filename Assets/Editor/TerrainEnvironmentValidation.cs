using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;

/// <summary>Read-only scene checks and temporary-camera previews for the defensive arena.</summary>
public static class TerrainEnvironmentValidation
{
    const string Output = "output/terrain-review";
    static float[,] heights;
    static Vector3 terrainOrigin,terrainSize;
    static int resolution;
    static float Ground(Terrain terrain, Vector3 p)
    {
        float x=Mathf.Clamp((p.x-terrainOrigin.x)/terrainSize.x*(resolution-1),0,resolution-1);
        float z=Mathf.Clamp((p.z-terrainOrigin.z)/terrainSize.z*(resolution-1),0,resolution-1);
        int ix=Mathf.Min((int)x,resolution-2),iz=Mathf.Min((int)z,resolution-2);
        return terrainOrigin.y+terrainSize.y*Mathf.Lerp(Mathf.Lerp(heights[iz,ix],heights[iz,ix+1],x-ix),Mathf.Lerp(heights[iz+1,ix],heights[iz+1,ix+1],x-ix),z-iz);
    }

    static bool Hidden(Terrain terrain, Vector3 eye, Vector3 point)
    {
        int steps = Mathf.CeilToInt(Vector3.Distance(eye,point)*2);
        for(int k=1;k<steps;k++)
        {
            Vector3 p=Vector3.Lerp(eye,point,k/(float)steps);
            if(Ground(terrain,p)>p.y) return true;
        }
        return false;
    }

    [MenuItem("Tools/Tower Foundry/Environment/Validate terrain and spawn routes")]
    public static string Validate()
    {
        var terrain=Object.FindFirstObjectByType<Terrain>();
        if(!terrain)throw new InvalidOperationException("Open the terrain scene first.");
        resolution=terrain.terrainData.heightmapResolution;terrainOrigin=terrain.transform.position;terrainSize=terrain.terrainData.size;
        heights=terrain.terrainData.GetHeights(0,0,resolution,resolution);
        var eyes=new List<Vector3>();
        // Four platform footprints, with camera height AND the configured 1.5 m jump allowance.
        for(int level=0;level<4;level++)
        {
            float half=28-level*8, y=3.25f+level*4;
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)eyes.Add(new Vector3(8+x*half,y,8+z*half));
        }
        var sb=new StringBuilder();int errors=0;
        sb.AppendLine("GameScene environment validation - "+DateTime.Now.ToString("s"));
        sb.AppendLine("45 grid samples per spawn including edges; 36 platform viewpoints including jump height; terrain-only occlusion.");
        var targets=Object.FindObjectsByType<AttackableTarget>(FindObjectsSortMode.None);
        foreach(var spawn in Object.FindObjectsByType<HordeSpawn>(FindObjectsSortMode.None).OrderBy(s=>s.direction))
        {
            var bounds=spawn.GetComponent<BoxCollider>().bounds;
            var axis=new Vector3(bounds.center.x,0,bounds.center.z).normalized;
            var target=new Vector3(8,0,8)+axis*34;target.y=Ground(terrain,target);
            bool targetFound=NavMesh.SamplePosition(target,out var targetHit,3,NavMesh.AllAreas);
            int visible=0,tallVisible=0,onMesh=0,paths=0,attackPaths=0,groundHits=0;float min=9999,max=0;
            var attackTarget=targets.Where(t=>t.StartsUnlocked&&t.Direction==spawn.direction).OrderBy(t=>t.Tier).FirstOrDefault();
            for(int x=0;x<9;x++)for(int z=0;z<5;z++)
            {
                var p=new Vector3(Mathf.Lerp(bounds.min.x,bounds.max.x,x/8f),0,Mathf.Lerp(bounds.min.z,bounds.max.z,z/4f));
                p.y=Ground(terrain,p);
                if(eyes.Any(eye=>!Hidden(terrain,eye,p+Vector3.up*1.7f)))visible++;
                if(eyes.Any(eye=>!Hidden(terrain,eye,p+Vector3.up*3)))tallVisible++;
                if(Physics.Raycast(p+Vector3.up*100,Vector3.down,out var groundHit,200,1<<LayerMask.NameToLayer("Floor"))&&groundHit.collider is TerrainCollider)groundHits++;
                if(!NavMesh.SamplePosition(p,out var hit,1,NavMesh.AllAreas))continue;
                onMesh++;
                var path=new NavMeshPath();
                if(targetFound&&NavMesh.CalculatePath(hit.position,targetHit.position,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete)
                {
                    paths++;float length=0;for(int k=1;k<path.corners.Length;k++)length+=Vector3.Distance(path.corners[k-1],path.corners[k]);
                    min=Mathf.Min(min,length);max=Mathf.Max(max,length);
                }
                if(attackTarget&&NavMesh.CalculatePath(hit.position,attackTarget.GetAttackPosition(hit.position),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete)attackPaths++;
            }
            sb.AppendLine($"{spawn.name}: visible 1.7m={visible}/45; visible 3m={tallVisible}/45; terrain hits={groundHits}/45; on NavMesh={onMesh}/45; complete approach routes={paths}/45; length={min:F1}-{max:F1}m; initial attack target routes={attackPaths}/45 ({(attackTarget?attackTarget.name:"no starting target")}).");
            if(visible>0||onMesh!=45||paths!=45||groundHits!=45||(attackTarget&&attackPaths!=45))errors++;
        }
        var root=GameObject.Find("EnvironmentDetail");
        if(root)
        {
            var renderers=root.GetComponentsInChildren<Renderer>();
            int badMaterials=renderers.Count(r=>r.sharedMaterials.Any(m=>!m||!m.shader||!m.shader.isSupported));
            sb.AppendLine($"Environment: {renderers.Length} renderers; {root.GetComponentsInChildren<Collider>().Length} colliders; unsupported/missing materials={badMaterials}.");
            errors+=badMaterials;
        }
        sb.AppendLine("Failures="+errors+". This check does not substitute for a full wave balance playtest.");
        Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt",sb.ToString());
        Debug.Log(sb.ToString());return sb.ToString();
    }

    [MenuItem("Tools/Tower Foundry/Environment/Capture environment views")]
    public static void CaptureViews()
    {
        Directory.CreateDirectory(Output);
        var go=new GameObject("Environment review camera"){hideFlags=HideFlags.HideAndDontSave};
        var c=go.AddComponent<Camera>();c.enabled=false;c.farClipPlane=1500;c.nearClipPlane=.1f;c.fieldOfView=75;
        c.cullingMask=~(1<<LayerMask.NameToLayer("UI"));c.clearFlags=CameraClearFlags.Skybox;
        var rt=new RenderTexture(1440,1000,24);var prior=RenderTexture.active;bool originalFog=RenderSettings.fog;
        try
        {
            c.targetTexture=rt;
            var positions=new[]{new Vector3(0,430,-240),new Vector3(8,13.75f,8),new Vector3(8,13.75f,8),new Vector3(0,550,0),new Vector3(84,34,91),new Vector3(8,13.75f,8)};
            var targets=new[]{Vector3.zero,new Vector3(0,0,195),new Vector3(-186,-5,0),Vector3.zero,new Vector3(8,1,8),new Vector3(195,-3,0)};
            for(int i=0;i<positions.Length;i++)
            {
                // Disable distance fog only for the two high-altitude layout inspection images.
                RenderSettings.fog=(i==0||i==3)?false:originalFog;
                c.transform.position=positions[i];c.transform.LookAt(targets[i],i==3?Vector3.forward:Vector3.up);c.orthographic=i==3;c.orthographicSize=270;
                c.Render();RenderTexture.active=rt;
                var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                try{tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes(Output+"/after-"+i+".png",tex.EncodeToPNG());}
                finally{Object.DestroyImmediate(tex);}
            }
        }
        finally{RenderSettings.fog=originalFog;c.targetTexture=null;RenderTexture.active=prior;rt.Release();Object.DestroyImmediate(rt);Object.DestroyImmediate(go);}
        Debug.Log("Environment previews: "+Path.GetFullPath(Output));
    }
}
