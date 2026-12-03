using Alteruna.Multiplayer.Unity;
using UnityEngine;

public class MouseActions : MonoBehaviour
{

    Transform thing;
    Vector3 worldPos1 = Vector3.zero;
    Vector3 worldPos2 = Vector3.zero;
    Vector3 worldPos = Vector3.zero;

    Quaternion previosRot;
    
    // Update is called once per frame
    void Update()
    {
        if  (Input.GetMouseButtonUp(0) && thing)
        {
            thing.GetComponent<TransformSynchronizable>().enabled = false;

            Quaternion qnow = thing.rotation;
            Quaternion qlast = previosRot;
            //fling by the difference
            FlingStem flinger = thing.GetComponent<FlingStem>();
            flinger.qp = qlast;
            flinger.qn = qnow;
            flinger.fling = true;
            flinger.Sync();
            
            thing = null;
        }
        if (Input.GetMouseButton(0))
        {
            if (thing == null)
            {

                int layerMask = LayerMask.GetMask("Bells", "Hammers");  //, "Core"
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100, layerMask))
                {
                    // Handle hit object
                    thing = hit.transform;
                    Debug.Log(thing.name);

                    //action depends on layer
                    int layer = thing.gameObject.layer;
                    if (layer == 6 || layer == 7)
                    {
                        //up the graph to object root
                        thing = thing.parent;

                        thing.GetComponent<TransformSynchronizable>().enabled = true;

                        FlingStem flinger = thing.GetComponent<FlingStem>();
                        flinger.fling = false;
                        flinger.qp = Quaternion.identity;
                        flinger.qn = Quaternion.identity;
                        flinger.Sync();

                        

                    }

                    if (layer == 8)
                    {
                        //undecided for now
                    }
                }
            }
            else
            {
                //I have a thing, so...
                //raycast again on the invisible outside sphere
                RaycastHit hit2;
                int layerMask = LayerMask.GetMask("Globe1");
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit2, 100, layerMask))
                {
                    worldPos1 = hit2.point;
                    

                }

                //and now on the inside spoon sphere
                layerMask = LayerMask.GetMask("Globe2");
                ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out hit2, 100, layerMask))
                {
                    worldPos2 = hit2.point;                    

                }

                //which is the smaller absolute Z?                
                float z1 = Mathf.Abs(worldPos1.z);
                float z2 = Mathf.Abs(worldPos2.z) + 2.0f; //not sure why??? half of 4??
                if ( z1 < z2)
                    worldPos = worldPos1;
                else
                    worldPos = worldPos2;


                //lets interpolate, right?
                Quaternion nowQ = thing.rotation;
                thing.LookAt(worldPos);
                Quaternion nextQ = thing.rotation;

                previosRot = thing.rotation;
                thing.rotation = Quaternion.Lerp(nowQ, nextQ, Time.deltaTime * 5);
                
            }

        }
        else { thing = null; }


    }
}
