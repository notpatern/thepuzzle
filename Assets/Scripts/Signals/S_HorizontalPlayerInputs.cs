using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GameEvent", menuName = "thepuzzle/GameEvent")]
public class S_HorizontalPlayerInputs : ScriptableObject
{
    private UnityEvent<float> m_inputEvent = new UnityEvent<float>();

    public void BindInputs(UnityAction<float> action)
    {
        m_inputEvent.AddListener(action);
    }

    public void UnbindInputs(UnityAction<float> action)
    {
        m_inputEvent.RemoveListener(action);
    }

    public void FireEvent(float data)
    {
        m_inputEvent.Invoke(data);
    }
}
