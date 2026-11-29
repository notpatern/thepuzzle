using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GameEvent", menuName = "thepuzzle/GameEvent")]
public class S_HorizontalPlayerInputs : ScriptableObject
{
    private UnityEvent<Vector2> m_inputEvent = new UnityEvent<Vector2>();

    public void BindInputs(UnityAction<Vector2> action)
    {
        m_inputEvent.AddListener(action);
    }

    public void UnbindInputs(UnityAction<Vector2> action)
    {
        m_inputEvent.RemoveListener(action);
    }

    public void FireEvent(Vector2 data)
    {
        m_inputEvent.Invoke(data);
    }
}
