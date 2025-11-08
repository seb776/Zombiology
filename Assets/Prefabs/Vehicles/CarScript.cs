using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CarScript : MonoBehaviour {
    public GameObject driver;
    private float timeEntered;

	// Use this for initialization
	void Start () {
        timeEntered = 0.0f;
        driver = null;
	}

    public void EnterCar(GameObject p)
    {
        driver = p;
        p.SetActive(false);
        GameObject.Find("Singleton").GetComponent<CameraFollow>().SetObjectToFollow(this.gameObject);
    }
    public Sprite BloodSprite = null;
    public void AddBlood()
    {
        this.transform.parent.Find("banshee").GetComponent<SpriteRenderer>().sprite = BloodSprite;
    }

    public void LeaveCar()
    {
        timeEntered = 0.0f;
        GameObject player = driver;
        driver = null;
        player.transform.position = this.transform.position + new Vector3(-1, 0, 0);
        player.SetActive(true);
        GameObject.Find("Singleton").GetComponent<CameraFollow>().SetObjectToFollow(player);
    }

    public List<AxleInfo> axleInfos; // the information about each individual axle
    public float maxMotorTorque; // maximum torque the motor can apply to wheel
    public float maxSteeringAngle; // maximum steer angle the wheel can have

    public void FixedUpdate()
    {
        if (driver)
        {
            float motor = maxMotorTorque * Input.GetAxis("Vertical");
            float steering = maxSteeringAngle * Input.GetAxis("Horizontal");

            foreach (AxleInfo axleInfo in axleInfos)
            {
                if (axleInfo.steering)
                {
                    axleInfo.leftWheel.steerAngle = steering;
                    axleInfo.rightWheel.steerAngle = steering;
                }
                if (axleInfo.motor)
                {
                    axleInfo.leftWheel.motorTorque = motor;
                    axleInfo.rightWheel.motorTorque = motor;
                }
            }
        }
    }

	// Update is called once per frame
	void Update () {
	    if (driver != null)
        {
            timeEntered += Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.F) && timeEntered > 0.5f)
                this.LeaveCar();
        }
	}
}

[System.Serializable]
public class AxleInfo
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public bool motor; // is this wheel attached to motor?
    public bool steering; // does this wheel apply steer angle?
}