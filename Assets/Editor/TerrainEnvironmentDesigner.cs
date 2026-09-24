using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

/// <summary>Editor-only, deterministic environment pass for GameScene. The source terrain is preserved.</summary>
public static class TerrainEnvironmentDesigner
{
    const string Folder = "Assets/Environment/GameScene";
    const string SourceTerrain = "Assets/New Terrain.asset";
    const string Machines = "Assets/Sci-Fi Styled Modular Pack/Prefabs/Machines/";
    static Terrain terrain;
    static Material rock, steel, concrete, cable, amber, cyan;
    static Mesh[] stones;
    static System.Random random;
    static readonly Vector2 Centre = new Vector2(8, 8);
    static readonly Vector2[] Spawns = { new Vector2(0,195), new Vector2(195.7f,0), new Vector2(0,-181.9f), new Vector2(-186.57f,0) };

    [MenuItem("Tools/Tower Foundry/Environment/Apply terrain and environment design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().path != "Assets/Scenes/GameScene.unity")
            throw new InvalidOperationException("Open GameScene in Edit mode first.");
        terrain = Object.FindFirstObjectByType<Terrain>();
        if (!terrain) throw new InvalidOperationException("GameScene requires its Terrain.");
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        Undo.IncrementCurrentGroup();
        int undo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Improve GameScene terrain and environment");
        var source = AssetDatabase.LoadAssetAtPath<TerrainData>(SourceTerrain);
        string path = Folder + "/GameSceneTerrain.asset";
        var data = AssetDatabase.LoadAssetAtPath<TerrainData>(path);
        if (!data) { AssetDatabase.CopyAsset(SourceTerrain, path); data = AssetDatabase.LoadAssetAtPath<TerrainData>(path); }
        Undo.RegisterCompleteObjectUndo(data, "Sculpt and paint terrain");
        Undo.RecordObject(terrain, "Assign scene terrain");
        var collider = terrain.GetComponent<TerrainCollider>();
        Undo.RecordObject(collider, "Assign terrain collider");
        terrain.terrainData = data;
        collider.terrainData = data;
        ConfigureTerrainLayers();
        Sculpt(source, data);
        Paint(data);
        terrain.Flush();
        Physics.SyncTransforms();
        var parent = terrain.transform.parent;
        var old = parent.Find("EnvironmentDetail");
        if (old) Undo.DestroyObjectImmediate(old.gameObject);
        var root = Group("EnvironmentDetail", parent);
        random = new System.Random(230926);
        MakeAssets();
        DressRocks(Group("Rock formations", root));
        Landmarks(Group("Sector landmarks", root));
        BaseApron(Group("Base service apron", root));
        Lighting();
        EditorUtility.SetDirty(data);
        EditorSceneManager.MarkSceneDirty(terrain.gameObject.scene);
        AssetDatabase.SaveAssets();
        Undo.CollapseUndoOperations(undo);
        Debug.Log("Environment applied. Rebuild navigation and validate before saving GameScene.");
    }

    static float Smooth(float a, float b, float v) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, v));
    static float Hill(float x, float z, float cx, float cz, float sx, float sz, float height)
        => height * Mathf.Exp(-((x-cx)*(x-cx)/(sx*sx)+(z-cz)*(z-cz)/(sz*sz))*2);

    // The original layers reference greyscale displacement images imported as normal maps.
    // Derive true tangent-space normals in scene-owned assets; do not change the shared imports.
    public static void ConfigureTerrainLayers()
    {
        terrain=Object.FindFirstObjectByType<Terrain>();
        var source=AssetDatabase.LoadAssetAtPath<TerrainData>(SourceTerrain);
        var layers=new TerrainLayer[source.terrainLayers.Length];
        for(int i=0;i<layers.Length;i++)
        {
            var original=source.terrainLayers[i];string path=Folder+"/"+original.name+".terrainlayer";
            var layer=AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if(!layer){layer=Object.Instantiate(original);layer.name=original.name;AssetDatabase.CreateAsset(layer,path);}
            string normalPath=Folder+"/"+original.name+"_Normal.png";
            if(!File.Exists(normalPath)&&original.normalMapTexture)
            {
                var heightImage=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
                var normalImage=new Texture2D(1024,1024,TextureFormat.RGBA32,false,true);
                try
                {
                    heightImage.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(original.normalMapTexture)));
                    var pixels=heightImage.GetPixels32();int w=heightImage.width,h=heightImage.height;
                    var output=new Color32[1024*1024];int dx=Mathf.Max(1,w/1024),dy=Mathf.Max(1,h/1024);
                    for(int z=0;z<1024;z++)for(int x=0;x<1024;x++)
                    {
                        int sx=x*w/1024,sz=z*h/1024;
                        float left=pixels[sz*w+(sx-dx+w)%w].r/255f,right=pixels[sz*w+(sx+dx)%w].r/255f;
                        float down=pixels[((sz-dy+h)%h)*w+sx].r/255f,up=pixels[((sz+dy)%h)*w+sx].r/255f;
                        Vector3 n=new Vector3((left-right)*4,(down-up)*4,1).normalized;
                        output[z*1024+x]=new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
                    }
                    normalImage.SetPixels32(output);normalImage.Apply();File.WriteAllBytes(normalPath,normalImage.EncodeToPNG());
                }
                finally{Object.DestroyImmediate(heightImage);Object.DestroyImmediate(normalImage);}
                AssetDatabase.ImportAsset(normalPath);
                var importer=(TextureImporter)AssetImporter.GetAtPath(normalPath);
                importer.textureType=TextureImporterType.NormalMap;importer.convertToNormalmap=false;importer.sRGBTexture=false;
                importer.maxTextureSize=1024;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Repeat;importer.SaveAndReimport();
            }
            layer.normalMapTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);layer.normalScale=.75f;
            EditorUtility.SetDirty(layer);layers[i]=layer;
        }
        terrain.terrainData.terrainLayers=layers;EditorUtility.SetDirty(terrain.terrainData);terrain.Flush();AssetDatabase.SaveAssets();
    }

    static void Sculpt(TerrainData source, TerrainData data)
    {
        int n = source.heightmapResolution;
        var heights = source.GetHeights(0, 0, n, n);
        for (int z=0; z<n; z++) for (int x=0; x<n; x++)
        {
            float wx = -250 + x*500f/(n-1), wz = -250 + z*500f/(n-1);
            float y = heights[z,x]*700 + terrain.transform.position.y;
            // Broad traversable berms shield the entire 100 m spawn frontage. No narrow gates.
            for (int side=0; side<4; side++)
            {
                float across = side%2==0 ? wx : wz;
                float along = side==0 ? wz : side==1 ? wx : side==2 ? -wz : -wx;
                float ridge = side==0 ? 166 : side==1 ? 166 : side==2 ? 154 : 155;
                ridge += 2.5f*Mathf.Sin(across*.043f+side);
                float target = (side==3 ? -3.0f : -1.6f) + .4f*Mathf.Sin(across*.065f+side);
                target -= 11f*Mathf.Pow((along-ridge)/30f,2);
                float blend = 1-Smooth(61,90,Mathf.Abs(across));
                y = Mathf.Lerp(y, Mathf.Max(y,target), blend);
            }
            // Foothills sit between the four attack fans; the central arena stays open.
            y += Hill(wx,wz,115,143,46,35,8) + Hill(wx,wz,-126,139,38,49,11);
            y += Hill(wx,wz,144,-123,44,38,7) + Hill(wx,wz,-139,-123,40,48,9);
            y += Hill(wx,wz,78,106,28,32,2.4f) + Hill(wx,wz,-95,-85,32,29,2.1f);
            // Vary the continuous skyline without moving the map boundaries or spawn depressions.
            float edge = Mathf.Max(Mathf.Abs(wx),Mathf.Abs(wz));
            float band = Smooth(207,231,edge);
            float variation = 9*Mathf.Sin(wx*.031f+wz*.014f) + 6*Mathf.Cos(wz*.052f-wx*.011f);
            y += band*variation;
            heights[z,x] = Mathf.Clamp01((y-terrain.transform.position.y)/700f);
        }
        data.SetHeights(0,0,heights);
    }

    static float RoadDistance(Vector2 p)
    {
        float best = 999;
        for(int i=0;i<Spawns.Length;i++)
        {
            Vector2 end=Spawns[i], axis=(end-Centre).normalized, normal=new Vector2(-axis.y,axis.x);
            float along=Vector2.Dot(p-Centre,axis), length=(end-Centre).magnitude;
            if(along<23 || along>length+4) continue;
            float bend=Mathf.Sin(Mathf.Clamp01((along-30)/(length-30))*Mathf.PI)*3.5f*Mathf.Sin(along*.024f+i);
            float cross=Mathf.Abs(Vector2.Dot(p-Centre,normal)-bend);
            float width=7.5f+2*Mathf.Sin(along*.047f+i)+Smooth(100,180,along)*3;
            best=Mathf.Min(best,cross/width);
        }
        return best;
    }

    static void Paint(TerrainData data)
    {
        int n=data.alphamapResolution;
        var a=new float[n,n,6];
        for(int z=0;z<n;z++) for(int x=0;x<n;x++)
        {
            float u=x/(float)(n-1),v=z/(float)(n-1),wx=u*500-250,wz=v*500-250;
            float slope=data.GetSteepness(u,v),height=data.GetInterpolatedHeight(u,v)+terrain.transform.position.y;
            float noise=Mathf.PerlinNoise(wx*.032f+18,wz*.032f+19);
            float broad=Mathf.PerlinNoise(wx*.011f+6,wz*.011f+4);
            float cliff=Smooth(24,53,slope), scree=Smooth(8,30,slope)*(1-cliff);
            float high=Smooth(1,19,height);
            float rd=RoadDistance(new Vector2(wx,wz));
            float road=1-Smooth(.65f+noise*.12f,1.45f+noise*.2f,rd);
            float apron=1-Smooth(1,9,Mathf.Max(Mathf.Abs(wx-8),Mathf.Abs(wz-8))-28);
            float dirt=Mathf.Max(road*.88f,apron*.92f);
            a[z,x,0]=(1-cliff)*(1-high)*(1-dirt)*(.15f+.25f*broad);
            a[z,x,1]=(1-cliff)*(.06f+noise*.08f+dirt*.70f);
            a[z,x,2]=(1-cliff)*(1-high)*(1-dirt)*(.34f+.3f*noise);
            a[z,x,3]=(1-cliff)*(.04f+scree*.65f+high*.55f+dirt*.23f);
            a[z,x,4]=cliff*(.17f+.20f*broad);
            a[z,x,5]=cliff*(.83f-.20f*broad)+high*.17f;
            float sum=0;for(int l=0;l<6;l++)sum+=a[z,x,l];
            for(int l=0;l<6;l++)a[z,x,l]/=sum;
        }
        data.SetAlphamaps(0,0,a);
    }

    static Material Mat(string name,Color color,float metallic=0,float smooth=.2f,Color? emission=null)
    {
        string path=Folder+"/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
        m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smooth);
        m.enableInstancing=true;
        if(emission.HasValue){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission.Value);}
        EditorUtility.SetDirty(m);return m;
    }

    static void MakeAssets()
    {
        rock=Mat("Weathered rock",new Color(.64f,.66f,.67f));
        rock.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/2D/Terrain/RockFace/rock_face_04_diff_4k.jpg"));
        steel=Mat("Weathered steel",new Color(.18f,.23f,.26f),.65f,.3f);
        concrete=Mat("Foundation concrete",new Color(.29f,.30f,.29f));
        cable=Mat("Conduit rubber",new Color(.06f,.08f,.09f),.15f,.2f);
        amber=Mat("Amber marker",new Color(.8f,.38f,.08f),.3f,.3f,new Color(1.2f,.40f,.05f));
        cyan=Mat("Cyan marker",new Color(.07f,.5f,.62f),.3f,.3f,new Color(.07f,.8f,1.1f));
        stones=new Mesh[4];
        for(int i=0;i<4;i++)
        {
            string path=Folder+"/Rock"+i+".asset";
            var mesh=RockMesh(i);var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(existing){EditorUtility.CopySerialized(mesh,existing);Object.DestroyImmediate(mesh);mesh=existing;}
            else AssetDatabase.CreateAsset(mesh,path);
            stones[i]=mesh;
        }
    }

    static Mesh RockMesh(int seed)
    {
        var rng=new System.Random(98+seed*71);var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
        const int segments=11,rings=6;var grid=new Vector3[rings,segments];
        for(int r=0;r<rings;r++) for(int s=0;s<segments;s++)
        {
            float y=r/(float)(rings-1),angle=s*Mathf.PI*2/segments;
            float radius=(.73f+.27f*Mathf.Sin(y*Mathf.PI))*(1-y*y*.86f);
            radius*=.8f+(float)rng.NextDouble()*.35f;
            grid[r,s]=new Vector3(Mathf.Cos(angle)*radius+(y*y*.27f),y*1.65f-.22f+(float)rng.NextDouble()*.14f,Mathf.Sin(angle)*radius);
        }
        void Triangle(Vector3 a,Vector3 b,Vector3 c)
        {
            var normal=Vector3.Cross(b-a,c-a).normalized;
            int axis=Mathf.Abs(normal.y)>.6f?1:Mathf.Abs(normal.x)>.6f?0:2;
            foreach(var p in new[]{a,b,c}){tris.Add(verts.Count);verts.Add(p);uv.Add(axis==1?new Vector2(p.x,p.z):axis==0?new Vector2(p.z,p.y):new Vector2(p.x,p.y));}
        }
        for(int r=0;r<rings-1;r++)for(int s=0;s<segments;s++)
        {int next=(s+1)%segments;Triangle(grid[r,s],grid[r+1,s],grid[r,next]);Triangle(grid[r,next],grid[r+1,s],grid[r+1,next]);}
        for(int s=0;s<segments;s++)Triangle(grid[rings-1,s],new Vector3(.27f,1.60f,0),grid[rings-1,(s+1)%segments]);
        var mesh=new Mesh{name="WeatheredRock"+seed};mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }

    static Transform Group(string name,Transform parent)
    {
        var go=new GameObject(name);Undo.RegisterCreatedObjectUndo(go,"Add environment group");
        go.transform.SetParent(parent,false);go.transform.position=Vector3.zero;return go.transform;
    }
    static float Ground(float x,float z)=>terrain.SampleHeight(new Vector3(x,0,z))+terrain.transform.position.y;
    static float R(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
    static void StaticCollider(GameObject go)
    {
        go.layer=LayerMask.NameToLayer("Floor");
        GameObjectUtility.SetStaticEditorFlags(go,StaticEditorFlags.BatchingStatic|StaticEditorFlags.OccludeeStatic|StaticEditorFlags.OccluderStatic);
    }
    static GameObject Stone(Transform parent,string name,float x,float z,Vector3 scale,float rotation)
    {
        var go=new GameObject(name);Undo.RegisterCreatedObjectUndo(go,"Place rock");go.transform.SetParent(parent,false);
        go.transform.position=new Vector3(x,Ground(x,z),z);go.transform.localScale=scale;go.transform.rotation=Quaternion.Euler(0,rotation,0);
        var mesh=stones[random.Next(stones.Length)];go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=rock;
        go.AddComponent<MeshCollider>().sharedMesh=mesh;StaticCollider(go);return go;
    }
    static void DressRocks(Transform parent)
    {
        Vector2[] centres={new Vector2(-127,143),new Vector2(114,149),new Vector2(146,-122),new Vector2(-136,-130),
            new Vector2(-183,101),new Vector2(-174,-96),new Vector2(181,105),new Vector2(174,-106),
            new Vector2(-94,193),new Vector2(102,191),new Vector2(-106,-189),new Vector2(98,-187),
            new Vector2(87,111),new Vector2(-96,-88),new Vector2(-88,104),new Vector2(103,-90)};
        for(int k=0;k<centres.Length;k++)
        {
            var group=Group("Outcrop "+(k+1).ToString("00"),parent);
            for(int j=0;j<5;j++)
            {
                float x=centres[k].x+R(-9,9),z=centres[k].y+R(-8,8),size=j==0?R(3,5.5f):R(.65f,2.6f);
                Stone(group,"Rock "+j,x,z,new Vector3(size*R(1,1.5f),size*R(.5f,1),size*R(.8f,1.3f)),R(0,360));
            }
        }
    }

    static GameObject Primitive(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material material,bool collision=true)
    {
        var go=GameObject.CreatePrimitive(type);Undo.RegisterCreatedObjectUndo(go,"Add environment detail");go.name=name;go.transform.SetParent(parent,false);
        go.transform.position=pos;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;
        if(!collision)Object.DestroyImmediate(go.GetComponent<Collider>());
        StaticCollider(go);return go;
    }
    static void Rod(Transform parent,string name,Vector3 a,Vector3 b,float radius,Material material,bool collision=true)
    {
        var go=Primitive(parent,name,PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(radius*2,Vector3.Distance(a,b)*.5f,radius*2),material,collision);
        go.transform.rotation=Quaternion.FromToRotation(Vector3.up,(b-a).normalized);
    }
    static GameObject Prop(Transform parent,string name,string asset,float x,float z,float yaw,float scale=1)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(asset);
        if(!prefab)throw new InvalidOperationException("Missing environment prefab "+asset);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);Undo.RegisterCreatedObjectUndo(go,"Place environment prop");
        go.name=name;go.transform.SetParent(parent,false);go.transform.position=new Vector3(x,Ground(x,z),z);go.transform.rotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=Vector3.one*scale;
        var renderers=go.GetComponentsInChildren<Renderer>();var b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);
        go.transform.position+=Vector3.up*(Ground(x,z)-b.min.y-.05f);
        foreach(var t in go.GetComponentsInChildren<Transform>())StaticCollider(t.gameObject);
        // Imported dressing contains no gameplay scripts. Give solid props conservative baked collision.
        if(go.GetComponentsInChildren<Collider>().Length==0)
        {var box=go.AddComponent<BoxCollider>();box.center=go.transform.InverseTransformPoint(b.center+Vector3.up*(Ground(x,z)-b.min.y-.05f));box.size=new Vector3(b.size.x/scale,b.size.y/scale,b.size.z/scale);}
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }

    static void Landmarks(Transform parent)
    {
        var north=Group("North - abandoned relay",parent);float x=73,z=143,y=Ground(x,z);
        Primitive(north,"Relay footing",PrimitiveType.Cube,new Vector3(x,y+.25f,z),new Vector3(5,.8f,5),concrete);
        for(int leg=0;leg<3;leg++)
        {
            float a=leg*Mathf.PI*2/3,b=(leg+1)*Mathf.PI*2/3;
            Vector3 p=new Vector3(x+Mathf.Cos(a)*1.45f,y+.5f,z+Mathf.Sin(a)*1.45f),q=new Vector3(x+Mathf.Cos(b)*1.45f,y+.5f,z+Mathf.Sin(b)*1.45f);
            Rod(north,"Mast leg",p,p+Vector3.up*13,.12f,steel);
            for(int k=0;k<4;k++)Rod(north,"Truss brace",p+Vector3.up*(k*3),q+Vector3.up*((k+1)*3),.065f,steel,false);
        }
        Primitive(north,"Relay panel",PrimitiveType.Cube,new Vector3(x,y+11,z),new Vector3(5.5f,2.3f,.4f),steel);
        Primitive(north,"Panel indicator",PrimitiveType.Cube,new Vector3(x,y+11,z-.24f),new Vector3(4.5f,.08f,.08f),cyan,false);
        Rod(north,"Aerial",new Vector3(x,y+12,z),new Vector3(x,y+17,z),.085f,steel,false);
        Primitive(north,"Beacon",PrimitiveType.Sphere,new Vector3(x,y+17,z),Vector3.one*.3f,amber,false);
        Prop(north,"Relay cabinet",Machines+"generator.prefab",x+5,z-1,20);

        var east=Group("East - supply depot",parent);
        Prop(east,"Abandoned cargo A",Machines+"container_big.prefab",147,-68,17,1.8f);
        Prop(east,"Abandoned cargo B",Machines+"container_big.prefab",154,-76,-12,1.4f);
        Prop(east,"Power module",Machines+"Battery_big.prefab",140,-75,100,1.1f);
        for(int i=0;i<3;i++)Prop(east,"Drum "+i,"Assets/WONILMAX/Sci-Fi Barrel Pack/Prefabs/Sci-Fi Barrel_Grey.prefab",143+i*1.2f,-81,20+i*47);

        var west=Group("West - fractured ridge",parent);
        for(int i=0;i<7;i++)Stone(west,"Fractured slab "+i,-149+R(-11,11),76+R(-12,12),new Vector3(R(2.7f,5),R(4,8),R(2.2f,4)),R(0,360));

        var south=Group("South - disused conduit",parent);
        for(int i=0;i<4;i++)
        {
            float px=-84+i*8,pz=-137-i*2,py=Ground(px,pz);
            Primitive(south,"Pipe footing "+i,PrimitiveType.Cube,new Vector3(px,py+.7f,pz),new Vector3(2,1.8f,3.4f),concrete);
            Rod(south,"Conduit section "+i,new Vector3(px-3.7f,py+2,pz),new Vector3(px+3.7f,py+2,pz-1.8f),.85f,steel);
            Rod(south,"Coupling "+i,new Vector3(px-3.4f,py+2,pz-.1f),new Vector3(px-2.95f,py+2,pz-.2f),1,concrete);
        }
        Prop(south,"Disconnected pump",Machines+"generator.prefab",-94,-134,-30,1.5f);
    }

    static void BaseApron(Transform parent)
    {
        foreach(var corner in new[]{new Vector2(-25,-25),new Vector2(41,-25),new Vector2(-25,41),new Vector2(41,41)})
        {
            var p=new Vector3(corner.x,Ground(corner.x,corner.y),corner.y);
            Primitive(parent,"Service footing",PrimitiveType.Cube,p+Vector3.up*.12f,new Vector3(4.8f,.4f,4.8f),concrete);
            var storage=Prop(parent,"Maintenance cache",Machines+"storage_container_small.prefab",corner.x,corner.y,corner.x<0?45:-45,.65f);
            storage.transform.position+=Vector3.up*.3f;PrefabUtility.RecordPrefabInstancePropertyModifications(storage.transform);
            Vector2 towards=Vector2.Lerp(corner,Centre,.13f);
            Vector3 a=p+new Vector3(1,.32f,1),b=new Vector3(towards.x,Ground(towards.x,towards.y)+.32f,towards.y);
            Rod(parent,"Service conduit",a,b,.12f,cable,false);
        }
        // Low markers flank the approaches; emissive materials add no additional realtime lights.
        for(int side=0;side<4;side++)
        {
            Vector2 axis=(Spawns[side]-Centre).normalized,normal=new Vector2(-axis.y,axis.x);
            foreach(int sign in new[]{-1,1}) for(int step=0;step<2;step++)
            {
                Vector2 p=Centre+axis*(47+step*23)+normal*(13*sign);
                float y=Ground(p.x,p.y);
                Primitive(parent,"Approach bollard",PrimitiveType.Cube,new Vector3(p.x,y+.55f,p.y),new Vector3(.35f,1.3f,.35f),steel);
                Primitive(parent,"Approach reflector",PrimitiveType.Cube,new Vector3(p.x,y+1.08f,p.y),new Vector3(.39f,.14f,.39f),side%2==0?cyan:amber,false);
            }
        }
    }

    public static void Lighting()
    {
        var renderSettings=typeof(RenderSettings).GetMethod("GetRenderSettings",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)?.Invoke(null,null) as Object;
        if(renderSettings)Undo.RecordObject(renderSettings,"Improve night lighting");
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.40f,.47f,.60f);
        RenderSettings.ambientEquatorColor=new Color(.28f,.33f,.40f);
        RenderSettings.ambientGroundColor=new Color(.18f,.21f,.25f);
        RenderSettings.ambientIntensity=1;
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogColor=new Color(.055f,.073f,.10f);RenderSettings.fogStartDistance=115;RenderSettings.fogEndDistance=520;
        var light=Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l=>l.type==LightType.Directional);
        Undo.RecordObject(light,"Moonlight");Undo.RecordObject(light.transform,"Moonlight direction");
        light.intensity=.9f;light.useColorTemperature=true;light.colorTemperature=10500;
        light.transform.rotation=Quaternion.Euler(48,-32,0);light.shadows=LightShadows.Soft;light.shadowStrength=.7f;
    }

    [MenuItem("Tools/Tower Foundry/Environment/Rebuild environment navigation")]
    public static void RebuildNavigation()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode first.");
        var surface=Object.FindFirstObjectByType<NavMeshSurface>();
        if(!surface)throw new InvalidOperationException("Missing NavMeshSurface.");
        Physics.SyncTransforms();Undo.RecordObject(surface,"Rebuild terrain navigation");
        surface.BuildNavMesh();
        var built=surface.navMeshData;
        if(!built)throw new InvalidOperationException("Navigation bake failed.");
        string path=Folder+"/GameSceneNavMesh.asset";
        var saved=AssetDatabase.LoadAssetAtPath<NavMeshData>(path);
        if(saved){surface.RemoveData();EditorUtility.CopySerialized(built,saved);surface.navMeshData=saved;surface.AddData();Object.DestroyImmediate(built);EditorUtility.SetDirty(saved);}
        else AssetDatabase.CreateAsset(built,path);
        EditorUtility.SetDirty(surface);AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(surface.gameObject.scene);
        Debug.Log("Environment navigation rebuilt: "+NavMesh.CalculateTriangulation().vertices.Length+" vertices.");
    }
}
