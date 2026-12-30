using UnityEngine;

namespace BeyondEarth.Spaceship
{
    /// <summary>
    /// Marks the astronaut spawn position and facing direction inside SpaceshipInterior
    /// for STEP 05 first-person controller integration.
    /// </summary>
    public class PlayerSpawnPoint : MonoBehaviour
    {
        [SerializeField] private string _spawnLabel = "Bridge_Entry_Spawn";

        public string SpawnLabel => _spawnLabel;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.85f, 1f, 0.85f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.9f, 0.35f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1.8f);
            Gizmos.color = new Color(1f, 0.55f, 0.15f, 0.95f);
            Gizmos.DrawRay(transform.position + Vector3.up * 1.4f, transform.forward * 1.2f);
        }
    }
}
