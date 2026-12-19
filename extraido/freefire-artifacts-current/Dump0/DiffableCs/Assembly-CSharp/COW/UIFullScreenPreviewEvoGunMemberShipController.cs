// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFullScreenPreviewEvoGunMemberShipController : UIPreviewPopUpWindowController // TypeDefIndex: 20524
{

	// Fields
	private UIFullScreenPreviewEvoGunMemberShipView m_View; // 0x118
	private MembershipBigAwardDesc m_Data; // 0x120
	private List<UIEvoGunMembershipPreviewGunItemController> m_ItemCtrlList; // 0x128
	private uint m_CurrentId; // 0x130
	private int m_ShowIndex; // 0x134
	private const int PriviewGunItemWidth = 220;

	// Methods

	// RVA: 0x30F615C Offset: 0x30F615C VA: 0x30F615C
	public static ResourceID GetResourceID() { }

	// RVA: 0x30F6208 Offset: 0x30F6208 VA: 0x30F6208 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x30F6268 Offset: 0x30F6268 VA: 0x30F6268 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x30F62D0 Offset: 0x30F62D0 VA: 0x30F62D0 Slot: 97
	protected override bool NeedForceBGBlur() { }

	// RVA: 0x30F6330 Offset: 0x30F6330 VA: 0x30F6330 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30F66BC Offset: 0x30F66BC VA: 0x30F66BC Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x30F672C Offset: 0x30F672C VA: 0x30F672C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30F67F8 Offset: 0x30F67F8 VA: 0x30F67F8 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x30F6858 Offset: 0x30F6858 VA: 0x30F6858
	public void SetData(MembershipBigAwardDesc data, int index) { }

	// RVA: 0x30F6D80 Offset: 0x30F6D80 VA: 0x30F6D80
	public void SetPreviewInfo(uint itemID, int index) { }

	// RVA: 0x30F700C Offset: 0x30F700C VA: 0x30F700C
	private void OnClickSwitchBtn(bool state) { }

	// RVA: 0x30F7088 Offset: 0x30F7088 VA: 0x30F7088
	private void OnGotoWeaponSkinUpgraderClick() { }

	// RVA: 0x30F6F08 Offset: 0x30F6F08 VA: 0x30F6F08
	private void RefreshBG() { }

	// RVA: 0x30F68E8 Offset: 0x30F68E8 VA: 0x30F68E8
	private void RefreshGunItem() { }

	// RVA: 0x30F72A0 Offset: 0x30F72A0 VA: 0x30F72A0
	private string GetTimeString(long startTime, long endTime) { }

	// RVA: 0x30F73D8 Offset: 0x30F73D8 VA: 0x30F73D8
	public void .ctor() { }

	// RVA: 0x30F7464 Offset: 0x30F7464 VA: 0x30F7464
	public bool <>iFixBaseProxy_NeedForceBGBlur() { }

	// RVA: 0x30F746C Offset: 0x30F746C VA: 0x30F746C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30F7474 Offset: 0x30F7474 VA: 0x30F7474
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x30F747C Offset: 0x30F747C VA: 0x30F747C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30F7484 Offset: 0x30F7484 VA: 0x30F7484
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
