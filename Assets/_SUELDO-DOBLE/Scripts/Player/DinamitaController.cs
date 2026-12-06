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

    [Header("Sonido")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _sonidoApuntar;

    private bool _flechaVisible;

    // (cargas actuales, cargas maximas) para el HUD
    public static event Action<int, int> OnCargasChanged;

    private bool _presionado;
    private Vector2 _inicioPuntero;
    private int _cargas;
    private float _timerRecarga;

    private void OnEnable()
    {
        InputManager.GameInputs.Player.Enable();

        InputManager.GameInputs.Player.Dinamita.started += OnPresionar;
        InputManager.GameInputs.Player.Dinamita.canceled += OnSoltar;
    }

    private void OnDisable()
    {
        InputManager.GameInputs.Player.Dinamita.started -= OnPresionar;
        InputManager.GameInputs.Player.Dinamita.canceled -= OnSoltar;

        InputManager.GameInputs.Player.Disable();
    }

    private void Start()
    {
        _cargas = Datos.cargasMax;
        AvisarCargas();
    }

    private void Update()
    {
        Recargar();
        ActualizarFlecha();
    }

    // ---------------- INPUT ----------------

    private void OnPresionar(InputAction.CallbackContext context)
    {
        if (GameManager.instance.GameEnded) return;
        if (_cargas <= 0) return;

        _presionado = true;
        _inicioPuntero = GetPunteroPantalla();
    }

    private void OnSoltar(InputAction.CallbackContext context)
    {
        // si no hubo un "presionar" nuestro (por ejemplo el clic del cañon), se ignora
        if (!_presionado) return;

        _presionado = false;

        if (GameManager.instance.GameEnded) return;

        Vector2 arrastre = GetPunteroPantalla() - _inicioPuntero;
        Vector2 direccion = GetDireccion(arrastre);

        if (direccion == Vector2.zero)
        {
            ClicSeco();
        }
        else
        {
            Direccional(direccion);
        }

        _cargas--;
        AvisarCargas();
    }

    // ---------------- CARGAS ----------------

    private void Recargar()
    {
        if (_cargas >= Datos.cargasMax) return;

        _timerRecarga += Time.deltaTime;

        if (_timerRecarga >= Datos.tiempoRecarga)
        {
            _timerRecarga = 0f;
            _cargas++;
            AvisarCargas();
        }
    }

    private void AvisarCargas()
    {
        OnCargasChanged?.Invoke(_cargas, Datos.cargasMax);
    }

    // ---------------- FLECHA ----------------

    private void ActualizarFlecha()
    {
        Vector2 direccion = Vector2.zero;

        if (_presionado)
        {
            direccion = GetDireccion(GetPunteroPantalla() - _inicioPuntero);
        }

        bool mostrarFlecha = direccion != Vector2.zero;
        _flecha.gameObject.SetActive(mostrarFlecha);

        if (mostrarFlecha)
        {
            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;
            _flecha.rotation = Quaternion.Euler(0f, 0f, angulo);
        }

        // solo suena en el momento en que aparece la flecha
        if (mostrarFlecha && !_flechaVisible)
        {
            _audioSource.PlayOneShot(_sonidoApuntar);
        }

        _flechaVisible = mostrarFlecha;
    }

    /// <summary>
    /// devuelve la direccion del arrastre quitando la parte hacia atras.
    /// si devuelve Vector2.zero es un clic seco
    /// </summary>
    private Vector2 GetDireccion(Vector2 arrastre)
    {
        // arrastre muy corto = clic seco
        if (arrastre.magnitude < Datos.umbralArrastrePx) return Vector2.zero;

        Vector2 direccion = arrastre.normalized;

        // no se puede impulsar hacia atras
        if (direccion.x < 0f)
        {
            direccion.x = 0f;
        }

        // si apuntaba totalmente hacia atras ya no queda nada = clic seco
        if (direccion.magnitude < 0.1f) return Vector2.zero;

        return direccion.normalized;
    }

    // ---------------- EXPLOSIONES ----------------

    private void ClicSeco()
    {
        Vector2 posicion = transform.position;

        GameManager.instance.AddWorldSpeed(Datos.impulsoRadial);
        GameEvents.Dinamita(posicion);

        // rompe las paredes de alrededor, pero no el suelo por el que corre
        Explotar(posicion, Datos.radio, false);

        _player.IniciarEmbestida(Datos.duracionEmbestida);
    }

    private void Direccional(Vector2 direccion)
    {
        Vector2 posicion = transform.position;

        GameManager.instance.AddWorldSpeed(Datos.fuerzaHorizontal * direccion.x);
        GameEvents.Dinamita(posicion);

        _player.SetNewVelocity(CalcularVelocidadY(direccion.y));

        // explosion detras de Rulo: rompe lo que haya alrededor (efecto y combo)
        Explotar(posicion - direccion, Datos.radio, false);

        // explosion pequeña delante: abre el camino (aqui si rompe losas, suelo o techo)
        Explotar(posicion + direccion * Datos.distanciaFrontal, Datos.radioFrontal, true);

        _player.IniciarEmbestida(Datos.duracionEmbestida);
    }

    private float CalcularVelocidadY(float direccionY)
    {
        float velocidadActual = _player.velocityY;

        if (direccionY > 0f)
        {
            float impulso = Datos.fuerzaArriba * direccionY;

            // si ya subia mas rapido, no lo frenamos
            return Mathf.Max(velocidadActual, impulso);
        }

        if (direccionY < 0f)
        {
            // direccionY es negativo, asi que el impulso tambien
            float impulso = Datos.fuerzaAbajo * direccionY;

            // si ya caia mas rapido, no lo frenamos
            return Mathf.Min(velocidadActual, impulso);
        }

        return velocidadActual;
    }

    private void Explotar(Vector2 centro, float radio, bool rompeLosas)
    {
        Collider2D[] objetosTocados = Physics2D.OverlapCircleAll(centro, radio);

        foreach (Collider2D objeto in objetosTocados)
        {
            IRompible rompible = objeto.GetComponent<IRompible>();

            if (rompible == null) continue;

            if (!rompeLosas && rompible is Losa) continue;

            rompible.Romper();
        }
    }

    private Vector2 GetPunteroPantalla()
    {
        return InputManager.GameInputs.Player.Mouse.ReadValue<Vector2>();
    }

    private DinamitaData Datos => _player.dinamitaData;
}
