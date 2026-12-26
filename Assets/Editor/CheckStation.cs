using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System;

public static class CheckStation
{
    [MenuItem("Helio/Animation/Edit Dock gate")]
    public static void Dock(){ EditGate(0); }
    [MenuItem("Helio/Animation/Edit Foundry gate")]
    public static void Foundry(){ EditGate(1); }
    [MenuItem("Helio/Animation/Edit Reactor gate")]
    public static void Reactor(){ EditGate(2); }
    static void EditGate(int index){
        Station.Create();
        var gate=UnityEngine.Object.FindFirstObjectByType<Mission>().doors[index];
        Selection.activeGameObject=gate.gameObject;
        var window=EditorWindow.GetWindow<AnimationWindow>();
        window.animationClip=gate.clip;
        window.Focus();
    }
    static void CheckGate(Animation gate){
        var clip=gate.clip;
        Require(clip && clip.length>0,"Gate animation");
        var sample=new GameObject("Temporary gate test");
        try{
            var origin=gate.transform.localPosition;
            sample.transform.localPosition=origin;
            float previous=origin.y;
            for(int i=0;i<=24;i++){
                clip.SampleAnimation(sample,clip.length*i/24f);
                var pos=sample.transform.localPosition;
                Require(Mathf.Abs(pos.z-origin.z)<.001f && Mathf.Abs(pos.x-origin.x)<.001f,"Airlock drift "+pos);
                Require(pos.y<=previous+.001f,"Gate reverses direction");
                if(i==0)Require(Mathf.Abs(pos.y-origin.y)<.001f,"Initial pose");
                if(i==1)Require(origin.y-pos.y<.08f,"Ease in");
                if(i==24)Require(pos.y< -1 && previous-pos.y<.08f,"Clearance and ease out");
                previous=pos.y;
            }
        }finally{ UnityEngine.Object.DestroyImmediate(sample); }
    }
    [MenuItem("Helio/Validate station")]
    public static void Run()
    {
        Station.Create();
        var game=SceneManager.GetActiveScene().GetRootGameObjects()
            .Select(root=>root.GetComponent<Mission>()).Single(m=>m);
        Require(game.cells.Length==9 && game.doors.Length==3 && game.lasers.Length==9,"Sector counts");
        Require(game.suit.runtimeAnimatorController && game.suit.GetComponent<SkinnedMeshRenderer>().bones.Length==5,"Explorer skeleton");
        Require(game.pilot.GetComponent<Shield>() && game.pilot.useGravity,"Pilot physics");
        Require(game.post && game.eye.useOcclusionCulling,"Camera and post processing");
        Require(PlayerSettings.colorSpace==ColorSpace.Linear,"Linear rendering");
        foreach(var shader in new[]{"Helio/Ceramic","Helio/Flux"}){
            var source=Shader.Find(shader);
            Require(source && !ShaderUtil.ShaderHasError(source),shader);
        }
        foreach(var cell in game.cells){
            Require(cell.GetComponent<Collider>() && cell.GetComponentsInChildren<Renderer>().Length>=2,"Cell art and collider");
            var model=cell.GetComponentsInChildren<MeshFilter>().First(m=>AssetDatabase.GetAssetPath(m.sharedMesh).EndsWith(".fbx",StringComparison.OrdinalIgnoreCase));
            Require(model.sharedMesh.uv.Length==model.sharedMesh.vertexCount,"Cell UV count");
            Require(model.GetComponent<Renderer>().bounds.size.magnitude<3,"FBX unit conversion");
        }
        foreach(var gate in game.doors)CheckGate(gate);
        foreach(var beam in game.lasers)Require(beam.GetComponent<Collider>().isTrigger,"Beam trigger");
        Mesh ring=OrbitMesh.Ring();
        Require(ring.vertexCount==162 && ring.triangles.Length==480,"Annulus topology");
        Require(Vector3.Distance(OrbitMesh.Point(0),OrbitMesh.Point(1))<.001f,"Drone circuit");
        UnityEngine.Object.DestroyImmediate(ring);
        Debug.Log("The Last of Run validation passed. Manual play and WebGL profiling still required.");
    }
    static void Require(bool result,string item)
    {
        if(!result)throw new InvalidOperationException("The Last of Run check failed for "+item);
    }
}
