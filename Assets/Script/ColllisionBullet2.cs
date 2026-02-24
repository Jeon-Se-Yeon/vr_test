using UnityEngine;

public class ColllisionBullet2 : MonoBehaviour
{
    [SerializeField] GameObject GridPanelController2;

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
        Destroy(collision.gameObject);

        GridPanelController2.GetComponent<GridPanelController2>().ChangeTargetsColor(this.GetComponent<ColllisionBullet2>());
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
