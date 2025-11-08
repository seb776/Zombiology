using UnityEngine;
using System.Collections;

public class FireBullet : MonoBehaviour {
    Vector3 movement;
	// Use this for initialization
	void Start () {
        movement = new Vector3(0.0f, 0.0f, 10);
        lastShot = 0.0f;
	}
	
	// Update is called once per frame
	void Update () {
	}

    float lastShot;

    public void ShootProjectile(Rigidbody bullet, float speed, float delay)
    {
        lastShot += Time.deltaTime;

        if (lastShot > delay)
        {
            Rigidbody clone = Instantiate(bullet, transform.position, transform.rotation) as Rigidbody;
            clone.velocity = transform.TransformDirection(0.0f, 0.0f, speed);
            Destroy(clone, 5.0f);
            lastShot = 0.0f;
        }
    }
}
