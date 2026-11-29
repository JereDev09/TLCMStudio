using UnityEngine;

public class Trampolin : MonoBehaviour, IImpactable
{
    public void OnImpact(PlayerController controller)
    {
        bool aplicoHit = controller.AplicarHit(controller.playerHitData.hitOnTrampolin);
        
        if (aplicoHit)
        {
            GameEvents.Rebote(transform.position);
        }
    }
}
