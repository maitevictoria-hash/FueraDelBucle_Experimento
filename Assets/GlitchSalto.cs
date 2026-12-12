using UnityEngine;
using System.Collections;
public class GlitchSalto : MonoBehaviour
{
    public enum NivelGlitchBloque2
    {
        Nivel4_Suave = 4,
        Nivel5_Medio = 5,
        Nivel6_Intenso = 6
    }

    [Header("Progresión en Niveles 4 a 6")]
    [SerializeField] private NivelGlitchBloque2 nivelActual = NivelGlitchBloque2.Nivel4_Suave;
    [Tooltip("Si está tildado, escala automáticamente la alteración de salto/gravedad del 4 al 6.")]
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Ciclo de pulsos (alteración de salto)")]
    [SerializeField] private float intervaloEntrePulsos = 4.5f;
    [SerializeField] private float duracionPulso = 1.2f;
    [Tooltip("Multiplicador aplicado a gravityScale durante el pulso (< 1 flota más, > 1 cae más pesado).")]
    [SerializeField] private float multiplicadorGravedadEnPulso = 0.65f;
    [Tooltip("Si es mayor a 0, aplica un impulso vertical extra al iniciar el pulso.")]
    [SerializeField] private float impulsoVerticalExtra = 1.5f;
    [Tooltip("Si está tildado, alterna entre gravedad liviana y pesada dentro del mismo pulso.")]
    [SerializeField] private bool alternarGravedadEnPulso = false;

    [Header("Aviso visual opcional (sin mover posición)")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorEnPulso = new Color(0.35f, 0.9f, 1f, 1f);
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Rigidbody2D rb2d;
    private float gravedadOriginal;
    private Color colorOriginal;
    private Coroutine cicloRoutine;
    private bool enPulso;

    private void OnValidate()
    {
        if (!usarEscalaPorNivel) return;

        switch (nivelActual)
        {
            case NivelGlitchBloque2.Nivel4_Suave:
                intervaloEntrePulsos = 4.8f;
                duracionPulso = 1.0f;
                multiplicadorGravedadEnPulso = 0.72f;
                impulsoVerticalExtra = 1.2f;
                alternarGravedadEnPulso = false;
                break;

            case NivelGlitchBloque2.Nivel5_Medio:
                intervaloEntrePulsos = 3.6f;
                duracionPulso = 1.3f;
                multiplicadorGravedadEnPulso = 0.55f;
                impulsoVerticalExtra = 2.0f;
                alternarGravedadEnPulso = true;
                break;

            case NivelGlitchBloque2.Nivel6_Intenso:
                intervaloEntrePulsos = 2.6f;
                duracionPulso = 1.6f;
                multiplicadorGravedadEnPulso = 0.4f;
                impulsoVerticalExtra = 2.8f;
                alternarGravedadEnPulso = true;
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
            if (rb2d != null)
            {
                gravedadOriginal = rb2d.gravityScale;
            }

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
            cicloRoutine = StartCoroutine(CicloDePulsosSalto());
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

    private IEnumerator CicloDePulsosSalto()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            enPulso = true;
            ActivarAvisoVisual(true);

            if (rb2d != null)
            {
                if (Mathf.Abs(impulsoVerticalExtra) > 0.01f)
                {
                    rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, rb2d.linearVelocity.y + impulsoVerticalExtra);
                }

                if (alternarGravedadEnPulso)
                {
                    float mitad = duracionPulso * 0.5f;
                    rb2d.gravityScale = gravedadOriginal * multiplicadorGravedadEnPulso;
                    yield return new WaitForSeconds(mitad);

                    float gravedadPesada = gravedadOriginal * (1f + (1f - multiplicadorGravedadEnPulso));
                    rb2d.gravityScale = gravedadPesada;
                    yield return new WaitForSeconds(duracionPulso - mitad);
                }
                else
                {
                    rb2d.gravityScale = gravedadOriginal * multiplicadorGravedadEnPulso;
                    yield return new WaitForSeconds(duracionPulso);
                }
            }
            else
            {
                yield return new WaitForSeconds(duracionPulso);
            }

            RestaurarEstadoNormal();
            enPulso = false;
        }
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

        if (rb2d != null)
        {
            rb2d.gravityScale = gravedadOriginal;
        }
    }
}
