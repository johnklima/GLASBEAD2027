using Alteruna.Multiplayer.Core.MethodArguments;
using Alteruna.Multiplayer.Core.PacketProcessing;
using Alteruna.Multiplayer.Unity;
using UnityEngine;
using UnityEngine.UI;
public class FlingStem : Synchronizable
{


    public Quaternion qp, qn = Quaternion.identity;
    public bool fling = false;
    public bool myFling = false;
    public Text debug;
    
    public Transform head;
    
    public override void DisassembleData(Reader reader, UnserializeInfo info)
    {
        //debug.text += "DisassembleData \n";
        fling = reader.ReadBool();
        myFling = fling;
       
    }

    public override void AssembleData(Writer writer, SerializeInfo info)
    {
        //debug.text += "AssembleData \n";
        writer.Write(myFling); 
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Sync()
    {
        myFling = !fling;
        Multiplayer.Sync(this);
    }

    public void SyncFull()
    {
        myFling = false;
        Multiplayer.Sync(this);
    }

    // Update is called once per frame
    void Update()
    {

    if (fling == false)
    {
        qp = Quaternion.identity;
        qn = Quaternion.identity;
            
        return;
    }
            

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
