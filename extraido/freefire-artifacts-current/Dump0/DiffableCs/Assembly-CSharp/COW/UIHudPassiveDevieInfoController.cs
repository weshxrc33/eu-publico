// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPassiveDevieInfoController : UIBaseController // TypeDefIndex: 21753
{

	// Fields
	private UIHudPassiveDevieInfoView m_View; // 0xB0
	private LGDPEFPFOBK m_Item; // 0xB8
	private BJKHNEKDLHM m_techDevice; // 0xC0
	private UIHudIngameHighLightTipController m_passiveTip; // 0xC8
	private UIClickMask m_ClickMask; // 0xD0
	private VisualInstanceHolder m_JammerBlockingVfxHolder; // 0xD8

	// Methods

	// RVA: 0x3779814 Offset: 0x3779814 VA: 0x3779814
	public static ResourceID GetResourceID() { }

	// RVA: 0x37798C0 Offset: 0x37798C0 VA: 0x37798C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3779E70 Offset: 0x3779E70 VA: 0x3779E70 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x377A218 Offset: 0x377A218 VA: 0x377A218
	private void OnEnquipmentEquipStateChanged(GEvent InParams) { }

	// RVA: 0x377A3F8 Offset: 0x377A3F8 VA: 0x377A3F8
	private void OnStartObserveTarget(StartObserveTargetContext ctx) { }

	// RVA: 0x3779D08 Offset: 0x3779D08 VA: 0x3779D08
	private void RefreshPassiveDeviceInfo() { }

	// RVA: 0x377A57C Offset: 0x377A57C VA: 0x377A57C
	public void SetItemData(LGDPEFPFOBK item) { }

	// RVA: 0x377A9A0 Offset: 0x377A9A0 VA: 0x377A9A0
	protected void Update() { }

	// RVA: 0x377A89C Offset: 0x377A89C VA: 0x377A89C
	private void UpdateCDInfo() { }

	// RVA: 0x377AA00 Offset: 0x377AA00 VA: 0x377AA00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x377AA6C Offset: 0x377AA6C VA: 0x377AA6C
	private void OnEnable() { }

	// RVA: 0x377AE20 Offset: 0x377AE20 VA: 0x377AE20
	private void OnDisable() { }

	// RVA: 0x377AACC Offset: 0x377AACC VA: 0x377AACC
	private void RefreshJammerEffect() { }

	// RVA: 0x377A194 Offset: 0x377A194 VA: 0x377A194
	private void ReleaseJammerEffect() { }

	// RVA: 0x377AECC Offset: 0x377AECC VA: 0x377AECC Slot: 39
	public override void Show() { }

	// RVA: 0x377AF38 Offset: 0x377AF38 VA: 0x377AF38 Slot: 40
	public override void Hide() { }

	// RVA: 0x377B000 Offset: 0x377B000 VA: 0x377B000
	private void OnPress(GameObject ob) { }

	// RVA: 0x377A468 Offset: 0x377A468 VA: 0x377A468
	private void HidePassiveHighlight() { }

	// RVA: 0x377B438 Offset: 0x377B438 VA: 0x377B438
	public void .ctor() { }

	// RVA: 0x377B4C0 Offset: 0x377B4C0 VA: 0x377B4C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x377B4C8 Offset: 0x377B4C8 VA: 0x377B4C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x377B4D0 Offset: 0x377B4D0 VA: 0x377B4D0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x377B4D8 Offset: 0x377B4D8 VA: 0x377B4D8
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x377B4E0 Offset: 0x377B4E0 VA: 0x377B4E0
	public void <>iFixBaseProxy_Hide() { }
}
