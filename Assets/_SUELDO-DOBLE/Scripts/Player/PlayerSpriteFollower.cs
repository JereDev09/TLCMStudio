using UnityEngine;

public class PlayerSpriteFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    private Vector2 oldPos;

    private void Start()
    {
        oldPos = target.position;
    }

    private void FixedUpdate()
    {
        oldPos = target.position;
    }

    private void LateUpdate()
    {
        float t = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        transform.position = Vector2.Lerp(oldPos,target.position, t);
    }
}
