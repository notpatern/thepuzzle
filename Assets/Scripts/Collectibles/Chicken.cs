using UnityEngine;

public class Chicken : MonoBehaviour, IGravitable, IInteractable
{
    [SerializeField] private Vector3 m_gravityDirection;
    [SerializeField] Rigidbody m_rb;
    private bool m_isInEnclosure = false;
    private Vector3 m_velocity = Vector3.zero;
    private Vector3 m_verticalVelocity = Vector3.zero;
    private Vector3 m_horizontalVelocity = Vector3.zero;

    void Start()
    {
    }

    public GameObject Interact()
    {
        return transform.gameObject;
    }

    public void ApplyGravity()
    {
        m_verticalVelocity += m_gravityDirection * (Gravity.Instance().GetGravity());
    }
    private void DecomposeVelocity()
    {
        m_verticalVelocity = transform.up * Vector3.Dot(m_velocity, transform.up);
        m_horizontalVelocity = m_velocity - m_verticalVelocity;
    }

    public void ChangeGravityDirection(Vector3 normal)
    {
        Gravity.Instance().SetGravityDirection(normal);
    }

    void Update()
    {
        DecomposeVelocity();
        ApplyGravity();
        m_velocity = m_horizontalVelocity * Time.deltaTime + m_verticalVelocity * Time.deltaTime;
        Move();
    }

    private void Move()
    {
        m_rb.AddForce(m_velocity, ForceMode.Impulse);
    } 
}
