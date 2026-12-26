using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float Speed = 20;

    // Update is called once per frame
    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        if (Input.GetKey(KeyCode.W))
        {
            this.transform.localPosition += new Vector3(0, 0, +Time.deltaTime * Speed);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            this.transform.localPosition += new Vector3(0, 0, -Time.deltaTime * Speed);
        }

        if (Input.GetKey(KeyCode.A))
        {
            this.transform.localPosition += new Vector3(-Time.deltaTime * Speed, 0, 0);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            this.transform.localPosition += new Vector3(Time.deltaTime * Speed, 0, 0);
        }
    }
}