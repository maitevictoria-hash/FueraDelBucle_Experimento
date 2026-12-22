
using UnityEngine;
public class BloqueoInicio : MonoBehaviour
{
    [Header("Paneles o diálogos que bloquean al inicio")]
    [SerializeField] private GameObject[] panelesBloqueantes;

    [Header("Jugador")]
    [SerializeField] private Behaviour[] scriptsMovimientoJugador;
    [SerializeField] private Rigidbody2D rbJugador;
    [SerializeField] private bool congelarFisicaMientrasBloqueado = true;

    [Header("Modos / scripts del nivel a activar al liberar")]
    [SerializeField] private Behaviour[] componentesModo;
    [SerializeField] private GameObject[] objetosModo;

    private bool yaLiberado;
    private bool bloqueadoActual;

    public bool EstaBloqueado => bloqueadoActual && !yaLiberado;

    private void Awake()
    {
        AplicarBloqueo(true);
    }

    private void Start()
    {
        // Refuerzo por si algún script tocó el Rigidbody o componentes en Awake
        if (!yaLiberado)
        {
            AplicarBloqueo(true);
        }
    }

    private void Update()
    {
        if (yaLiberado) return;

        if (!HayPanelBloqueanteActivo())
        {
            Liberar();
        }
    }

    private void LateUpdate()
    {
        if (yaLiberado) return;

        // Re-aplica el freno si otro script intentó mover o des-congelar al jugador
        if (HayPanelBloqueanteActivo())
        {
            AplicarBloqueo(true);
        }
    }

    public void Liberar()
    {
        if (yaLiberado) return;
        yaLiberado = true;

        AplicarBloqueo(false);
        SetEstadoModo(true);
    }

    private bool HayPanelBloqueanteActivo()
    {
        if (panelesBloqueantes == null || panelesBloqueantes.Length == 0)
            return false;

        foreach (GameObject panel in panelesBloqueantes)
        {
            if (panel != null && panel.activeInHierarchy)
                return true;
        }
        return false;
    }

    private void AplicarBloqueo(bool bloquear)
    {
        bloqueadoActual = bloquear;

        if (scriptsMovimientoJugador != null)
        {
            foreach (Behaviour s in scriptsMovimientoJugador)
            {
                if (s != null) s.enabled = !bloquear;
            }
        }

        if (rbJugador != null && congelarFisicaMientrasBloqueado)
        {
            if (bloquear)
            {
                rbJugador.linearVelocity = Vector2.zero;
                rbJugador.angularVelocity = 0f;
                rbJugador.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else
            {
                rbJugador.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }

    private void SetEstadoModo(bool habilitado)
    {
        if (componentesModo != null)
        {
            foreach (Behaviour c in componentesModo)
            {
                if (c != null) c.enabled = habilitado;
            }
        }

        if (objetosModo != null)
        {
            foreach (GameObject go in objetosModo)
            {
                if (go != null) go.SetActive(habilitado);
            }
        }
    }
}

