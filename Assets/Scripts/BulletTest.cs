using UnityEngine;
using System.Collections;

public class BulletTest : MonoBehaviour {

	// Use this for initialization
	void Start () {
        speed = 15;
        delay = 0.07f;
	}
    public Rigidbody projectile;
    float speed;
    float delay;

	// Update is called once per frame
	void Update () {
        if (Input.GetMouseButton(0))
        {
            transform.Find("Spawn").gameObject.GetComponent<FireBullet>().ShootProjectile(projectile, speed, delay);
        }
	}
}
