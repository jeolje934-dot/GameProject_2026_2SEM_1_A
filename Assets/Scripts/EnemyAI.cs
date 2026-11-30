using UnityEngine;
using System.Collections;
using System.Runtime.CompilerServices;

public class EnemyAI : MonoBehaviour
{
    // 대상 감지 
    [SerializeField] private PlayerHealth playerHealth;  //플레이어 체력

    [SerializeField] private float detectRange = 6.0f;  //감지 범위 

    private Vector3 OffsetToPlayer()  //플레이어까지의 수평 방향을 계산 
    {
        Vector3 Offset = playerHealth.transform.position - transform.position;
        Offset.y = 0;
        return Offset;

    }

    //정지 거리와 속도 

    [SerializeField] private float attackRange = 1.5f;   //공격 범위 

    [SerializeField] private float moveSpeed = 2.0f;     //이동 속도

    // 공격 관련된 변수
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float windUpTime = 0f;
    [SerializeField] private float attackRecovery = 0.4f;
    [SerializeField] private float attackCooldonw = 1.0f;

    bool isAttacking = false;

    [SerializeField] private Animator animator;
    private string currentMotion;

    [SerializeField] private float hitDuration = 0.35f;
    
    public void ReactToHit()
    {
        if (!PlayMotion("GeHit", true)) return;

        StopAllCoroutines();
        StartCoroutine(HoldHitPose());

    }
    private IEnumerator HoldHitPose()
    {
        isAttacking = true;
        yield return new WaitForSeconds(hitDuration);
        isAttacking = false;

    }

    private bool PlayMotion(string motoin, bool restart = false)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;
        int state = Animator.StringToHash("Base Layer" + motoin);
        if (!animator.HasState(0, state)) return false;
        if (currentMotion == motoin && !restart) return true;

        animator.CrossFadeInFixedTime(state, 0.1f, 0, 0f);
        currentMotion = motoin;
        return true; 
    }
    public bool StopforDeath()
    {
        StopAllCoroutines();
        enabled = false;
        return PlayMotion("Death01");

    }




    private IEnumerator Attack()
    {
        isAttacking = true;

        PlayMotion("Attack02", true);



        Debug.Log("적 공격 준비", this);
        yield return new WaitForSeconds(windUpTime);

        if (playerHealth != null && !playerHealth.IsDead() && OffsetToPlayer().magnitude <= attackRange + 0.01f)
        {
            playerHealth.TakeDamage(attackDamage);
            Debug.Log("적 공격 명중", this);

        }
        else
        {
            Debug.Log("적 공격 빗나감", this);

        }
        yield return new WaitForSeconds(attackRecovery);
        PlayMotion("Idle", true);
        yield return new WaitForSeconds(attackCooldonw);

        isAttacking = false;

    }
    
    void Update()
    {
        if (isAttacking) return;
        if (playerHealth == null && playerHealth.IsDead())
        {
            PlayMotion("Idle01");
            return;
        }


        Vector3 offset = OffsetToPlayer();
        float distance = offset.magnitude; //플레이어와의 거리 계산



        if (distance > detectRange)
        {
            PlayMotion("Idle01");
            return;
        }

        if (distance > 0.01f) transform.rotation = Quaternion.LookRotation(offset);

        if (distance <= attackRange + 0.01f)
        {
            PlayMotion("Run01");

            Vector3 stopPoint = transform.position + offset.normalized * (distance - attackRange);

            transform.position = Vector3.MoveTowards(transform.position, stopPoint, moveSpeed * Time.deltaTime);
        }
        else
        {
            StartCoroutine(Attack());
        }
       
    }
}
