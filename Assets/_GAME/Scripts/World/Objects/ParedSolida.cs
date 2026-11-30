using UnityEngine;

public class ParedSolida : MonoBehaviour, IImpactable, IRompible
{
    public void OnImpact(PlayerController controller)
    {
        // con la embestida de la dinamita la atraviesa sin perder velocidad
        if (controller.Embistiendo)
        {
            Romper();
            return;
        }

        // sin embestida: golpe fuerte y pierde velocidad
        GameEvents.GolpeDuro(transform.position);
        controller.AplicarHit(controller.playerHitData.hitOnParedSolida);
        Romper();
    }

    public void Romper()
    {
        GameEvents.Rotura(transform.position, TipoRotura.Pared);

        Destroy(gameObject);
    }
}
