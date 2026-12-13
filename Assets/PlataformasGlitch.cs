using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformasGlitch : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Plataformas con tag SUELO")]
    [SerializeField] private string tagSuelo = "SUELO";
    [Tooltip("Distancia extra en Y por encima del borde superior de la plataforma para aterrizar limpio.")]
    [SerializeField] private float margenAlturaSobreSuelo = 0.25f;
    [Tooltip("Si está tildado, prioriza plataformas que estén por delante o cerca en X para no mandarte tan atrás.")]
    [SerializeField] private bool priorizarPlataformasAdelante = true;
    [Tooltip("Margen hacia atrás en X permitido si no hay plataformas adelante o si querés algo de variedad.")]
    [SerializeField] private float margenAtrasEnX = 4f;

    [Header("Ciclo de pulsos")]
    [SerializeField] private float intervaloEntrePulsos = 5.0f;
    [SerializeField] private float duracionAviso = 0.35f;

    [Header("Aviso visual opcional")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorEnSaltoPlataforma = new Color(0.2f, 1f, 0.75f, 1f);
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Rigidbody2D rb2d;
    private Color colorOriginal;
    private Coroutine cicloRoutine;
    private readonly List<Collider2D> plataformasCandidatas = new List<Collider2D>();

    private void OnEnable()
    {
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

        BuscarPlataformasSuelo();

        if (objetivoJugador != null)
        {
            cicloRoutine = StartCoroutine(CicloTeletransporteSuelo());
        }
    }

    private void OnDisable()
    {
        if (cicloRoutine != null)
        {
            StopCoroutine(cicloRoutine);
            cicloRoutine = null;
        }

        RestaurarVisual();
    }

    private void BuscarPlataformasSuelo()
    {
        plataformasCandidatas.Clear();

        GameObject[] objetosSuelo = GameObject.FindGameObjectsWithTag(tagSuelo);
        for (int i = 0; i < objetosSuelo.Length; i++)
        {
            if (objetosSuelo[i] == null || !objetosSuelo[i].activeInHierarchy) continue;

            Collider2D col = objetosSuelo[i].GetComponent<Collider2D>();
            if (col == null)
            {
                col = objetosSuelo[i].GetComponentInChildren<Collider2D>();
            }

            if (col != null && col.enabled)
            {
                plataformasCandidatas.Add(col);
            }
        }
    }

    private IEnumerator CicloTeletransporteSuelo()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            if (objetivoJugador == null) continue;

            if (plataformasCandidatas.Count == 0)
            {
                BuscarPlataformasSuelo();
                if (plataformasCandidatas.Count == 0) continue;
            }

            Collider2D elegida = ElegirPlataforma();
            if (elegida == null) continue;

            ActivarVisual(true);
            if (duracionAviso > 0f)
            {
                yield return new WaitForSeconds(duracionAviso);
            }

            Bounds bounds = elegida.bounds;
            float destinoX = Random.Range(bounds.min.x + 0.35f, bounds.max.x - 0.35f);
            if (bounds.max.x - bounds.min.x <= 0.7f)
            {
                destinoX = bounds.center.x;
            }

            float destinoY = bounds.max.y + margenAlturaSobreSuelo;

            objetivoJugador.position = new Vector3(destinoX, destinoY, objetivoJugador.position.z);

            if (rb2d != null)
            {
                rb2d.linearVelocity = Vector2.zero;
            }

            RestaurarVisual();
        }
    }

    private Collider2D ElegirPlataforma()
    {
        List<Collider2D> filtradas = new List<Collider2D>();
        float xJugador = objetivoJugador.position.x;

        for (int i = 0; i < plataformasCandidatas.Count; i++)
        {
            Collider2D col = plataformasCandidatas[i];
            if (col == null || !col.enabled || !col.gameObject.activeInHierarchy) continue;

            // Evita mandarte exactamente a la plataforma donde ya estás parada
            if (col.bounds.Contains(new Vector3(xJugador, objetivoJugador.position.y - 0.2f, col.bounds.center.z)))
            {
                continue;
            }

            if (!priorizarPlataformasAdelante || col.bounds.center.x >= xJugador - margenAtrasEnX)
            {
                filtradas.Add(col);
            }
        }

        if (filtradas.Count > 0)
        {
            return filtradas[Random.Range(0, filtradas.Count)];
        }

        // Respaldo: cualquier plataforma válida distinta a la actual
        List<Collider2D> respaldo = new List<Collider2D>();
        for (int i = 0; i < plataformasCandidatas.Count; i++)
        {
            Collider2D col = plataformasCandidatas[i];
            if (col != null && col.enabled && col.gameObject.activeInHierarchy)
            {
                respaldo.Add(col);
            }
        }

        if (respaldo.Count == 0) return null;
        return respaldo[Random.Range(0, respaldo.Count)];
    }

    private void ActivarVisual(bool activo)
    {
        if (spriteJugador != null)
        {
            spriteJugador.color = activo ? colorEnSaltoPlataforma : colorOriginal;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(activo);
        }
    }

    private void RestaurarVisual()
    {
        ActivarVisual(false);
    }
}
