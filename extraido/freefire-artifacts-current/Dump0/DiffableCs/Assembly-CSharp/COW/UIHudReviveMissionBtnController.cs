// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReviveMissionBtnController : UIBaseController // TypeDefIndex: 21930
{

	// Fields
	private UIHudReviveMissionBtnView m_View; // 0xB0
	private PBOCCFHCAPB m_ReviveMission; // 0xB8
	private float m_TickCount; // 0xC0
	private UIGrid m_ParentGrid; // 0xC8
	private uint m_DelayCallID; // 0xD0
	private const float CLOSETIME = 3;
	private bool m_NeedClose; // 0xD4

	// Methods

	// RVA: 0x3869A34 Offset: 0x3869A34 VA: 0x3869A34
	public static ResourceID GetResourceID() { }

	// RVA: 0x3869AE0 Offset: 0x3869AE0 VA: 0x3869AE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3869D60 Offset: 0x3869D60 VA: 0x3869D60
	public void SetViewData(UIGrid grid, PBOCCFHCAPB mission) { }

	// RVA: 0x386A20C Offset: 0x386A20C VA: 0x386A20C
	private void OnReviveMissionBtnClick(GameObject go, bool pressed) { }

	// RVA: 0x386A29C Offset: 0x386A29C VA: 0x386A29C
	private void Update() { }

	// RVA: 0x386A358 Offset: 0x386A358 VA: 0x386A358
	private void OnReviveMissionEnd(uint id, bool success) { }

	// RVA: 0x386A5C4 Offset: 0x386A5C4 VA: 0x386A5C4
	private void CloseHud() { }

	// RVA: 0x3869FE0 Offset: 0x3869FE0 VA: 0x3869FE0
	private UIHudInventoryTagController OpenInventoryTagFromPool(Transform transform) { }

	// RVA: 0x386A780 Offset: 0x386A780 VA: 0x386A780
	public void .ctor() { }

	// RVA: 0x386A808 Offset: 0x386A808 VA: 0x386A808
	public void <>iFixBaseProxy_OnUIInit() { }
}
