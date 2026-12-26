using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Mission : MonoBehaviour
{
    public Camera eye;
    public Rigidbody pilot;
    public Animator suit;
    public Transform[] cells, lasers, drones, consoles;
    public Animation[] doors;
    public ParticleSystem sparks;
    public AudioSource speaker;
    public PostProcessLayer post;
    public Material halo;
    public Texture2D pilotTag;

    readonly HashSet<int> collected=new HashSet<int>();
    int bay, integrity=4, step, phase;
    float clock, invulnerable, noticeUntil, fps;
    Vector3 movement;
    string notice="";
    bool debug, zoom, console, quick;
    float charge, cursor=.5f, signalTime;
    int sampledFrames;
    double sampleStart;
    const float SecondsPerCell=12;
    float Limit => quick?300:420;
    public bool Tuning => console && !quick && charge<3*SecondsPerCell;
    public float FlightSeconds => clock;
    public bool Evacuated => phase==4;
    int Channel => Mathf.Min(2,(int)(charge/SecondsPerCell));
    float Width => .16f-.02f*bay;
    float Target {
        get {
            float t=signalTime*(.62f+.11f*bay);
            if(Channel==0)return .5f+.31f*Mathf.Sin(t);
            if(Channel==1)return .18f+.64f*Mathf.PingPong(t*.38f,1);
            return .5f+.22f*Mathf.Sin(t)+.12f*Mathf.Sin(2.3f*t);
        }
    }
    public float TrackingError => Target-cursor;
    void Stabilize(Keyboard keys,float dt){
        signalTime+=dt;
        float axis=(keys.dKey.isPressed?1:0)-(keys.aKey.isPressed?1:0);
        cursor=Mathf.Clamp01(cursor+axis*.59f*dt);
        if(Mathf.Abs(TrackingError)>Width)return;
        int before=Channel;
        charge=Mathf.Min(3*SecondsPerCell,charge+dt);
        if(before!=Channel || !Tuning)speaker.PlayOneShot(ping);
    }
    void SampleFrames(){
        // Use elapsed wall time. Scaled deltaTime is capped on slow browsers.
        double now=Time.realtimeSinceStartupAsDouble;
        sampledFrames++;
        if(now-sampleStart<1)return;
        fps=(float)(sampledFrames/(now-sampleStart));
        sampledFrames=0;sampleStart=now;
    }
    readonly string[] codes={"213","3121","13223"};
    readonly string[] names={"DOCK","FOUNDRY","REACTOR"};
    AudioClip ping,buzz;
    static AudioClip Tone(float hz)
    {
        float[] data=new float[11025];
        for(int i=0;i<data.Length;i++){
            float t=i/44100f;
            data[i]=.19f*Mathf.Sin(6.283185f*hz*t*(1+t))*Mathf.Exp(-14*t);
        }
        var clip=AudioClip.Create("Transponder",data.Length,1,44100,false);
        clip.SetData(data,0);return clip;
    }
    void Start()
    {
        ping=Tone(780);buzz=Tone(104);
        sampleStart=Time.realtimeSinceStartupAsDouble;
        #if UNITY_WEBGL && !UNITY_EDITOR
        QualitySettings.shadowDistance=24;
        QualitySettings.shadowCascades=0;
        QualitySettings.shadowResolution=ShadowResolution.Low;
        QualitySettings.antiAliasing=0; // The camera already uses FXAA.
        QualitySettings.pixelLightCount=2;
        eye.farClipPlane=36;
        if(Application.absoluteURL.Contains("lite=1")){
            QualitySettings.shadows=ShadowQuality.Disable;
            post.enabled=false;
            eye.allowHDR=false;
            eye.farClipPlane=28;
            QualitySettings.pixelLightCount=1;
            QualitySettings.realtimeReflectionProbes=false;
        }
        #endif
        Mesh ring=OrbitMesh.Ring();
        foreach(var c in cells){
            GameObject g=new GameObject("Beacon");
            g.transform.SetParent(c,false);
            g.transform.localPosition=Vector3.down*.65f;
            g.AddComponent<MeshFilter>().sharedMesh=ring;
            g.AddComponent<MeshRenderer>().sharedMaterial=halo;
        }
        Follow(true);
    }
    void Follow(bool instant)
    {
        Vector3 aim=pilot.position+Vector3.forward*2;
        Vector3 p=aim+new Vector3(0,13,-9);
        eye.transform.position=instant?p:Vector3.Lerp(eye.transform.position,p,1-Mathf.Exp(-10*Time.deltaTime));
        eye.transform.rotation=Quaternion.LookRotation(new Vector3(0,-13,9),Vector3.up);
        eye.fieldOfView=Mathf.MoveTowards(eye.fieldOfView,zoom?42:62,60*Time.deltaTime);
    }
    void LateUpdate(){Follow(false);}
    void FixedUpdate()
    {
        Vector3 v=movement*4.7f;
        v.y=pilot.linearVelocity.y;pilot.linearVelocity=v;
        if(movement.sqrMagnitude>.01f)
            pilot.MoveRotation(Quaternion.Slerp(pilot.rotation,Quaternion.LookRotation(movement),12*Time.fixedDeltaTime));
    }
    void Message(string text,bool ok)
    {
        notice=text;noticeUntil=clock+1.7f;speaker.PlayOneShot(ok?ping:buzz);
    }
    public void Hit()
    {
        if(phase!=1 || console || clock<invulnerable)return;
        invulnerable=clock+2;
        sparks.transform.position=pilot.position+Vector3.up;sparks.Play();
        Message("Shield damaged",false);
        if(--integrity==0){phase=3;movement=Vector3.zero;console=false;}
    }
    void Scan(Ray ray)
    {
        if(!Physics.Raycast(ray,out RaycastHit hit,60))return;
        for(int i=bay*3;i<bay*3+3;i++){
            Transform c=cells[i];
            if(!hit.transform.IsChildOf(c))continue;
            if(Vector3.Distance(c.position,pilot.position)>3.6f){Message("Move closer to the cell",false);return;}
            collected.Add(i);c.gameObject.SetActive(false);
            sparks.transform.position=c.position;sparks.Play();
            Message("Ion cell secured",true);return;
        }
    }
    void Key(int key)
    {
        if(codes[bay][step]-'0'!=key){step=0;Message("Sequence reset",false);return;}
        speaker.PlayOneShot(ping);
        if(++step<codes[bay].Length)return;
        doors[bay].Play();console=false;step=0;bay++;charge=0;cursor=.5f;signalTime=0;
        integrity=Mathf.Min(4,integrity+1);
        Message(bay==3?"Escape pod ready":"Sector unlocked",true);
    }
    void Update()
    {
        float dt=Time.deltaTime;
        SampleFrames();
        Keyboard k=Keyboard.current;
        Mouse mouse=Mouse.current;
        if(k!=null){
            if(k.rKey.wasPressedThisFrame){Time.timeScale=1;SceneManager.LoadScene(0);return;}
            #if UNITY_EDITOR
            if(k.f9Key.wasPressedThisFrame){
                System.IO.Directory.CreateDirectory("Docs/Captures");
                ScreenCapture.CaptureScreenshot("Docs/Captures/Helio-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".png");
            }
            #endif
            if(k.f3Key.wasPressedThisFrame)debug=!debug;
            if(k.cKey.wasPressedThisFrame)zoom=!zoom;
            if(phase==0 && (k.enterKey.wasPressedThisFrame || k.qKey.wasPressedThisFrame)){
                quick=k.qKey.wasPressedThisFrame;phase=1;
            }
            if(k.escapeKey.wasPressedThisFrame){
                if(console)console=false;
                else if(phase==1)phase=2;else if(phase==2)phase=1;
            }
        }
        Time.timeScale=phase==2?0:1;
        movement=Vector3.zero;
        if(phase!=1){suit.SetFloat("Speed",0);return;}
        clock+=dt;
        for(int i=0;i<drones.Length;i++){
            Transform d=drones[i];
            d.position=new Vector3(0,3.3f,12+28*i)+OrbitMesh.Point(Mathf.Repeat(clock*.09f,1));
            d.Rotate(Vector3.up,80*dt);
            d.localScale=Vector3.one*(.8f+.14f*Mathf.Sin(clock*3));
        }
        for(int i=0;i<cells.Length;i++){
            var c=cells[i];if(!c.gameObject.activeSelf)continue;c.Rotate(Vector3.up,92*dt);
            Vector3 p=c.position;p.y=1+.18f*Mathf.Sin(clock*2+i);c.position=p;
        }
        for(int i=0;i<lasers.Length;i++){
            var l=lasers[i];
            Vector3 p=l.position;p.x=5.5f*Mathf.Sin(clock*(.74f+i*.05f)+i);l.position=p;
        }
        if(clock>=Limit){phase=3;console=false;return;}
        if(bay==3 && pilot.position.z>84){phase=4;return;}
        if(k==null)return;
        if(console){
            if(Tuning){Stabilize(k,dt);return;}
            if(k.digit1Key.wasPressedThisFrame)Key(1);
            else if(k.digit2Key.wasPressedThisFrame)Key(2);
            else if(k.digit3Key.wasPressedThisFrame)Key(3);
            return;
        }
        movement=new Vector3((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)).normalized;
        suit.SetFloat("Speed",movement.magnitude,.12f,dt);
        if(bay>=3)return;
        if(mouse!=null && mouse.leftButton.wasPressedThisFrame)Scan(eye.ScreenPointToRay(mouse.position.ReadValue()));
        if(k.eKey.wasPressedThisFrame){
            if(Vector3.Distance(pilot.position,consoles[bay].position)<3.8f){
                if(collected.Count==3*(bay+1)){console=true;step=0;movement=Vector3.zero;suit.SetFloat("Speed",0);}
                else Message("Collect all three cells first",false);
            }else{
                int closest=-1;float best=float.MaxValue;
                for(int i=bay*3;i<bay*3+3;i++)if(!collected.Contains(i)){
                    float dist=Vector3.Distance(pilot.position,cells[i].position);
                    if(dist<best){best=dist;closest=i;}
                }
                if(closest>=0)Scan(new Ray(eye.transform.position,cells[closest].position-eye.transform.position));
                else Message("Go to the cyan terminal",false);
            }
        }
    }
    readonly Dictionary<int,GUIStyle> labelStyles=new Dictionary<int,GUIStyle>();
    void Label(float x,float y,float w,string value,int size,Color color)
    {
        if(Event.current.type!=EventType.Repaint)return;
        if(!labelStyles.TryGetValue(size,out var style)){
            style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
            labelStyles[size]=style;
        }
        style.normal.textColor=color;GUI.Label(new Rect(x,y,w,size+15),value,style);
    }
    void Block(float x,float y,float w,float h,Color c){
        if(Event.current.type!=EventType.Repaint)return;
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void OnGUI()
    {
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        var ink=new Color(.018f,.04f,.09f,.95f);var mint=new Color(.34f,1,.89f);var sun=new Color(1,.63f,.19f);
        if(phase!=1){
            Block(58,84,560,552,ink);Block(58,84,7,552,mint);
            Label(100,120,460,"ORBITAL RESCUE     /     07",18,mint);
            Label(98,164,500,phase==0?"The Last of Run":phase==2?"PAUSED":phase==3?"SIGNAL LOST":"EVACUATED",48,Color.white);
            Label(100,250,495,phase==4?"Flight time   "+clock.ToString("0.0")+" s":phase==0?"Track three signals at each relay.  7 min":quick?"Quick run   /   5 min":"Full mission   /   7 min",22,sun);
            Label(100,322,500,"WASD     Move      /      C     Zoom",18,Color.white);
            Label(100,366,500,"E or click     Recover a nearby amber cell",18,Color.white);
            Label(100,410,500,"E    Terminal    /    A D    Tune    /    1–3    Code",18,Color.white);
            Label(100,454,500,"Avoid red beams.   Esc   Pause   /   R   Restart",17,mint);
            if(phase==0 && GUI.Button(new Rect(377,529,195,56),"QUICK RUN   [Q]   5 min")){
                quick=true;phase=1;
            }
            if(GUI.Button(new Rect(100,529,265,56),phase==0?"FULL MISSION   [ENTER]":phase==2?"RESUME":"RETRY")){
                if(phase>=3)SceneManager.LoadScene(0);else phase=1;
            }
            return;
        }
        if(pilotTag){
            var head=eye.WorldToScreenPoint(pilot.position+Vector3.up*1.78f+eye.transform.up*.52f);
            if(head.z>0)GUI.DrawTexture(new Rect(head.x*1280f/Screen.width-60,720-head.y*720f/Screen.height-36,120,30),pilotTag);
        }
        Block(32,24,1216,68,ink);Block(32,24,6,68,mint);
        Label(58,39,310,bay<3?"0"+(bay+1)+"   /   "+names[bay]:"EXTRACTION",22,mint);
        Label(370,39,235,"CELLS   "+collected.Count+" / 9",21,sun);
        Label(615,39,275,"SHIELD   "+integrity+" / 4",21,clock<invulnerable?Color.red:Color.white);
        Label(1040,39,200,"T − "+Mathf.CeilToInt(Limit-clock)+" s",21,Color.white);
        Block(325,644,630,50,ink);
        Label(350,650,590,console?(Tuning?"A / D    Move the marker into the cyan band":"Press the digits in order   /   Esc to leave"):clock<noticeUntil?notice:bay>=3?"Move north into the escape pod":collected.Count==3*(bay+1)?"Approach the cyan terminal and press E":"Find amber cells on both sides of the deck   /   E",19,mint);
        if(Tuning){
            Block(306,211,668,304,ink);
            Label(349,235,600,"RELAY   0"+(bay+1)+"    /    STABILIZE CELL   "+(Channel+1)+" OF 3",21,mint);
            Label(349,281,600,"Hold A or D to follow the moving band.",19,Color.white);
            Block(354,355,572,7,new Color(.25f,.34f,.46f));
            Block(354+572*(Target-Width),339,1144*Width,39,mint);
            Block(348+572*cursor,327,12,63,Color.black);
            Block(351+572*cursor,329,6,59,sun);
            for(int j=0;j<3;j++){
                Block(355+j*193,418,184,8,new Color(.2f,.26f,.39f));
                Block(355+j*193,418,184*Mathf.Clamp01(charge/SecondsPerCell-j),8,sun);
            }
            Label(350,444,600,Mathf.Abs(TrackingError)<=Width?"Charging   /   "+Mathf.FloorToInt(100*charge/(3*SecondsPerCell))+"%":"Off signal   /   Progress saved",18,Color.white);
        }else if(console){
            Block(405,247,470,214,ink);Label(447,270,400,"RELAY   /   TYPE IN ORDER",20,mint);
            Label(447,319,400,string.Join("   ",codes[bay].ToCharArray()),38,sun);
            Label(447,393,400,"Accepted   "+step+"     /     Esc to close",17,Color.white);
        }
        if(debug){
            Block(32,110,200,140,ink);Label(45,116,170,"FPS   "+fps.ToString("0"),20,mint);
            if(GUI.Button(new Rect(45,160,173,32),"Toggle shadows"))QualitySettings.shadows=QualitySettings.shadows==ShadowQuality.Disable?ShadowQuality.All:ShadowQuality.Disable;
            if(GUI.Button(new Rect(45,200,173,32),"Toggle effects"))post.enabled=!post.enabled;
        }
    }
}



