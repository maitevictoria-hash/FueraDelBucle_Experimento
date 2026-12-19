using UnityEngine;
using UnityEngine.UI;

public class NivelSelector : MonoBehaviour
{
    public GameObject cuadradoCompletado;

    [Header("Sprite de nivel bloqueado")]
    public GameObject spriteBloqueado;

    [Header("Número de este nivel")]
    public int numeroNivel;

    [Header("Clave nivel completado")]
    public string claveNivel;

    [Header("Modo Glitch (separa guardado del modo normal)")]
    public bool esModoGlitch = false;
    public string prefijoGlitch = "Glitch_";
    public int totalNiveles = 10;

    // Cheats separados por mapa
    private static bool cheatNormalActivo = false;
    private static bool cheatGlitchActivo = false;

    public static bool CheatDesbloqueoActivo => cheatNormalActivo || cheatGlitchActivo;

    private string ClaveDesbloqueado => esModoGlitch ? $"{prefijoGlitch}NivelDesbloqueado" : "NivelDesbloqueado";
    private string ClaveCompletado => esModoGlitch ? $"{prefijoGlitch}{claveNivel}" : claveNivel;

    private bool CheatActivo
    {
        get => esModoGlitch ? cheatGlitchActivo : cheatNormalActivo;
        set
        {
            if (esModoGlitch) cheatGlitchActivo = value;
            else cheatNormalActivo = value;
        }
    }

    void OnEnable()
    {
        // Si es el mapa Glitch y nunca se inicializó, arranca solo con el Nivel 1
        if (esModoGlitch && PlayerPrefs.GetInt("Glitch_Inicializado", 0) == 0)
        {
            InicializarGlitchSoloNivel1(prefijoGlitch, totalNiveles);
        }

        ActualizarEstado();
    }

    void Update()
    {
        // L: desbloquea todos los niveles de este mapa
        if (Input.GetKeyDown(KeyCode.L))
        {
            CheatActivo = true;
            ActualizarTodosLosSelectores();
        }

        // P: vuelve a que solo esté desbloqueado el Nivel 1 en este mapa
        if (Input.GetKeyDown(KeyCode.P))
        {
            ResetearSoloNivel1();
        }
    }

    /// <summary>
    /// Llamá esto una sola vez al desbloquear el Modo Glitch (por ej., al completar el Nivel 10)
    /// para garantizar que arranque solo con el Nivel 1 desbloqueado.
    /// </summary>
    public static void InicializarGlitchSoloNivel1(string prefijo = "Glitch_", int cantidadNiveles = 10)
    {
        cheatGlitchActivo = false;
        PlayerPrefs.SetInt($"{prefijo}NivelDesbloqueado", 1);

        for (int i = 1; i <= cantidadNiveles; i++)
        {
            PlayerPrefs.DeleteKey($"{prefijo}Nivel{i}_Completado");
            PlayerPrefs.DeleteKey($"{prefijo}Nivel{i}");
        }

        PlayerPrefs.SetInt("Glitch_Inicializado", 1);
        PlayerPrefs.Save();
    }

    private void ResetearSoloNivel1()
    {
        CheatActivo = false;
        PlayerPrefs.SetInt(ClaveDesbloqueado, 1);

        if (!string.IsNullOrEmpty(claveNivel))
        {
            PlayerPrefs.DeleteKey(ClaveCompletado);
            PlayerPrefs.DeleteKey(claveNivel);
        }

        string pref = esModoGlitch ? prefijoGlitch : "";
        for (int i = 1; i <= totalNiveles; i++)
        {
            PlayerPrefs.DeleteKey($"{pref}Nivel{i}_Completado");
            PlayerPrefs.DeleteKey($"{pref}Nivel{i}");
        }

        if (esModoGlitch)
        {
            PlayerPrefs.SetInt("Glitch_Inicializado", 1);
        }

        PlayerPrefs.Save();
        ActualizarTodosLosSelectores();
    }

    private void ActualizarTodosLosSelectores()
    {
        NivelSelector[] selectores = FindObjectsByType<NivelSelector>(FindObjectsSortMode.None);
        foreach (NivelSelector selector in selectores)
        {
            if (selector.esModoGlitch == esModoGlitch)
            {
                selector.ActualizarEstado();
            }
        }
    }

    public void ActualizarEstado()
    {
        Button boton = GetComponent<Button>();
        int nivelDesbloqueado = PlayerPrefs.GetInt(ClaveDesbloqueado, 1);

        if (boton != null)
        {
            bool estaDesbloqueado = (numeroNivel <= nivelDesbloqueado) || CheatActivo;
            boton.interactable = estaDesbloqueado;

            if (spriteBloqueado != null)
            {
                spriteBloqueado.SetActive(!estaDesbloqueado);
            }
        }

        if (cuadradoCompletado != null)
        {
            bool completado = (PlayerPrefs.GetInt(ClaveCompletado, 0) == 1) || CheatActivo;
            cuadradoCompletado.SetActive(completado);
        }
    }
}