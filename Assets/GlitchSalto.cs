using UnityEngine;
using System.Collections;

public class GlitchSalto : MonoBehaviour
{
    public enum DificultadGlitchBloque2
    {
        Nivel4_Base = 4,
        Nivel5_Saltos = 5,
        Nivel6_Intenso = 6
    }

    public enum TipoPulsoSalto
    {
        SaltoLiviano,
        CaidaPesada
    }

    [Header("Escala del Modo 2 (Niveles 4 a 6)")]
    [SerializeField] private DificultadGlitchBloque2 dificultad = DificultadGlitchBloque2.Nivel5_Saltos;
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Jugador y Física")]
    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private SpriteRenderer spriteJugador;

    [Header("Ritmo del Pulso")]
    [SerializeField] private float intervaloEntrePulsos = 2.6f;
    [SerializeField] private float duracionPulso = 1.8f;
    [SerializeField] private bool alternarLivianoYPesada = true;
    [SerializeField] private TipoPulsoSalto pulsoInicial = TipoPulsoSalto.SaltoLiviano;

    [Header("Peso en los Saltos (sin trabas al avanzar)")]
    [Tooltip("Multiplicador de gravityScale cuando el salto se siente liviano/flotante.")]
    [SerializeField][Range(0.2f, 1.0f)] private float multiplicadorGravedadLiviana = 0.55f;
    [Tooltip("Multiplicador de gravityScale cuando la caída se siente más pesada (sin golpe).")]
    [SerializeField][Range(1.0f, 1.8f)] private float multiplicadorGravedadPesada = 1.35f;
    [Tooltip("Impulso vertical suave al arrancar un pulso de Salto Liviano (0 = sin impulso).")]
    [SerializeField][Range(0f, 6.5f)] private float impulsoVerticalLiviano = 2.2f;

    [Header("Aviso Visual del Pulso (sin tocar posición)")]
    [SerializeField] private GameObject indicadorPulsoActivo;
    [SerializeField] private bool tenirSpriteEnPulso = true;
    [SerializeField] private Color colorPulsoLiviano = new Color(0.35f, 0.95f, 1f, 1f);
    [SerializeField] private Color colorPulsoPesado = new Color(1f, 0.45f, 0.85f, 1f);

    private float gravedadOriginal;
    private bool gravedadGuardada;
    private Color colorOriginal;
    private bool colorGuardado;
    private TipoPulsoSalto pulsoActual;
    private bool enPulso;
    private Coroutine cicloRoutine;

    private void OnValidate()
    {
        if (intervaloEntrePulsos < 0.5f) intervaloEntrePulsos = 0.5f;
        if (duracionPulso < 0.4f) duracionPulso = 0.4f;

        if (!usarEscalaPorNivel) return;

        switch (dificultad)
        {
            case DificultadGlitchBloque2.Nivel4_Base:
                intervaloEntrePulsos = 3.2f;
                duracionPulso = 1.6f;
                multiplicadorGravedadLiviana = 0.65f;
                multiplicadorGravedadPesada = 1.20f;
                impulsoVerticalLiviano = 1.8f;
                break;

            case DificultadGlitchBloque2.Nivel5_Saltos:
                intervaloEntrePulsos = 2.4f;
                duracionPulso = 1.9f;
                multiplicadorGravedadLiviana = 0.55f;
                multiplicadorGravedadPesada = 1.35f;
                impulsoVerticalLiviano = 2.4f;
                break;

            case DificultadGlitchBloque2.Nivel6_Intenso:
                intervaloEntrePulsos = 1.8f;
                duracionPulso = 2.1f;
                multiplicadorGravedadLiviana = 0.45f;
                multiplicadorGravedadPesada = 1.50f;
                impulsoVerticalLiviano = 3.0f;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel) OnValidate();

        if (rb2d == null)
        {
            rb2d = GetComponentInParent<Rigidbody2D>();
            if (rb2d == null) rb2d = FindFirstObjectByType<Rigidbody2D>();
        }

        if (spriteJugador == null && rb2d != null)
        {
            spriteJugador = rb2d.GetComponentInChildren<SpriteRenderer>();
        }

        if (rb2d != null)
        {
            gravedadOriginal = rb2d.gravityScale;
            gravedadGuardada = true;
        }

        if (spriteJugador != null)
        {
            colorOriginal = spriteJugador.color;
            colorGuardado = true;
        }

        pulsoActual = pulsoInicial;
        enPulso = false;
        AplicarEstadoVisual(false);

        if (rb2d != null)
        {
            cicloRoutine = StartCoroutine(CicloPulsosSalto());
        }
    }

    private void OnDisable()
    {
        if (cicloRoutine != null)
        {
            StopCoroutine(cicloRoutine);
            cicloRoutine = null;
        }

        enPulso = false;
        RestaurarFisicaYVisual();
    }

    private IEnumerator CicloPulsosSalto()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            if (rb2d == null) continue;

            enPulso = true;
            AplicarEfectoFisicoAlIniciarPulso();
            AplicarEstadoVisual(true);

            yield return new WaitForSeconds(duracionPulso);

            enPulso = false;
            RestaurarFisicaYVisual();

            if (alternarLivianoYPesada)
            {
                pulsoActual = (pulsoActual == TipoPulsoSalto.SaltoLiviano)
                    ? TipoPulsoSalto.CaidaPesada
                    : TipoPulsoSalto.SaltoLiviano;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!enPulso || rb2d == null || !gravedadGuardada) return;

        float factor = (pulsoActual == TipoPulsoSalto.SaltoLiviano)
            ? multiplicadorGravedadLiviana
            : multiplicadorGravedadPesada;

        rb2d.gravityScale = gravedadOriginal * factor;
    }

    private void LateUpdate()
    {
        if (!enPulso || !tenirSpriteEnPulso || spriteJugador == null) return;

        spriteJugador.color = (pulsoActual == TipoPulsoSalto.SaltoLiviano)
            ? colorPulsoLiviano
            : colorPulsoPesado;
    }

    private void AplicarEfectoFisicoAlIniciarPulso()
    {
        if (!gravedadGuardada)
        {
            gravedadOriginal = rb2d.gravityScale;
            gravedadGuardada = true;
        }

        if (pulsoActual == TipoPulsoSalto.SaltoLiviano)
        {
            rb2d.gravityScale = gravedadOriginal * multiplicadorGravedadLiviana;

            if (impulsoVerticalLiviano > 0f)
            {
                float nuevaVy = Mathf.Max(rb2d.linearVelocity.y, impulsoVerticalLiviano);
                rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, nuevaVy);
            }
        }
        else
        {
            // Sin golpe hacia abajo: solo subimos un poco la gravedad
            rb2d.gravityScale = gravedadOriginal * multiplicadorGravedadPesada;
        }
    }

    private void AplicarEstadoVisual(bool activo)
    {
        if (indicadorPulsoActivo != null)
        {
            indicadorPulsoActivo.SetActive(activo);
        }

        if (!tenirSpriteEnPulso || spriteJugador == null) return;

        if (!activo)
        {
            if (colorGuardado) spriteJugador.color = colorOriginal;
            return;
        }

        spriteJugador.color = (pulsoActual == TipoPulsoSalto.SaltoLiviano)
            ? colorPulsoLiviano
            : colorPulsoPesado;
    }

    private void RestaurarFisicaYVisual()
    {
        if (rb2d != null && gravedadGuardada)
        {
            rb2d.gravityScale = gravedadOriginal;
        }

        AplicarEstadoVisual(false);
    }

    public bool EstaEnPulso() => enPulso;
}