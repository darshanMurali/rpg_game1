using UnityEngine;
using Game.Player;

namespace Game.Flame
{
    /// <summary>
    /// Refills the player's flame energy while they stand inside its trigger radius
    /// and registers this campfire as the player's respawn checkpoint.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Campfire : MonoBehaviour
    {
        [SerializeField] private Vector2 respawnOffset = new Vector2(0f, -1f);

        private PlayerFlameEnergy playerInZone;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerFlameEnergy flame = other.GetComponent<PlayerFlameEnergy>() ?? other.GetComponentInParent<PlayerFlameEnergy>();
            if (flame != null && flame != playerInZone)
            {
                playerInZone = flame;
                playerInZone.EnterCampfireZone();

                PlayerHealth health = flame.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.SetRespawnPoint(transform.position + (Vector3)respawnOffset);
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (playerInZone == null) return;

            PlayerFlameEnergy flame = other.GetComponent<PlayerFlameEnergy>() ?? other.GetComponentInParent<PlayerFlameEnergy>();
            if (flame == playerInZone)
            {
                playerInZone.ExitCampfireZone();
                playerInZone = null;
            }
        }

        private void OnDisable()
        {
            if (playerInZone != null)
            {
                playerInZone.ExitCampfireZone();
                playerInZone = null;
            }
        }
    }
}
