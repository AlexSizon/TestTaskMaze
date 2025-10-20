using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class PlayerDistanceTracker : MonoBehaviour
    {
        [Header("References")] [SerializeField]
        private Transform player;

        [SerializeField] private TMP_Text distanceText;

        [Header("Display")] [SerializeField] private string prefix = "Distance: ";
        [SerializeField] private string unit = " m";
        [SerializeField] private int decimals = 1;

        private Vector3 _lastPosition;
        private float _distanceTravelled;


        private void Update()
        {
            if (player == null) return;

            Vector3 pos = player.position;
            float delta = Vector3.Distance(pos, _lastPosition);

            if (delta > 0.0001f)
            {
                _distanceTravelled += delta;
                _lastPosition = pos;
                UpdateUI();
            }
        }

        public void SetPlayer(Transform player)
        {
            this.player = player;
            ResetDistance();
        }

        private void UpdateUI()
        {
            if (distanceText == null) return;

            distanceText.text = prefix + _distanceTravelled.ToString($"F{decimals}") + unit;
        }

        public void ResetDistance()
        {
            _distanceTravelled = 0f;
            if (player != null) _lastPosition = player.position;
            UpdateUI();
            Debug.Log("[PlayerDistanceTracker] Distance reset.");
        }

        public float GetDistance() => _distanceTravelled;
    }
}