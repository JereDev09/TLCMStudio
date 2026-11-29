using UnityEngine;

public class ParedFragil : MonoBehaviour, IImpactable, IRompible
{
    public void OnImpact(PlayerController controller)
    {
        Romper();
    }

    public void Romper()
    {
        GameManager.instance.AddOneCombo();

        GameEvents.Rotura(transform.position, TipoRotura.Vidrio);

        Destroy(gameObject);
    }
}
