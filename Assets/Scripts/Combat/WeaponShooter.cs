using UnityEngine;

namespace CoverDuel.Combat
{
    public sealed class WeaponShooter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera aimCamera;
        [SerializeField] private CombatStateController stateController;

        [Header("Weapon")]
        [SerializeField, Min(1)] private int damage = 25;
        [SerializeField, Min(0.1f)] private float range = 100f;
        [SerializeField] private LayerMask hittableLayers = ~0;

        public bool TryShoot()
        {
            if (!ValidateReferences())
            {
                return false;
            }

            if (!stateController.IsInState(CombatState.Aiming))
            {
                Debug.LogWarning("Shoot request ignored because the combatant is not aiming.", this);
                return false;
            }

            if (!stateController.TryChangeState(CombatState.Shooting))
            {
                return false;
            }

            Ray ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, range, hittableLayers, QueryTriggerInteraction.Ignore))
            {
                IDamageable target = FindDamageable(hit.collider);
                target?.TakeDamage(damage);
                Debug.DrawLine(ray.origin, hit.point, Color.red, 1f);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * range, Color.yellow, 1f);
            }

            stateController.TryChangeState(CombatState.Hidden);
            return true;
        }

        private bool ValidateReferences()
        {
            if (aimCamera == null)
            {
                Debug.LogError("WeaponShooter requires an Aim Camera reference.", this);
                return false;
            }

            if (stateController == null)
            {
                Debug.LogError("WeaponShooter requires a CombatStateController reference.", this);
                return false;
            }

            return true;
        }

        private static IDamageable FindDamageable(Collider hitCollider)
        {
            MonoBehaviour[] behaviours = hitCollider.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is IDamageable damageable)
                {
                    return damageable;
                }
            }

            return null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            damage = Mathf.Max(1, damage);
            range = Mathf.Max(0.1f, range);
        }
#endif
    }
}
