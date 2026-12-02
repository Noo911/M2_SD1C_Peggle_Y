using UnityEngine;

public class ShootBall : MonoBehaviour
{
    private Rigidbody2D rb;
    public float ShootForce = 500f;
    public Vector3 Direction = new Vector3(0f,1f,0f);
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Direction * ShootForce);
        }

    }
}
