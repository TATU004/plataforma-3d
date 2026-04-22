using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody playerRigidBody;

    public float horizontalAxis;
    public float verticalAxis;
    public float jumpForce;
    bool IsGrounded;
    public float movementForce;
    void Start()
    {
        playerRigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalAxis = Input.GetAxis("Horizontal");
        verticalAxis = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void Jump()
    {
        if (IsGrounded) return;
        playerRigidBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        IsGrounded = false;
    }
    private void FixedUpdate()
    {
        playerRigidBody.AddForce(horizontalAxis * movementForce, 0, verticalAxis * 10);
    }

}
