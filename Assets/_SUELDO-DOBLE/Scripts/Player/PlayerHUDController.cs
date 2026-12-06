using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUDController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private TMP_Text _metrosRecorridos;
    [SerializeField] private string _metrosName;
    [SerializeField] private TMP_Text _velocidadMovimiento;
    [SerializeField] private string _velocidadaName;
    [Header("Dinamita")]
    [SerializeField] private Image[] _iconosDinamita;
    [SerializeField] private Sprite _dinamitaLlena;    // dinamitacolor
    [SerializeField] private Sprite _dinamitaVacia;    // dinamitagris
    [SerializeField] private MMF_Player[] _feedbacksIconos;   // uno por icono, en el mismo orden

    private int _cargasAnteriores = -1;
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
        _metrosRecorridos.text = _metrosName + (int)GameManager.instance.MetrosAvanzados;
        _velocidadMovimiento.text = _velocidadaName + (int)GameManager.instance.WorldSpeed;
    }

    private void ActualizarCombo(int combo)
    {
        // un combo de 1 no se muestra
        if (combo > 1)
        {
            _combo.text = "x" + combo;
        }
        else
        {
            _combo.text = "";
        }
    }

    private void ActualizarCargas(int actuales, int maximo)
    {
        for (int i = 0; i < _iconosDinamita.Length; i++)
        {
            // las primeras "actuales" se ven a color, el resto en gris
            if (i < actuales)
            {
                _iconosDinamita[i].sprite = _dinamitaLlena;
            }
            else
            {
                _iconosDinamita[i].sprite = _dinamitaVacia;
            }
        }

        AnimarIconoCambiado(actuales);
        _cargasAnteriores = actuales;
    }

    private void AnimarIconoCambiado(int actuales)
    {
        // la primera vez solo se pintan los iconos, sin animacion
        if (_cargasAnteriores < 0) return;

        if (actuales < _cargasAnteriores)
        {
            // se gasto una carga: rebota el icono que se acaba de apagar
            _feedbacksIconos[actuales].PlayFeedbacks();
        }
        else if (actuales > _cargasAnteriores)
        {
            // se recargo una: rebota el icono que se acaba de encender
            _feedbacksIconos[actuales - 1].PlayFeedbacks();
        }
    }
}
