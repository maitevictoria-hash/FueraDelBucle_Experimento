using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EfectoGlitchMapa : MonoBehaviour
{
    [Header("Objetivo del glitch")]
    [Tooltip("Arrastrá Fondo o un contenedor/panel (evitá arrastrar un Canvas en Screen Space Overlay).")]
    [SerializeField] private RectTransform objetivoGlitch;

    [Header("Duración y movimiento")]
    [SerializeField] private bool glitchInfinito = true;
    [SerializeField] private float duracion = 1.2f;
    [SerializeField] private float intensidadPosicion = 22f;
    [SerializeField] private float intervaloPulso = 0.04f;
    [SerializeField] private float escalaExtraBorde = 1.08f;
    [SerializeField] private bool aplicarMicroEscala = false;

    [Header("Tinte / parpadeo opcional")]
    [SerializeField] private List<Graphic> graficosParaParpadear = new List<Graphic>();
    [SerializeField] private Color colorGlitchA = new Color(0.2f, 1f, 0.95f, 1f);
    [SerializeField] private Color colorGlitchB = new Color(1f, 0.25f, 0.75f, 1f);

    private Vector2 posicionOriginal;
    private Vector3 escalaOriginal;
    private Vector3 escalaBase;
    private readonly Dictionary<Graphic, Color> coloresOriginales = new Dictionary<Graphic, Color>();
    private Coroutine rutinaGlitch;

    private void Awake()
    {
        if (objetivoGlitch == null)
        {
            objetivoGlitch = GetComponent<RectTransform>();
        }

        if (objetivoGlitch != null)
        {
            posicionOriginal = objetivoGlitch.anchoredPosition;
            escalaOriginal = objetivoGlitch.localScale;
            escalaBase = escalaOriginal * Mathf.Max(1f, escalaExtraBorde);
            objetivoGlitch.localScale = escalaBase;
        }

        foreach (Graphic g in graficosParaParpadear)
        {
            if (g != null && !coloresOriginales.ContainsKey(g))
            {
                coloresOriginales[g] = g.color;
            }
        }
    }

    private void OnEnable()
    {
        if (objetivoGlitch != null && escalaBase != Vector3.zero)
        {
            objetivoGlitch.localScale = escalaBase;
        }

        DispararGlitch();
    }

    public void DispararGlitch()
    {
        if (rutinaGlitch != null)
        {
            StopCoroutine(rutinaGlitch);
        }

        rutinaGlitch = StartCoroutine(RutinaGlitch());
    }

    private IEnumerator RutinaGlitch()
    {
        float transcurrido = 0f;
        bool alternarColor = false;

        while (glitchInfinito || transcurrido < duracion)
        {
            float factor = 1f;
            if (!glitchInfinito && duracion > 0f)
            {
                factor = 1f - Mathf.Clamp01(transcurrido / duracion);
            }

            // Pequeñas pausas limpias cada tanto para que parezca interferencia real y no ruido estático plano
            bool hayGolpe = Random.value > 0.18f;

            if (objetivoGlitch != null)
            {
                if (hayGolpe)
                {
                    float offsetX = Random.Range(-intensidadPosicion * 1.8f, intensidadPosicion * 1.8f) * factor;
                    float offsetY = Random.Range(-intensidadPosicion * 0.5f, intensidadPosicion * 0.5f) * factor;
                    objetivoGlitch.anchoredPosition = posicionOriginal + new Vector2(offsetX, offsetY);

                    if (aplicarMicroEscala)
                    {
                        float jitterScale = Random.Range(-0.025f, 0.025f) * factor;
                        objetivoGlitch.localScale = escalaBase + new Vector3(jitterScale, -jitterScale * 0.5f, 0f);
                    }
                    else
                    {
                        objetivoGlitch.localScale = escalaBase;
                    }
                }
                else
                {
                    objetivoGlitch.anchoredPosition = posicionOriginal;
                    objetivoGlitch.localScale = escalaBase;
                }
            }

            alternarColor = !alternarColor;
            foreach (var par in coloresOriginales)
            {
                if (par.Key == null) continue;

                if (!hayGolpe || Random.value < 0.35f)
                {
                    par.Key.color = par.Value;
                }
                else
                {
                    par.Key.color = alternarColor ? colorGlitchA : colorGlitchB;
                }
            }

            yield return new WaitForSecondsRealtime(intervaloPulso);
            transcurrido += intervaloPulso;
        }

        RestaurarEstadoActivo();
        rutinaGlitch = null;
    }

    private void RestaurarEstadoActivo()
    {
        if (objetivoGlitch != null)
        {
            objetivoGlitch.anchoredPosition = posicionOriginal;
            objetivoGlitch.localScale = escalaBase;
        }

        foreach (var par in coloresOriginales)
        {
            if (par.Key != null)
            {
                par.Key.color = par.Value;
            }
        }
    }

    private void RestaurarEstadoOriginal()
    {
        if (objetivoGlitch != null)
        {
            objetivoGlitch.anchoredPosition = posicionOriginal;
            objetivoGlitch.localScale = escalaOriginal;
        }

        foreach (var par in coloresOriginales)
        {
            if (par.Key != null)
            {
                par.Key.color = par.Value;
            }
        }
    }

    private void OnDisable()
    {
        if (rutinaGlitch != null)
        {
            StopCoroutine(rutinaGlitch);
            rutinaGlitch = null;
        }
        RestaurarEstadoOriginal();
    }
}