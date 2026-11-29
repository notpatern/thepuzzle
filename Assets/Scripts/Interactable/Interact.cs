using UnityEditor;
using UnityEngine;

[System.Serializable]
public class Interact
{
    [SerializeField] float m_interactDistance;
    private Transform m_transform;
    private bool m_isHolding = false;
    private GameObject m_heldObject;

    public void Start(Transform transform)
    {
        m_transform = transform;
    }

    public void OnDrawGizmos()
    {
        //Gizmos.DrawLine(m_transform.position, m_transform.position + m_transform.forward * m_interactDistance);
    }

    public void OnAttackInput()
    {
        if (!m_isHolding)
        {
            Physics.Raycast(m_transform.position, m_transform.forward, out RaycastHit hit, m_interactDistance);
            if (hit.transform)
            {
                IInteractable interactable = hit.transform.GetComponentInChildren<IInteractable>();
                if (interactable != null)
                {
                    m_heldObject = interactable.Interact();
                    Rigidbody rb = m_heldObject.GetComponent<Rigidbody>();
                    rb.isKinematic = true;
                    rb.interpolation = RigidbodyInterpolation.None;
                    m_heldObject.transform.parent = m_transform; 
                    m_isHolding = true;
                }
            }
        }
        else
        {
            Rigidbody rb = m_heldObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            m_isHolding = false;
            m_heldObject.transform.SetParent(null);
            m_heldObject = null;
        }
    }
}










