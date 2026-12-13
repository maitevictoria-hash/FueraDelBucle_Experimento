using System.Collections;
using UnityEngine;

public class GlitchFreno : MonoBehaviour
{

    public enum NivelGlitchBloque3
    {
        Nivel7_Suave = 7,
        Nivel8_Medio = 8,
        Nivel9_Intenso = 9
    }

    [Header("Progresión en Niveles 7 a 9")]
    [SerializeField] private NivelGlitchBloque3 nivelActual = NivelGlitchBloque3.Nivel7_Suave;
    [Tooltip("Si está tildado, escala automáticamente la frecuencia y fuerza del freno del 7 al 9.")]
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Ciclo de pulsos (frenos de movimiento)")]
    [SerializeField] private float intervaloEntrePulsos = 4.2f;
    [SerializeField] private float duracionPulso = 0.85f;
    [Tooltip("Factor multiplicador sobre linearVelocity.x durante el freno (0 = frenado total, 0.25 = freno fuerte).")]
    [SerializeField][Range(0f, 1f)] private float factorVelocidadHorizontal = 0.25f;
    [Tooltip("Si está tildado, corta la velocidad de golpe al iniciar cada pulso además de frenar mientras dura.")]
    [SerializeField] private bool corteSecoAlIniciar = true;

    [Header("Aviso visual opcional (sin mover posición)")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorEnPulso = new Color(1f, 0.75f, 0.15f, 1f);
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Rigidbody2D rb2d;
    private Color colorOriginal;
    private Coroutine cicloRoutine;
    private bool enPulso;

    private void OnValidate()
    {
        if (!usarEscalaPorNivel) return;

        switch (nivelActual)
        {
            case NivelGlitchBloque3.Nivel7_Suave:
                intervaloEntrePulsos = 4.5f;
                duracionPulso = 0.7f;
                factorVelocidadHorizontal = 0.35f;
                corteSecoAlIniciar = false;
                break;

            case NivelGlitchBloque3.Nivel8_Medio:
                intervaloEntrePulsos = 3.2f;
                duracionPulso = 0.95f;
                factorVelocidadHorizontal = 0.12f;
                corteSecoAlIniciar = true;
                break;

            case NivelGlitchBloque3.Nivel9_Intenso:
                intervaloEntrePulsos = 2.2f;
                duracionPulso = 1.2f;
                factorVelocidadHorizontal = 0f;
                corteSecoAlIniciar = true;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel)
        {
            OnValidate();
        }

        if (objetivoJugador != null)
        {
            rb2d = objetivoJugador.GetComponent<Rigidbody2D>();

            if (spriteJugador == null)
            {
                spriteJugador = objetivoJugador.GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (spriteJugador != null)
        {
            colorOriginal = spriteJugador.color;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(false);
        }

        if (objetivoJugador != null && rb2d != null)
        {
            cicloRoutine = StartCoroutine(CicloDeFrenos());
        }
    }

    private void OnDisable()
    {
        if (cicloRoutine != null)
        {
            StopCoroutine(cicloRoutine);
            cicloRoutine = null;
        }

        RestaurarEstadoNormal();
    }

    private IEnumerator CicloDeFrenos()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            enPulso = true;
            ActivarAvisoVisual(true);

            if (corteSecoAlIniciar && rb2d != null)
            {
                rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x * factorVelocidadHorizontal, rb2d.linearVelocity.y);
            }

            yield return new WaitForSeconds(duracionPulso);

            RestaurarEstadoNormal();
            enPulso = false;
        }
    }

    private void FixedUpdate()
    {
        if (!enPulso || rb2d == null) return;

        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x * factorVelocidadHorizontal, rb2d.linearVelocity.y);
    }

    private void ActivarAvisoVisual(bool activo)
    {
        if (spriteJugador != null)
        {
            spriteJugador.color = activo ? colorEnPulso : colorOriginal;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(activo);
        }
    }

    private void RestaurarEstadoNormal()
    {
        ActivarAvisoVisual(false);
    }
}
