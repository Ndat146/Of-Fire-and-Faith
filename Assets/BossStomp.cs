// using UnityEngine;
//
// public class BossStomp : StateMachineBehaviour
// {
//     public GameObject bulletPrefab;
//     public Transform shootPoint;
//
//     public int bulletCount = 16;
//     public float bulletSpeed = 5f;
//
//     public float fireInterval = 2f;
//     public int totalShots = 5;
//
//     private int shotCount = 0;
//     private float fireTimer = 0f;
//     private Animator animator;
//
//     private bool initialized = false;
//
//     public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
//     {
//         this.animator = animator;
//
//         var bossCtrl = animator.GetComponent<BossController>();
//         if (bossCtrl != null)
//         {
//             bulletPrefab = bossCtrl.bulletPrefab;
//             shootPoint = bossCtrl.shootPoint;
//         }
//
//         shotCount = 0;
//         fireTimer = 0f;
//         initialized = true;
//     }
//
//     public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
//     {
//         if (!initialized || bulletPrefab == null || shootPoint == null) return;
//
//         fireTimer += Time.deltaTime;
//
//         if (fireTimer >= fireInterval && shotCount < totalShots)
//         {
//             FireCircle();
//             fireTimer = 0f;
//             shotCount++;
//         }
//
//         // Sau khi bắn đủ 3 lần → quay về Idle
//         if (shotCount >= totalShots)
//         {
//             animator.SetTrigger("StompDone");
//             initialized = false; // Ngăn gọi lặp lại
//         }
//     }
//
//     private void FireCircle()
//     {
//         float angleStep = 360f / bulletCount;
//
//         for (int i = 0; i < bulletCount; i++)
//         {
//             float angle = i * angleStep * Mathf.Deg2Rad;
//             Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
//
//             GameObject bullet = GameObject.Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
//             bullet.GetComponent<Rigidbody2D>().linearVelocity = dir * bulletSpeed;
//         }
//
//         Debug.Log(" Boss Stomp - Bắn đạn vòng tròn lần " + (shotCount + 1));
//     }
// }
