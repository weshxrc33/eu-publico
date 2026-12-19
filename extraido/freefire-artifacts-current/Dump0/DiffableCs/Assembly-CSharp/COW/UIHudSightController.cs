// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSightController : UIHudButtonBaseController // TypeDefIndex: 22021
{

	// Fields
	private UIHudSightView m_View; // 0xB8
	private bool m_bSighting; // 0xC0
	private const string AimShoot = "UI_icon_aim";
	private const string AimShootClose = "UI_icon_aim_close";
	private const string AimShoot_Shield = "UI_icon_Shield";
	private const string AimShootClose_Shield = "UI_icon_Shield_close";
	private uint m_SightDataID; // 0xC4
	private uint weaponID; // 0xC8
	private bool m_PendingHideAfterSightClose; // 0xCC

	// Methods

	// RVA: 0x38CE98C Offset: 0x38CE98C VA: 0x38CE98C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38CEA38 Offset: 0x38CEA38 VA: 0x38CEA38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38CEF78 Offset: 0x38CEF78 VA: 0x38CEF78 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38CEE40 Offset: 0x38CEE40 VA: 0x38CEE40
	private void InitIsNewUI() { }

	// RVA: 0x38CF16C Offset: 0x38CF16C VA: 0x38CF16C Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x38CF1F4 Offset: 0x38CF1F4 VA: 0x38CF1F4 Slot: 39
	public override void Show() { }

	// RVA: 0x38CF25C Offset: 0x38CF25C VA: 0x38CF25C
	public void HideWhenSightClosed() { }

	// RVA: 0x38CF3C8 Offset: 0x38CF3C8 VA: 0x38CF3C8
	private void Update() { }

	// RVA: 0x38CFF88 Offset: 0x38CFF88 VA: 0x38CFF88
	private void SetBtnSpriteView(string spriteName, bool useHighlightColor = false) { }

	// RVA: 0x38D0160 Offset: 0x38D0160 VA: 0x38D0160
	private void RefreshMountGrenadeIcon(bool sighting) { }

	// RVA: 0x38CFE9C Offset: 0x38CFE9C VA: 0x38CFE9C
	private void CloseClickEffect(bool bBtnSightVisible) { }

	// RVA: 0x38D02CC Offset: 0x38D02CC VA: 0x38D02CC
	private void ShowTutorialOpenGunSight() { }

	// RVA: 0x38D03B4 Offset: 0x38D03B4 VA: 0x38D03B4
	private void ShowTutorialSightOpeningInForceTutorial() { }

	// RVA: 0x38D04A0 Offset: 0x38D04A0 VA: 0x38D04A0
	private void ShowTutorialSightClosingInForceTutorial() { }

	// RVA: 0x38D058C Offset: 0x38D058C VA: 0x38D058C Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x38D0684 Offset: 0x38D0684 VA: 0x38D0684 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x38D06E8 Offset: 0x38D06E8 VA: 0x38D06E8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38D07C4 Offset: 0x38D07C4 VA: 0x38D07C4
	private void OnEquipAttachment(InventoryAttachmentEquipStateChangedContext data) { }

	// RVA: 0x38D0B9C Offset: 0x38D0B9C VA: 0x38D0B9C
	public void .ctor() { }

	// RVA: 0x38D0BA4 Offset: 0x38D0BA4 VA: 0x38D0BA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38D0BAC Offset: 0x38D0BAC VA: 0x38D0BAC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x38D0BB4 Offset: 0x38D0BB4 VA: 0x38D0BB4
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x38D0BBC Offset: 0x38D0BBC VA: 0x38D0BBC
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x38D0BC4 Offset: 0x38D0BC4 VA: 0x38D0BC4
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x38D0BCC Offset: 0x38D0BCC VA: 0x38D0BCC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
