using UnityEngine;
using UnityEngine.UI;

public class FondoGlitch : MonoBehaviour
{
    [Header("Resolución del Glitch")]
    [SerializeField] private int ancho = 320;
    [SerializeField] private int alto = 180;

    [Header("Ritmo y Confort Visual")]
    [Tooltip("Más alto = más lento (0.25 - 0.45 se siente más suave).")]
    [SerializeField] private float intervaloActualizacion = 0.28f;
    [SerializeField][Range(0f, 1f)] private float densidadLineas = 0.08f;
    [SerializeField][Range(0f, 1f)] private float opacidad = 0.38f;
    [SerializeField] private bool usarRafagasSuaves = true;
    [Tooltip("Segundos de glitch suave antes de una pausa casi limpia.")]
    [SerializeField] private float duracionRafaga = 1.4f;
    [Tooltip("Segundos de respiro visual para no cansar la vista.")]
    [SerializeField] private float duracionPausa = 2.2f;

    [Header("Canvas Auto")]
    [SerializeField] private int sortingOrder = -100;
    [SerializeField] private bool usarTiempoReal = true;

    private Texture2D textura;
    private Color32[] pixeles;
    private RawImage rawImage;
    private GameObject canvasObj;
    private float timer;
    private float cicloTimer;
    private bool enRafaga = true;

    // Paleta más apagada y menos fatigante que el RGB puro
    private static readonly Color32[] Paleta =
    {
        new Color32(190, 55, 95, 255),
        new Color32(65, 185, 130, 255),
        new Color32(75, 135, 210, 255),
        new Color32(195, 205, 225, 255)
    };

    private void Awake()
    {
        ancho = Mathf.Max(64, ancho);
        alto = Mathf.Max(32, alto);

        textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };
        pixeles = new Color32[ancho * alto];

        canvasObj = new GameObject("_GlitchOverlayAuto");
        canvasObj.transform.SetParent(transform, false);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        rawImage = canvasObj.AddComponent<RawImage>();
        rawImage.texture = textura;
        rawImage.raycastTarget = false;

        RectTransform rt = rawImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Regenerar(1f);
    }

    private void Update()
    {
        float dt = usarTiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;

        float multiplicadorSuave = 1f;
        if (usarRafagasSuaves)
        {
            cicloTimer += dt;
            if (enRafaga && cicloTimer >= duracionRafaga)
            {
                enRafaga = false;
                cicloTimer = 0f;
            }
            else if (!enRafaga && cicloTimer >= duracionPausa)
            {
                enRafaga = true;
                cicloTimer = 0f;
            }

            multiplicadorSuave = enRafaga ? 1f : 0.22f;
        }

        timer += dt;
        float intervaloEfectivo = enRafaga ? intervaloActualizacion : intervaloActualizacion * 2.2f;
        if (timer >= intervaloEfectivo)
        {
            timer = 0f;
            Regenerar(multiplicadorSuave);
        }
    }

    private void Regenerar(float factorSuavidad)
    {
        byte alpha = (byte)(Mathf.Clamp01(opacidad * factorSuavidad) * 255f);
        Color32 negro = new Color32(4, 5, 8, (byte)(alpha * 0.35f));

        for (int i = 0; i < pixeles.Length; i++)
        {
            pixeles[i] = negro;
        }

        int barras = Mathf.Max(1, Mathf.RoundToInt(alto * densidadLineas * factorSuavidad));
        for (int b = 0; b < barras; b++)
        {
            int y = Random.Range(0, alto);
            int grosor = Random.Range(1, 2);
            int xInicio = Random.Range(0, ancho);
            int largo = Random.Range(ancho / 14, ancho / 3);
            Color32 colorBarra = Paleta[Random.Range(0, Paleta.Length)];
            colorBarra.a = alpha;

            for (int dy = 0; dy < grosor; dy++)
            {
                int fila = y + dy;
                if (fila >= alto) break;

                for (int dx = 0; dx < largo; dx++)
                {
                    int col = (xInicio + dx) % ancho;
                    int idx = fila * ancho + col;

                    if (Random.value < 0.25f)
                    {
                        pixeles[idx] = negro;
                    }
                    else
                    {
                        Color32 c = Paleta[(b + dx / 8) % Paleta.Length];
                        c.a = alpha;
                        pixeles[idx] = Random.value < 0.75f ? colorBarra : c;
                    }
                }
            }
        }

        int chispas = Mathf.RoundToInt(((ancho * alto) / 1400f) * factorSuavidad);
        for (int s = 0; s < chispas; s++)
        {
            Color32 chispa = new Color32(215, 225, 240, alpha);
            pixeles[Random.Range(0, pixeles.Length)] = chispa;
        }

        textura.SetPixels32(pixeles);
        textura.Apply(false);
    }

    private void OnDestroy()
    {
        if (canvasObj != null) Destroy(canvasObj);
        if (textura != null) Destroy(textura);
    }
}