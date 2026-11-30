using UnityEngine;

public class Losa : MonoBehaviour, IImpactable , IRompible
{
    [Tooltip("1 = resistencia normal. Mas alto = mas dura (multiplica la velocidad de rotura del PlayerData)")]
    [SerializeField] private float _multiplicador = 1f;
    [SerializeField] private float _conservacion = 0.8f;

    public void OnImpact(PlayerController controller)
    {
        float velocidadImpacto = Mathf.Abs(controller.LastVelocityY);
        float velocidadNecesaria = controller.VelocidadRompeLosa * _multiplicador;

        if (velocidadImpacto > velocidadNecesaria)
        {
            // la atraviesa perdiendo un poco de velocidad
            controller.SetNewVelocity(controller.LastVelocityY * _conservacion);
            Romper();
        }
    }

    public void Romper()
    {
        GameManager.instance.AddOneCombo();

        GameEvents.Rotura(transform.position, TipoRotura.Losa);

        Destroy(gameObject);
    }
}
