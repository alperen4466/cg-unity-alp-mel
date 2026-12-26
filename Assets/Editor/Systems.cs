using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

public static partial class Station
{
    static Light Lamp(LightType type,Vector3 p,Color color,float energy)
    {
        Light l=Node(type.ToString(),p).AddComponent<Light>();
        l.type=type;l.color=color;l.intensity=energy;l.range=13;l.spotAngle=65;
        return l;
    }
    static void Lighting()
    {
        var sun=Lamp(LightType.Directional,Vector3.zero,new Color(1,.92f,.8f),1.28f);
        sun.transform.rotation=Quaternion.Euler(54,-32,0);
        sun.shadows=LightShadows.Soft;sun.shadowBias=.035f;sun.shadowNormalBias=.22f;
        RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.42f,.52f,.69f);
        var probe=Node("Reflection",new Vector3(0,3,40)).AddComponent<ReflectionProbe>();
        probe.size=new Vector3(23,15,100);probe.mode=ReflectionProbeMode.Baked;
        var grid=Node("Lighting grid",Vector3.zero).AddComponent<LightProbeGroup>();
        var points=new List<Vector3>();
        for(int i=0;i<12;i++)foreach(int x in new[]{-6,0,6})foreach(float y in new[]{.4f,3f})points.Add(new Vector3(x,y,i*8));
        grid.probePositions=points.ToArray();
        var profile=Save(ScriptableObject.CreateInstance<PostProcessProfile>(),"Optics.asset");
        var grade=profile.AddSettings<ColorGrading>();grade.enabled.Override(true);
        grade.gradingMode.Override(GradingMode.HighDefinitionRange);grade.tonemapper.Override(Tonemapper.ACES);
        var bloom=profile.AddSettings<Bloom>();bloom.enabled.Override(true);bloom.intensity.Override(2.4f);bloom.threshold.Override(.85f);
        AssetDatabase.AddObjectToAsset(grade,profile);AssetDatabase.AddObjectToAsset(bloom,profile);EditorUtility.SetDirty(profile);
        var volume=Node("Optics",Vector3.zero).AddComponent<PostProcessVolume>();
        volume.isGlobal=true;volume.sharedProfile=profile;
        game.post=game.eye.gameObject.AddComponent<PostProcessLayer>();
        game.post.Init(AssetDatabase.LoadAssetAtPath<PostProcessResources>("Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset"));
        game.post.volumeLayer=1;game.post.volumeTrigger=game.eye.transform;
        game.post.antialiasingMode=PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
    }
    static void Pilot()
    {
        var player=Node("Explorer",Vector3.up*.1f);
        game.pilot=player.AddComponent<Rigidbody>();game.pilot.constraints=RigidbodyConstraints.FreezeRotation;
        game.pilot.interpolation=RigidbodyInterpolation.Interpolate;
        var capsule=player.AddComponent<CapsuleCollider>();capsule.radius=.43f;capsule.height=1.88f;capsule.center=Vector3.up*.94f;
        player.AddComponent<Shield>().game=game;
        var rig=Node("Suit",Vector3.zero,player.transform);
        var hip=Node("Hip",Vector3.up*.8f,rig.transform).transform;
        var bones=new List<Transform>{hip};
        var pieces=new List<CombineInstance>();var weights=new List<BoneWeight>();
        var matrices=new List<Matrix4x4>();
        var block=GameObject.CreatePrimitive(PrimitiveType.Cube);Mesh cube=block.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(block);
        for(int i=0;i<5;i++){
            bool arm=i>2;
            if(i>0)bones.Add(Node("Joint"+i,new Vector3((i%2==0?1:-1)*(arm?.47f:.205f),arm?.52f:0,0),hip).transform);
            Vector3 offset=Vector3.up*(i==0?.32f:-.35f);
            Vector3 size=i==0?new Vector3(.68f,.7f,.46f):new Vector3(.26f,.7f,.33f);
            Vector3 center=rig.transform.InverseTransformPoint(bones[i].position)+offset;
            pieces.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(center,Quaternion.identity,size)});
            matrices.Add(bones[i].worldToLocalMatrix*rig.transform.localToWorldMatrix);
            for(int j=0;j<cube.vertexCount;j++)weights.Add(new BoneWeight{boneIndex0=i,weight0=1});
        }
        var mesh=new Mesh();mesh.CombineMeshes(pieces.ToArray());mesh.bindposes=matrices.ToArray();mesh.boneWeights=weights.ToArray();
        var skin=rig.AddComponent<SkinnedMeshRenderer>();skin.bones=bones.ToArray();skin.rootBone=hip;
        skin.sharedMesh=Save(mesh,"Suit.asset");skin.sharedMaterial=white;
        Part("Helmet",new Vector3(0,.95f,0),Vector3.one*.68f,white,false,hip,PrimitiveType.Sphere);
        Part("Visor",new Vector3(0,.97f,.15f),new Vector3(.61f,.42f,.49f),metal,false,hip,PrimitiveType.Sphere);
        Part("Pack",new Vector3(0,.38f,-.28f),new Vector3(.5f,.64f,.23f),orange,false,hip);
        Part("Oxygen",new Vector3(0,.632f,-.41f),new Vector3(.35f,.05f,.03f),cyan,false,hip);
        void Patch(string id,Vector3 at,float width,float height,float angle)
        {
            Material ink=Save(new Material(Shader.Find("Unlit/Texture")),id+".mat");
            ink.mainTexture=Map(id);EditorUtility.SetDirty(ink);
            var patch=Part(id,at,new Vector3(width,height,1),ink,false,hip,PrimitiveType.Quad);
            patch.transform.localRotation=Quaternion.Euler(angle,0,0);
            patch.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
        Patch("Eagle",new Vector3(0,.356f,-.4f),.49f,.3675f,0);
        Patch("Callsign",new Vector3(0,1.251f,-.18f),.52f,.195f,59);
        game.pilotTag=Map("PilotTag");
        var ctrl=AnimatorController.CreateAnimatorControllerAtPath(Dir+"Suit.controller");
        ctrl.AddParameter("Speed",AnimatorControllerParameterType.Float);
        var state=ctrl.CreateBlendTreeInController("Stride",out BlendTree tree);
        ctrl.layers[0].stateMachine.defaultState=state;tree.blendParameter="Speed";tree.useAutomaticThresholds=false;
        for(int mode=0;mode<=1;mode++){
            var clip=new AnimationClip();
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            for(int i=1;i<=4;i++){
                float angle=mode*(i==1||i==4?32:-32);
                var curve=new AnimationCurve(new Keyframe(0,-angle),new Keyframe(.32f,angle),new Keyframe(.64f,-angle));
                AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("Hip/Joint"+i,typeof(Transform),"localEulerAnglesRaw.x"),curve);
            }
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("Hip",typeof(Transform),"m_LocalPosition.y"),
                new AnimationCurve(new Keyframe(0,.8f),new Keyframe(.32f,.825f+mode*.04f),new Keyframe(.64f,.8f)));
            tree.AddChild(Save(clip,mode==0?"Idle.anim":"Walk.anim"),mode);
        }
        game.suit=rig.AddComponent<Animator>();game.suit.runtimeAnimatorController=ctrl;
    }
    [MenuItem("Helio/2 Bake probes")]
    public static void Bake(){
        Create();Lightmapping.Bake();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
    }
    [MenuItem("Helio/3 Windows")]
    public static void Desktop(){
        Build(BuildTarget.StandaloneWindows64,"Build/Win12/The Last of Run.exe");
        string zip="Build/The-Last-of-Run-v1.2-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".zip";
        ZipFile.CreateFromDirectory("Build/Win12",zip);
    }
    public static void CaptureBuild(){Build(BuildTarget.StandaloneWindows64,"Build/Capture/The Last of Run.exe");}
    [MenuItem("Helio/4 WebGL")]
    public static void Web(){Build(BuildTarget.WebGL,"Build/Web");}
    static void Build(BuildTarget platform,string path){
        CheckStation.Run();
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},path,platform,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed: "+platform);
    }
}


