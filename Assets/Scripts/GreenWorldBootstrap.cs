using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GreenWorldBootstrap : MonoBehaviour
{
    [Header("World")]
    public int treeCount = 90;
    public int grassCount = 650;
    public float worldSize = 100f;

    void Start()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.48f, 0.62f, 0.78f);
        RenderSettings.ambientEquatorColor = new Color(0.38f, 0.43f, 0.32f);
        RenderSettings.ambientGroundColor = new Color(0.18f, 0.22f, 0.14f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.66f, 0.76f, 0.70f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.006f;

        var sun = new GameObject("Sunlight").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        sun.intensity = 1.25f;
        sun.color = new Color(1f, 0.94f, 0.82f);
        sun.shadows = LightShadows.Soft;

        MakeGround();
        MakeForest();
        MakePlayer();
        MakeUI();
    }

    Material Mat(Color c, float smooth = 0f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        if (m.shader == null) m = new Material(Shader.Find("Standard"));
        m.color = c; m.SetFloat("_Smoothness", smooth); return m;
    }

    void MakeGround()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Green meadow"; ground.transform.localScale = new Vector3(worldSize / 10f, 1, worldSize / 10f);
        ground.GetComponent<Renderer>().material = Mat(new Color(0.20f, 0.39f, 0.16f));
        for (int i = 0; i < 24; i++)
        {
            float x = Random.Range(-worldSize/2, worldSize/2), z = Random.Range(-worldSize/2, worldSize/2);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Meadow stone"; rock.transform.position = new Vector3(x, 0.12f, z);
            rock.transform.localScale = new Vector3(Random.Range(.25f,.8f), Random.Range(.15f,.4f), Random.Range(.25f,.7f));
            rock.GetComponent<Renderer>().material = Mat(new Color(.34f,.37f,.31f));
        }
        var sky = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sky.name = "Distant sky backdrop"; sky.transform.position = Vector3.zero; sky.transform.localScale = Vector3.one * 700f;
        sky.GetComponent<Collider>().enabled = false;
        var sm = Mat(new Color(.42f,.64f,.78f)); sm.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Front); sky.GetComponent<Renderer>().material = sm;
    }

    void MakeForest()
    {
        var bark = Mat(new Color(.25f,.14f,.075f));
        var leaves = Mat(new Color(.12f,.31f,.12f));
        var brightLeaves = Mat(new Color(.20f,.40f,.16f));
        for (int i=0;i<treeCount;i++)
        {
            float x=Random.Range(-worldSize/2,worldSize/2), z=Random.Range(-worldSize/2,worldSize/2);
            if (new Vector2(x,z).magnitude < 8f) continue;
            float h=Random.Range(3.2f,6.5f);
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder); trunk.name="Tree trunk";
            trunk.transform.position=new Vector3(x,h*.36f,z); trunk.transform.localScale=new Vector3(.28f,h*.36f,.28f); trunk.GetComponent<Renderer>().material=bark;
            var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere); crown.name="Tree canopy";
            crown.transform.position=new Vector3(x,h*.86f,z); crown.transform.localScale=new Vector3(Random.Range(2.4f,3.5f),Random.Range(2.4f,3.6f),Random.Range(2.4f,3.5f));
            crown.GetComponent<Renderer>().material=(i%3==0)?brightLeaves:leaves;
        }
        var grassMat=Mat(new Color(.30f,.48f,.18f));
        for(int i=0;i<grassCount;i++)
        {
            float x=Random.Range(-worldSize/2,worldSize/2), z=Random.Range(-worldSize/2,worldSize/2);
            var tuft=GameObject.CreatePrimitive(PrimitiveType.Capsule); tuft.name="Grass tuft";
            tuft.transform.position=new Vector3(x,.22f,z); tuft.transform.localScale=new Vector3(.055f,Random.Range(.12f,.28f),.055f);
            tuft.transform.rotation=Quaternion.Euler(0,Random.Range(0,360),Random.Range(-12,12));
            tuft.GetComponent<Renderer>().material=grassMat; Destroy(tuft.GetComponent<Collider>());
        }
    }

    void MakePlayer()
    {
        var player=new GameObject("First Person Player"); player.transform.position=new Vector3(0,1.1f,0);
        var cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        var look=player.AddComponent<MobileFirstPersonController>();
        var cam=new GameObject("Player Camera").AddComponent<Camera>(); cam.transform.SetParent(player.transform);
        cam.transform.localPosition=new Vector3(0,1.55f,0); cam.tag="MainCamera"; cam.fieldOfView=78;
        look.playerCamera=cam;
        var audio=cam.gameObject.AddComponent<AudioListener>();
    }

    void MakeUI()
    {
        if(!FindObjectOfType<EventSystem>()) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var canvasGO=new GameObject("Mobile Controls",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
        var joy=CreateUI("Joystick",canvas.transform,new Vector2(0,0),new Vector2(190,190),new Vector2(.13f,.18f));
        joy.GetComponent<Image>().color=new Color(.05f,.08f,.06f,.32f);
        var knob=CreateUI("Joystick Knob",joy.transform,Vector2.zero,new Vector2(76,76),new Vector2(.5f,.5f));
        knob.GetComponent<Image>().color=new Color(.75f,.88f,.72f,.72f);
        var joystick=joy.AddComponent<MobileJoystick>(); joystick.knob=knob.GetComponent<RectTransform>();
        var lookArea=CreateUI("Look Area",canvas.transform,new Vector2(0,0),new Vector2(100,100),new Vector2(.72f,.5f));
        lookArea.GetComponent<Image>().color=new Color(1,1,1,.001f);
        lookArea.GetComponent<RectTransform>().anchorMin=new Vector2(.42f,0); lookArea.GetComponent<RectTransform>().anchorMax=new Vector2(1,1);
        lookArea.GetComponent<RectTransform>().offsetMin=Vector2.zero; lookArea.GetComponent<RectTransform>().offsetMax=Vector2.zero;
        lookArea.AddComponent<MobileLookArea>();
        var hint=CreateUI("Hint",canvas.transform,new Vector2(0,0),new Vector2(600,60),new Vector2(.5f,.94f));
        var txt=hint.AddComponent<Text>(); txt.text="MOVE  •  LEFT JOYSTICK       LOOK  •  DRAG RIGHT SIDE"; txt.alignment=TextAnchor.MiddleCenter; txt.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); txt.fontSize=22; txt.color=new Color(1,1,1,.8f);
    }

    GameObject CreateUI(string name,Transform parent,Vector2 anchored,Vector2 size,Vector2 anchor)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
        var r=go.GetComponent<RectTransform>(); r.anchorMin=anchor; r.anchorMax=anchor; r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=anchored; r.sizeDelta=size; return go;
    }
}
