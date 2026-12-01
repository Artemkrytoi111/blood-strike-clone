// Барьер Ethan: односторонний щит, который можно расстрелять.
// Канон: 400 HP, 30 секунд, блокирует пули, НЕ блокирует гранаты
// (гранат в Фазе 1 нет). PROPOSED: кулдаун 45 сек.
using UnityEngine;

namespace BloodStrikeClone.Strikers
{
    public class ProtectionMatrixAbility : AbilityBase
    {
        private StrikerData _data;
        private Barrier _activeBarrier;

        public void Initialize(GameObject owner, StrikerData data)
        {
            _data = data;
            base.Initialize(owner, data.activeCooldownSeconds);
        }

        public override bool TryActivate()
        {
            if (_data == null || Owner == null)
            {
                return false;
            }

            if (!IsReady)
            {
                return false;
            }

            if (_activeBarrier != null)
            {
                return false;
            }

            if (!StartCooldown())
            {
                return false;
            }

            SpawnBarrier();
            return true;
        }

        private void SpawnBarrier()
        {
            Vector3 position = Owner.transform.position + Owner.transform.forward * 2f;
            position.y = Owner.transform.position.y + _data.barrierHeight / 2f;

            GameObject barrierObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrierObject.name = "ProtectionMatrixBarrier";
            barrierObject.transform.position = position;
            barrierObject.transform.rotation = Owner.transform.rotation;
            barrierObject.transform.localScale = new Vector3(_data.barrierWidth, _data.barrierHeight, 0.2f);

            Renderer renderer = barrierObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Standard"));
                material.color = new Color(0.2f, 0.6f, 1f, 0.4f);
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
                renderer.material = material;
            }

            _activeBarrier = barrierObject.AddComponent<Barrier>();
            _activeBarrier.Initialize(_data.barrierHealth, _data.barrierDurationSeconds);
            _activeBarrier.OnDestroyed += () => _activeBarrier = null;
        }
    }
}
