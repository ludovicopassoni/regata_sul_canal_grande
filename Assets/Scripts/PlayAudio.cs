using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class PlayAudio : MonoBehaviour
{
    private AudioSource audioSource;
    private Camera arCamera;
    bool mplay;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>();
        arCamera = Camera.main;
	mplay = true;

        Debug.Log("AudioSource: " + audioSource);
        Debug.Log("Camera: " + arCamera);
    }

    private void Update()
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
		if (mplay == true){
			audioSource.Stop();
			mplay = false;
		}
		else{
                	audioSource.Play();
			mplay = true;
		}
                Debug.Log("Sound played");
            }
        }
        
        /* only touch:
         if (Touch.activeTouches.Count == 0)

               return;

           foreach (var touch in Touch.activeTouches)

           {

               if (touch.phase != TouchPhase.Began)

                   continue;

               Ray ray = arCamera.ScreenPointToRay(touch.screenPosition);

               if (Physics.Raycast(ray, out RaycastHit hit))

               {

                   Debug.Log("Hit: " + hit.transform.name);

                   if (hit.transform == transform || hit.transform.IsChildOf(transform))

                   {

                       audioSource.Play();

                       Debug.Log("Sound played");

                   }

               }

           }*/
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