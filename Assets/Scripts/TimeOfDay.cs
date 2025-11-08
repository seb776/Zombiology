using UnityEngine;
using System.Collections;

public class TimeOfDay : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        GetComponent<Light>().transform.Rotate(5.0f * Time.deltaTime, 0.0f, 0.0f);
	}
}
