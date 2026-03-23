using UnityEngine;

public class EnemyReaction : MonoBehaviour
{
    public Transform player;      // 플레이어 오브젝트 연결
    public float maxDistance = 7f; // 시야 거리 제한
    public float viewAngle = 45f;   // 시야각 (정면 기준 좌우 45도)

    void Update()
    {
        if (player == null) return;

        // 1. 거리 계산
        float distance = Vector3.Distance(transform.position, player.position);

        // 2. 각도 계산 (내적 원리)
        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        // 3. 조건 체크 (거리 안쪽 AND 시야각 안쪽)
        if (distance <= maxDistance && angle <= viewAngle)
        {
            // 발견하면 크기 2배
            transform.localScale = Vector3.one * 2;
        }
        else
        {
            // 놓치면 원래 크기
            transform.localScale = Vector3.one;
        }
    }

    // 시야 범위를 시각적으로 확인 (에디터 전용)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
        Vector3 leftDir = Quaternion.Euler(0, -viewAngle, 0) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0, viewAngle, 0) * transform.forward;
        Gizmos.DrawRay(transform.position, leftDir * maxDistance);
        Gizmos.DrawRay(transform.position, rightDir * maxDistance);
    }
}