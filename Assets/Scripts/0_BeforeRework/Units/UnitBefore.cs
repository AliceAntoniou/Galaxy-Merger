using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody2D))]
public class UnitBefore : ATeamBefore, IDamageable
{
    public NetworkVariable<Vector3> netpos = new NetworkVariable<Vector3>();
    [SerializeField] protected float detectionRange;
    protected Transform target;
    [SerializeField] protected float acceleration;
    [SerializeField] protected float maxSpeed;
    [SerializeField] protected int hp;
    [SerializeField] protected int damage;
    protected float currentMoveSpeed;

    void Start()
    {
        if (!blackhole)
        {
            Debug.LogWarning("Missing blackhole");
        }
        target = blackhole.GetEnemyBlackHole().transform;
    }

    protected void DetectTarget()
    {
        LayerMask mask = blackhole.GetEnemyBlackHole().GetMask();

        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, detectionRange, mask);

        if (cols.Length == 0)
        {
            target = blackhole.GetEnemyBlackHole().transform;
            return;
        }
        if (target == null)
        {
            target = blackhole.GetEnemyBlackHole().transform;
        }
        foreach (Collider2D col in cols)
        {
            Vector3 point = col.ClosestPoint(transform.position);
            if (Vector3.Distance(transform.position, point) < Vector3.Distance(transform.position, target.position))
            {
                target = col.transform;
            }
        }
    }
    public void OnStateChanged(Vector3 previous, Vector3 current)
    {
        if (netpos.Value != previous)
        {
            transform.position = netpos.Value;
        }
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        currentMoveSpeed -= dmg;
        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void HealHp(int heal)
    {
        hp += heal;
    }
    public int GetHp()
    {
        return hp;
    }

    public bool IsPlayer()
    {
        throw new System.NotImplementedException();
    }
}
