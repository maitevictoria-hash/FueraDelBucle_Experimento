using System.Collections;
using UnityEngine;

public class GlitchPhase : MonoBehaviour
{
    public enum DificultadGlitchBloque1
    {
        Facil_Nivel1 = 1,
        Medio_Nivel2 = 2,
        Avanzado_Nivel3 = 3
    }

    [Header("Dificultad (Nivel 1 arranca intenso -> Nivel 3 máximo)")]
    [SerializeField] private DificultadGlitchBloque1 dificultad = DificultadGlitchBloque1.Facil_Nivel1;
    [Tooltip("Escala desde un Nivel 1 intenso hasta un Nivel 3 al máximo sin tocar posición.")]
    [SerializeField] private bool usarEscalaPorDificultad = true;

    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Dirección sostenida unos segundos (sin tirar al vacío)")]
    [Tooltip("Segundos entre cada activación de pulso de dirección.")]
    [SerializeField] private float intervaloEntrePulsos = 2.8f;
    [Tooltip("Cuánto tiempo se mantiene activa la dirección en cada cambio (en segundos).")]
    [SerializeField][Min(0.4f)] private float segundosEnCadaDireccion = 1.6f;
    [Tooltip("Cuántas veces cambia de dirección dentro del ciclo activo.")]
    [SerializeField] private int cambiosDireccionPorCiclo = 2;
    [SerializeField] private bool invertirDireccionHorizontal = true;
    [Tooltip("Aplica un avance suave en X hacia la dirección actual sin tocar la velocidad vertical (Y).")]
    [SerializeField] private bool avanzarSuaveEnDireccion = true;
    [Tooltip("Velocidad horizontal suave para no pasarse de plataformas chicas.")]
    [SerializeField][Range(0f, 3.5f)] private float velocidadSuaveX = 1.5f;

    [Header("Tamaños sostenidos (se quedan unos segundos)")]
    [SerializeField] private bool variarTamanoSostenido = true;
    [Tooltip("Cuánto tiempo se queda en cada tamaño antes de pasar al siguiente (en segundos).")]
    [SerializeField][Min(0.5f)] private float segundosEnCadaTamano = 2.6f;
    [Tooltip("Tamaño chico contenido (ej: 0.84 = 16% más chico).")]
    [SerializeField][Range(0.75f, 0.98f)] private float factorChico = 0.84f;
    [Tooltip("Tamaño mediano / intermedio.")]
    [SerializeField][Range(0.92f, 1.05f)] private float factorMediano = 1.0f;
    [Tooltip("Tamaño grande contenido para plataformero (ej: 1.11 = 11% más grande).")]
    [SerializeField][Range(1.02f, 1.15f)] private float factorGrande = 1.11f;

