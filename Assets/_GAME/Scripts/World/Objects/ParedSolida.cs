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

        controller.AplicarHit(controller.playerHitData.hitOnParedSolida);
        Romper();
    }

    public void Romper()
    {
        Destroy(gameObject);
    }
}
