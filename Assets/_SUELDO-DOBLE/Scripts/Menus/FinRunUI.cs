using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class FinRunUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _metros;
    [SerializeField] private TMP_Text _combo;
    [SerializeField] private TMP_Text _sueldo;
    [SerializeField] private TMP_Text _record;

    [Header("Sueldo")]
    [SerializeField] private float _sueldoPorMetro = 0.5f;
    [SerializeField] private float _sueldoPorCombo = 10f;

    [Tooltip("segundos que espera antes de mostrar el panel, para que se vea a Rulo detenerse")]
    [SerializeField] private float _retraso = 1f;

    private bool _cargando;

    private void OnEnable()
    {
        GameManager.OnGameEnd += Mostrar;
        InputManager.GameInputs.Player.Reintentar.performed += OnReintentar;
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= Mostrar;
        InputManager.GameInputs.Player.Reintentar.performed -= OnReintentar;
    }

    private void OnReintentar(InputAction.CallbackContext context)
    {
        // la R solo funciona cuando el panel esta visible
        if (_panel.activeSelf)
        {
            Reintentar();
        }
    }

    private void Mostrar()
    {
        // llama a MostrarPanel dentro de "_retraso" segundos
        Invoke(nameof(MostrarPanel), _retraso);
    }

    private void MostrarPanel()
    {
        int metros = (int)GameManager.instance.MetrosAvanzados;
        int comboMax = GameManager.instance.ComboMax;
        int sueldo = CalcularSueldo(metros, comboMax);
        int record = ActualizarRecord(sueldo);

        _metros.text = metros + " m";
        _combo.text = "x" + comboMax;
        _sueldo.text = "$" + sueldo;
        _record.text = "RECORD: $" + record;

        _panel.SetActive(true);
    }

    private int CalcularSueldo(int metros, int comboMax)
    {
        float sueldo = metros * _sueldoPorMetro + comboMax * _sueldoPorCombo;
        return Mathf.RoundToInt(sueldo);
    }

    /// <summary>
    /// guarda el sueldo si supera el record y devuelve el record actual
    /// </summary>
    private int ActualizarRecord(int sueldo)
    {
        int record = PlayerPrefs.GetInt("Record", 0);

        if (sueldo > record)
        {
            record = sueldo;
            PlayerPrefs.SetInt("Record", record);
        }

        return record;
    }

    public void Reintentar()   // boton y tecla R
    {
        CargarEscena("MainGame");
    }

    public void IrAlMenu()
    {
        CargarEscena("MainMenu");
    }

    private void CargarEscena(string nombreEscena)
    {
        // evita que se lance la transicion dos veces si se pulsa rapido
        if (_cargando) return;

        _cargando = true;
        SceneLoader.LoadSceneWithTransition(nombreEscena);
    }
}