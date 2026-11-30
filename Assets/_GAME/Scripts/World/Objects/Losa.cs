using UnityEngine;

public class Losa : MonoBehaviour, IImpactable , IRompible
{
    [SerializeField] private float _multiplicador = 25f;
    [SerializeField] private float _conservacion = 0.8f;

    public void OnImpact(PlayerController controller)
    {
        float velocityY = Mathf.Abs(controller.LastVelocityY);

        if (velocityY > controller.VelocidadRompeLosa * _multiplicador)
        {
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
