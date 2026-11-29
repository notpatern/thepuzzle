using UnityEngine;

[System.Serializable]
public class Interact
{
    [SerializeField] float m_interactDistance = 3f;
    [SerializeField] float m_holdDistance = 2f;
    [SerializeField] float m_maximumHoldSpeed = 20f;
    [SerializeField] float m_breakDistance = 3f;
    [SerializeField, Range(0f, 1f)] float m_rotationFollowStrength = 0.5f;

    private Transform m_transform;
    private Collider m_playerCollider;

    private Rigidbody m_heldRigidbody;
    private Collider[] m_heldColliders;
    private Quaternion m_heldRotationOffset;
    private bool m_previousUseGravity;
    private CollisionDetectionMode m_previousCollisionDetectionMode;

    public bool IsHolding
    {
        get
        {
            return m_heldRigidbody != null;
        }
    }

    public void Start(Transform transform, Collider playerCollider = null)
    {
        m_transform = transform;
        m_playerCollider = playerCollider;
    }

    public void OnAttackInput()
    {
        if (IsHolding)
        {
            Drop();
            return;
        }

        bool hasHit = Physics.Raycast(m_transform.position, m_transform.forward, out RaycastHit raycastHit, m_interactDistance);
        if (!hasHit)
        {
            return;
        }

        IInteractable interactable = raycastHit.transform.GetComponentInChildren<IInteractable>();
        if (interactable == null)
        {
            return;
        }

        GameObject interactedObject = interactable.Interact();
        if (interactedObject == null)
        {
            return;
        }

        if (!interactedObject.TryGetComponent(out Rigidbody interactedRigidbody))
        {
            return;
        }

        Grab(interactedRigidbody);
    }

    private void Grab(Rigidbody rigidbodyToGrab)
    {
        m_heldRigidbody = rigidbodyToGrab;
        m_previousUseGravity = rigidbodyToGrab.useGravity;
        m_previousCollisionDetectionMode = rigidbodyToGrab.collisionDetectionMode;

        rigidbodyToGrab.useGravity = false;
        rigidbodyToGrab.interpolation = RigidbodyInterpolation.Interpolate;
        rigidbodyToGrab.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        m_heldRotationOffset = Quaternion.Inverse(m_transform.rotation) * rigidbodyToGrab.rotation;

        m_heldColliders = rigidbodyToGrab.GetComponentsInChildren<Collider>();
        if (m_playerCollider != null)
        {
            foreach (Collider heldCollider in m_heldColliders)
            {
                Physics.IgnoreCollision(heldCollider, m_playerCollider, true);
            }
        }
    }

    public void Drop()
    {
        if (!IsHolding)
        {
            return;
        }

        m_heldRigidbody.useGravity = m_previousUseGravity;
        m_heldRigidbody.collisionDetectionMode = m_previousCollisionDetectionMode;

        if (m_playerCollider != null)
        {
            foreach (Collider heldCollider in m_heldColliders)
            {
                if (heldCollider != null)
                {
                    Physics.IgnoreCollision(heldCollider, m_playerCollider, false);
                }
            }
        }

        m_heldRigidbody = null;
        m_heldColliders = null;
    }

    public void FixedUpdate()
    {
        if (!IsHolding)
        {
            return;
        }

        float fixedDeltaTime = Time.fixedDeltaTime;

        Vector3 targetPosition = m_transform.position + m_transform.forward * m_holdDistance;
        Vector3 directionToTarget = targetPosition - m_heldRigidbody.position;

        if (directionToTarget.magnitude > m_breakDistance)
        {
            Drop();
            return;
        }

        Vector3 desiredVelocity = directionToTarget / fixedDeltaTime;
        m_heldRigidbody.linearVelocity = Vector3.ClampMagnitude(desiredVelocity, m_maximumHoldSpeed);

        Quaternion targetRotation = m_transform.rotation * m_heldRotationOffset;
        Quaternion rotationDelta = targetRotation * Quaternion.Inverse(m_heldRigidbody.rotation);
        rotationDelta.ToAngleAxis(out float rotationAngle, out Vector3 rotationAxis);

        if (rotationAngle > 180f)
        {
            rotationAngle -= 360f;
        }

        bool hasValidRotation = Mathf.Abs(rotationAngle) > 0.01f && !float.IsInfinity(rotationAxis.x);
        if (hasValidRotation)
        {
            float angularSpeed = rotationAngle * Mathf.Deg2Rad / fixedDeltaTime;
            m_heldRigidbody.angularVelocity = rotationAxis * angularSpeed * m_rotationFollowStrength;
        }
        else
        {
            m_heldRigidbody.angularVelocity = Vector3.zero;
        }
    }
}