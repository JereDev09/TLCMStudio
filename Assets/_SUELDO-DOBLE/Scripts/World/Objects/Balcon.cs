using UnityEngine;

public class Balcon : MonoBehaviour, IImpactable
{
    [SerializeField] private HitDataSO hitData;

    public void OnImpact(PlayerController controller)
    {
        bool aplicoHit = controller.AplicarHit(hitData.data);

        if (aplicoHit)
        {
            GameManager.instance.AddOneCombo();
            GameEvents.Rebote(transform.position);
        }
    }
}
