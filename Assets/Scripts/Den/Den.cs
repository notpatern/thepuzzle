using UnityEngine;
using System.Collections.Generic;

public class Den : MonoBehaviour
{
    [Header("Behavior")]
    [SerializeField] private int m_requiredChickens;
    private bool m_isValid = false;

    [Header("Visuals")]
    [SerializeField] private Material m_defaultMat;
    [SerializeField] private Material m_winMat;
    [SerializeField] private MeshRenderer m_meshRenderer;
    [SerializeField] private Animator m_animator;

    private List<Collider> m_chickenList = new List<Collider>();

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Chicken")
        {
            if (!m_chickenList.Contains(other))
            {
                m_chickenList.Add(other);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Chicken")
        {
            if (m_chickenList.Contains(other))
            {
                m_chickenList.Remove(other);
            }
        }
    }

    private void Start()
    {
        m_meshRenderer.material = m_defaultMat;
    }

    private void Update()
    {
        if (m_chickenList.Count == m_requiredChickens)
        {
            if (!m_isValid)
            {
                m_meshRenderer.material = m_winMat;
                m_animator.SetBool("Opened", true);
                m_isValid = true;
            }
        } else
        {
            if (m_isValid)
            {
                m_animator.SetBool("Opened", false);
                m_meshRenderer.material = m_defaultMat;
                m_isValid = false;
            }
        }
    }

    //TODO: REFACTOR THIS TO TAKE INTO DESIGNATED CHICKENS AND MAKE IT BETTER IN THE UPDATE
    //TODO: fix make the chicken grab better
}
