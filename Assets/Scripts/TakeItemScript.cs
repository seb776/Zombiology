using UnityEngine;
using System.Collections;

public class TakeItemScript : MonoBehaviour {
    public Sprite ItemSprite
    {
        get
        {
            return this.gameObject.transform.FindChild("Icon").GetComponent<SpriteRenderer>().sprite;
        }
        set
        {
            this.gameObject.transform.FindChild("Icon").GetComponent<SpriteRenderer>().sprite = value;
        }
    }
    public string ItemName = "Life";

    private GameObject player = null;

	// Use this for initialization
	void Start () {
	}

    void OnGUI()
    {
        if (player)
        {
            GUI.Label(new Rect(Screen.width / 2.0f, Screen.height / 2.0f, 150.0f, 150.0f), "Press F to take \"" + "Life" + "\"");
        }
    }

    void OnTriggerEnter(Collider obj)
    {
        if (obj.gameObject.name.Equals("player"))
        {
            player = obj.gameObject;
        }
    }

    void OnTriggerExit(Collider obj)
    {
        if (obj.gameObject.name.Equals("player"))
        {
            player = null;
        }
    }

	// Update is called once per frame
	void Update () {
        if (player && Input.GetKeyDown("f"))
        {
            if (player.GetComponent<InventoryScript>().TryTakeItem(this.gameObject.transform.parent.gameObject))
                ;
            player.GetComponent<LifeSystem>().Life += 20;
            this.gameObject.SetActive(false);
        }
	}
}
