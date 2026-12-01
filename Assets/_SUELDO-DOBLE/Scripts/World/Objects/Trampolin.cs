using UnityEngine;

public class Trampolin : MonoBehaviour, IImpactable
{
    [SerializeField] private HitDataSO hitData;
    public void OnImpact(PlayerController controller)
    {
        bool aplicoHit = controller.AplicarHit(hitData.data);
        
        if (aplicoHit)
        {
            GameEvents.Rebote(transform.position);
        }
    }
}
