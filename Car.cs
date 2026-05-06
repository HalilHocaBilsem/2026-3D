using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{

    public WheelCollider RL, RR, FL, FR;
    public GameObject RLG, RRG, FLG, FRG;

    public float motorGuc = 1000f;
    public float frenGuc = 3000f;

    float direksiyonDonusu = 0;
    float direksiyonHiz = 10;

    AudioSource SesCalici;
    void Start()
    {
        SesCalici = GetComponent<AudioSource>();
    }
    void Update()
    {
        //direksiyon
        if (Input.GetKey(KeyCode.A))
        {
            direksiyonDonusu -= direksiyonHiz * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            direksiyonDonusu += direksiyonHiz * Time.deltaTime;
        }
        else
        {
            direksiyonDonusu = 0;
        }

        direksiyonDonusu = UnityEngine.Mathf.Clamp(direksiyonDonusu, -30, 30);

        //gaz
        if (Input.GetKey(KeyCode.W))
        {
            FL.motorTorque = FR.motorTorque = motorGuc;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            FL.motorTorque = FR.motorTorque = motorGuc / -2;
        }
        else
        {
            FL.motorTorque = FR.motorTorque = 0;
        }

        FL.steerAngle = FR.steerAngle = direksiyonDonusu;

        TekerDondur(FL, FLG);
        TekerDondur(FR, FRG);
        TekerDondur(RL, RLG);
        TekerDondur(RR, RRG);
        //ses
        if (SesCalici != null)
        {
            SesCalici.pitch = Mathf.Clamp(FR.rpm / 5000f, 0.8f, 5.0f);
        }

    }

    void TekerDondur(WheelCollider col, GameObject tr)
    {
        Vector3 konum;
        Quaternion donus;
        col.GetWorldPose(out konum, out donus);
        tr.transform.position = konum;
        tr.transform.rotation = donus;
    }
}
