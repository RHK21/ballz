using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class LaunchControlsUI : MonoBehaviour
{
    [SerializeField] private Pulse pulse;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float steeringHintDuration = 3f;
    private CanvasGroup group, steeringGroup;
    private readonly Image[] steeringKeys = new Image[2];
    private readonly Image[] keys = new Image[7];
    private readonly Color normal = new Color32(55, 63, 74, 255);
    private readonly Color active = new Color32(205, 112, 39, 255);
    private float fade;

    void Start()
    {
        if (pulse == null) pulse = FindFirstObjectByType<Pulse>();
        if (pulse == null) { Debug.LogWarning("LaunchControlsUI: assign the ball's Pulse component."); enabled = false; return; }
        var canvas = new GameObject("Launch Controls Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        canvas.transform.SetParent(transform, false);
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.GetComponent<Canvas>().sortingOrder = 20;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvas.GetComponent<CanvasGroup>().blocksRaycasts = false;
        var panel = Rect("Guide", canvas.transform, 0, 0, 620, 174);
        panel.anchorMin = panel.anchorMax = new Vector2(.5f,0);
        panel.pivot = new Vector2(.5f,0); panel.anchoredPosition = new Vector2(0,28);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false; group.interactable = false;
        AddImage(panel, new Color32(25,30,37,230));
        Label(panel,"READY TO LAUNCH",0,69,580,24,19);
        Key(panel,0,"W", "↑",-208,25); Key(panel,1,"A","←",-260,-27);
        Key(panel,2,"S","↓",-208,-27); Key(panel,3,"D","→",-156,-27);
        Key(panel,4,"R","+",-20,25); Key(panel,5,"F","−",-20,-27);
        Flame(panel,35,25,29); Flame(panel,35,-27,17);
        Key(panel,6,"SPACE","",200,0,132);
        Label(panel,"AIM",-208,-70,150,24,18);
        Label(panel,"POWER",10,-70,150,24,18);
        Label(panel,"LAUNCH",200,-70,150,24,18);
        AddImage(Rect("Divider",panel,-108,-5,1,110),new Color(1,1,1,.18f));
        AddImage(Rect("Divider",panel,108,-5,1,110),new Color(1,1,1,.18f));
        var steer = Rect("Steering Guide", canvas.transform, 0, 0, 250, 140);
        steer.anchorMin = steer.anchorMax = new Vector2(.5f,0);
        steer.pivot = new Vector2(.5f,0); steer.anchoredPosition = new Vector2(0,28);
        steeringGroup = steer.gameObject.AddComponent<CanvasGroup>();
        steeringGroup.blocksRaycasts = false; steeringGroup.interactable = false;
        AddImage(steer, new Color32(25,30,37,230));
        var oldA = keys[1]; var oldD = keys[3];
        Key(steer,1,"A","←",-34,22,56); steeringKeys[0] = keys[1];
        Key(steer,3,"D","→",34,22,56); steeringKeys[1] = keys[3];
        keys[1] = oldA; keys[3] = oldD;
        Label(steer,"STEER",0,-40,220,26,20);
        group.alpha = pulse.HasLaunched ? 0 : 1;
        steeringGroup.alpha = 0;
        if (pulse.HasLaunched) fade = 3 * Mathf.Max(.001f,fadeDuration) + Mathf.Max(0,steeringHintDuration);
    }
    void LateUpdate()
    {
        if (group == null || pulse == null) return;
        if (pulse.HasLaunched)
        {
            float f = Mathf.Max(.001f,fadeDuration);
            float hold = Mathf.Max(0,steeringHintDuration);
            fade = Mathf.Min(fade + Time.unscaledDeltaTime, 3*f + hold);
            group.alpha = 1-Mathf.Clamp01(fade/f);
            float t = fade-f;
            steeringGroup.alpha = Mathf.Clamp01(t/f) * (1-Mathf.Clamp01((t-f-hold)/f));
            var keyboard = Keyboard.current;
            steeringKeys[0].color = keyboard != null && keyboard.aKey.isPressed ? active : normal;
            steeringKeys[1].color = keyboard != null && keyboard.dKey.isPressed ? active : normal;
            return;
        }
        fade = 0; group.alpha = 1; steeringGroup.alpha = 0;
        var k = Keyboard.current;
        if(k == null) return;
        bool[] pressed = {k.wKey.isPressed,k.aKey.isPressed,k.sKey.isPressed,k.dKey.isPressed,k.rKey.isPressed,k.fKey.isPressed,k.spaceKey.isPressed};
        for(int i=0;i<keys.Length;i++) keys[i].color = pressed[i] ? active : normal;
    }
    private RectTransform Rect(string name, Transform parent,float x,float y,float w,float h)
    {
        var r = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false); r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.sizeDelta=new Vector2(w,h); r.anchoredPosition=new Vector2(x,y); return r;
    }
    private Image AddImage(RectTransform r,Color c) { var im=r.gameObject.AddComponent<Image>(); im.color=c; im.raycastTarget=false; return im; }
    private void Label(Transform p,string s,float x,float y,float w,float h,float size)
    {
        var t=Rect(s,p,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>(); t.text=s; t.fontSize=size; t.alignment=TextAlignmentOptions.Center; t.color=Color.white; t.raycastTarget=false;
    }
    private void Key(Transform p,int i,string s,string symbol,float x,float y,float w=46)
    {
        var r=Rect(s+" key",p,x,y,w,46); AddImage(r,new Color32(170,180,190,255));
        keys[i]=AddImage(Rect("Face",r,0,0,w-3,43),normal);
        Label(r,s,0,symbol==""?0:11,w-4,20,16);
        if(symbol!="") Label(r,symbol,0,-10,w-4,22,22);
    }
    private void Flame(Transform p,float x,float y,float size)
    {
        var r=Rect("Flame",p,x,y,size,size*1.25f);
        var im=AddImage(r,Color.white); im.sprite=FlameSprite(); im.preserveAspect=true;
    }
    private static Sprite flameSprite;
    private static Sprite FlameSprite()
    {
        if(flameSprite!=null) return flameSprite;
        var tex=new Texture2D(48,64,TextureFormat.RGBA32,false); tex.filterMode=FilterMode.Bilinear;
        for(int y=0;y<64;y++) for(int x=0;x<48;x++) {
            float v=y/63f, u=(x-23.5f)/23.5f;
            float width=v<.25f?Mathf.Sqrt(Mathf.Max(0,1-Mathf.Pow((v-.25f)/.25f,2)))*.84f:.84f*(1-v)/.75f;
            float center=.22f*Mathf.Sin(v*5f)*v;
            bool outer=Mathf.Abs(u-center)<width;
            bool inner=v<.55f && Mathf.Abs(u+.05f)<.36f*Mathf.Sin(Mathf.PI*v/.55f);
            tex.SetPixel(x,y,inner?new Color32(255,222,130,255):outer?new Color32(255,145,55,255):Color.clear);
        }
        tex.Apply(); flameSprite=Sprite.Create(tex,new Rect(0,0,48,64),new Vector2(.5f,.5f)); return flameSprite;
    }
}
