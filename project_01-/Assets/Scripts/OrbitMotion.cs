using UnityEngine;

public class OrbitMotion : MonoBehaviour
{
    public Transform centerObject;
    public float radius = 5f;
    public float speed = 1f;

    private float angle;

    void Update()
    {
        if (centerObject == null) return;

        // 각도 업데이트
        angle += speed * Time.deltaTime;

        // 원형 궤도 좌표 계산 (로컬 기준)
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // 중심 오브젝트의 현재 위치에 계산된 오프셋을 더함
        // 이렇게 하면 중심점이 이동해도 정확히 그 주변을 돕니다.
        Vector3 orbitOffset = new Vector3(x, 0, z);
        transform.position = centerObject.position + orbitOffset;
    }
    void Start()
    {
        // 시작할 때 각도를 랜덤하게 설정하여 일렬로 서는 것을 방지
        angle = Random.Range(0f, Mathf.PI * 2);
    }
}

   
        
    
 