using UnityEngine;

public class ColllisionBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (this.GetComponent<Renderer>().material.color == Color.red)
        {
            Destroy(collision.gameObject);
            this.GetComponent<Renderer>().material.color = Color.green;
        }
    }

    // void OnTriggerEnter(Collider collision)
    // {
    //     if (this.GetComponent<Renderer>().material.color == Color.red)
    //     {
    //         Destroy(collision.gameObject);
    //         this.GetComponent<Renderer>().material.color = Color.green;
    //     }
    // }
}
