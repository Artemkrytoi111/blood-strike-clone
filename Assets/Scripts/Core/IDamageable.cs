// Всё, что можно ранить выстрелом: игрок, бот, барьер Ethan.
namespace BloodStrikeClone.Core
{
    public interface IDamageable
    {
        bool IsDead { get; }
        void ApplyDamage(float damage);
    }
}
