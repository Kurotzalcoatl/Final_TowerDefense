using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected EnemyData data;
    protected float currentHealth;
    protected Transform targetPoint;

    
    public void Setup(EnemyData enemyData, Transform target)
    {
        data = enemyData;
        currentHealth = data.maxHealth;
        targetPoint = target;
    }

    protected virtual void Update()
    {
        if (targetPoint == null) return;

        
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint.position,
            data.moveSpeed * Time.deltaTime
        );

        
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.2f)
        {
            OnReachGoal();
        }
    }

    public virtual void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void OnReachGoal()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeBaseDamage(data.damage);
        }
        Destroy(gameObject);
    }

    protected virtual void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnEnemyKilled();
        }
        Destroy(gameObject);
    }
}