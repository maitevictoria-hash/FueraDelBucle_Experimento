using System.Collections;
using UnityEngine;

public class GlitchFreno : MonoBehaviour
{

    public enum DificultadGlitchBloque3
    {
        Nivel7_Base = 7,
        Nivel8_Medio = 8,
        Nivel9_Intenso = 9
    }

    public enum TipoPulsoTiempo
    {
        CamaraLenta,
        Aceleron
    }

    [Header("Escala del Modo 3 (Niveles 7 a 9)")]
    [SerializeField] private DificultadGlitchBloque3 dificultad = DificultadGlitchBloque3.Nivel7_Base;
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Ritmo del Pulso (en tiempo real)")]
    [SerializeField] private float intervaloEntrePulsos = 3.2f;
    [SerializeField] private float duracionPulso = 1.7f;
    [SerializeField] private bool alternarLentoYRapido = true;
    [SerializeField] private TipoPulsoTiempo pulsoInicial = TipoPulsoTiempo.CamaraLenta;

    [Header("Alteración del Tiempo (Time.timeScale)")]
    [Tooltip("Escala de tiempo durante Cámara Lenta (ej: 0.70 = 30% más lento).")]
    [SerializeField][Range(0.4f, 0.95f)] private float escalaCamaraLenta = 0.70f;
    [Tooltip("Escala de tiempo durante Acelerón (ej: 1.22 = 22% más rápido).")]
    [SerializeField][Range(1.05f, 1.65f)] private float escalaAceleron = 1.22f;

    private float fixedDeltaOriginal;
    private TipoPulsoTiempo pulsoActual;
    private bool enPulso;
    private Coroutine cicloRoutine;

    private void OnValidate()
    {
        if (intervaloEntrePulsos < 0.6f)
        {
            intervaloEntrePulsos = 0.6f;
        }

        if (duracionPulso < 0.5f)
        {
            duracionPulso = 0.5f;
        }

        if (!usarEscalaPorNivel) return;

        switch (dificultad)
        {
            case DificultadGlitchBloque3.Nivel7_Base:
                intervaloEntrePulsos = 3.2f;
                duracionPulso = 1.7f;
                escalaCamaraLenta = 0.70f;
                escalaAceleron = 1.22f;
                break;

            case DificultadGlitchBloque3.Nivel8_Medio:
                intervaloEntrePulsos = 2.5f;
                duracionPulso = 1.9f;
                escalaCamaraLenta = 0.60f;
                escalaAceleron = 1.32f;
                break;

            case DificultadGlitchBloque3.Nivel9_Intenso:
                intervaloEntrePulsos = 1.9f;
                duracionPulso = 2.1f;
                escalaCamaraLenta = 0.52f;
                escalaAceleron = 1.42f;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel)
        {
            OnValidate();
        }

        fixedDeltaOriginal = Time.fixedDeltaTime;
        pulsoActual = pulsoInicial;
        enPulso = false;

        cicloRoutine = StartCoroutine(CicloPulsosTiempo());
    }

    private void OnDisable()
    {
        if (cicloRoutine != null)
        {
            StopCoroutine(cicloRoutine);
            cicloRoutine = null;
        }

        enPulso = false;
        RestaurarTiempo();
    }

    private IEnumerator CicloPulsosTiempo()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(intervaloEntrePulsos);

            enPulso = true;
            AplicarEscalaTiempoPulso();

            yield return new WaitForSecondsRealtime(duracionPulso);

            enPulso = false;
            RestaurarTiempo();

            if (alternarLentoYRapido)
            {
                pulsoActual = (pulsoActual == TipoPulsoTiempo.CamaraLenta)
                    ? TipoPulsoTiempo.Aceleron
                    : TipoPulsoTiempo.CamaraLenta;
            }
        }
    }

    private void LateUpdate()
    {
        if (!enPulso) return;

        if (Time.timeScale > 0f)
        {
            AplicarEscalaTiempoPulso();
        }
    }

    private void AplicarEscalaTiempoPulso()
    {
        float escalaObjetivo = (pulsoActual == TipoPulsoTiempo.CamaraLenta)
            ? escalaCamaraLenta
            : escalaAceleron;

        Time.timeScale = escalaObjetivo;
        Time.fixedDeltaTime = fixedDeltaOriginal * escalaObjetivo;
    }

    private void RestaurarTiempo()
    {
        if (Time.timeScale > 0f)
        {
            Time.timeScale = 1f;
        }
        if (fixedDeltaOriginal > 0f)
        {
            Time.fixedDeltaTime = fixedDeltaOriginal;
        }
    }

    public bool EstaEnPulso()
    {
        return enPulso;
    }
}