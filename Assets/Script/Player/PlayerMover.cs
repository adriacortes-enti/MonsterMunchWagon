using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover : MonoBehaviour
{
    public float speed;
    public float rotateSpeed;
    public GameObject cam;
    float cameraPitch;

    Rigidbody rb;
    Vector3 dir;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        rotateSpeed = Settings.Instance.setSens;
        GetComponentInChildren<Camera>().fieldOfView = Settings.Instance.setFov;
        GameManager.Instance.player = gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        //camara
        if (!GameManager.Instance.paused)
        {
            transform.Rotate(0, Mouse.current.delta.ReadValue().x * rotateSpeed, 0);

            cameraPitch = Mathf.Clamp(cameraPitch - Mouse.current.delta.ReadValue().y * rotateSpeed, -75f, 75f);
            cam.transform.localRotation = Quaternion.Euler(cameraPitch, cam.transform.localEulerAngles.y, cam.transform.localEulerAngles.z);  
        }  

        //wasd
        dir = GameManager.Instance.input.Player.Move.ReadValue<Vector2>();
        dir.z = dir.y;
        dir.y = 0;

        dir = transform.TransformDirection(dir);

        //lock mouse
        if (GameManager.Instance.input.Player.Attack.WasPressedThisFrame())
        {
            //Cursor.lockState = CursorLockMode.Locked;
        }

        //pause menu
        if (GameManager.Instance.input.UI.PauseMenu.WasPressedThisFrame() && !GameManager.Instance.pauseUI.activeSelf)
        {
            GameManager.Instance.pauseUI.SetActive(true);
        }
    }

    void FixedUpdate()
    {
        Vector3 targetVelocity = dir * speed;
        targetVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = targetVelocity;
    }


}
