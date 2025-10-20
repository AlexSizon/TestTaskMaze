using System;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public sealed class PlayerController2D : MonoBehaviour
    {
        [Header("Move")] [SerializeField] private float moveSpeed = 4.5f; 
        [SerializeField] private float acceleration = 20f; 
        [SerializeField] private bool faceMoveDirection = true;

        private Rigidbody2D _rb;
        private Vector2 _input; 
        private Vector2 _planarVelocity; 
        private PlayerHud playerHud;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f; // top-down
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        private void Start()
        {
            Camera.main.GetComponent<Camera2DFollower>().SetTarget(this.transform);
        }

        private void Update()
        {
            float ix = Input.GetAxisRaw("Horizontal");
            float iy = Input.GetAxisRaw("Vertical");
            _input = new Vector2(ix, iy);
            if (_input.sqrMagnitude > 1f) _input.Normalize();
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            
            Vector2 desired = _input * moveSpeed;
            _planarVelocity = Vector2.MoveTowards(_planarVelocity, desired, acceleration * dt);
            
            Vector2 newPos = _rb.position + _planarVelocity * dt;
            _rb.MovePosition(newPos);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var resultData = new ResultData();
            playerHud.GetStopwatchUI().StopTimer();
            resultData.Time = playerHud.GetStopwatchUI().GetStopwatchData();
            UIMenusHolder.Instance.FinishGame(resultData);
        }

        public void SetPlayerHud(PlayerHud playerHud)
        {
            this.playerHud = playerHud;
        }
    }
}