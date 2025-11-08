using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class InventoryScript : MonoBehaviour {
    // Use this for initialization
	void Start () {
        _items = new ArrayList();
	}

    ArrayList _items;

    // This function returns true if the object was taken else false
    public bool TryTakeItem(GameObject obj)
    {
        _items.Add(obj);
        return true;
    }
}
