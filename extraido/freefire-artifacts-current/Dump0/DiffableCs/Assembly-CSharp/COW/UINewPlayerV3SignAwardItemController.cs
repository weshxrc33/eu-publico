// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3SignAwardItemController : UIBaseController // TypeDefIndex: 18117
{

	// Fields
	private UIStandardItemMAXBController m_SignAwardItemMAXCtrl; // 0xB0
	private UINewPlayerV3SignAwardItemView m_View; // 0xB8
	private Color HIGH_LIGHT_BG; // 0xC0
	private Color SIGN_BG; // 0xD0
	private Color BIGREWARD_BG; // 0xE0
	private Vector3 STANDARDITEM_MAX_RESIZE; // 0xF0

	// Methods

	// RVA: 0x2646074 Offset: 0x2646074 VA: 0x2646074
	public static ResourceID GetResourceID() { }

	// RVA: 0x2646120 Offset: 0x2646120 VA: 0x2646120 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26462BC Offset: 0x26462BC VA: 0x26462BC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2646320 Offset: 0x2646320 VA: 0x2646320 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2646384 Offset: 0x2646384 VA: 0x2646384 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26463E8 Offset: 0x26463E8 VA: 0x26463E8
	public void SetViewData(BaseItemInfo item) { }

	// RVA: 0x2646454 Offset: 0x2646454 VA: 0x2646454
	private void SetItemMaxData(BaseItemInfo item) { }

	// RVA: 0x26466D8 Offset: 0x26466D8 VA: 0x26466D8
	public void SetClaimedState(bool isShow) { }

	// RVA: 0x264679C Offset: 0x264679C VA: 0x264679C
	public void SetHighLightState(bool isShow) { }

	// RVA: 0x2646860 Offset: 0x2646860 VA: 0x2646860
	public void SetBgState(bool canClaim, bool isSignAward) { }

	// RVA: 0x264694C Offset: 0x264694C VA: 0x264694C
	public void .ctor() { }

	// RVA: 0x2646A20 Offset: 0x2646A20 VA: 0x2646A20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2646A28 Offset: 0x2646A28 VA: 0x2646A28
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2646A30 Offset: 0x2646A30 VA: 0x2646A30
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2646A38 Offset: 0x2646A38 VA: 0x2646A38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
