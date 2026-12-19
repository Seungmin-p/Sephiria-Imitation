using UnityEngine;

public sealed class AgmaProjectionSwordEffect : ArtifactSpecialEffect
{
    [Header("이동 값")]
    [SerializeField] private float followOffsetStrength = 0.1f;
    [SerializeField] private float followSmoothTime = 0.1f;
    [SerializeField] private float maxOffsetDistance = 0.2f;

    private Transform ownerTransform;
    private Vector3 previousOwnerPosition;
    private Vector3 currentLocalOffset;
    private Vector3 localOffsetVelocity;

    private void OnEnable()
    {
        ownerTransform = transform.parent;

        if (ownerTransform != null)
            previousOwnerPosition = ownerTransform.position;

        currentLocalOffset = Vector3.zero;
        localOffsetVelocity = Vector3.zero;
        transform.localPosition = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (ownerTransform == null) return;

        //직전 프레임과 이번 프레임의 위치 차이 확보
        Vector3 ownerDelta = ownerTransform.position - previousOwnerPosition;
        previousOwnerPosition = ownerTransform.position;

        //초당 이동속도를 기준으로, 떨어질 최대 거리 안에서 떨어질 정도 확보
        Vector3 targetOffset = Time.deltaTime > 0f ? -ownerDelta / Time.deltaTime * followOffsetStrength : Vector3.zero;
        targetOffset = Vector3.ClampMagnitude(targetOffset, maxOffsetDistance);

        //보간처리 하면서 원래 위치(플레이어 위치)로 이동
        currentLocalOffset = Vector3.SmoothDamp(currentLocalOffset, targetOffset, ref localOffsetVelocity, followSmoothTime);
        transform.localPosition = currentLocalOffset;
    }
}