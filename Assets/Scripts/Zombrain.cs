using UnityEngine;
using System.Collections;
using System.Timers;

public class Zombrain : MonoBehaviour {
    GameObject player;
    float zombieRange;
    float zombieSpeed;
    public float AttackSpeed; // hit interval in seconds
    float elapsedHitTime;
    public int AttackPoint;
    private float elapsedTimeMove;
    // Use this for initialization
	void Start () {
        player = GameObject.Find("player");
        zombieRange = 10.0f;
        zombieSpeed = 1.2f;
        AttackSpeed = .5f;
        elapsedHitTime = .0f;
        AttackPoint = 1;
        elapsedTimeMove = 0.0f;
	}
    public GameObject bloodFX;
    void OnTriggerEnter(Collider smash) {
        if (smash.gameObject.name.Equals("Bullet5mm(Clone)"))
        {
            Destroy(smash.gameObject);
            this.GetComponent<LifeSystem>().TakeDamage(10);
            var particle = Instantiate(bloodFX, smash.transform.position, smash.transform.rotation) as GameObject;
            particle.GetComponent<ParticleSystem>().enableEmission = true;
            //bloodFX
        }

        var vehicleBox = smash.transform.Find("Vehicle");
        if (vehicleBox != null)
        {
            this.Die();
            var wheels = vehicleBox.transform.parent.transform.parent.Find("Wheels");
            var cs = wheels.GetComponent<CarScript>();
            cs.AddBlood();
        }
    }

    public void Die()
    {
        var particle = Instantiate(bloodFX, this.transform.position, this.transform.rotation) as GameObject;
        particle.GetComponent<ParticleSystem>().enableEmission = true;
        Destroy(this.GetComponent<LifeSystem>());
        Destroy(this.GetComponent<Zombrain>());
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.GetComponent<CapsuleCollider>());
        Destroy(this.GetComponent<CharacterController>());
    }
    bool alive = true;
	// Update is called once per frame
    void Update()
    {
        if (alive)
        {
            if (this.GetComponent<LifeSystem>().Life < 0)
            {
                this.Die();
                alive = false;
            }
            Vector3 direction = new Vector3();
            var moveDir = transform.TransformDirection(new Vector3(0, 0, 1));
            float radPerSec = 1.5f + (Random.value - 0.5f) * 3.0f;

            if (player.activeInHierarchy)
            {
                float distTarget = Vector3.Distance(player.transform.position, transform.position);
                if (distTarget < 0.9f)
                {
                    elapsedHitTime += Time.deltaTime;
                    if (elapsedHitTime > AttackSpeed)
                    {
                        player.GetComponent<LifeSystem>().TakeDamage(AttackPoint);
                        elapsedHitTime = 0;
                    }
                }
                else if (distTarget < zombieRange)
                {
                    var plannedVec = player.transform.position;
                    plannedVec.y = transform.position.y; // for the zombie position to stay the same


                    direction = Vector3.RotateTowards(moveDir, -transform.position + plannedVec, radPerSec * Time.deltaTime, 0.0f);

                }
                else
                {
                    elapsedTimeMove += Time.deltaTime;
                    if (elapsedTimeMove > 0.2f)
                    {
                        direction = Vector3.RotateTowards(moveDir, -transform.position + new Vector3((Random.value - 0.5f) * 10, transform.position.y, (Random.value - 0.5f) * 10), radPerSec * Time.deltaTime, 0.0f);
                        elapsedTimeMove = 0.0f;
                    }
                    else
                        direction = moveDir;
                }
            }
            else
            {
                elapsedTimeMove += Time.deltaTime;
                if (elapsedTimeMove > 0.2f)
                {
                    direction = Vector3.RotateTowards(moveDir, -transform.position + new Vector3((Random.value - 0.5f) * 10, transform.position.y, (Random.value - 0.5f) * 10), radPerSec * Time.deltaTime, 0.0f);
                    elapsedTimeMove = 0.0f;
                }
                else
                    direction = moveDir;
            }
            transform.LookAt(transform.position + direction);
            moveDir.y -= 20.0f * Time.deltaTime;
            this.GetComponent<CharacterController>().Move(moveDir * Time.deltaTime * 3.0f);
        }
    }
}
