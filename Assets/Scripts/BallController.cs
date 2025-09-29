using UnityEngine;

public class BallController : MonoBehaviour
{
    private Rigidbody rb;
    bool isHorizontal;
    public float speed = 1f;
    public float maxMove;
    public float minMove;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        isHorizontal = true;
    }

    void Update()
    {
        // マウスクリックでボールを転がす
        if (Input.GetButtonDown("Fire1"))
        {
            rb.isKinematic = false;
            isHorizontal = false;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.isKinematic = false;
            isHorizontal = false;
        }
        if (Input.GetButton("Horizontal") && isHorizontal == true)
        {
            float move = Input.GetAxis("Horizontal");
            Vector3 newPosition = transform.position + new Vector3((-move) * speed * Time.deltaTime, 0f, 0f);

            // X座標を制限
            newPosition.x = Mathf.Clamp(newPosition.x, minMove, maxMove);

            transform.position = newPosition;
        }
    }
}
