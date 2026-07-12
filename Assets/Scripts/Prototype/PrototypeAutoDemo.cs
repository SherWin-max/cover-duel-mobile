using System.Collections;
using CoverDuel.Combat;
using UnityEngine;

namespace CoverDuel.Prototype
{
    /// <summary>
    /// Temporary prototype driver. It automatically runs the smallest combat loop
    /// so the scene can be validated without building UI or input first.
    /// </summary>
    public sealed class PrototypeAutoDemo : MonoBehaviour
    {
        [SerializeField] private CombatStateController stateController;
        [SerializeField] private WeaponShooter weaponShooter;
        [SerializeField, Min(0.1f)] private float delayBeforeAim = 1f;
        [SerializeField, Min(0.1f)] private float delayBeforeShot = 1f;
        [SerializeField, Min(0.1f)] private float delayBetweenRounds = 1.5f;
        [SerializeField, Min(1)] private int numberOfShots = 4;

        private IEnumerator Start()
        {
            if (stateController == null || weaponShooter == null)
            {
                Debug.LogError("PrototypeAutoDemo is missing required references.", this);
                yield break;
            }

            yield return new WaitForSeconds(delayBeforeAim);

            for (int shotIndex = 0; shotIndex < numberOfShots; shotIndex++)
            {
                if (!stateController.TryChangeState(CombatState.Aiming))
                {
                    Debug.LogError("Prototype demo could not enter Aiming state.", this);
                    yield break;
                }

                Debug.Log($"Prototype round {shotIndex + 1}: Aiming", this);
                yield return new WaitForSeconds(delayBeforeShot);

                if (!weaponShooter.TryShoot())
                {
                    Debug.LogError("Prototype demo shot failed.", this);
                    yield break;
                }

                Debug.Log($"Prototype round {shotIndex + 1}: Shot completed and returned to Hidden", this);
                yield return new WaitForSeconds(delayBetweenRounds);
            }

            Debug.Log("Prototype combat loop completed successfully.", this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            delayBeforeAim = Mathf.Max(0.1f, delayBeforeAim);
            delayBeforeShot = Mathf.Max(0.1f, delayBeforeShot);
            delayBetweenRounds = Mathf.Max(0.1f, delayBetweenRounds);
            numberOfShots = Mathf.Max(1, numberOfShots);
        }
#endif
    }
}
