using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookArea : MonoBehaviour, IDragHandler
{
    public Vector2 Delta { get; private set; }
    public void OnDrag(PointerEventData e){Delta=e.delta;}
    void LateUpdate(){Delta=Vector2.zero;}
}
