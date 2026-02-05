using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Block : MonoBehaviour
{
    public float Width { get; private set; }

    Rigidbody rb;
    bool dropped;
    bool hasCollided;
    bool landed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        rb.constraints =
            RigidbodyConstraints.FreezePositionZ |
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationY |
            RigidbodyConstraints.FreezeRotationZ;
    }

    public void Initialize(float width)
    {
        Width = width;
        transform.localScale = new Vector3(width, 1f, 1f);

        dropped = false;
        hasCollided = false;
        landed = false;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.Sleep();
    }

    public void AttachToHook(Transform hook)
    {
        transform.SetParent(hook, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.Sleep();

        dropped = false;
    }

    public void Drop()
    {
        if (dropped) return;
        dropped = true;

        transform.SetParent(null);

        rb.isKinematic = false;

        rb.useGravity = false;

        rb.linearVelocity = Vector3.down * GameManager.Instance.Config.blockForce;

        rb.angularVelocity = Vector3.zero;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!dropped || hasCollided)
            return;

        hasCollided = true;
    }

    void FixedUpdate()
    {
        if (!hasCollided || landed)
            return;

        if (Mathf.Abs(rb.linearVelocity.y) < 0.05f)
        {
            landed = true;

            rb.isKinematic = true;
            rb.useGravity = false;

            BlockSpawner.Instance.OnBlockLanded(this);
        }
    }

    void LateUpdate()
    {
        if (!dropped && transform.parent != null)
            transform.localPosition = Vector3.zero;
    }
}