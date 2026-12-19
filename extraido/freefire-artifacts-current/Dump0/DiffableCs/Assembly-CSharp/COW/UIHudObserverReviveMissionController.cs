// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudObserverReviveMissionController : UIBaseController // TypeDefIndex: 21743
{

	// Fields
	private UIHudObserverReviveMissionView m_View; // 0xB0
	private PBOCCFHCAPB m_ReviveMission; // 0xB8
	private float m_TickCount; // 0xC0
	private Queue<TweenPositionArcWithScaleAndAlpha> m_FlyObjectPool; // 0xC8
	private List<TweenPositionArcWithScaleAndAlpha> m_AllFlyObj; // 0xD0

	// Methods

	// RVA: 0x37725E4 Offset: 0x37725E4 VA: 0x37725E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3772690 Offset: 0x3772690 VA: 0x3772690 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3772954 Offset: 0x3772954 VA: 0x3772954
	private void Update() { }

	// RVA: 0x3772EA4 Offset: 0x3772EA4 VA: 0x3772EA4
	private void OnReviveMissionEnd(uint id, bool success) { }

	// RVA: 0x3772F78 Offset: 0x3772F78 VA: 0x3772F78
	private void OnReviveMissionBtnClick(GameObject go, bool pressed) { }

	// RVA: 0x3773008 Offset: 0x3773008 VA: 0x3773008
	public void SetViewData(PBOCCFHCAPB mission) { }

	// RVA: 0x37731EC Offset: 0x37731EC VA: 0x37731EC
	private UIHudInventoryTagController OpenInventoryTagFromPool(Transform transform) { }

	// RVA: 0x3772A40 Offset: 0x3772A40 VA: 0x3772A40
	public void PlayFly(float flySpeed) { }

	// RVA: 0x3773410 Offset: 0x3773410 VA: 0x3773410
	private void OnFlyObjEnd(TweenPositionArcWithScaleAndAlpha flyObj) { }

	// RVA: 0x3773534 Offset: 0x3773534 VA: 0x3773534
	public void .ctor() { }

	// RVA: 0x3773640 Offset: 0x3773640 VA: 0x3773640
	public void <>iFixBaseProxy_OnUIInit() { }
}
