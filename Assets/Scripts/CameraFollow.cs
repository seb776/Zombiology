using UnityEngine;
using System.Collections;

public class CameraFollow : MonoBehaviour {
    public GameObject obj;
    public GameObject mainCam;
    Vector2 lastPos;
	// Use this for initialization
	void Start () {
        obj = GameObject.Find("player");
        newPos = new Vector3();
        newPos.y = 7;
        lastPos = new Vector2(obj.transform.position.x, obj.transform.position.z);
        stepUp = 0.0f;
	}

    public void SetObjectToFollow(GameObject o)
    {
        obj = o;
    }

    Vector3 newPos;
    float stepUp;
	// Update is called once per frame
	void Update () {
        float speed = Vector2.Distance(lastPos, new Vector2(obj.transform.position.x, obj.transform.position.z)) / Time.deltaTime;
        
        lastPos.x = obj.transform.position.x;
        lastPos.y = obj.transform.position.z;
        newPos.x = obj.transform.position.x;
        newPos.z = obj.transform.position.z;
        if (Mathf.Abs(speed - stepUp) > 0.1f)
            stepUp += (speed - stepUp < 0.0f ? -1.0f : 1.0f) * 0.1f;
        newPos.y = 7.0f + stepUp / 1.0f;
        mainCam.transform.position = newPos;
	}
}
