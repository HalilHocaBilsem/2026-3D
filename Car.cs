using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Bir arabayı hareket ettirmek için kullanılır.


public class Car : MonoBehaviour
{
    public WheelCollider FL;
    public WheelCollider FR;
   public GameObject BL, BR;
   

    float tekerlekDonusAcisi = 0;
    void Update()
    {
        float tork = 0;
        float direksiyon = 0;
        if(Input.GetKey(KeyCode.W))
        { 
            tork = 380;
        }
        if(Input.GetKey(KeyCode.S))
        {
            tork = -380;
        }

        if (Input.GetKey(KeyCode.D))
        {
            direksiyon = 45;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            direksiyon = -45;
        }


        FL.motorTorque = FR.motorTorque = tork;
        FL.steerAngle = FR.steerAngle = direksiyon;


        tekerlekDonusAcisi += FL.rpm * 6 * Time.deltaTime;

        Quaternion yeniRotasyon = Quaternion.Euler(tekerlekDonusAcisi, FR.steerAngle, 0);

        FL.gameObject.transform.localRotation = FR.gameObject.transform.localRotation = yeniRotasyon;


        BL.transform.localRotation= BR.transform.localRotation=Quaternion.Euler(tekerlekDonusAcisi,0,0);

    }
}
