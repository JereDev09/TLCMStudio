using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneLoader.LoadSceneWithTransition("MainGame");
    }

    public void SalirJuego()
    {
        Debug.Log("CerrandoJuego");
        Application.Quit();
    }
}
