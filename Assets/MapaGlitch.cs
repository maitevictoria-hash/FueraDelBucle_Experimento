using UnityEngine;
using UnityEngine.SceneManagement;
public class MapaGlitch : MonoBehaviour
{
    [SerializeField] private string nombreEscenaGlitch = "MapaNivelesGlitch";

    public void CargarEscenaGlitch()
    {
        if (string.IsNullOrEmpty(nombreEscenaGlitch)) return;

        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaGlitch);
    }
}
