using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

public static partial class Station
{
    const string Dir="Assets/Station/";
    const string ScenePath=Dir+"Helio.unity";
    static Material shell,metal,orange,cyan,red,white,blue;
    static Mission game;
    static GameObject Node(string name,Vector3 p,Transform parent=null)
    {
        var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=p;return o;
    }
    static GameObject Part(string name,Vector3 p,Vector3 size,Material mat,bool solid=false,Transform parent=null,PrimitiveType type=PrimitiveType.Cube)
    {
        var o=GameObject.CreatePrimitive(type);o.name=name;
        o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=mat;
        if(!solid)Object.DestroyImmediate(o.GetComponent<Collider>());
        return o;
    }
    static T Save<T>(T asset,string path) where T:Object
    {
        AssetDatabase.CreateAsset(asset,Dir+path);return asset;
    }
    static Texture2D Map(string name)
    {
        string path="Assets/Art/"+name+".png";
        var t=(TextureImporter)AssetImporter.GetAtPath(path);
        if(name=="Relief")t.textureType=TextureImporterType.NormalMap;
        if(name=="Alloy")t.sRGBTexture=false;
        t.mipmapEnabled=true;t.filterMode=FilterMode.Trilinear;t.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static Material Paint(string name, Color color,string shader="Standard")
    {
        var m=new Material(Shader.Find(shader));m.color=color;return Save(m,name+".mat");
    }
    static void Materials()
    {
        shell=Paint("Deck",new Color(.46f,.62f,.75f));
        shell.mainTexture=Map("Hull");shell.mainTextureScale=new Vector2(4,7);
        shell.SetTexture("_BumpMap",Map("Relief"));shell.EnableKeyword("_NORMALMAP");
        shell.SetTexture("_MetallicGlossMap",Map("Alloy"));shell.EnableKeyword("_METALLICGLOSSMAP");
        metal=Paint("Graphite",new Color(.09f,.14f,.21f));
        white=Paint("Porcelain",new Color(.88f,.94f,1));
        orange=Paint("Amber",new Color(1,.49f,.09f),"Helio/Ceramic");orange.mainTexture=shell.mainTexture;
        red=Paint("Hazard",new Color(4,.025f,.07f),"Helio/Flux");
        cyan=Paint("Signal",new Color(.02f,2,2.6f),"Helio/Flux");
        blue=Paint("Beacon",new Color(3,1.2f,.015f),"Helio/Flux");blue.SetFloat("_Warp",.022f);
        foreach(Material mat in new[]{shell,orange,blue})EditorUtility.SetDirty(mat);
        var sky=new Material(Shader.Find("Skybox/Panoramic"));sky.mainTexture=Map("Orbit");
        RenderSettings.skybox=Save(sky,"Night.mat");
    }
    [InitializeOnLoadMethod]
    static void FirstLoad(){
        if(!Application.isBatchMode && !File.Exists(ScenePath) && !Directory.Exists(Dir))
            EditorApplication.delayCall+=Auto;
    }
    static void Auto(){
        if(!EditorApplication.isPlayingOrWillChangePlaymode && !Directory.Exists(Dir) && !SceneManager.GetActiveScene().isDirty) Create();
    }
    [MenuItem("Helio/1 Create station")]
    public static void Create()
    {
        if(File.Exists(ScenePath)){
            if(SceneManager.GetActiveScene().path!=ScenePath){
                if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())throw new System.OperationCanceledException();
                EditorSceneManager.OpenScene(ScenePath);
            }
            return;
        }
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())throw new System.OperationCanceledException();
        if(!Directory.Exists(Dir))AssetDatabase.CreateFolder("Assets","Station");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.productName="The Last of Run";
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        EditorSettings.serializationMode=SerializationMode.ForceText;
        Materials();
        game=Node("Flight director",Vector3.zero).AddComponent<Mission>();
        game.cells=new Transform[9];game.lasers=new Transform[9];game.drones=new Transform[3];
        game.consoles=new Transform[3];game.doors=new Animation[3];game.halo=blue;
        game.speaker=game.gameObject.AddComponent<AudioSource>();
        var fx=Node("Ion spray",Vector3.zero).AddComponent<ParticleSystem>();
        fx.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=fx.main;main.loop=false;main.playOnAwake=false;main.duration=.24f;
        main.startLifetime=.52f;main.startSpeed=3;main.startSize=.13f;
        fx.GetComponent<ParticleSystemRenderer>().sharedMaterial=blue;game.sparks=fx;
        var cam=Node("Main Camera",new Vector3(0,13,-7));cam.tag="MainCamera";
        game.eye=cam.AddComponent<Camera>();game.eye.fieldOfView=62;game.eye.farClipPlane=100;
        game.eye.useOcclusionCulling=true;game.eye.allowHDR=true;
        cam.transform.rotation=Quaternion.LookRotation(new Vector3(0,-13,9));cam.AddComponent<AudioListener>();
        Lighting();
        Pilot();
        for(int i=0;i<3;i++)Bay(i);
        Part("Pod",new Vector3(0,-.25f,86),new Vector3(16,.5f,8),shell,true);
        Part("Arrival",new Vector3(0,.03f,85),new Vector3(14,.04f,2),cyan);
        Part("Aft wall",new Vector3(0,1,-2),new Vector3(16,2,1),metal,true);
        EditorSceneManager.SaveScene(scene,ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
    }
    static void Bay(int index)
    {
        float z=index*28;
        var root=Node("Sector "+(index+1),new Vector3(0,0,z)).transform;
        Part("Tiles",new Vector3(0,-.25f,12),new Vector3(16,.5f,28),shell,true,root);
        foreach(int s in new[]{-1,1}){
            Part("Rail",new Vector3(s*8,.48f,12),new Vector3(.45f,1,28),metal,true,root);
            Part("Guide",new Vector3(s*8,1,12),new Vector3(.13f,.08f,28),cyan,false,root);
            for(int j=0;j<7;j++){
                Part("Frame",new Vector3(s*8,1,j*4),new Vector3(.8f,2,.8f),white,false,root);
                Part("Fin",new Vector3(s*9.2f,-.6f,j*4),new Vector3(2.4f,.7f,1.1f),metal,false,root);
            }
            Part("Bulkhead",new Vector3(s*5,1,25),new Vector3(6,2,1),metal,true,root);
            Part("Stripe",new Vector3(s*5,2.04f,25),new Vector3(6,.08f,.2f),cyan,false,root);
        }
        for(int j=0;j<3;j++){
            int id=index*3+j;
            float side=(id%2==0?1:-1);
            var anchor=Node("Cell "+id,new Vector3(side*5.7f,1,4+j*7),root);
            var ion=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Ion.fbx"));
            ion.transform.SetParent(anchor.transform,false);
            foreach(var r in ion.GetComponentsInChildren<Renderer>())r.sharedMaterial=orange;
            anchor.AddComponent<BoxCollider>().size=new Vector3(1.3f,1.8f,1.3f);
            Part("Core",Vector3.zero,new Vector3(.76f,.18f,.76f),blue,false,anchor.transform,PrimitiveType.Cylinder);
            game.cells[id]=anchor.transform;
            var laser=Part("Beam",new Vector3(0,.65f,6+j*7),new Vector3(5.5f,.28f,.3f),red,true,root);
            laser.GetComponent<Collider>().isTrigger=true;game.lasers[id]=laser.transform;
            Part("Cargo",new Vector3(-side*2.8f,.72f,4+j*7),new Vector3(3,1.44f,2),metal,true,root);
            Part("Cap",new Vector3(-side*2.8f,1.46f,4+j*7),new Vector3(2.9f,.1f,1.85f),white,false,root);
        }
        game.consoles[index]=Part("Relay",new Vector3(-2.8f,1,23),new Vector3(1.2f,2,1),cyan,true,root).transform;
        var door=Part("Airlock",new Vector3(0,1,25),new Vector3(4,2,.55f),white,true,root);
        var clip=new AnimationClip{legacy=true,wrapMode=WrapMode.ClampForever};
        clip.SetCurve("",typeof(Transform),"localPosition.y",AnimationCurve.EaseInOut(0,1,1.2f,-1.4f));
        clip.SetCurve("",typeof(Transform),"localPosition.z",AnimationCurve.Constant(0,1.2f,25));
        Save(clip,"Gate"+index+".anim");
        var a=door.AddComponent<Animation>();a.playAutomatically=false;a.AddClip(clip,"Open");a.clip=clip;game.doors[index]=a;
        var drone=Node("Surveyor",new Vector3(0,3,12),root).transform;game.drones[index]=drone;
        Part("Lens",Vector3.zero,Vector3.one*.63f,cyan,false,drone,PrimitiveType.Sphere);
        Part("Wing",Vector3.zero,new Vector3(1.7f,.13f,.3f),white,false,drone);
        Lamp(LightType.Point,new Vector3(0,4,z+12),new Color(.12f,.63f,1),2.5f);
        Lamp(LightType.Spot,new Vector3(-2,6,z+22),new Color(1,.58f,.2f),5).transform.rotation=Quaternion.Euler(90,0,0);
    }
}

