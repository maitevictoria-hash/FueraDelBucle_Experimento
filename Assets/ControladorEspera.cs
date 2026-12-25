using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorEspera : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string escenaMapaGlitch = "MapaNivelesGlitch";
    [SerializeField] private string escenaMenuPrincipal = "MenuPrincipal";

    [Header("Condición Nivel 10")]
    [SerializeField] private string claveNivelDesbloqueado = "NivelDesbloqueado";
    [SerializeField] private int nivelRequerido = 10;
    [SerializeField] private string claveModoGlitchActivo = "ModoGlitchActivo";

    [Header("UI cuando está bloqueado")]
    [SerializeField] private GameObject cartelBloqueado;
    [SerializeField] private TMP_Text textoCartel;
    [TextArea]
    [SerializeField] private string mensajeBloqueado = "Se desbloquea al pasar el nivel 10";
    [SerializeField] private Button botonVolver;

    private static bool glitchModeStartRegistradoEnSesion = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (!glitchModeStartRegistradoEnSesion)
        {
            glitchModeStartRegistradoEnSesion = true;
            Eventos.LogGlitchModeStart();
        }

        if (botonVolver != null)
        {
            botonVolver.onClick.RemoveAllListeners();
            botonVolver.onClick.AddListener(VolverAlMenu);
        }

        bool nivel10Desbloqueado = PlayerPrefs.GetInt(claveNivelDesbloqueado, 1) >= nivelRequerido
                                   || NivelSelector.CheatDesbloqueoActivo;

        if (nivel10Desbloqueado)
        {
            IrAMapaGlitch();
            return;
        }

        if (cartelBloqueado != null) cartelBloqueado.SetActive(true);
        if (textoCartel != null) textoCartel.text = mensajeBloqueado;
    }

    public void IrAMapaGlitch()
    {
        PlayerPrefs.SetInt(claveModoGlitchActivo, 1);
        PlayerPrefs.Save();
        Eventos.SetModoGlitch(true);
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(escenaMapaGlitch))
        {
            SceneManager.LoadScene(escenaMapaGlitch);
        }
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(escenaMenuPrincipal))
        {
            SceneManager.LoadScene(escenaMenuPrincipal);
        }
    }
}