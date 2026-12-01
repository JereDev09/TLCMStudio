using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator _anim;
    [SerializeField] private PlayerController _player;
    [SerializeField] private Transform _cuerpo;

    [Tooltip("velocidad del mundo a la que Rulo da una vuelta por segundo")]
    [SerializeField] private float _velocidadGiroReferencia = 60f;

    [Tooltip("tiempo que tiene que estar sin velocidad vertical para considerar que esta corriendo")]
    [SerializeField] private float _tiempoParaCorrer = 0.08f;

    private float _tiempoSinVelocidadY;

    // indices de las capas del Animator
    private const int CapaBase = 0;
    private const int CapaGiro = 1;

    private void OnEnable()
    {
        GameManager.OnGameEnd += PlayerDeath;
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= PlayerDeath;
    }

    private void Update()
    {
        float velocidadY = _player.velocityY;

        ActualizarTiempoSinVelocidadY(velocidadY);

        _anim.SetFloat("VelY", velocidadY);
        _anim.SetBool("Corriendo", EstaCorriendo());
        _anim.SetBool("RompeSuelo", PuedeRomperSuelo(velocidadY));
        _anim.SetFloat("VelGiro", GameManager.instance.WorldSpeed / _velocidadGiroReferencia);
        _anim.SetBool("Lanzando", EstaEnEstado(CapaBase, "Disparado"));
    }

    // LateUpdate se ejecuta despues del Animator, por eso aqui podemos cambiar la rotacion
    private void LateUpdate()
    {
        bool estaDisparado = EstaEnEstado(CapaBase, "Disparado");
        bool giroEsperando = EstaEnEstado(CapaGiro, "Quieto");
        bool sigueLanzando = _anim.GetBool("Lanzando");

        // durante la plancha, y un frame extra mientras la capa de giro se entera de que termino
        if (estaDisparado || (giroEsperando && sigueLanzando))
        {
            OrientarSegunTrayectoria();
        }
        else if (giroEsperando)
        {
            // asi el siguiente giro empieza derecho
            _anim.SetFloat("OffsetGiro", 0f);
        }
    }

    private void ActualizarTiempoSinVelocidadY(float velocidadY)
    {
        if (Mathf.Abs(velocidadY) < 0.1f)
        {
            _tiempoSinVelocidadY += Time.deltaTime;
        }
        else
        {
            _tiempoSinVelocidadY = 0f;
        }
    }

    private bool EstaCorriendo()
    {
        // en lo mas alto de cada salto la velocidad Y tambien es 0, pero solo un instante
        return _tiempoSinVelocidadY > _tiempoParaCorrer;
    }

    private bool PuedeRomperSuelo(float velocidadY)
    {
        // solo cuenta cuando cae (velocidad negativa)
        return velocidadY < -_player.VelocidadRompeLosa;
    }

    private void OrientarSegunTrayectoria()
    {
        float angulo = Mathf.Atan2(_player.velocityY, GameManager.instance.WorldSpeed) * Mathf.Rad2Deg;

        _cuerpo.localRotation = Quaternion.Euler(0f, 0f, angulo);

        // el clip de giro va de 0 a -360 grados durante un ciclo (de 0 a 1)
        // buscamos en que punto del ciclo la rotacion coincide con "angulo"
        float offset = -angulo / 360f;

        if (offset < 0f)
        {
            offset += 1f;
        }

        _anim.SetFloat("OffsetGiro", offset);
    }

    private bool EstaEnEstado(int capa, string nombreEstado)
    {
        return _anim.GetCurrentAnimatorStateInfo(capa).IsName(nombreEstado);
    }

    private void PlayerDeath()
    {
        _anim.SetBool("Muerto", true);
    }
}