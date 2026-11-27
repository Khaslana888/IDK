using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float Rotatespeed = 5f;
    void Update()
    {
        float moveY = Input.GetAxis("Vertical");
        float moveX = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(moveY, 0, 0);
        transform.Translate(movement * speed * Time.deltaTime);
        Vector3 rotate = new Vector3(0, moveX, 0);
        transform.Rotate(rotate * Rotatespeed * Time.deltaTime);
    }
}
