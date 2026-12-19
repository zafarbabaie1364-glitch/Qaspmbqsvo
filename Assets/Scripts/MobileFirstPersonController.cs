using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobileFirstPersonController : MonoBehaviour
{
    public Camera playerCamera;
    public float moveSpeed=4.5f;
    public float lookSensitivity=.12f;
    public float gravity=-18f;
    CharacterController controller;
    MobileJoystick joystick;
    MobileLookArea lookArea;
    float pitch, verticalVelocity;
    void Start(){controller=GetComponent<CharacterController>();joystick=FindObjectOfType<MobileJoystick>();lookArea=FindObjectOfType<MobileLookArea>();}
    void Update()
    {
        Vector2 move=joystick?joystick.Value:Vector2.zero;
        Vector3 direction=transform.right*move.x+transform.forward*move.y;
        if(Input.GetKey(KeyCode.W)) direction+=transform.forward;
        if(Input.GetKey(KeyCode.S)) direction-=transform.forward;
        if(Input.GetKey(KeyCode.A)) direction-=transform.right;
        if(Input.GetKey(KeyCode.D)) direction+=transform.right;
        if(controller.isGrounded&&verticalVelocity<0)verticalVelocity=-2f;
        verticalVelocity+=gravity*Time.deltaTime;
        controller.Move((direction.normalized*moveSpeed+Vector3.up*verticalVelocity)*Time.deltaTime);
        Vector2 look=lookArea?lookArea.Delta:Vector2.zero;
        if(Input.GetMouseButton(0)) look+=new Vector2(Input.GetAxis("Mouse X")*8f,Input.GetAxis("Mouse Y")*8f);
        transform.Rotate(Vector3.up,look.x*lookSensitivity,Space.World);
        pitch=Mathf.Clamp(pitch-look.y*lookSensitivity,-82f,82f);
        if(playerCamera)playerCamera.transform.localRotation=Quaternion.Euler(pitch,0,0);
    }
}
