using UnityEngine;
using System.Collections.Generic;
using TMPro;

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
    [SerializeField] private Transform m_canva;
    [SerializeField] private TextMeshProUGUI m_capacityText;

    private bool m_isCanvaActive = false;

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
        m_canva.gameObject.SetActive(false);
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
        if (m_chickenList.Count > 0)
        {
            if (!m_isCanvaActive)
            {
                m_canva.gameObject.SetActive(true);
            }
            m_isCanvaActive = true;
            m_capacityText.text = m_chickenList.Count.ToString() + " / " + m_requiredChickens;
        }
        else if (m_isCanvaActive && m_chickenList.Count == 0)
        {
            m_isCanvaActive = false;
            m_canva.gameObject.SetActive(false);
        }
    }

    //TODO: REFACTOR THIS TO TAKE INTO DESIGNATED CHICKENS
}
