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

            // un solo uso: si no, a poca velocidad rebota una y otra vez en el mismo balcon
            Romper();
        }
    }

    private void Romper()
    {
        // usa los escombros de la losa para que no desaparezca de golpe
        GameEvents.Rotura(transform.position, TipoRotura.Losa);
        Destroy(gameObject);
    }
}