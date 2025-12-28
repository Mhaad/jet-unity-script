using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering.Universal;

public class jJet : MonoBehaviour
{
    public Rigidbody rb;
    public float maxthrust = 750f;
    public float gas = 2f;
    public WheelCollider F;
    public WheelCollider BR;
    public WheelCollider BL;
    [Header("control")]
    public float roll = 50f;
    public float pitch = 50f;
    public float sentivitythrottle = 0.1f;
    [Header("forces")]
    public float dragQ = 0.01f;
    public float drag;
    public float thrust = 1f;
    public float lift;
    [Header("reader")]
    public TMP_Text speed;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        LiftCtrl();
        throttle();
        PitchCtrl();
        RotateCtrl();
        Screen();
    }
    void LiftCtrl()
    {
        float speed= rb.linearVelocity.magnitude;
        lift=Mathf.Clamp(lift,1f,1470f);
        lift=speed*speed*1.5f;
        rb.AddForce(Vector3.up * lift);
    }
    void throttle()
    {
       if (Input.GetKey(KeyCode.UpArrow))
        {
            //thrust = gas * sentivitythrottle;
            thrust=Mathf.MoveTowards(thrust, maxthrust, 14f);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            //thrust = gas * sentivitythrottle;
            thrust=Mathf.MoveTowards(thrust, 0f, 14f);
        }
        
        rb.AddRelativeForce(Vector3.forward * thrust);
        F.motorTorque = thrust;
        BR.motorTorque = thrust;
        BL.motorTorque = thrust; 
    }
    void PitchCtrl()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForceAtPosition(transform.up*pitch,transform.position+transform.forward,ForceMode.Force);
            //rb.AddRelativeTorque(Vector3.right * pitch, ForceMode.Force);
        }
        else
        {
            rb.AddForceAtPosition(-transform.up*pitch,transform.position+transform.forward,ForceMode.Force);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForceAtPosition(-transform.up*pitch,transform.position+transform.forward,ForceMode.Force);
            //rb.AddRelativeTorque(-Vector3.right * pitch, ForceMode.Force);
        }
        else
        {
            rb.AddForceAtPosition(transform.up*pitch,transform.position+transform.forward,ForceMode.Force);
        }
    }
    void RotateCtrl()
    {
         
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForceAtPosition(transform.up*roll,transform.position+transform.right,ForceMode.VelocityChange);
            //rb.AddRelativeTorque(-Vector3.forward * pitch, ForceMode.Force);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForceAtPosition(-transform.up*roll,transform.position+transform.right,ForceMode.VelocityChange);
            //rb.AddRelativeTorque(Vector3.forward * pitch, ForceMode.Force);
        }
    }
    void Screen()
    {
        float mea_speed=rb.linearVelocity.magnitude;
        speed.text=mea_speed.ToString("f0");
    }
}

