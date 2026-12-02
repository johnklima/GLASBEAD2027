using UnityEngine;

public class FlingStem : MonoBehaviour
{


    public Quaternion qp, qn = Quaternion.identity;
    public bool fling = false;



    public Transform head;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        head = transform.GetChild(1);
        head.rotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {

        if (fling == false)
            return;

        float angularSpeed;
        Vector3 axis;

        Quaternion delta = qp * Quaternion.Inverse(qn);
        delta.ToAngleAxis(out angularSpeed, out axis);

        // Ensure shortest rotation direction
        if (angularSpeed > 180f)
            angularSpeed -= 360f;


        transform.rotation =
           Quaternion.AngleAxis(angularSpeed * Time.deltaTime, axis)
           * transform.rotation;

    }



}
