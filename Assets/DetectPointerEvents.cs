using UnityEngine;
using UnityEngine.EventSystems;

public class DetectPointerEvents : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        Color color = GetComponent<MeshRenderer>().material.color;
        color.a = 0.5f;
        GetComponent<MeshRenderer>().material.color = color;
        Vector3 mouseScreenPos = eventData.position;
        Vector3 objectScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
        mouseScreenPos.z = objectScreenPosition.z;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Color color = GetComponent<MeshRenderer>().material.color;
        color.a = 1f;
        GetComponent<MeshRenderer>().material.color = color;
        //transform.GetComponent<Collider>().enabled = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mouseScreenPos = eventData.position;
        Vector3 objectScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
        mouseScreenPos.z = objectScreenPosition.z;
        Vector3 mouseClickedInWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        transform.position = mouseClickedInWorldPosition;
    }
}
