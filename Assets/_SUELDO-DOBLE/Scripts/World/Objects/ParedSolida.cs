using UnityEngine;

public class ParedSolida : MonoBehaviour, IImpactable, IRompible
{
    [SerializeField] private HitDataSO hitData;
    [Header("Rotura")]
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private Sprite _spriteDestruida;
    [SerializeField] private Collider2D _collider;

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
        controller.AplicarHit(hitData.data);
        Romper();
    }

    public void Romper()
    {
        GameEvents.Rotura(transform.position, TipoRotura.Pared);

        // en vez de desaparecer, queda la pared rota de fondo
        _sprite.sprite = _spriteDestruida;
        _collider.enabled = false;
    }
}
