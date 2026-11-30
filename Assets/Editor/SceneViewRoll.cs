using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

public static class SceneViewRoll
{
    public const float STEP = 45f;
    public static Vector3 CustomUp {  get; private set; }

    public static void SetRoll(SceneView sceneView, float degrees)
    {
        Vector3 forward = sceneView.rotation * Vector3.forward;
        Apply(sceneView, NoRoll(forward, Vector3.up) * Quaternion.Euler(0, 0, degrees));
    }

    public static float GetRoll(SceneView sceneView)
    {
        Quaternion currentRotation = sceneView.rotation;
        Vector3 forward = currentRotation * Vector3.forward;
        Vector3 currentUp = currentRotation * Vector3.up;

        Quaternion levelRotation = NoRoll(forward, Vector3.up);
        Vector3 levelUp = levelRotation * Vector3.up;

        return Vector3.SignedAngle(levelUp, currentUp, forward);
    }

    public static void StepRoll(SceneView sceneView, float direction)
    {
        float currentRoll = GetRoll(sceneView);
        float snappedRoll = Mathf.Round(currentRoll / STEP) * STEP;
        float targetRoll = snappedRoll + (direction * STEP);

        SetRoll(sceneView, targetRoll);
    }

    static Quaternion NoRoll(Vector3 forward, Vector3 up)
    {
        if (Mathf.Abs(Vector3.Dot(forward.normalized, up.normalized)) > 0.999f)
        {
            up = Vector3.forward;
        }
        return Quaternion.LookRotation(forward, up);
    }

    static void Apply(SceneView sceneView, Quaternion rotation)
    {
        sceneView.LookAt(sceneView.pivot, rotation, sceneView.size, sceneView.orthographic, true);
        sceneView.Repaint();
        CustomUp = rotation * Vector3.up;
    }

    [Shortcut("Scene View/Roll Left", typeof(SceneView), UnityEngine.KeyCode.Q, ShortcutModifiers.Alt)] static void RollLeft()
    {
        StepRoll(SceneView.lastActiveSceneView, 1f);
    }

    [Shortcut("Scene View/Roll Right", typeof(SceneView), UnityEngine.KeyCode.E, ShortcutModifiers.Alt)] static void RollRight()
    {
        StepRoll(SceneView.lastActiveSceneView, -1f);
    }

    [Shortcut("Scene View/Reset Roll", typeof(SceneView), UnityEngine.KeyCode.R, ShortcutModifiers.Alt)] static void ResetRoll()
    {
        SetRoll(SceneView.lastActiveSceneView, 0);
    }
}