using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class HeartMouseEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart = false;
    [SerializeField] private float duration = 4f;
    [SerializeField] private int heartCount = 60;
    [SerializeField] private float heartSize = 48f;
    private RectTransform layer;
    private Sprite heartSprite, glowSprite;
    private readonly Color[] palette = { new Color(1f,.12f,.35f), new Color(1f,.35f,.65f), new Color(1f,.65f,.82f), new Color(1f,.95f,.98f) };

    private void Start() { if (playOnStart) PlayEffect(); }
    public void PlayEffect()
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines(); Clear();
        if (!heartSprite) heartSprite = MakeSprite(false);
        if (!glowSprite) glowSprite = MakeSprite(true);
        StartCoroutine(Sequence());
    }
    private IEnumerator Sequence()
    {
        Canvas.ForceUpdateCanvases(); yield return null;
        RectTransform area = GetComponent<RectTransform>();
        float w = area.rect.width, h = area.rect.height;
        if (w < 1 || h < 1) { Debug.LogWarning("[HeartMouse] RectTransform size is zero"); yield break; }
        layer = new GameObject("HeartMouseLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(area, false); layer.anchorMin = Vector2.zero; layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero; layer.SetAsLastSibling();
        int count = Mathf.Clamp(heartCount, 1, 150);
        float total = Mathf.Max(1f, duration), spawnTime = total * .45f;
        for (int i = 0; i < count; i++)
        {
            StartCoroutine(FloatHeart(w, h, total - spawnTime));
            if (i < count - 1) yield return new WaitForSecondsRealtime(spawnTime / Mathf.Max(1, count - 1));
        }
        yield return new WaitForSecondsRealtime(total - spawnTime + .1f);
        Clear();
    }
    private IEnumerator FloatHeart(float w, float h, float maxLife)
    {
        float size = Mathf.Max(4f, heartSize) * Random.Range(.55f, 1.5f);
        Color tint = palette[Random.Range(0, palette.Length)];
        Image glow = MakeImage(glowSprite, size * 1.8f, tint);
        Image heart = MakeImage(heartSprite, size, tint);
        float x = Random.Range(-.43f,.43f)*w, y = Random.Range(-.48f,-.30f)*h;
        float life = maxLife * Random.Range(.75f,1f), phase = Random.Range(0f,6.28f);
        float sway = Mathf.Min(w*.08f,55f)*Random.Range(.4f,1f);
        float rise = h * Random.Range(.72f,.98f), elapsed = 0f;
        while (elapsed < life && heart && glow)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed/life);
            Vector2 p = new Vector2(x + Mathf.Sin(t*7f+phase)*sway, y+rise*t);
            float alpha = Mathf.Clamp01(t*9f)*Mathf.Clamp01((1f-t)*4f);
            heart.rectTransform.anchoredPosition = glow.rectTransform.anchoredPosition = p;
            heart.rectTransform.localRotation = Quaternion.Euler(0,0,Mathf.Sin(t*6f+phase)*18f);
            heart.rectTransform.localScale = Vector3.one * (.85f+.15f*Mathf.Sin(t*8f+phase));
            Color c = tint; c.a = alpha; heart.color = c; c.a = alpha*.38f; glow.color = c;
            yield return null;
        }
        if (heart) Destroy(heart.gameObject); if (glow) Destroy(glow.gameObject);
    }
    private Image MakeImage(Sprite sprite, float size, Color tint)
    {
        Image img = new GameObject("HeartParticle",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(layer,false); img.sprite=sprite; img.color=tint; img.raycastTarget=false; img.maskable=false;
        RectTransform r=img.rectTransform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.sizeDelta=Vector2.one*size;
        return img;
    }
    private Sprite MakeSprite(bool glow)
    {
        const int n=128; Texture2D tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
        tex.wrapMode=TextureWrapMode.Clamp; tex.filterMode=FilterMode.Bilinear;
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            float u=((x+.5f)/n*2f-1f), v=((y+.5f)/n*2f-1f);
            float a;
            if(glow) a=Mathf.Pow(Mathf.Clamp01(1f-Mathf.Sqrt(u*u+v*v)),1.6f);
            else { float px=u*1.35f, py=v*1.35f+.15f; float q=px*px+py*py-1f; float f=q*q*q-px*px*py*py*py; a=Mathf.Clamp01(.5f-f*35f); }
            tex.SetPixel(x,y,new Color(1,1,1,a));
        }
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
    }
    private void Clear(){ if(layer){layer.gameObject.SetActive(false);Destroy(layer.gameObject);layer=null;} }
    private void OnDisable(){StopAllCoroutines();Clear();}
    private void OnDestroy(){if(heartSprite){Destroy(heartSprite.texture);Destroy(heartSprite);}if(glowSprite){Destroy(glowSprite.texture);Destroy(glowSprite);}}
}
