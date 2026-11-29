using System;
using TMPro;
using UnityEngine;

public class PlayerHUDController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private TMP_Text _metrosRecorridos;
    [SerializeField] private string _metrosName;
    [SerializeField] private TMP_Text _velocidadMovimiento;
    [SerializeField] private string _velocidadaName;
    [SerializeField] private TMP_Text _cargas;
    [SerializeField] private TMP_Text _combo;

    private void OnEnable()
    {
        CañonController.OnCañonDisparado += MostrarUI;
        GameManager.OnComboChanged += ActualizarCombo;
        DinamitaController.OnCargasChanged += ActualizarCargas;
    }
    private void OnDisable()
    {
        CañonController.OnCañonDisparado -= MostrarUI;
        GameManager.OnComboChanged -= ActualizarCombo;
        DinamitaController.OnCargasChanged -= ActualizarCargas;
    }

    private void MostrarUI(Vector2 vector, float arg2)
    {
        if (animator == null) return;

        animator.SetTrigger("MostrarHUD");
    }

    private void Update()
    {
        _metrosRecorridos.text = _metrosName + (int)GameManager.instance.MetrosAvanzados + "| test TimeScale:" + Time.timeScale;
        _velocidadMovimiento.text = _velocidadaName + (int)GameManager.instance.WorldSpeed;
    }

    private void ActualizarCombo(int combo) => _combo.text = combo > 1 ? "x" + combo : "";
    private void ActualizarCargas(int actuales, int max) => _cargas.text = "Dinamita " + actuales + "/" + max;
}
