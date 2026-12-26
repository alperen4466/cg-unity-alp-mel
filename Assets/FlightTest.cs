#if UNITY_STANDALONE_WIN
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.IO;

// Opt-in local playtest. Sends events to a virtual device inside the game only.
public class FlightTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-flightTest")>=0)
            new GameObject("Local test").AddComponent<FlightTest>();
    }
    Keyboard device;
    Mission mission;
    string folder;
    int frame;
    IEnumerator Start(){
        Application.runInBackground=true;
        folder=Path.Combine(Application.dataPath,"..","FlightTest");
        Directory.CreateDirectory(folder);
        mission=FindFirstObjectByType<Mission>();
        device=InputSystem.AddDevice<Keyboard>();
        Time.captureFramerate=30;
        StartCoroutine(Record());
        yield return new WaitForSeconds(2);
        yield return Tap(Key.Enter);
        yield return new WaitForSeconds(1);
        yield return Tap(Key.C);
        yield return new WaitForSeconds(2);
        yield return Tap(Key.C);
        string[] codes={"213","3121","13223"};
        for(int i=0;i<3;i++){
            float z=28*i;
            for(int j=0;j<3;j++){
                int index=3*i+j;
                Vector3 cell=mission.cells[index].position;
                yield return Walk(true,cell.x*.82f);
                yield return Walk(false,cell.z-.6f);
                yield return new WaitForSeconds(.6f);
                yield return Tap(Key.E);
                yield return new WaitForSeconds(.7f);
                if(mission.cells[index].gameObject.activeSelf){Debug.LogError("Test missed cell "+index);yield break;}
                yield return Walk(true,0);
                float plane=z+6+j*7;
                int guard=0;
                while(Mathf.Abs(mission.lasers[index].position.x)<4.7f && ++guard<250)yield return null;
                yield return Walk(false,plane+1.5f);
            }
            yield return Walk(false,z+23);
            yield return Tap(Key.E);
            yield return new WaitForSeconds(1);
            foreach(char n in codes[i]){
                yield return Tap(n=='1'?Key.Digit1:n=='2'?Key.Digit2:Key.Digit3);
                yield return new WaitForSeconds(.45f);
            }
            yield return new WaitForSeconds(1.3f);
            yield return Walk(false,z+28.6f);
            Debug.Log("Flight test completed sector "+(i+1));
        }
        yield return new WaitForSeconds(3);
        Debug.Log("Flight test finished");Application.Quit();
    }
    void Press(params Key[] keys){InputSystem.QueueStateEvent(device,new KeyboardState(keys));}
    IEnumerator Tap(Key key){Press(key);yield return null;Press();yield return null;}
    IEnumerator Walk(bool x,float target){
        for(int i=0;i<140;i++){
            Vector3 pos=mission.pilot.position;
            float delta=target-(x?pos.x:pos.z);
            if(Mathf.Abs(delta)<.23f)break;
            Press(x?(delta>0?Key.D:Key.A):(delta>0?Key.W:Key.S));
            yield return null;
        }
        Press();yield return null;yield return null;
    }
    IEnumerator Record(){
        while(frame<3600){
            yield return new WaitForEndOfFrame();
            if(frame%2==0){
                var texture=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder,(frame/2).ToString("D4")+".jpg"),texture.EncodeToJPG(91));
                Destroy(texture);
            }
            frame++;
        }
        Application.Quit();
    }
}
#endif