    [Header("Sensación visual Glitch (sin tocar posición)")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorPulsoA = new Color(1f, 0.15f, 0.85f, 1f);
    [SerializeField] private Color colorPulsoB = new Color(0.1f, 1f, 1f, 1f);
    [SerializeField] private float velocidadStrobe = 28f;
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Rigidbody2D rb2d;
    private Vector3 escalaBaseJugador;
    private Vector3 escalaBaseSprite;
    private Transform transformSprite;
    private Color colorOriginal;
    private Coroutine cicloGlitchRoutine;
    private Coroutine cicloTamanosRoutine;
    private bool enPulso;
    private bool direccionInvertida;

    private void OnValidate()
    {
        if (cambiosDireccionPorCiclo < 1)
        {
            cambiosDireccionPorCiclo = 1;
        }

        if (segundosEnCadaDireccion < 0.4f)
        {
            segundosEnCadaDireccion = 0.4f;
        }

        if (segundosEnCadaTamano < 0.5f)
        {
            segundosEnCadaTamano = 0.5f;
        }

        if (!usarEscalaPorDificultad) return;

        switch (dificultad)
        {
            case DificultadGlitchBloque1.Facil_Nivel1:
                // Nivel 1: ya arranca con buena presencia de Modo Glitch
                intervaloEntrePulsos = 2.8f;
                segundosEnCadaDireccion = 1.5f;
                cambiosDireccionPorCiclo = 2;
                velocidadSuaveX = 1.4f;
                velocidadStrobe = 28f;
                segundosEnCadaTamano = 2.8f;
                factorChico = 0.85f;
                factorMediano = 1.0f;
                factorGrande = 1.10f;
                break;

            case DificultadGlitchBloque1.Medio_Nivel2:
                // Nivel 2: sube frecuencia, alternancias y ritmo de tamaños
                intervaloEntrePulsos = 2.2f;
                segundosEnCadaDireccion = 1.7f;
                cambiosDireccionPorCiclo = 3;
                velocidadSuaveX = 1.75f;
                velocidadStrobe = 36f;
                segundosEnCadaTamano = 2.2f;
                factorChico = 0.82f;
                factorMediano = 0.98f;
                factorGrande = 1.12f;
                break;

            case DificultadGlitchBloque1.Avanzado_Nivel3:
                // Nivel 3: máximo caos controlado sin romper plataformas ni posición
                intervaloEntrePulsos = 1.7f;
                segundosEnCadaDireccion = 1.9f;
                cambiosDireccionPorCiclo = 4;
                velocidadSuaveX = 2.1f;
                velocidadStrobe = 45f;
                segundosEnCadaTamano = 1.7f;
                factorChico = 0.79f;
                factorMediano = 1.02f;
                factorGrande = 1.14f;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorDificultad)
        {
            OnValidate();
        }

        if (objetivoJugador != null)
        {
            rb2d = objetivoJugador.GetComponent<Rigidbody2D>();
            escalaBaseJugador = objetivoJugador.localScale;

            if (spriteJugador == null)
            {
                spriteJugador = objetivoJugador.GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (spriteJugador != null)
        {
            transformSprite = spriteJugador.transform;
            escalaBaseSprite = transformSprite.localScale;
            colorOriginal = spriteJugador.color;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(false);
        }

        if (objetivoJugador != null)
        {
            cicloGlitchRoutine = StartCoroutine(CicloDeGlitch());

            if (variarTamanoSostenido && transformSprite != null)
            {
                cicloTamanosRoutine = StartCoroutine(CicloTamanosSostenidos());
            }
        }
    }

    private void OnDisable()
    {
        if (cicloGlitchRoutine != null)
        {
            StopCoroutine(cicloGlitchRoutine);
            cicloGlitchRoutine = null;
        }

        if (cicloTamanosRoutine != null)
        {
            StopCoroutine(cicloTamanosRoutine);
            cicloTamanosRoutine = null;
        }

        RestaurarTodo();
    }

    private IEnumerator CicloDeGlitch()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            enPulso = true;
            if (indicadorVisualGlitch != null)
            {
                indicadorVisualGlitch.SetActive(true);
            }

            int pasos = Mathf.Max(1, cambiosDireccionPorCiclo);
            for (int i = 0; i < pasos; i++)
            {
                direccionInvertida = !direccionInvertida;
                yield return new WaitForSeconds(segundosEnCadaDireccion);
            }

            RestaurarPulso();
            enPulso = false;
        }
    }

    private IEnumerator CicloTamanosSostenidos()
    {
        float[] secuencia = new float[] { factorChico, factorMediano, factorGrande, factorMediano };
        int indice = 0;

        while (true)
        {
            if (transformSprite != null)
            {
                float factorActual = secuencia[indice % secuencia.Length];
                transformSprite.localScale = new Vector3(
                    escalaBaseSprite.x * factorActual,
                    escalaBaseSprite.y * factorActual,
                    escalaBaseSprite.z
                );
            }

            indice++;
            yield return new WaitForSeconds(segundosEnCadaTamano);
        }
    }

    private void Update()
    {
        if (!enPulso) return;

        if (spriteJugador != null)
        {
            float onda = Mathf.Sin(Time.unscaledTime * velocidadStrobe);
            if (onda > 0.25f)
            {
                spriteJugador.color = colorPulsoA;
            }
            else if (onda < -0.25f)
            {
                spriteJugador.color = colorPulsoB;
            }
            else
            {
                spriteJugador.color = colorOriginal;
            }
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(Random.value > 0.2f);
        }
    }

    private void FixedUpdate()
    {
        if (!enPulso || objetivoJugador == null) return;

        float signoBase = escalaBaseJugador.x >= 0f ? 1f : -1f;
        float signoFinal = direccionInvertida ? -signoBase : signoBase;

        if (invertirDireccionHorizontal)
        {
            Vector3 escalaActual = objetivoJugador.localScale;
            escalaActual.x = Mathf.Abs(escalaActual.x) * signoFinal;
            objetivoJugador.localScale = escalaActual;
        }

        if (avanzarSuaveEnDireccion && rb2d != null && velocidadSuaveX > 0f)
        {
            float nuevaVelX = Mathf.Lerp(rb2d.linearVelocity.x, signoFinal * velocidadSuaveX, 0.35f);
            rb2d.linearVelocity = new Vector2(nuevaVelX, rb2d.linearVelocity.y);
        }
    }

    private void RestaurarPulso()
    {
        direccionInvertida = false;

        if (objetivoJugador != null)
        {
            objetivoJugador.localScale = escalaBaseJugador;
        }

        if (spriteJugador != null)
        {
            spriteJugador.color = colorOriginal;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(false);
        }
    }

    private void RestaurarTodo()
    {
        RestaurarPulso();

        if (transformSprite != null)
        {
            transformSprite.localScale = escalaBaseSprite;
        }
    }
}