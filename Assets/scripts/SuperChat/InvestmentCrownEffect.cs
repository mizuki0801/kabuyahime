using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class InvestmentCrownEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField] private int starCount = 20;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float starSize = 26f;
    [SerializeField] private float trailLength = 170f;
    private RectTransform area, layer;
    private Sprite glow, star;
    private Coroutine sequence;
    private readonly Color[] palette = {new Color(1f,.94f,.02f), new Color(.76f,1f,.04f), new Color(1f,.78f,.08f), new Color(.94f,1f,.58f)};

    private void Start() { if (playOnStart) PlayEffect(); }
    public void PlayEffect()
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines();
        Clear();
        area = GetComponent<RectTransform>();
        if (glow == null) glow = MakeSprite(false);
        if (star == null) star = MakeSprite(true);
        sequence = StartCoroutine(Sequence());
    }
    private IEnumerator Sequence()
    {
        Canvas.ForceUpdateCanvases();
        yield return null;
        float w = area.rect.width, h = area.rect.height;
        if (w < 1 || h < 1) { Debug.LogWarning("[InvestmentCrown] RectTransform size is zero"); yield break; }
        layer = new GameObject("CrownMeteorLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(area, false);
        layer.anchorMin = Vector2.zero; layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero;
        layer.SetAsLastSibling();
        Debug.Log("[InvestmentCrown] Meteor shower started");
        int count = Mathf.Clamp(starCount, 1, 60);
        float span = Mathf.Max(.2f, duration - 1.8f);
        for (int i = 0; i < count; i++)
        {
            Vector2 start = new Vector2(Random.Range(-.05f,.48f)*w, Random.Range(.12f,.48f)*h);
            Vector2 end = start + new Vector2(-w*.48f,-h*.65f);
            StartCoroutine(Meteor(start,end,Random.Range(.65f,1.1f),Random.Range(.65f,1.15f),palette[Random.Range(0,palette.Length)]));
            yield return new WaitForSecondsRealtime(span/count);
        }
        StartCoroutine(Meteor(new Vector2(w*.43f,h*.43f),new Vector2(-w*.43f,-h*.40f),1.25f,2.1f,palette[0]));
        yield return new WaitForSecondsRealtime(1.8f);
        Clear(); sequence = null;
    }
    private IEnumerator Meteor(Vector2 from, Vector2 to, float life, float scale, Color tint)
    {
        if (layer == null) yield break;
        Image head = MakeImage(star, new Vector2(starSize,starSize)*scale,Color.white);
        Image halo = MakeImage(glow, Vector2.one*starSize*4f*scale,tint);
        halo.transform.SetAsFirstSibling();
        Image[] tail = new Image[12];
        Vector2 direction = (to-from).normalized;
        for(int i=0;i<tail.Length;i++) tail[i]=MakeImage(glow,Vector2.one*starSize*scale,tint);
        float elapsed=0, nextSpark=0;
        while(elapsed<life && head!=null)
        {
            elapsed+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01(elapsed/life);
            Vector2 pos=Vector2.Lerp(from,to,t);
            float fade=Mathf.Clamp01(t*8f)*Mathf.Clamp01((1-t)*5f);
            head.rectTransform.anchoredPosition=pos;
            head.rectTransform.localRotation=Quaternion.Euler(0,0,elapsed*100f);
            halo.rectTransform.anchoredPosition=pos;
            SetAlpha(head,Color.white,fade); SetAlpha(halo,tint,fade*.85f);
            for(int i=0;i<tail.Length;i++)
            {
                float f=(i+1f)/tail.Length;
                tail[i].rectTransform.anchoredPosition=pos-direction*trailLength*scale*f*Mathf.Min(1,t*5f);
                tail[i].rectTransform.sizeDelta=Vector2.one*starSize*scale*(1.2f-f*.9f);
                SetAlpha(tail[i],tint,fade*(1-f)*.98f);
            }
            if(elapsed>=nextSpark){nextSpark=elapsed+.09f; StartCoroutine(Spark(pos,tint,scale));}
            yield return null;
        }
        if(head) Destroy(head.gameObject); if(halo) Destroy(halo.gameObject);
        foreach(Image img in tail) if(img) Destroy(img.gameObject);
    }
    private IEnumerator Spark(Vector2 pos,Color tint,float scale)
    {
        if(layer==null) yield break;
        Image img=MakeImage(star,Vector2.one*Random.Range(5f,12f)*scale,tint);
        Vector2 drift=Random.insideUnitCircle*45f;
        float t=0;
        while(t<.45f && img!=null){t+=Time.unscaledDeltaTime; img.rectTransform.anchoredPosition=pos+drift*(t/.45f); SetAlpha(img,tint,Mathf.Clamp01(1-t/.45f)); yield return null;}
        if(img) Destroy(img.gameObject);
    }
    private Image MakeImage(Sprite sprite,Vector2 size,Color tint)
    {
        Image img=new GameObject("MeteorParticle",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(layer,false); img.sprite=sprite; img.color=tint; img.raycastTarget=false; img.maskable=false;
        RectTransform r=img.rectTransform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.sizeDelta=size;
        return img;
    }
    private static void SetAlpha(Image img,Color c,float a){c.a=Mathf.Clamp01(a);img.color=c;}
    private Sprite MakeSprite(bool pointed)
    {
        const int n=64; Texture2D tex=new Texture2D(n,n,TextureFormat.RGBA32,false); tex.wrapMode=TextureWrapMode.Clamp; tex.filterMode=FilterMode.Bilinear;
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            float dx=Mathf.Abs((x+.5f)/n*2-1),dy=Mathf.Abs((y+.5f)/n*2-1);
            float d=Mathf.Sqrt(dx*dx+dy*dy);
            float a=pointed?Mathf.Clamp01((1-Mathf.Pow(dx,.7f)-Mathf.Pow(dy,.7f))*4f):Mathf.Pow(Mathf.Clamp01(1-d),1.1f);
            tex.SetPixel(x,y,new Color(1,1,1,a));
        }
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f));
    }
    private void Clear(){if(layer!=null){layer.gameObject.SetActive(false);Destroy(layer.gameObject);layer=null;}}
    private void OnDisable(){StopAllCoroutines();Clear();sequence=null;}
    private void OnDestroy(){if(glow){Destroy(glow.texture);Destroy(glow);}if(star){Destroy(star.texture);Destroy(star);}}
}
