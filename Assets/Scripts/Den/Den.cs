using UnityEngine;
using System.Collections.Generic;

public class Den : MonoBehaviour
{
    [Header("Behavior")]
    [SerializeField] private int m_requiredChickens;

    [Header("Visuals")]
    [SerializeField] private Material m_defaultMat;
    [SerializeField] private Material m_winMat;
    [SerializeField] private MeshRenderer m_meshRenderer;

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

    private void Update()
    {
        if (m_chickenList.Count == m_requiredChickens)
        {
            m_meshRenderer.material = m_winMat;
            return;
        }

        m_meshRenderer.material = m_defaultMat;
    }

    //TODO: REFACTOR THIS TO TAKE INTO DESIGNATED CHICKENS AND MAKE IT BETTER IN THE UPDATE
    //TODO: CHICKEN MESS THE GRAVITY UP
    //TODO: Fix the den collider being walked on
}
