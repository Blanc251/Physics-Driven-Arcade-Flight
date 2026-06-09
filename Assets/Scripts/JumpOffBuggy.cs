using UnityEngine;

public class JumpOffBuggy : MonoBehaviour
{
    [SerializeField] private Vector3 movementVector;
    [SerializeField] private float speed;
    private Vector3 startPosition;
    private Vector3 endPostion;
    private float lastMovementFactor;

    private void Start()
    {
        startPosition = gameObject.transform.position;
        endPostion = startPosition + movementVector;
        lastMovementFactor = 0f;
    }

    private void Update()
    {
        float currentMovementFactor = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(startPosition, endPostion, currentMovementFactor);

        if (currentMovementFactor < lastMovementFactor)
        {
            this.enabled = false;

        }

        lastMovementFactor = currentMovementFactor;
    }
}
