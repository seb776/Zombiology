using UnityEngine;
using System.Collections;

public class EnterCar : MonoBehaviour {
    public CarScript car;
    private GameObject player;
	// Use this for initialization
	void Start () {
        player = null;
	}
	
	// Update is called once per frame
	void Update () {
        if (player != null)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                car.EnterCar(player);
                player = null;
            }
        }
	}

    public void OnGUI()
    {
        if (player != null)
        {
            GUI.Label(new Rect(Screen.width / 2, Screen.height / 2, 150, 50), new GUIContent("Press F to Enter"));
        }
    }

    public void OnTriggerExit(Collider obj)
    {
        if (obj.gameObject.name.Equals("player"))
        {
            player = null;
        }
    }

    public void OnTriggerEnter(Collider obj)
    {
        if (obj.gameObject.name.Equals("player"))
        {
            player = obj.gameObject;
        }
    }
}
