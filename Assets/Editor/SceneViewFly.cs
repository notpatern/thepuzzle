using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SceneViewFly
{
    public static float LookSensitivity = 0.2f;
    public static float MoveSpeed = 10f;
    public static float BoostMultiplier = 3f;
    public static bool LockHorizon = false;

    private const float MinimumAngleFromUp = 1f;
    private const float MaximumAngleFromUp = 179f;
    private const double MaximumDeltaTime = 0.1;

    private static readonly int FlyControlHint = "SceneViewFly".GetHashCode();

    private static bool isFlying = false;
    private static bool isBoosting = false;
    private static readonly HashSet<KeyCode> heldKeys = new HashSet<KeyCode>();
    private static double lastUpdateTime = 0;

    static SceneViewFly()
    {
        SceneView.beforeSceneGui -= OnBeforeSceneGui;
        SceneView.beforeSceneGui += OnBeforeSceneGui;

        EditorApplication.update -= OnEditorUpdate;
        EditorApplication.update += OnEditorUpdate;
    }

    private static void OnBeforeSceneGui(SceneView sceneView)
    {
        if (sceneView == null)
        {
            return;
        }

        if (sceneView.in2DMode)
        {
            return;
        }

        Event currentEvent = Event.current;

        int flyControlId = GUIUtility.GetControlID(FlyControlHint, FocusType.Passive);

        EventType eventTypeForControl = currentEvent.GetTypeForControl(flyControlId);
        bool ownsHotControl = GUIUtility.hotControl == flyControlId;

        bool isRightMouseDown = eventTypeForControl == EventType.MouseDown && currentEvent.button == 1 && !currentEvent.alt;
        bool isRightMouseUp = eventTypeForControl == EventType.MouseUp && currentEvent.button == 1;
        bool isRightMouseDrag = eventTypeForControl == EventType.MouseDrag && ownsHotControl;
        bool isOrbitDrag = currentEvent.type == EventType.MouseDrag && currentEvent.button == 0 && currentEvent.alt;
        bool isKeyEvent = currentEvent.type == EventType.KeyDown || currentEvent.type == EventType.KeyUp;

        if (isRightMouseDown)
        {
            StartFlying(flyControlId);
            currentEvent.Use();
            return;
        }

        if (isRightMouseUp && ownsHotControl)
        {
            StopFlying();
            currentEvent.Use();
            return;
        }

        if (isRightMouseDrag)
        {
            HandleLook(sceneView, currentEvent);
            return;
        }

        if (isOrbitDrag)
        {
            HandleOrbit(sceneView, currentEvent);
            return;
        }

        if (isKeyEvent && isFlying)
        {
            HandleKeys(currentEvent);
        }
    }

    private static void StartFlying(int flyControlId)
    {
        isFlying = true;
        isBoosting = false;
        heldKeys.Clear();
        lastUpdateTime = EditorApplication.timeSinceStartup;

        GUIUtility.hotControl = flyControlId;

        EditorGUIUtility.SetWantsMouseJumping(1);
    }

    private static void StopFlying()
    {
        isFlying = false;
        isBoosting = false;
        heldKeys.Clear();

        GUIUtility.hotControl = 0;
        EditorGUIUtility.SetWantsMouseJumping(0);
    }

    private static void HandleLook(SceneView sceneView, Event currentEvent)
    {
        Quaternion currentRotation = sceneView.rotation;
        float cameraDistance = sceneView.cameraDistance;

        Vector3 cameraPosition = sceneView.pivot - (currentRotation * Vector3.forward * cameraDistance);

        Quaternion newRotation = ComputeNewRotation(currentRotation, currentEvent.delta);

        Vector3 newPivot = cameraPosition + (newRotation * Vector3.forward * cameraDistance);

        sceneView.LookAt(newPivot, newRotation, sceneView.size, sceneView.orthographic, true);
        sceneView.Repaint();

        currentEvent.Use();
    }

    private static void HandleOrbit(SceneView sceneView, Event currentEvent)
    {
        Quaternion newRotation = ComputeNewRotation(sceneView.rotation, currentEvent.delta);

        sceneView.LookAt(sceneView.pivot, newRotation, sceneView.size, sceneView.orthographic, true);
        sceneView.Repaint();

        currentEvent.Use();
    }

    private static Quaternion ComputeNewRotation(Quaternion currentRotation, Vector2 mouseDelta)
    {
        if (LockHorizon)
        {
            Vector3 upVector = SceneViewRoll.CustomUp;

            if (upVector.sqrMagnitude < 0.0001f)
            {
                upVector = Vector3.up;
            }

            return LookLocked(currentRotation, mouseDelta, upVector);
        }
        else
        {
            return LookFree(currentRotation, mouseDelta);
        }
    }

    private static Quaternion LookFree(Quaternion currentRotation, Vector2 mouseDelta)
    {
        float yawAngle = mouseDelta.x * LookSensitivity;
        float pitchAngle = mouseDelta.y * LookSensitivity;

        Quaternion localRotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);

        return currentRotation * localRotation;
    }

    private static Quaternion LookLocked(Quaternion currentRotation, Vector2 mouseDelta, Vector3 upVector)
    {
        float yawAngle = mouseDelta.x * LookSensitivity;
        float pitchAngle = mouseDelta.y * LookSensitivity;

        Quaternion yawRotation = Quaternion.AngleAxis(yawAngle, upVector);
        Quaternion rotationAfterYaw = yawRotation * currentRotation;

        Vector3 forwardAfterYaw = rotationAfterYaw * Vector3.forward;
        float currentAngleFromUp = Vector3.Angle(forwardAfterYaw, upVector);
        float targetAngleFromUp = Mathf.Clamp(currentAngleFromUp + pitchAngle, MinimumAngleFromUp, MaximumAngleFromUp);
        float clampedPitchAngle = targetAngleFromUp - currentAngleFromUp;

        Vector3 rightVector = rotationAfterYaw * Vector3.right;
        Quaternion pitchRotation = Quaternion.AngleAxis(clampedPitchAngle, rightVector);
        Quaternion rotationAfterPitch = pitchRotation * rotationAfterYaw;

        Vector3 finalForward = rotationAfterPitch * Vector3.forward;

        return Quaternion.LookRotation(finalForward, upVector);
    }

    private static void HandleKeys(Event currentEvent)
    {
        KeyCode pressedKey = currentEvent.keyCode;

        bool isMovementKey =
            pressedKey == KeyCode.W ||
            pressedKey == KeyCode.A ||
            pressedKey == KeyCode.S ||
            pressedKey == KeyCode.D;

        isBoosting = currentEvent.shift;

        if (!isMovementKey)
        {
            return;
        }

        if (currentEvent.type == EventType.KeyDown)
        {
            heldKeys.Add(pressedKey);
        }
        else
        {
            heldKeys.Remove(pressedKey);
        }

        currentEvent.Use();
    }

    private static Vector3 GetMoveInput()
    {
        Vector3 moveInput = Vector3.zero;

        if (heldKeys.Contains(KeyCode.W))
        {
            moveInput.z += 1f;
        }

        if (heldKeys.Contains(KeyCode.S))
        {
            moveInput.z -= 1f;
        }

        if (heldKeys.Contains(KeyCode.D))
        {
            moveInput.x += 1f;
        }

        if (heldKeys.Contains(KeyCode.A))
        {
            moveInput.x -= 1f;
        }

        return moveInput;
    }

    private static void OnEditorUpdate()
    {
        double currentTime = EditorApplication.timeSinceStartup;
        double deltaTime = currentTime - lastUpdateTime;
        lastUpdateTime = currentTime;

        if (!isFlying)
        {
            return;
        }

        if (!(EditorWindow.focusedWindow is SceneView))
        {
            StopFlying();
            return;
        }

        SceneView sceneView = SceneView.lastActiveSceneView;

        if (sceneView == null)
        {
            return;
        }

        Vector3 moveInput = GetMoveInput();

        if (moveInput == Vector3.zero)
        {
            return;
        }

        if (deltaTime > MaximumDeltaTime)
        {
            deltaTime = MaximumDeltaTime;
        }

        float currentSpeed = MoveSpeed;

        if (isBoosting)
        {
            currentSpeed = MoveSpeed * BoostMultiplier;
        }

        Vector3 worldDirection = sceneView.rotation * moveInput.normalized;
        Vector3 newPivot = sceneView.pivot + (worldDirection * currentSpeed * (float)deltaTime);

        sceneView.LookAt(newPivot, sceneView.rotation, sceneView.size, sceneView.orthographic, true);
        sceneView.Repaint();
    }
}