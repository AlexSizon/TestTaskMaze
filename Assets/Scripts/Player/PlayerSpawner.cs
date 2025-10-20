using UnityEngine;

namespace Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;

        public GameObject SpawnPlayer(Vector2 position)
        {
            return Instantiate(playerPrefab, position, Quaternion.identity);
        }
    }
}