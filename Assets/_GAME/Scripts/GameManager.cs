using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private float _intialWorldSpeed;
    [SerializeField] private float _intialMetrosAvanzados;

    private float _worldSpeed;
    private float _metrosAvanzados;
    private int _combo;
    private int _comboMax;

    public static event Action OnGameStart;
    public static event Action OnGameEnd;
    public static event Action<int> OnComboChanged;
    public bool GameEnded;
    private bool _enPartida;

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetRun()
    {
        _worldSpeed = _intialWorldSpeed;
        _metrosAvanzados = _intialMetrosAvanzados;
        _combo = 0;
        _comboMax = 0;
        GameEnded = false;
        _enPartida = false;
    }

    public void StartGame()
    {
        GameEnded = false;
        _enPartida = true;
        OnGameStart?.Invoke();
    }

    private void Start()
    {
        ResetRun();
    }

    private void Update()
    {
        if (!_enPartida) return;

        _metrosAvanzados += WorldSpeed * Time.deltaTime;

        CheckGameEnd();
    }

    private void CheckGameEnd()
    {
        if (_worldSpeed > 0f) return;

        _enPartida = false;
        GameEnded = true;
        _worldSpeed = 0;
        OnGameEnd?.Invoke();
    }

    public void AddOneCombo()
    {
        _combo += 1;
        _comboMax = Mathf.Max(_comboMax, _combo);
        OnComboChanged?.Invoke(_combo);
        Debug.Log("combo " + _combo + "!");
    }

    public void RestartCombo()
    {
        _combo = 0;
        OnComboChanged?.Invoke(_combo);
        Debug.Log("COMBO PERDIDO :C");
    }

    public void SetWorldSpeed(float speed)
    {
        _worldSpeed = speed;
    }

    public void AddWorldSpeed(float value)
    {
        if (!_enPartida) return;

        _worldSpeed += value;
    }

    public float MetrosAvanzados => _metrosAvanzados;
    public float WorldSpeed => _worldSpeed;
    public int Combo => _combo;
    public int ComboMax => _comboMax;
    public bool EnPartida => _enPartida;
}
