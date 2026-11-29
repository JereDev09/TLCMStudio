using UnityEngine;

public class ParedSolida : MonoBehaviour, IImpactable, IRompible
{
    public void OnImpact(PlayerController controller)
    {
        if (controller.Embistiendo)
        {
            Romper();

            return;
        }
        else
        {
            GameEvents.GolpeDuro(transform.position);
        }

        controller.AplicarHit(controller.playerHitData.hitOnParedSolida);
        Romper();
    }

    public void Romper()
    {
        GameEvents.Rotura(transform.position, TipoRotura.Pared);

        Destroy(gameObject);
    }
}
