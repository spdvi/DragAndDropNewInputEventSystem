using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class TouchManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction touchPressAction;
    private InputAction touchMoveAction;
    private Transform selectedObject;
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        touchPressAction = playerInput.actions.FindAction("TouchPress");
        touchMoveAction = playerInput.actions.FindAction("TouchMove");
    }

    private void OnEnable()
    {
        touchPressAction.started += FingerDown;
        touchPressAction.canceled += FingerUp;
        touchMoveAction.performed += FingerDragged;
    }

    private void OnDisable()
    {
        touchPressAction.started -= FingerDown;
        touchPressAction.canceled += FingerUp;
        touchMoveAction.performed -= FingerDragged;
    }

    private void FingerDown(InputAction.CallbackContext context)
    {
        Vector2 touchPosition = Touchscreen.current.primaryTouch.position.value;
        Debug.Log("FingerDown> " + touchPosition);
        Ray ray = Camera.main.ScreenPointToRay(touchPosition);
        if (Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, 100, LayerMask.GetMask("Targets")))
        {
            Color color = hit.transform.gameObject.GetComponent<MeshRenderer>().material.color;
            color.a = 0.5f;
            hit.transform.gameObject.GetComponent<MeshRenderer>().material.color = color;
            selectedObject = hit.transform;
        }
    }
    private void FingerUp(InputAction.CallbackContext context)
    {
        Vector2 touchPosition = Touchscreen.current.primaryTouch.position.value;
        Debug.Log("FingerUp> " + touchPosition);
        Ray ray = Camera.main.ScreenPointToRay(touchPosition);
        if (Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, 100, LayerMask.GetMask("Targets")))
        {
            Color color = hit.transform.gameObject.GetComponent<MeshRenderer>().material.color;
            color.a = 1f;
            hit.transform.gameObject.GetComponent<MeshRenderer>().material.color = color;
            selectedObject = null;
        }
    }

    private void FingerDragged(InputAction.CallbackContext context)
    {
        if (selectedObject != null)
        {
            Vector3 fingerPosition = context.ReadValue<Vector2>();
            fingerPosition.z = Camera.main.WorldToScreenPoint(selectedObject.position).z; 
            selectedObject.position = Camera.main.ScreenToWorldPoint(fingerPosition);
        }
    }
    
}
