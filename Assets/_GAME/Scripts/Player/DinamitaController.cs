using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class DinamitaData
{
    [Header("Clic seco")]
    public float impulsoRadial = 10f;

    [Header("Direccional")]
    public float fuerzaHorizontal = 15f;
    public float fuerzaArriba = 30f;
    public float fuerzaAbajo = 15f;

    [Header("Explosión")]
    public float radio = 3f;
    public float radioFrontal = 1f;
    public float distanciaFrontal = 1.5f;
    public float duracionEmbestida = 0.4f;

    [Header("Input")]
    public float umbralArrastrePx = 30f;

    [Header("Cargas")]
    public int cargasMax = 3;
    public float tiempoRecarga = 5f;
}

public class DinamitaController : MonoBehaviour
{
    [SerializeField] private PlayerController _player;
    [SerializeField] private Transform _flecha;

    public static event Action<int, int> OnCargasChanged; // (actuales, máximo) para el HUD

    private bool _presionado;
    private Vector2 _inicioPuntero;
    private int _cargas;
    private float _timerRecarga;

    private void OnEnable()
    {
        var mapa = InputManager.GameInputs.Player;
        mapa.Enable();
        mapa.Dinamita.started += OnPresionar;
        mapa.Dinamita.canceled += OnSoltar;
    }

    private void OnDisable()
    {
        var mapa = InputManager.GameInputs.Player;

        mapa.Dinamita.started -= OnPresionar;
        mapa.Dinamita.canceled -= OnSoltar;

        mapa.Disable();
    }

    private void Start()
    {
        _cargas = D.cargasMax;
        OnCargasChanged?.Invoke(_cargas, D.cargasMax);
    }

    private void OnPresionar(InputAction.CallbackContext context)
    {
        if (GameManager.instance.GameEnded || _cargas <= 0) return;
        _presionado = true;
        _inicioPuntero = PunteroPantalla;
    }

    private void OnSoltar(InputAction.CallbackContext context)
    {
        if (!_presionado) return;          // evita el soltar del clic del cañón

        _presionado = false;

        if (GameManager.instance.GameEnded) return;

        Vector2 arrastre = PunteroPantalla - _inicioPuntero;
        Vector2 dir = DireccionRecortada(arrastre);

        if (dir == Vector2.zero) ClicSeco();

        else Direccional(dir);

        _cargas--;

        OnCargasChanged?.Invoke(_cargas, D.cargasMax);
    }

    private void Update()
    {
        if (_cargas < D.cargasMax)
        {
            _timerRecarga += Time.deltaTime;
            if (_timerRecarga >= D.tiempoRecarga)
            {
                _timerRecarga = 0f;
                _cargas++;
                OnCargasChanged?.Invoke(_cargas, D.cargasMax);
            }
        }

        Vector2 d = _presionado ? DireccionRecortada(PunteroPantalla - _inicioPuntero) : Vector2.zero;

        _flecha.gameObject.SetActive(d != Vector2.zero);

        if (d != Vector2.zero)
            _flecha.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
    }

    // Devuelve zero si es un clic seco (arrastre corto o totalmente hacia atrás)
    private Vector2 DireccionRecortada(Vector2 arrastre)
    {
        if (arrastre.magnitude < D.umbralArrastrePx) return Vector2.zero;

        Vector2 dir = arrastre.normalized;

        if (dir.x < 0f) dir.x = 0f;                 // nada hacia atrás

        if (dir.sqrMagnitude < 0.01f) return Vector2.zero;

        return dir.normalized;
    }

    private void ClicSeco()
    {
        GameManager.instance.AddWorldSpeed(D.impulsoRadial);

        GameEvents.Dinamita(transform.position);

        Explotar(transform.position, D.radio, false);

        _player.IniciarEmbestida(D.duracionEmbestida);
    }

    private void Direccional(Vector2 dir)
    {
        Vector2 pos = transform.position;

        GameManager.instance.AddWorldSpeed(D.fuerzaHorizontal * dir.x);
        GameEvents.Dinamita(transform.position);

        float verticalSpeed = _player.velocityY;

        if (dir.y > 0f)
        {
            verticalSpeed = Mathf.Max(verticalSpeed, D.fuerzaArriba * dir.y);
        }
        else if (dir.y < 0f)
        {
            verticalSpeed = Mathf.Min(verticalSpeed, -D.fuerzaAbajo * -dir.y);
        }

        _player.SetNewVelocity(verticalSpeed);

        Explotar(pos - dir, D.radio, false);                                // detrás: efecto y combo

        Explotar(pos + dir * D.distanciaFrontal, D.radioFrontal, true);     // delante: abre el camino

        _player.IniciarEmbestida(D.duracionEmbestida);
    }

    private void Explotar(Vector2 centro, float radio, bool rompeLosas)
    {
        foreach (Collider2D col in Physics2D.OverlapCircleAll(centro, radio))
        {
            IRompible rompible = col.GetComponent<IRompible>();

            if (rompible == null) continue;

            if (!rompeLosas && rompible is Losa) continue;

            rompible.Romper();
        }
    }

    private DinamitaData D => _player.dinamitaData;
    private Vector2 PunteroPantalla => InputManager.GameInputs.Player.Mouse.ReadValue<Vector2>();
}
