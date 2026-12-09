using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class HeroSwordEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField, Min(1f)] private float duration = 6f;
    [SerializeField, Range(8, 40)] private int streamCount = 24;
    [SerializeField, Range(20, 160)] private int sprayCount = 100;
    [SerializeField, Range(.1f, .9f)] private float waterfallWidth = .55f;
    private RectTransform area;
    private RectTransform layer;
    private Texture2D texture;
    private Sprite sprite;
    private Image[] streams, spray;
    private Image waterfall;
    private Texture2D waterTexture;
    private Sprite waterSprite;
    private float[] phases, speeds, offsets;
    private float elapsed;
    private bool playing;
    private readonly Color aqua = new Color(.12f,.75f,1f);
    private readonly Color ice = new Color(.8f,.97f,1f);
    private readonly Color gold = new Color(1f,.82f,.35f);

    private void Awake()
    {
        area = GetComponent<RectTransform>();
        texture = new Texture2D(64,64,TextureFormat.RGBA32,false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        for(int y=0;y<64;y++) for(int x=0;x<64;x++)
        {
            float r = Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))/31.5f;
            texture.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),1.5f)));
        }
        texture.Apply();
        sprite = Sprite.Create(texture,new Rect(0,0,64,64),Vector2.one*.5f,100f,0,SpriteMeshType.FullRect);
        waterTexture = new Texture2D(128,128,TextureFormat.RGBA32,false);
        waterTexture.wrapMode = TextureWrapMode.Clamp;
        waterTexture.filterMode = FilterMode.Bilinear;
        for(int y=0;y<128;y++) for(int x=0;x<128;x++)
        {
            float u=x/127f, v=y/127f;
            float edge=Mathf.SmoothStep(0,1,Mathf.Min(u,1-u)*9f);
            float streak=Mathf.PerlinNoise(u*28f,v*2f);
            Color c=Color.Lerp(new Color(.04f,.48f,.95f),new Color(.85f,1f,1f),streak);
            c.a=edge*Mathf.Lerp(.75f,1f,streak);
            waterTexture.SetPixel(x,y,c);
        }
        waterTexture.Apply();
        waterSprite=Sprite.Create(waterTexture,new Rect(0,0,128,128),Vector2.one*.5f,100f,0,SpriteMeshType.FullRect);
    }
    private System.Collections.IEnumerator Start()
    {
        yield return null;
        if(playOnStart) PlayEffect();
    }
    private Image Make(string name)
    {
        var go = new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(layer,false);
        var image=go.GetComponent<Image>();
        image.sprite=sprite; image.raycastTarget=false; image.maskable=false;
        image.rectTransform.anchorMin=image.rectTransform.anchorMax=image.rectTransform.pivot=Vector2.one*.5f;
        return image;
    }
    [ContextMenu("Test Waterfall")]
    public void PlayEffect()
    {
        if(!Application.isPlaying || !isActiveAndEnabled || playing) return;
        Canvas.ForceUpdateCanvases();
        if(area.rect.width < 1f || area.rect.height < 1f) { Debug.LogError("[HeroSword] RectTransform has zero size."); return; }
        var go=new GameObject("HeroSwordWaterfall",typeof(RectTransform));
        layer=go.GetComponent<RectTransform>(); layer.SetParent(area,false);
        layer.anchorMin=Vector2.zero; layer.anchorMax=Vector2.one; layer.offsetMin=layer.offsetMax=Vector2.zero;
        layer.SetAsLastSibling();
        waterfall=Make("SingleWaterfall"); waterfall.sprite=waterSprite;
        streams=new Image[streamCount]; spray=new Image[sprayCount];
        phases=new float[sprayCount]; speeds=new float[sprayCount]; offsets=new float[sprayCount];
        for(int i=0;i<streams.Length;i++) streams[i]=Make("WaterStream");
        for(int i=0;i<spray.Length;i++) { spray[i]=Make("WaterSpark"); phases[i]=Random.value; speeds[i]=Random.Range(.7f,1.6f); offsets[i]=Random.Range(-1f,1f); }
        elapsed=0; playing=true; Debug.Log("[HeroSword] Waterfall started: " + area.rect.size); Update();
    }
    private void Update()
    {
        if(!playing) return;
        elapsed+=Time.unscaledDeltaTime;
        if(elapsed>=duration) { Clear(); return; }
        float w=area.rect.width*waterfallWidth, h=area.rect.height;
        float fade=Mathf.Clamp01(elapsed/.35f)*Mathf.Clamp01((duration-elapsed)/1.1f);
        waterfall.rectTransform.anchoredPosition=new Vector2(0,h*.04f);
        waterfall.rectTransform.sizeDelta=new Vector2(w,h*.92f);
        waterfall.color=new Color(1,1,1,fade*.95f);
        for(int i=0;i<streams.Length;i++)
        {
            float u=(i+.5f)/streams.Length-.5f;
            float t=Mathf.Repeat(elapsed*(.8f+(i%5)*.13f)+i*.618f,1f);
            var im=streams[i];
            im.rectTransform.anchoredPosition=new Vector2(u*w*.82f+Mathf.Sin(elapsed*3+i)*w*.015f,h*(.48f-t*.92f));
            im.rectTransform.sizeDelta=new Vector2(w/streams.Length*2.8f,h*(.38f+(i%4)*.09f));
            Color c=Color.Lerp(aqua,ice,(i%5)/4f); c.a=fade*(.25f+.35f*Mathf.Sin(t*Mathf.PI)); im.color=c;
        }
        for(int i=0;i<spray.Length;i++)
        {
            float t=Mathf.Repeat(elapsed*speeds[i]+phases[i],1f);
            bool splash=i%3==0;
            float x=splash?offsets[i]*w*(.2f+t*.65f):offsets[i]*w*.5f;
            float y=splash?-h*.43f+h*.23f*4*t*(1-t):h*(.5f-t*.94f);
            var im=spray[i]; im.rectTransform.anchoredPosition=new Vector2(x,y);
            float s=(i%7==0?18f:8f)*(1f-.45f*t);
            im.rectTransform.sizeDelta=new Vector2(s,s*(splash?1f:3.8f));
            Color c=i%7==0?gold:ice; c.a=fade*Mathf.Sin(t*Mathf.PI); im.color=c;
        }
    }
    private void Clear() { playing=false; if(layer!=null) { layer.gameObject.SetActive(false); Destroy(layer.gameObject); } layer=null; }
    private void OnDisable() { Clear(); }
    private void OnDestroy() { if(sprite!=null) Destroy(sprite); if(texture!=null) Destroy(texture); if(waterSprite!=null) Destroy(waterSprite); if(waterTexture!=null) Destroy(waterTexture); }
}
