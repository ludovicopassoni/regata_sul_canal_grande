using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class ChangeColor : MonoBehaviour
{

    private Renderer _renderer;
    private Camera arCamera;

    // Start is called before the first frame update
    void Start()
    {
        _renderer = GetComponent<Renderer>();
        arCamera = Camera.main;
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        /*  Mouse + Touch new input */
        Vector2? screenPosition = GetPointerPosition();

        if (screenPosition == null)
            return;

        Ray ray = arCamera.ScreenPointToRay(screenPosition.Value);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log("Hit: " + hit.transform.name);

            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                _renderer.material.color =
                    _renderer.material.color == Color.red ? Color.blue : Color.red;
            }


        }
    }

    private Vector2? GetPointerPosition()
    {
        // Phone / tablet touch
        foreach (var touch in Touch.activeTouches)
        {
            if (touch.phase == TouchPhase.Began)
                return touch.screenPosition;
        }

        // Unity Editor mouse click, New Input System
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return Mouse.current.position.ReadValue();
        }

        return null;
    }
}
