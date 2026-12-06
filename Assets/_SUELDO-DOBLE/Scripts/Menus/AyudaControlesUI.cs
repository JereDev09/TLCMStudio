using UnityEngine;

public class AyudaControlesUI : MonoBehaviour
{
    [SerializeField] private GameObject _ayudaCañon;
    [SerializeField] private GameObject _ayudaDinamita;

    [Tooltip("cuantas veces tiene que usar la dinamita para que desaparezca la ayuda")]
    [SerializeField] private int _usosParaOcultar = 3;

    private int _usosDinamita;

    private void OnEnable()
    {
        CañonController.OnCañonDisparado += AlDisparar;
        GameEvents.OnDinamita += AlUsarDinamita;
    }

    private void OnDisable()
    {
        CañonController.OnCañonDisparado -= AlDisparar;
        GameEvents.OnDinamita -= AlUsarDinamita;
    }

    private void Start()
    {
        _ayudaCañon.SetActive(true);
        _ayudaDinamita.SetActive(false);
    }

    private void AlDisparar(Vector2 direccion, float potencia)
    {
        _ayudaCañon.SetActive(false);
        _ayudaDinamita.SetActive(true);
    }

    private void AlUsarDinamita(Vector3 posicion)
    {
        _usosDinamita++;

        // despues de unos usos ya sabe como funciona
        if (_usosDinamita >= _usosParaOcultar)
        {
            _ayudaDinamita.SetActive(false);
        }
    }
}