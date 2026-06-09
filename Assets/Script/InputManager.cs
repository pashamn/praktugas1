using UnityEngine;

public class InputManager : MonoBehaviour
{
    Rigidbody rb;
    public float speed = 10f;
    public float RotatioTime = 0.1f;
    public float jumpForce = 5f;
    public float sprintMultiplier = 2f;
    Animator anim;

    private void MoveOn()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        float Vertical = Input.GetAxis("Vertical");

        float currentSpeed = speed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= sprintMultiplier;
        }

        // Debug.Log("Speed =" + currentSpeed);

        if (Horizontal == 0 && Vertical == 0) 
        {
            return;
        }

        Vector3 Axis = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        anim.SetFloat("Blend", Axis.magnitude * new Vector3(Horizontal, 0f, Vertical).magnitude);
        float rotasiAngle = Mathf.Atan2(Horizontal, Vertical) * Mathf.Rad2Deg + Camera.main.transform.eulerAngles.y;
        float SmoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, rotasiAngle, ref RotatioTime, RotatioTime);
        transform.rotation = Quaternion.Euler(0f, SmoothAngle, 0f);

        Vector3 MovemmetDirection = Quaternion.Euler(0f, rotasiAngle, 0f) * Vector3.forward;

        rb.AddForce(MovemmetDirection.normalized * currentSpeed * Time.deltaTime, ForceMode.VelocityChange);
    }

    private void Jump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        MoveOn();
        Jump();
    }
}