using UnityEngine;

public interface IDamageable
{
    public void TakeDamage(int dmg);
    public void HealHp(int heal);
    public int GetHp();
    public bool IsPlayer();
}
