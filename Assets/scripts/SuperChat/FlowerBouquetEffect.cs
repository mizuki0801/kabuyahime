using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class FlowerBouquetEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField] private Sprite bouquetSprite;
    [SerializeField] private float duration = 5f;
    [SerializeField] private float bouquetSize = 260f;
    [SerializeField] private int petalCount = 80;
    [SerializeField] private float petalSize = 25f;
    private RectTransform layer;
    private Sprite petal;
    private readonly Color[] colors = { new Color(1f,.25f,.48f), new Color(1f,.55f,.75f), new Color(1f,.94f,.96f), new Color(1f,.85f,.3f) };
    private void Start() { if (playOnStart) PlayEffect(); }
    public void PlayEffect()
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines(); Clear();
        if (bouquetSprite == null) { Debug.LogWarning("[FlowerBouquet] Bouquet Sprite is not assigned"); return; }
        if (petal == null) petal = MakePetal();
        StartCoroutine(Sequence());
    }
    private IEnumerator Sequence()
    {
        Canvas.ForceUpdateCanvases(); yield return null;
        RectTransform area = GetComponent<RectTransform>();
        float w = area.rect.width, h = area.rect.height;
        if (w < 1 || h < 1) yield break;
        layer = new GameObject("BouquetLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(area, false); layer.anchorMin = Vector2.zero; layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero; layer.SetAsLastSibling();
        Image bouquet = MakeImage(bouquetSprite, Vector2.one * bouquetSize, Color.white);
        bouquet.preserveAspect = true;
        float total = Mathf.Max(3f, duration);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t);
            float s = Mathf.Lerp(.15f, 1f, 1f-Mathf.Pow(1f-u,3f));
            bouquet.rectTransform.localScale = Vector3.one * s;
            bouquet.rectTransform.anchoredPosition = new Vector2(0, Mathf.Lerp(-h*.15f,0,u));
            bouquet.color = new Color(1,1,1,Mathf.Clamp01(u*3));
            yield return null;
        }
        int count = Mathf.Clamp(petalCount,1,150);
        for(int i=0;i<count;i++) StartCoroutine(Petal(w,h,total-1f, Random.Range(0f,.65f)));
        t=0;
        while(t<.8f)
        {
            t+=Time.unscaledDeltaTime; float u=Mathf.Clamp01(t/.8f);
            bouquet.rectTransform.localScale=Vector3.one*(1f+.25f*u);
            bouquet.color=new Color(1,1,1,1-u); yield return null;
        }
        Destroy(bouquet.gameObject);
        yield return new WaitForSecondsRealtime(total-1.8f);
        Clear();
    }
    private IEnumerator Petal(float w,float h,float life,float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if(layer==null) yield break;
        Color c=colors[Random.Range(0,colors.Length)];
        float size=petalSize*Random.Range(.55f,1.45f);
        Image img=MakeImage(petal,new Vector2(size,size*1.3f),c);
        float angle=Random.Range(0f,Mathf.PI*2f);
        Vector2 start=Random.insideUnitCircle*35f;
        Vector2 target=new Vector2(Mathf.Cos(angle)*w*.46f,Mathf.Sin(angle)*h*.44f);
        float phase=Random.Range(0f,6.28f), spin=Random.Range(-180f,180f);
        float span=Mathf.Max(.5f,life-delay-.1f), t=0;
        while(t<span && img!=null)
        {
            t+=Time.unscaledDeltaTime; float u=Mathf.Clamp01(t/span);
            float spread=1-Mathf.Pow(1-Mathf.Clamp01(u*2.5f),3);
            img.rectTransform.anchoredPosition=start+target*spread+new Vector2(Mathf.Sin(t*3+phase)*22f*u,-h*.22f*u*u);
            img.rectTransform.localRotation=Quaternion.Euler(0,0,phase*57.3f+spin*t);
            img.rectTransform.localScale=new Vector3(.45f+.55f*Mathf.Abs(Mathf.Cos(t*4+phase)),1,1);
            c.a=Mathf.Clamp01(u*12)*Mathf.Clamp01((1-u)*4); img.color=c;
            yield return null;
        }
        if(img) Destroy(img.gameObject);
    }
    private Image MakeImage(Sprite sprite,Vector2 size,Color color)
    {
        Image img=new GameObject("FlowerParticle",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(layer,false); img.sprite=sprite; img.color=color; img.raycastTarget=false; img.maskable=false;
        RectTransform r=img.rectTransform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.sizeDelta=size; return img;
    }
    private Sprite MakePetal()
    {
        const int n=64; Texture2D tex=new Texture2D(n,n,TextureFormat.RGBA32,false); tex.filterMode=FilterMode.Bilinear; tex.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            float v=(y+.5f)/n, u=(x+.5f)/n*2-1;
            float width=Mathf.Max(.01f,Mathf.Sin(Mathf.PI*v)*(.65f+.3f*v));
            float a=Mathf.Clamp01((1-Mathf.Abs(u)/width)*12f)*Mathf.Clamp01(Mathf.Min(v,1-v)*30f);
            float shade=.72f+.28f*v; tex.SetPixel(x,y,new Color(shade,shade,shade,a));
        }
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f));
    }
    private void Clear(){if(layer!=null){layer.gameObject.SetActive(false);Destroy(layer.gameObject);layer=null;}}
    private void OnDisable(){StopAllCoroutines();Clear();}
    private void OnDestroy(){if(petal){Destroy(petal.texture);Destroy(petal);}}
}
