using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public bool withinAttackRange;
    public float timeBetweenAttacks = 2f;
    public float attackCoolDown = 0f;
    stats myStats;

    public GameObject target;

    EnemyLocomotion locomotion;
    void Start()
    {
        locomotion = GetComponent<EnemyLocomotion>();
        myStats = GetComponent<stats>();
    }

    void Update()
    {
        attackCheck();
        checkIfTargetIsVaild();

        if(target != null)locomotion.setTarget(target);
    }

    void attackCheck()
    {
        if (attackCoolDown <= 0 && withinAttackRange && target != null)
        {
            locomotion.attackAnimation();
            attackCoolDown = timeBetweenAttacks;

            stats targetStats = target.GetComponent<stats>();
            if (targetStats != null)
            {
                targetStats.takeDamage(myStats.damage);
            }


        }
        else if (attackCoolDown > 0) attackCoolDown -= Time.deltaTime;
    }

    void checkIfTargetIsVaild()
    {
        if (target == null)
        {
            locomotion.nullifyTarget();
            locomotion.setTarget(gameObject);
        }

    }
}
