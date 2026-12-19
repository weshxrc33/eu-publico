// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSMainEggController : UIBaseController // TypeDefIndex: 15098
{

	// Fields
	private UINB2RESYSMainEggView m_View; // 0xB0
	private UINB2RESYSMainEggPathConfig m_PathConfig; // 0xB8
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xC0
	private Action m_OnEggClicked; // 0xC8
	private Action m_OnEggTriggered; // 0xD0
	private UINB2RESYSMainEggController.EState m_State; // 0xD8
	private bool m_Covered; // 0xDC
	private Transform m_ButterflyFx; // 0xE0
	private uint m_ButterflyFxTicket; // 0xE8
	private SkeletonAnimation m_ButterflySpine; // 0xF0
	private bool m_IsIdleAnimation; // 0xF8
	private Transform m_WayPoints; // 0x100
	private readonly List<Transform> m_Points; // 0x108
	private int m_PointIndex; // 0x110
	private float m_StayLeft; // 0x114
	private Vector3 m_SegmentFrom; // 0x118
	private Vector3 m_SegmentTo; // 0x124
	private float m_SegmentLength; // 0x130
	private float m_SegmentTraveled; // 0x134

	// Properties
	public Vector3 FlyTargetWorldPosition { get; }
	public bool IsFlyingToTarget { get; }

	// Methods

	// RVA: 0x18606C4 Offset: 0x18606C4 VA: 0x18606C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1860770 Offset: 0x1860770 VA: 0x1860770 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1860B98 Offset: 0x1860B98 VA: 0x1860B98 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1860C44 Offset: 0x1860C44 VA: 0x1860C44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1860CF0 Offset: 0x1860CF0 VA: 0x1860CF0
	public void StartEgg(Action onEggClicked, Action onEggArrived) { }

	// RVA: 0x186101C Offset: 0x186101C VA: 0x186101C
	public void SetCovered(bool covered) { }

	// RVA: 0x1861488 Offset: 0x1861488 VA: 0x1861488
	public Vector3 get_FlyTargetWorldPosition() { }

	// RVA: 0x18614FC Offset: 0x18614FC VA: 0x18614FC
	public bool get_IsFlyingToTarget() { }

	// RVA: 0x1860B38 Offset: 0x1860B38 VA: 0x1860B38
	public void StopEgg() { }

	// RVA: 0x186163C Offset: 0x186163C VA: 0x186163C
	private void OnButterflyClick() { }

	// RVA: 0x1861AB0 Offset: 0x1861AB0 VA: 0x1861AB0
	private void OnFlyToTargetFinished() { }

	// RVA: 0x1860E14 Offset: 0x1860E14 VA: 0x1860E14
	private void CreateButterflyFx() { }

	// RVA: 0x1861B30 Offset: 0x1861B30 VA: 0x1861B30
	private void OnButterflyFxLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x1862158 Offset: 0x1862158 VA: 0x1862158
	private void DestroyButterflyFx() { }

	// RVA: 0x186155C Offset: 0x186155C VA: 0x186155C
	private void HideAllVisuals() { }

	// RVA: 0x18622AC Offset: 0x18622AC VA: 0x18622AC
	private void Update() { }

	// RVA: 0x1861F00 Offset: 0x1861F00 VA: 0x1861F00
	private void BeginPath() { }

	// RVA: 0x1862888 Offset: 0x1862888 VA: 0x1862888
	private void RefreshPoints() { }

	// RVA: 0x1862D44 Offset: 0x1862D44 VA: 0x1862D44
	private void OnReachPoint() { }

	// RVA: 0x1862A28 Offset: 0x1862A28 VA: 0x1862A28
	private void EnterStay(float duration) { }

	// RVA: 0x18624EC Offset: 0x18624EC VA: 0x18624EC
	private void UpdateStay(float deltaTime) { }

	// RVA: 0x186301C Offset: 0x186301C VA: 0x186301C
	private void BeginNextSegment() { }

	// RVA: 0x186240C Offset: 0x186240C VA: 0x186240C
	private void AdvancePath(float distance) { }

	// RVA: 0x186194C Offset: 0x186194C VA: 0x186194C
	private void BeginSegment(Vector3 to) { }

	// RVA: 0x1862594 Offset: 0x1862594 VA: 0x1862594
	private bool AdvanceSegment(float distance) { }

	// RVA: 0x1862AA4 Offset: 0x1862AA4 VA: 0x1862AA4
	private Vector3 GetPointPosition(int index) { }

	// RVA: 0x1861890 Offset: 0x1861890 VA: 0x1861890
	private Vector3 ToFlyLocalPosition(Vector3 worldPosition) { }

	// RVA: 0x1862BE0 Offset: 0x1862BE0 VA: 0x1862BE0
	private void FaceDirection(Vector3 localDirection) { }

	// RVA: 0x1862B58 Offset: 0x1862B58 VA: 0x1862B58
	private void FaceAngle(float angle) { }

	// RVA: 0x18627D4 Offset: 0x18627D4 VA: 0x18627D4
	private void SyncButtonToButterfly() { }

	// RVA: 0x1861234 Offset: 0x1861234 VA: 0x1861234
	private void PlayAnimation(bool isIdle) { }

	// RVA: 0x18626A0 Offset: 0x18626A0 VA: 0x18626A0
	private void UpdateAnimationTimeScale() { }

	// RVA: 0x18630C8 Offset: 0x18630C8 VA: 0x18630C8
	public void .ctor() { }

	// RVA: 0x1863180 Offset: 0x1863180 VA: 0x1863180
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1863188 Offset: 0x1863188 VA: 0x1863188
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1863190 Offset: 0x1863190 VA: 0x1863190
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 15097
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSMainEggController.EState Hidden = 0;
	public const UINB2RESYSMainEggController.EState Flying = 1;
	public const UINB2RESYSMainEggController.EState Staying = 2;
	public const UINB2RESYSMainEggController.EState FlyingToTarget = 3;
	public const UINB2RESYSMainEggController.EState Triggered = 4;
}
