using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FondoGlitch : MonoBehaviour
{
    [Header("Overlay UI (no toca Z ni capas del mundo)")]
    [Tooltip("Sorting Order del Canvas de glitch. Bajalo si tapa diálogos/menús.")]
    [SerializeField] private int canvasSortOrder = 1;
    [Tooltip("Si lo dejás vacío, usa ScreenSpaceOverlay. Si asignás cámara, usa ScreenSpaceCamera.")]
    [SerializeField] private Camera camaraUI;
    [SerializeField] private float distanciaPlanoCamara = 5f;

    [Header("Cantidad y forma de las franjas")]
    [SerializeField][Range(4, 60)] private int cantidadBarras = 22;
    [SerializeField] private Vector2 anchoBarraRango = new Vector2(120f, 700f);
    [SerializeField] private Vector2 altoBarraRango = new Vector2(2f, 14f);
    [SerializeField][Range(0f, 1f)] private float opacidadMaxima = 0.72f;

    [Header("Ritmo del glitch")]
    [SerializeField] private float intervaloEntreRafagas = 1.6f;
    [SerializeField] private Vector2 duracionRafagaRango = new Vector2(0.12f, 0.45f);
    [SerializeField] private float tiempoEntreSaltos = 0.05f;
    [SerializeField] private bool modoContinuoSuave = false;

    [Header("Colores tipo señal/RGB")]
    [SerializeField]
    private Color[] paletaColores = new Color[]
    {
        new Color(0.15f, 1f, 0.95f, 1f),
        new Color(1f, 0.18f, 0.45f, 1f),
        new Color(0.35f, 1f, 0.25f, 1f),
        new Color(0.25f, 0.55f, 1f, 1f),
        new Color(1f, 1f, 1f, 1f)
    };

    private Canvas canvasGlitch;
    private RectTransform contenedor;
    private readonly List<RectTransform> barras = new List<RectTransform>();
    private readonly List<Image> imagenes = new List<Image>();
    private Coroutine rutinaGlitch;

    private void OnEnable()
    {
        CrearCanvasSiNoExiste();
        ConfigurarModoCanvas();
        SetBarrasActivas(modoContinuoSuave);
        rutinaGlitch = StartCoroutine(LoopGlitch());
    }

    private void OnDisable()
    {
        if (rutinaGlitch != null)
        {
            StopCoroutine(rutinaGlitch);
            rutinaGlitch = null;
        }
        SetBarrasActivas(false);
    }

    private void OnDestroy()
    {
        if (canvasGlitch != null)
        {
            Destroy(canvasGlitch.gameObject);
        }
    }

    private void CrearCanvasSiNoExiste()
    {
        if (canvasGlitch != null) return;

        GameObject canvasGO = new GameObject("FondoGlitch_OverlayCanvas");
        canvasGO.transform.SetParent(transform, false);

        canvasGlitch = canvasGO.AddComponent<Canvas>();
        canvasGlitch.overrideSorting = true;
        canvasGlitch.sortingOrder = canvasSortOrder;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject contGO = new GameObject("Barras");
        contGO.transform.SetParent(canvasGO.transform, false);
        contenedor = contGO.AddComponent<RectTransform>();
        contenedor.anchorMin = Vector2.zero;
        contenedor.anchorMax = Vector2.one;
        contenedor.offsetMin = Vector2.zero;
        contenedor.offsetMax = Vector2.zero;

        for (int i = 0; i < cantidadBarras; i++)
        {
            GameObject go = new GameObject($"Barra_{i}");
            go.transform.SetParent(contenedor, false);

            Image img = go.AddComponent<Image>();
            img.raycastTarget = false;

            barras.Add(go.GetComponent<RectTransform>());
            imagenes.Add(img);
        }
    }

    private void ConfigurarModoCanvas()
    {
        if (canvasGlitch == null) return;

        canvasGlitch.sortingOrder = canvasSortOrder;

        if (camaraUI != null)
        {
            canvasGlitch.renderMode = RenderMode.ScreenSpaceCamera;
            canvasGlitch.worldCamera = camaraUI;
            canvasGlitch.planeDistance = Mathf.Max(0.5f, distanciaPlanoCamara);
        }
        else
        {
            canvasGlitch.renderMode = RenderMode.ScreenSpaceOverlay;
        }
    }

    private IEnumerator LoopGlitch()
    {
        while (true)
        {
            if (!modoContinuoSuave)
            {
                yield return new WaitForSecondsRealtime(Mathf.Max(0.05f, intervaloEntreRafagas));
                SetBarrasActivas(true);

                float duracion = Random.Range(duracionRafagaRango.x, duracionRafagaRango.y);
                float transcurrido = 0f;

                while (transcurrido < duracion)
                {
                    ActualizarBarras();
                    float paso = Mathf.Max(0.02f, tiempoEntreSaltos);
                    yield return new WaitForSecondsRealtime(paso);
                    transcurrido += paso;
                }

                SetBarrasActivas(false);
            }
            else
            {
                ActualizarBarras();
                yield return new WaitForSecondsRealtime(Mathf.Max(0.02f, tiempoEntreSaltos));
            }
        }
    }

    private void ActualizarBarras()
    {
        if (contenedor == null) return;

        float w = contenedor.rect.width > 0f ? contenedor.rect.width : 1920f;
        float h = contenedor.rect.height > 0f ? contenedor.rect.height : 1080f;

        for (int i = 0; i < barras.Count; i++)
        {
            Image img = imagenes[i];
            RectTransform rt = barras[i];
            if (img == null || rt == null) continue;

            bool visible = Random.value > 0.35f;
            img.enabled = visible;
            if (!visible) continue;

            float ancho = Random.Range(anchoBarraRango.x, anchoBarraRango.y);
            float alto = Random.Range(altoBarraRango.x, altoBarraRango.y);

            float x = Random.Range(-w * 0.5f + ancho * 0.25f, w * 0.5f - ancho * 0.25f);
            float y = Random.Range(-h * 0.5f, h * 0.5f);

            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(ancho, alto);

            Color baseColor = (paletaColores != null && paletaColores.Length > 0)
                ? paletaColores[Random.Range(0, paletaColores.Length)]
                : Color.white;
            baseColor.a = Random.Range(opacidadMaxima * 0.35f, opacidadMaxima);

            img.color = baseColor;
        }
    }

    private void SetBarrasActivas(bool estado)
    {
        for (int i = 0; i < imagenes.Count; i++)
        {
            if (imagenes[i] != null) imagenes[i].enabled = estado;
        }
    }
}