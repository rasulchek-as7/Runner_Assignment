using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private int currentLane = 1; 
    public float laneDistance = 3f; 
    public float forwardSpeed = 10f;
    public float jumpForce = 7f;
    private bool isGrounded;

    void Start() {
        rb = GetComponent<Rigidbody>();
       
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Update() {
       
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) {
            if (currentLane > 0) currentLane--;
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) {
            if (currentLane < 2) currentLane++;
        }

       
        Vector3 targetPosition = transform.position;
        targetPosition.x = (currentLane - 1) * laneDistance;
        
        
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 10f);

       
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

   
    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
        
        if (collision.gameObject.CompareTag("Obstacle")) {
            GameOver();
        }
    }

    void GameOver() {
        forwardSpeed = 0;
        GameObject.Find("Canvas").transform.Find("GameOverPanel").gameObject.SetActive(true); 
    }
}