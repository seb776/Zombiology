using UnityEngine;
using System.Collections;

public class LifeSystem : MonoBehaviour {
    public int Life;
	// Use this for initialization
	void Start () {
        Life = 100;
	}
	
	// Update is called once per frame
	void Update () {
	}

    public void TakeDamage(int count)
    {
        Life -= count;
        //if (Life <= 0)
        //{
        //    Destroy(this.transform.gameObject);
        //    int childrenCount = this.transform.childCount;
        //    for (int i = 0; i < childrenCount; ++i)
        //    {
        //        DestroyImmediate(this.transform.GetChild(i).gameObject);
        //    }
        //}
    }
}
