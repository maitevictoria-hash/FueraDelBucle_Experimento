using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlitchAmbiente : MonoBehaviour
{
    public enum NivelEscalaAmbiente
    {
        Nivel1 = 1,
        Nivel2 = 2,
        Nivel3 = 3
    }

    [Header("Escala (Niveles 1 a 3)")]
    [SerializeField] private NivelEscalaAmbiente nivel = NivelEscalaAmbiente.Nivel1;
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Ritmo sincronizado con pulsos")]
    [SerializeField] private float intervaloEntrePulsos = 2.8f;
    [SerializeField] private float duracionPulso = 1.5f;

    [Header("Fondo (acepta contenedor o sprite, sin romper parallax)")]
    [Tooltip("Podés arrastrar el objeto BACKGROUND o cualquier hijo con SpriteRenderer; si lo dejás vacío, intenta buscar uno llamado BACKGROUND.")]
    [SerializeField] private Transform contenedorFondo;
    [SerializeField] private Color tinteGlitchFondo = new Color(0.82f, 0.72f, 1f, 1f);

    [Header("Cámara (mareo visual suave)")]
    [SerializeField] private Camera camaraObjetivo;
    [SerializeField] private bool inclinarCamaraSuave = true;
    [SerializeField][Range(0f, 2.5f)] private float anguloMaximoMareo = 0.7f;
    [SerializeField] private float velocidadMareo = 4.5f;
    [SerializeField] private bool zoomSutilCamara = true;
    [SerializeField][Range(0f, 0.12f)] private float variacionZoomPorcentaje = 0.03f;

    [Header("SFX de pulso (sin tocar música)")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip clipPulsoGlitch;

    private readonly List<SpriteRenderer> spritesFondo = new List<SpriteRenderer>();
    private readonly List<Color> coloresOriginalesFondo = new List<Color>();
    private Quaternion rotacionCamaraOriginal;
    private float orthoSizeOriginal;
    private bool tieneCamaraOrtografica;
    private Coroutine rutina;
    private bool enPulso;

    private void OnValidate()
    {
        if (!usarEscalaPorNivel) return;

        switch (nivel)
        {
            case NivelEscalaAmbiente.Nivel1:
                intervaloEntrePulsos = 2.8f;
                duracionPulso = 1.4f;
                anguloMaximoMareo = 0.45f;
                velocidadMareo = 3.5f;
                variacionZoomPorcentaje = 0.02f;
                break;

            case NivelEscalaAmbiente.Nivel2:
                intervaloEntrePulsos = 2.2f;
                duracionPulso = 1.6f;
                anguloMaximoMareo = 0.85f;
                velocidadMareo = 5.0f;
                variacionZoomPorcentaje = 0.035f;
                break;

            case NivelEscalaAmbiente.Nivel3:
                intervaloEntrePulsos = 1.7f;
                duracionPulso = 1.8f;
                anguloMaximoMareo = 1.25f;
                velocidadMareo = 6.8f;
                variacionZoomPorcentaje = 0.05f;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel)
        {
            OnValidate();
        }

        if (camaraObjetivo == null)
        {
            camaraObjetivo = Camera.main;
        }

        if (camaraObjetivo != null)
        {
            rotacionCamaraOriginal = camaraObjetivo.transform.localRotation;
            tieneCamaraOrtografica = camaraObjetivo.orthographic;
            if (tieneCamaraOrtografica)
            {
                orthoSizeOriginal = camaraObjetivo.orthographicSize;
            }
        }

        RecolectarSpritesFondo();
        rutina = StartCoroutine(CicloAmbiente());
    }

    private void OnDisable()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        RestaurarAmbiente();
    }

    private void RecolectarSpritesFondo()
    {
        spritesFondo.Clear();
        coloresOriginalesFondo.Clear();

        Transform raiz = contenedorFondo;
        if (raiz == null)
        {
            GameObject encontrado = GameObject.Find("BACKGROUND");
            if (encontrado != null)
            {
                raiz = encontrado.transform;
            }
        }

        if (raiz == null) return;

        SpriteRenderer[] encontrados = raiz.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < encontrados.Length; i++)
        {
            if (encontrados[i] == null) continue;
            spritesFondo.Add(encontrados[i]);
            coloresOriginalesFondo.Add(encontrados[i].color);
        }
    }

    private IEnumerator CicloAmbiente()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            enPulso = true;

            if (sfxSource != null && clipPulsoGlitch != null)
            {
                sfxSource.pitch = Random.Range(0.95f, 1.08f);
                sfxSource.PlayOneShot(clipPulsoGlitch);
            }

            AplicarTinteFondo(true);

            yield return new WaitForSeconds(duracionPulso);

            RestaurarAmbiente();
            enPulso = false;
        }
    }

    private void Update()
    {
        if (!enPulso || camaraObjetivo == null) return;

        float onda = Mathf.Sin(Time.unscaledTime * velocidadMareo);

        if (inclinarCamaraSuave)
        {
            float angulo = onda * anguloMaximoMareo;
            camaraObjetivo.transform.localRotation = rotacionCamaraOriginal * Quaternion.Euler(0f, 0f, angulo);
        }

        if (zoomSutilCamara && tieneCamaraOrtografica)
        {
            float factorZoom = 1f + (onda * variacionZoomPorcentaje);
            camaraObjetivo.orthographicSize = orthoSizeOriginal * factorZoom;
        }
    }

    private void AplicarTinteFondo(bool activo)
    {
        for (int i = 0; i < spritesFondo.Count; i++)
        {
            SpriteRenderer sr = spritesFondo[i];
            if (sr == null) continue;

            sr.color = activo ? tinteGlitchFondo : coloresOriginalesFondo[i];
        }
    }

    private void RestaurarAmbiente()
    {
        AplicarTinteFondo(false);

        if (camaraObjetivo != null)
        {
            camaraObjetivo.transform.localRotation = rotacionCamaraOriginal;

            if (tieneCamaraOrtografica)
            {
                camaraObjetivo.orthographicSize = orthoSizeOriginal;
            }
        }
    }
}