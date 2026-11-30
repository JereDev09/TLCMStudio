using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator _anim;
    [SerializeField] private PlayerController _player;
    [SerializeField] private Transform _cuerpo;
    [SerializeField] private float _velocidadGiroReferencia = 60f;   // a esta velocidad, 1 vuelta/s
    
    // parámetros
    private static readonly int VelY = Animator.StringToHash("VelY");
    private static readonly int Corriendo = Animator.StringToHash("Corriendo");
    private static readonly int Muerto = Animator.StringToHash("Muerto");
    private static readonly int VelGiro = Animator.StringToHash("VelGiro");
    private static readonly int RompeSuelo = Animator.StringToHash("RompeSuelo");
    private static readonly int Lanzando = Animator.StringToHash("Lanzando");
    private static readonly int OffsetGiro = Animator.StringToHash("OffsetGiro");

    // estados
    private static readonly int EstadoDisparado = Animator.StringToHash("Disparado");
    private static readonly int EstadoQuieto = Animator.StringToHash("Quieto");

    private const int CapaBase = 0;
    private const int CapaGiro = 1;

    private float _tiempoSinVelY;

    private void OnEnable() => GameManager.OnGameEnd += PlayerDeath;
    private void OnDisable() => GameManager.OnGameEnd -= PlayerDeath;


    private void Update()
    {
        float vy = _player.velocityY;
        _tiempoSinVelY = Mathf.Abs(vy) < 0.1f ? _tiempoSinVelY + Time.deltaTime : 0f;

        _anim.SetFloat(VelY, vy);
        _anim.SetBool(Corriendo, _tiempoSinVelY > 0.08f);
        _anim.SetFloat(VelGiro, GameManager.instance.WorldSpeed / _velocidadGiroReferencia);
        _anim.SetBool(RompeSuelo, vy < -_player.VelocidadRompeLosa);
        _anim.SetBool(Lanzando, EstadoActual(CapaBase) == EstadoDisparado);
    }

    private void LateUpdate()
    {
        bool enDisparado = EstadoActual(CapaBase) == EstadoDisparado;
        bool giroEnQuieto = EstadoActual(CapaGiro) == EstadoQuieto;

        // Durante la plancha, y un frame extra mientras la capa Giro se entera de que acabó
        if (enDisparado || (giroEnQuieto && _anim.GetBool(Lanzando)))
        {
            float angulo = Mathf.Atan2(_player.velocityY, GameManager.instance.WorldSpeed) * Mathf.Rad2Deg;
            _cuerpo.localRotation = Quaternion.Euler(0f, 0f, angulo);

            // el clip va de 0 a -360: empezar en este punto del ciclo = empezar en "angulo"
            _anim.SetFloat(OffsetGiro, Mathf.Repeat(-angulo / 360f, 1f));
        }
        else if (giroEnQuieto)
        {
            // tras el lanzamiento, el giro siempre vuelve a empezar derecho
            _anim.SetFloat(OffsetGiro, 0f);
        }
    }

    private int EstadoActual(int capa) => _anim.GetCurrentAnimatorStateInfo(capa).shortNameHash;

    private void PlayerDeath() => _anim.SetBool(Muerto, true);
}
