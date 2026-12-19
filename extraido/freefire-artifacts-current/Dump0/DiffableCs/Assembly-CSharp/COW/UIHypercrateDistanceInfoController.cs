// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHypercrateDistanceInfoController : UIBaseController // TypeDefIndex: 22320
{

	// Fields
	private UIHypercrateDistanceInfoView m_View; // 0xB0
	private LevelObjectHypercrate m_Hypercrate; // 0xB8
	private FollowCamera m_FollowCamera; // 0xC0
	protected Camera m_FollowCameraComponent; // 0xC8
	private StringBuilder m_Builder; // 0xD0
	private uint m_VFXHolder; // 0xD8
	private const float DeltaHeight = 3;

	// Methods

	// RVA: 0x3A34558 Offset: 0x3A34558 VA: 0x3A34558
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A34604 Offset: 0x3A34604 VA: 0x3A34604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A348FC Offset: 0x3A348FC VA: 0x3A348FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3A349CC Offset: 0x3A349CC VA: 0x3A349CC
	public void SetData(LevelObjectHypercrate hypercrate) { }

	// RVA: 0x3A34B3C Offset: 0x3A34B3C VA: 0x3A34B3C
	public void UpdateDistance() { }

	// RVA: 0x3A34F44 Offset: 0x3A34F44 VA: 0x3A34F44
	public void Update() { }

	// RVA: 0x3A35414 Offset: 0x3A35414 VA: 0x3A35414
	private void LateUpdate() { }

	// RVA: 0x3A35038 Offset: 0x3A35038 VA: 0x3A35038
	private void UpdateNamePosition(Transform trans, Vector3 position) { }

	// RVA: 0x3A35514 Offset: 0x3A35514 VA: 0x3A35514
	public void .ctor() { }

	// RVA: 0x3A3559C Offset: 0x3A3559C VA: 0x3A3559C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A355A4 Offset: 0x3A355A4 VA: 0x3A355A4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
