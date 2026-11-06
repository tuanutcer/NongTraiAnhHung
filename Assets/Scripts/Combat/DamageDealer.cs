using UnityEngine;

namespace NongTraiAnhHung.Combat
{
    /// <summary>
    /// Tính và áp sát thương giữa 2 bên (mục 11: Combat/DamageDealer.cs).
    /// Công thức tối giản cho quy mô đồ án: sát thương thực = max(1, Atk - Def).
    /// </summary>
    public static class DamageDealer
    {
        public static float ComputeDamage(float attackerDamage, float defenderDefense)
        {
            return Mathf.Max(1f, attackerDamage - defenderDefense);
        }

        public static void ApplyAttack(float attackerDamage, float defenderDefense, Health target)
        {
            if (target == null || target.IsDead) return;
            float dmg = ComputeDamage(attackerDamage, defenderDefense);
            target.TakeDamage(dmg);
        }
    }
}
