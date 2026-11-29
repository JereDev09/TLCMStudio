using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FinRunUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _metros, _combo, _sueldo;
    [SerializeField] private float _sueldoPorMetro = 0.5f, _sueldoPorCombo = 10f;
    [SerializeField] private float _retraso = 1f;

    private bool _cargando;

    private void OnEnable()
    {
        GameManager.OnGameEnd += Mostrar;
        InputManager.GameInputs.Player.Reintentar.performed += OnReintentar;
    }

    private void OnReintentar(InputAction.CallbackContext context)
    {
        if (_panel.activeSelf) Reintentar();
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= Mostrar;
        InputManager.GameInputs.Player.Reintentar.performed -= OnReintentar;
    }

    private void Mostrar() => Invoke(nameof(MostrarPanel), _retraso);

    private void MostrarPanel()
    {
        var gm = GameManager.instance;
        int metros = (int)gm.MetrosAvanzados;
        int sueldo = Mathf.RoundToInt(metros * _sueldoPorMetro + gm.ComboMax * _sueldoPorCombo);

        _metros.text = metros + " m";
        _combo.text = "x" + gm.ComboMax;
        _sueldo.text = "$" + sueldo;
        _panel.SetActive(true);
    }

    public void Reintentar()   // botón y tecla R
    {
        if (_cargando) return;     // evita doble transición
        _cargando = true;
        SceneLoader.LoadSceneWithTransition("MainGame");
    }

    public void IrAlMenu()
    {
        if (_cargando) return;     // evita doble transición
        _cargando = true;
        SceneLoader.LoadSceneWithTransition("MainMenu");
    }
}
