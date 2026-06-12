    using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 0.1f;

    [SerializeField] float steerSpeed = 0.1f;

    [SerializeField] float boostSpeed = 30f;

    [SerializeField] float normalSpeed = 20f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //trả về các giá trị từ -1 đến 1, và sẽ là 0 khi không có tác động
        float changSteer = Input.GetAxis("Horizontal") * steerSpeed * Time.deltaTime;
        float changMove = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(0, changMove, 0);
        transform.Rotate(0,0,changSteer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = normalSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Boost")
        {
            moveSpeed = boostSpeed;
        }
        
    }
}
