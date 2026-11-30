using GLTFast.Schema;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;


public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float deathDuration = 1f;

    [SerializeField] private int maxHealth = 30;  //초기 최대 최력

    [SerializeField] private int currentHealth; //현재 남아 있는 체력

    //아이템 드롭 관련 변수 추가 
    [SerializeField] private GameObject dropItemPrefabs;

    [SerializeField] private Vector3 drop0ffest = new Vector3(0f, 0.5f, 0f);

    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;

    }
    public void TakeDamage(int damage)   //외부에서 피해를 전달 받는 함수 
    {

        if (isDead) return;  //중복 사망 방지 처리 추가 

        currentHealth -= damage;
        Debug.Log(name + "남은 체력" + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
        else
        {
            EnemyAI enemyAI = GetComponent<EnemyAI>();
            if (enemyAI != null) enemyAI.ReactToHit();

        }
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private IEnumerator Die() // 사망 시 드롭 아이템을 생성 한다 
    {
        isDead = true;

        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null && enemyAI.StopforDeath())
        {
            yield return new WaitForSeconds(deathDuration);

        }

        if (dropItemPrefabs != null)
        {
            Instantiate(dropItemPrefabs, transform.position + drop0ffest, Quaternion.identity);
        }

        Destroy(gameObject);

    }
    
} 

