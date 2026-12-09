using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class InvestmentPCEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField, Min(1f)] private float duration = 4f;
    [SerializeField, Range(4, 60)] private int arrowCount = 24;
    [SerializeField, Min(10f)] private float arrowSize = 65f;
    private RectTransform area, layer;
    private Texture2D texture;
    private Sprite sprite;
    private Coroutine routine;
    private Image[,] arrows;
    private float[] lanes, sizes;
    private Color[] colors;
    private const int Copies = 5;

    private void Awake()
    {
        area = GetComponent<RectTransform>();
        texture = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        Vector2 a = new Vector2(22,22), b = new Vector2(100,100);
        for (int y=0;y<128;y++) for(int x=0;x<128;x++)
        {
            Vector2 p = new Vector2(x,y);
            float d = Mathf.Min(Distance(p,a,b), Mathf.Min(Distance(p,b,new Vector2(58,100)),Distance(p,b,new Vector2(100,58))));
            float alpha = 1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(5f,8f,d));
            texture.SetPixel(x,y,new Color(1,1,1,alpha));
        }
        texture.Apply();
        sprite = Sprite.Create(texture,new Rect(0,0,128,128),Vector2.one*.5f,100f,0,SpriteMeshType.FullRect);
    }
    private static float Distance(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 v=b-a;
        return Vector2.Distance(p,a+v*Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude));
    }
    private void Start() { if(playOnStart) PlayEffect(); }
    [ContextMenu("Test Arrows")]
    public void PlayEffect()
    {
        if(!Application.isPlaying || !isActiveAndEnabled) return;
        Clear();
        routine=StartCoroutine(Animate());
    }
    private Image Make()
    {
        var go=new GameObject("NeonArrow",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
        go.transform.SetParent(layer,false);
        var im=go.GetComponent<Image>();
        im.sprite=sprite; im.raycastTarget=false; im.maskable=false;
        im.rectTransform.anchorMin=im.rectTransform.anchorMax=im.rectTransform.pivot=Vector2.one*.5f;
        return im;
    }
    private IEnumerator Animate()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        if(area.rect.width<1f || area.rect.height<1f) { Debug.LogWarning("[InvestmentPC] RectTransform size is zero."); routine=null; yield break; }
        var go=new GameObject("InvestmentPCArrows",typeof(RectTransform));
        layer=go.GetComponent<RectTransform>(); layer.SetParent(area,false);
        layer.anchorMin=Vector2.zero; layer.anchorMax=Vector2.one; layer.offsetMin=layer.offsetMax=Vector2.zero;
        layer.SetAsLastSibling();
        int n=Mathf.Clamp(arrowCount,4,60);
        arrows=new Image[n,Copies]; lanes=new float[n]; sizes=new float[n]; colors=new Color[n];
        for(int i=0;i<n;i++)
        {
            lanes[i]=Random.Range(-.24f,.24f); sizes[i]=arrowSize*Random.Range(.65f,1.35f);
            colors[i]=i%2==0?new Color(0f,1f,.38f):new Color(1f,.08f,.23f);
            for(int j=Copies-1;j>=0;j--) { arrows[i,j]=Make(); arrows[i,j].enabled=false; }
        }
        Debug.Log("[InvestmentPC] Arrow effect started");
        float life=Mathf.Min(1.35f,duration*.65f), elapsed=0f;
        while(elapsed<duration)
        {
            elapsed+=Time.unscaledDeltaTime;
            float w=area.rect.width,h=area.rect.height;
            float span=Mathf.Min(w*.76f,h*.76f);
            for(int i=0;i<n;i++)
            {
                float start=(duration-life)*i/(n-1f);
                float t=(elapsed-start)/life;
                float fade=Mathf.Clamp01(t*6f)*Mathf.Clamp01((1f-t)*5f);
                Vector2 pos=new Vector2((t-.5f)*span+lanes[i]*w,(t-.5f)*span-lanes[i]*h);
                for(int j=0;j<Copies;j++)
                {
                    Image im=arrows[i,j]; im.enabled=t>0f&&t<1f;
                    if(!im.enabled) continue;
                    float s=sizes[i];
                    im.rectTransform.anchoredPosition=pos-new Vector2(j*s*.14f,j*s*.14f);
                    im.rectTransform.sizeDelta=Vector2.one*s*(j==1?1.24f:1f);
                    Color c=j==0?Color.Lerp(colors[i],Color.white,.18f):colors[i];
                    c.a=fade*(j==0?1f:j==1?.35f:.24f/(j-1)); im.color=c;
                }
            }
            yield return null;
        }
        RemoveLayer(); routine=null;
    }
    private void RemoveLayer() { if(layer!=null){layer.gameObject.SetActive(false);Destroy(layer.gameObject);} layer=null; }
    private void Clear() { if(routine!=null) StopCoroutine(routine); routine=null; RemoveLayer(); }
    private void OnDisable() { Clear(); }
    private void OnDestroy() { if(sprite!=null) Destroy(sprite); if(texture!=null) Destroy(texture); }
}
