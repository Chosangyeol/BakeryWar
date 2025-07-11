using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    // 생성할 투사체 프리팹 (예: 회전하며 날아가는 칼, 수리검 등)
    public GameObject projectilePrefab;

    // 투사체가 생성될 위치 (예: 캐릭터 손 위치, 몸 앞 등)
    public Transform spawnPoint;

    /// <summary>
    /// 애니메이션 이벤트를 통해 호출되는 함수
    /// 6프레임쯤에 실행되도록 애니메이션 타임라인에 이벤트로 등록해줘야 함
    /// </summary>
    public void SpawnProjectile()
    {
        // 지정한 위치에 투사체 프리팹을 생성 (회전, 이동, 작아짐은 프리팹 안에 있는 스크립트가 처리함)
        Instantiate(projectilePrefab, spawnPoint.position, Quaternion.identity);
    }
}
