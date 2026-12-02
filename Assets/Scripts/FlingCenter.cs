using UnityEngine;

public class FlingCenter : MonoBehaviour
{
    public bool myturn = false;
    public float speed = 10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (myturn)
            transform.Rotate(0, 0, Time.deltaTime * speed);
    }
}
