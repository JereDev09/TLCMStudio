using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaController : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _musicaJuego;      // intro
    [SerializeField] private AudioClip _musicaGameOver;   // gameoveraudi

    private void OnEnable()
    {
        GameManager.OnGameEnd += PonerMusicaGameOver;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= PonerMusicaGameOver;
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void Start()
    {
        PonerMusica(_musicaJuego);
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        // al reintentar o volver al menu vuelve la musica normal
        PonerMusica(_musicaJuego);
    }

    private void PonerMusicaGameOver()
    {
        PonerMusica(_musicaGameOver);
    }

    private void PonerMusica(AudioClip musica)
    {
        // si ya esta sonando esta musica, no la reiniciamos
        if (_audioSource.clip == musica && _audioSource.isPlaying) return;

        _audioSource.clip = musica;
        _audioSource.Play();
    }
}