// Отдача: накапливает кик выстрелов, плавно возвращает к нулю.
// Оффсеты читает PlayerController и добавляет к обзору камеры.
// Паттерн — детерминированный (RecoilPattern), спрей контролируется мышью.
using UnityEngine;

namespace BloodStrikeClone.Weapons
{
    public class RecoilController : MonoBehaviour
    {
        public float recoverySpeed = 6f;

        public float PitchOffset { get; private set; }
        public float YawOffset { get; private set; }

        public void AddRecoil(float pitch, float yaw)
        {
            PitchOffset += pitch;
            YawOffset += yaw;
        }

        private void Update()
        {
            PitchOffset = Mathf.MoveTowards(PitchOffset, 0f, recoverySpeed * Time.deltaTime);
            YawOffset = Mathf.MoveTowards(YawOffset, 0f, recoverySpeed * Time.deltaTime);
        }
    }
}
