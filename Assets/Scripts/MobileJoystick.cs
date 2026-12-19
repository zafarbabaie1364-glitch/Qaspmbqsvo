using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform knob;
    public Vector2 Value { get; private set; }
    RectTransform rect;
    void Awake(){rect=GetComponent<RectTransform>();}
    public void OnPointerDown(PointerEventData e){OnDrag(e);}
    public void OnDrag(PointerEventData e)
    {
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out var p))
        {
            float radius=rect.sizeDelta.x*.36f;
            Vector2 v=Vector2.ClampMagnitude(p/radius,1f); Value=v;
            if(knob) knob.anchoredPosition=v*radius;
        }
    }
    public void OnPointerUp(PointerEventData e){Value=Vector2.zero;if(knob)knob.anchoredPosition=Vector2.zero;}
}
