using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;

    [SerializeField] private Transform playerTransform;

    [Tooltip("cuanta parte de la velocidad brindada se le pasara")]
    [Range(0f, 1f)]
    [SerializeField] private float _intialVelocityFactor;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private string _groundTag;

    private float lastValidYVelocity;

    private float _finEmbestida;

    private void OnEnable()
    {
        GameManager.OnGameEnd += GameEnd;
        PlayerCollisionController.ChocoConCollider += OnCollisionEnter2D;
        PlayerCollisionController.ChocoConTrigger += OnTriggerEnter2D;
    }

    private void GameEnd()
    {
        
    }

    private void OnDisable()
    {
        GameManager.OnGameEnd -= GameEnd;
        PlayerCollisionController.ChocoConCollider -= OnCollisionEnter2D;
        PlayerCollisionController.ChocoConTrigger -= OnTriggerEnter2D;
    }

    public void SetIntialVelocity(float velocity, Vector2 dir)
    {
        rb.linearVelocity = new Vector2(0f, dir.y * velocity * _intialVelocityFactor);
    }

    private void FixedUpdate()
    {
        if (rb.linearVelocityY != 0f)
        {
            lastValidYVelocity = rb.linearVelocityY;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.instance.GameEnded) return;

        if (collision.gameObject.CompareTag(_groundTag))
        {
            Debug.Log("chocoConGround");

            GameEvents.GolpeDuro(transform.position);

            AplicarHit(playerData.playerOnHitData.hitOnGround);

            GameManager.instance.RestartCombo();
        }
        else
        {
            IImpactable Entity = collision.collider.GetComponent<IImpactable>();

            if (Entity != null)
            {
                Entity.OnImpact(this);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.instance.GameEnded) return;

        IImpactable Entity = collision.GetComponent<IImpactable>();

        if (Entity != null)
        {
            Entity.OnImpact(this);
        }
    }

    /// <summary>
    /// aplica el hit al jugador y devuelve true si el jugador recibio el hit
    /// </summary>
    public bool AplicarHit(HitData hitData)
    {
        if (hitData.bounceData.soloCayendo && lastValidYVelocity > 0f) return false;

        GameManager.instance.AddWorldSpeed(-(GameManager.instance.WorldSpeed * hitData.perdidaPorcentual));
        GameManager.instance.AddWorldSpeed(hitData.velocidad);

        if (GameManager.instance.WorldSpeed <= 0f) return true;

        if (hitData.bounceData.tipoRebote == TipoRebote.None) return true;

        SetNewVelocity(hitData.bounceData.GetNewYSpeed(lastValidYVelocity));

        return true;
    }

    public void SetNewVelocity(float velocity)
    {
        Debug.Log(velocity);

        rb.linearVelocity = new Vector2(0, velocity);
    }
    public void IniciarEmbestida(float duracion)
    {
        // la embestida dura hasta este momento
        _finEmbestida = Time.time + duracion;
    }

    public float velocityY => rb.linearVelocityY;
    public float LastVelocityY => lastValidYVelocity;
    public bool Embistiendo => Time.time < _finEmbestida;

    public DinamitaData dinamitaData => playerData.dinamitaData;
    public float VelocidadRompeLosa => playerData.velocidadRompeLosa;

    public PlayerHitData playerHitData => playerData.playerOnHitData;

    public Transform PlayerTransform => playerTransform;
}
