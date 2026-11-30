using MoreMountains.Feedbacks;
using System;
using System.Collections;
using UnityEngine;

public static class GameEvents
{
    public static event Action<Vector3> OnRebote;              // balcon, trampolin
    public static event Action<Vector3, TipoRotura> OnRotura;  // cualquier cosa que se rompe
    public static event Action<Vector3> OnDinamita;
    public static event Action<Vector3> OnGolpeDuro;           // suelo, pared solida sin embestida

    // los eventos solo se pueden invocar desde dentro de esta clase,
    // por eso los demas scripts llaman a estos metodos
    public static void Rebote(Vector3 posicion)
    {
        OnRebote?.Invoke(posicion);
    }

    public static void Rotura(Vector3 posicion, TipoRotura tipo)
    {
        OnRotura?.Invoke(posicion, tipo);
    }

    public static void Dinamita(Vector3 posicion)
    {
        OnDinamita?.Invoke(posicion);
    }

    public static void GolpeDuro(Vector3 posicion)
    {
        OnGolpeDuro?.Invoke(posicion);
    }
}

public class FeedBackController : MonoBehaviour
{
    [Header("Feedbacks")]
    [SerializeField] private MMF_Player _rebote;
    [SerializeField] private MMF_Player _dinamita;
    [SerializeField] private MMF_Player _golpeDuro;
    [SerializeField] private MMF_Player _roturaVidrio;
    [SerializeField] private MMF_Player _roturaPared;
    [SerializeField] private MMF_Player _roturaLosa;

    [Header("Hitstop")]
    [SerializeField] private float _hitstopDinamita = 0.06f;
    [SerializeField] private float _hitstopGolpeDuro = 0.08f;
    [SerializeField] private float _hitstopPared = 0.03f;
    [Tooltip("tiempo minimo entre un hitstop y el siguiente")]
    [SerializeField] private float _separacionMinima = 0.25f;

    private float _hitstopPedido;          // la pausa mas larga que se pidio en este frame
    private float _proximoHitstopPermitido;
    private Coroutine _hitstopActual;

    private void OnEnable()
    {
        GameEvents.OnRebote += Rebote;
        GameEvents.OnRotura += Rotura;
        GameEvents.OnDinamita += Dinamita;
        GameEvents.OnGolpeDuro += GolpeDuro;
    }

    private void OnDisable()
    {
        GameEvents.OnRebote -= Rebote;
        GameEvents.OnRotura -= Rotura;
        GameEvents.OnDinamita -= Dinamita;
        GameEvents.OnGolpeDuro -= GolpeDuro;

        // si la escena se descarga a mitad de un hitstop, el juego no se queda congelado
        Time.timeScale = 1f;
    }

    // ---------------- EVENTOS ----------------

    private void Rebote(Vector3 posicion)
    {
        _rebote.PlayFeedbacks(posicion);
    }

    private void Dinamita(Vector3 posicion)
    {
        _dinamita.PlayFeedbacks(posicion);
        PedirHitstop(_hitstopDinamita);
    }

    private void GolpeDuro(Vector3 posicion)
    {
        _golpeDuro.PlayFeedbacks(posicion);
        PedirHitstop(_hitstopGolpeDuro);
    }

    private void Rotura(Vector3 posicion, TipoRotura tipo)
    {
        switch (tipo)
        {
            case TipoRotura.Vidrio:
                _roturaVidrio.PlayFeedbacks(posicion);
                break;

            case TipoRotura.Pared:
                _roturaPared.PlayFeedbacks(posicion);
                PedirHitstop(_hitstopPared);   // solo la pared solida pide pausa
                break;

            case TipoRotura.Losa:
                _roturaLosa.PlayFeedbacks(posicion);
                break;
        }
    }

    // ---------------- HITSTOP ----------------

    private void PedirHitstop(float duracion)
    {
        // si en el mismo frame se piden varias pausas, nos quedamos con la mas larga
        if (duracion > _hitstopPedido)
        {
            _hitstopPedido = duracion;
        }
    }

    // al final del frame, se hace un solo hitstop con la pausa mas larga que se pidio
    private void LateUpdate()
    {
        if (_hitstopPedido <= 0f) return;

        bool hayHitstopActivo = _hitstopActual != null;
        bool pasoSuficienteTiempo = Time.unscaledTime >= _proximoHitstopPermitido;

        if (!hayHitstopActivo && pasoSuficienteTiempo)
        {
            _hitstopActual = StartCoroutine(HacerHitstop(_hitstopPedido));
            _proximoHitstopPermitido = Time.unscaledTime + _hitstopPedido + _separacionMinima;
        }

        // limpiamos el pedido para el siguiente frame
        _hitstopPedido = 0f;
    }

    private IEnumerator HacerHitstop(float duracion)
    {
        Time.timeScale = 0f;

        // Realtime porque con timeScale en 0 el tiempo normal no avanza
        yield return new WaitForSecondsRealtime(duracion);

        Time.timeScale = 1f;
        _hitstopActual = null;
    }
}
