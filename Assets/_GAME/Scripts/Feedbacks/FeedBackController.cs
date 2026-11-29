using MoreMountains.Feedbacks;
using System;
using System.Collections;
using UnityEngine;

public enum TipoRotura { Vidrio, Pared, Losa }

public static class GameEvents
{
    public static event Action<Vector3> OnRebote;              // balcón, trampolín
    public static event Action<Vector3, TipoRotura> OnRotura;  // cualquier cosa rota
    public static event Action<Vector3> OnDinamita;
    public static event Action<Vector3> OnGolpeDuro;           // suelo, pared sólida sin embestida

    public static void Rebote(Vector3 p) => OnRebote?.Invoke(p);
    public static void Rotura(Vector3 p, TipoRotura t) => OnRotura?.Invoke(p, t);
    
    public static void Dinamita(Vector3 p) => OnDinamita?.Invoke(p);
    public static void GolpeDuro(Vector3 p) => OnGolpeDuro?.Invoke(p);
}

public class FeedBackController : MonoBehaviour
{
    [SerializeField] private MMF_Player _rebote, _dinamita, _golpeDuro;
    [SerializeField] private MMF_Player _roturaVidrio, _roturaPared, _roturaLosa;
    
    [Header("Hitstop")]
    [SerializeField] private float _hitstopDinamita = 0.06f;
    [SerializeField] private float _hitstopGolpeDuro = 0.08f;
    [SerializeField] private float _hitstopPared = 0.03f;
    [SerializeField] private float _separacionMinima = 0.25f;

    private float _hitstopPedido;
    private float _proximoPermitido;

    private void PedirHitstop(float duracion) => _hitstopPedido = Mathf.Max(_hitstopPedido, duracion);

    private Coroutine _hitstop;

    private IEnumerator HitstopRutina(float duracion)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duracion);
        Time.timeScale = 1f;
        _hitstop = null;
    }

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

        Time.timeScale = 1f;
    }
    private void LateUpdate()
    {
        if (_hitstopPedido <= 0f) return;

        if (_hitstop == null && Time.unscaledTime >= _proximoPermitido)
        {
            _hitstop = StartCoroutine(HitstopRutina(_hitstopPedido));
            _proximoPermitido = Time.unscaledTime + _hitstopPedido + _separacionMinima;
        }
        _hitstopPedido = 0f;
    }

    private void GolpeDuro(Vector3 vector)
    {
        _golpeDuro.PlayFeedbacks(vector);
        PedirHitstop(_hitstopGolpeDuro);
    }

    private void Dinamita(Vector3 vector)
    {
        _dinamita.PlayFeedbacks(vector);
        PedirHitstop(_hitstopDinamita);
    }

    private void Rebote(Vector3 vector)
    {
        _rebote.PlayFeedbacks(vector);
    }
    private void Rotura(Vector3 vector, TipoRotura tipo)
    {
        MMF_Player player = tipo switch
        {
            TipoRotura.Vidrio => _roturaVidrio,
            TipoRotura.Pared => _roturaPared,
            _                   => _roturaLosa,
        };

        player.PlayFeedbacks(vector);

        if (tipo == TipoRotura.Pared)        // solo la pared sólida pide pausa
            PedirHitstop(_hitstopPared);
    }
}
