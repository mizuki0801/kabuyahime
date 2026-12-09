using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class StockIconEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField] private float duration = 3f;
    [SerializeField] private int arrowCount = 10;
    [SerializeField] private float arrowSize = 55f;
    private RectTransform layer;
    private Sprite arrow;
    private void Start() { if (playOnStart) PlayEffect(); }
    public void PlayEffect()
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines(); Clear();
        if (arrow == null) arrow = MakeArrow();
        bool rising = Random.Range(0, 2) == 0;
        StartCoroutine(Sequence(rising));
    }
    private IEnumerator Sequence(bool rising)
    {
        Canvas.ForceUpdateCanvases(); yield return null;
        RectTransform area = GetComponent<RectTransform>();
        float w = area.rect.width, h = area.rect.height;
        if (w < 1 || h < 1) { Debug.LogWarning("[StockIcon] RectTransform size is zero"); yield break; }
        layer = new GameObject("StockArrowLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(area, false); layer.anchorMin = Vector2.zero; layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero; layer.pivot = new Vector2(.5f,.5f);
        layer.SetAsLastSibling();
        int count = Mathf.Clamp(arrowCount, 1, 40);
        float total = Mathf.Max(.5f, duration), life = total * .48f;
        float interval = (total-life)/Mathf.Max(1,count-1);
        for (int i=0;i<count;i++)
        {
            Vector2 from = new Vector2(Random.Range(-.45f,-.12f)*w, Random.Range(-.43f,-.12f)*h);
            Vector2 to = new Vector2(Random.Range(.12f,.45f)*w, Random.Range(.12f,.43f)*h);
            if (!rising) { from.y = -from.y; to.y = -to.y; }
            StartCoroutine(MoveArrow(from,to,life,rising));
            if(i<count-1) yield return new WaitForSecondsRealtime(interval);
        }
        yield return new WaitForSecondsRealtime(life); Clear();
    }
    private IEnumerator MoveArrow(Vector2 from, Vector2 to, float life, bool rising)
    {
        Image img = new GameObject(rising ? "GreenArrow" : "RedArrow",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(layer,false); img.sprite=arrow; img.raycastTarget=false; img.maskable=false;
        RectTransform r=img.rectTransform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);
        r.sizeDelta=Vector2.one*arrowSize*Random.Range(.75f,1.15f);
        r.localScale = new Vector3(1f, rising ? 1f : -1f, 1f);
        float elapsed=0;
        while(elapsed<life && img!=null)
        {
            float t=Mathf.Clamp01(elapsed/life);
            r.anchoredPosition=Vector2.Lerp(from,to,t);
            float alpha = Mathf.Clamp01(t*8f)*Mathf.Clamp01((1-t)*5f);
            img.color = rising ? new Color(.18f,1f,.43f,alpha) : new Color(1f,.22f,.30f,alpha);
            elapsed+=Time.unscaledDeltaTime; yield return null;
        }
        if(img) Destroy(img.gameObject);
    }
    private static float Distance(Vector2 p,Vector2 a,Vector2 b)
    { Vector2 d=b-a; return Vector2.Distance(p,a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude)); }
    private Sprite MakeArrow()
    {
        const int n=96;
        Texture2D tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp; tex.filterMode=FilterMode.Bilinear;
        Vector2 a=new Vector2(20,20), b=new Vector2(73,73), c=new Vector2(43,73), d=new Vector2(73,43);
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            Vector2 p=new Vector2(x+.5f,y+.5f);
            float dist=Mathf.Min(Distance(p,a,b),Mathf.Min(Distance(p,c,b),Distance(p,b,d)));
            float alpha=Mathf.Max(Mathf.Clamp01((6f-dist)/1.5f),.18f*Mathf.Clamp01((12f-dist)/6f));
            tex.SetPixel(x,y,new Color(1,1,1,alpha));
        }
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f));
    }
    private void Clear(){if(layer!=null){layer.gameObject.SetActive(false);Destroy(layer.gameObject);layer=null;}}
    private void OnDisable(){StopAllCoroutines();Clear();}
    private void OnDestroy(){if(arrow){Destroy(arrow.texture);Destroy(arrow);}}
}
