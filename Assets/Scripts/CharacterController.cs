
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.Searcher.SearcherWindow.Alignment;
namespace WildBall.Inputs
{
    [RequireComponent(typeof(Rigidbody))]
    public class CharacterController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform; // камера, за которой синхронизируемся
        private Rigidbody playerRigitBody;
        [SerializeField, Range(0, 20)] private float jumpForce = 5f; // сила прыжка
        [SerializeField, Range(0, 100)] private float sceedPlayer = 2f;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpHeight = 2f; // высота прыжка
        private Vector3 moveDirection;
        private Vector3 moveVect;
        float horizontal;
        float vertical;
        float jump;
        private bool isGrounded = true; // проверка на землю
        void Awake()
        {
            playerRigitBody = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void Update()
        {

            horizontal = Input.GetAxis(GlobalStringVars.HORIZONTAL_AXIS);
            vertical = Input.GetAxis(GlobalStringVars.VERTICAL_AXIS);
            jump = Input.GetAxis(GlobalStringVars.JUMP_BUTTON);

            // Берём направления камеры по XZ (без учёта наклона вверх/вниз)
            Vector3 camForward = cameraTransform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = cameraTransform.right;
            camRight.y = 0f;
            camRight.Normalize();

            // Движение относительно камеры
            moveVect = (camForward * vertical + camRight * horizontal).normalized;
            moveDirection = new Vector3(horizontal, 0, vertical).normalized * moveSpeed;
            if (Input.GetButtonDown(GlobalStringVars.JUMP_BUTTON) && isGrounded)
            {
                Jump();
            }
        }

        private void FixedUpdate()
        {
            MoveCharacter();
        }

        private void MoveCharacter()
        {
            Vector3 targetVelocity = moveVect * sceedPlayer;
            targetVelocity.y = playerRigitBody.linearVelocity.y; // сохраняем вертикальную скорость
            playerRigitBody.linearVelocity = Vector3.Lerp(playerRigitBody.linearVelocity, targetVelocity, Time.fixedDeltaTime * 10f);
        }

        private void Jump()
        {
            // Не трогаем X/Z
            playerRigitBody.linearVelocity = new Vector3(playerRigitBody.linearVelocity.x, Mathf.Sqrt(2 * jumpHeight * Physics.gravity.y * -1), playerRigitBody.linearVelocity.z);
            playerRigitBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Когда касаемся чего-то снизу — считаем что на земле
            if (collision.contacts[0].normal.y > 0.5f)
            {
                isGrounded = true;
            }
        }

#if UNITY_EDITOR
        [ContextMenu("reset value")]
        private void ResetValue()
        {
            sceedPlayer = 2f;
        }
#endif
    }
}
