// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudInGamePersonalShopV2Controller : UIHudInGameShopV2Controller // TypeDefIndex: 17178
{

	// Fields
	private static readonly Vector3 m_DefaultDetailTipsOffset; // 0x0
	private bool m_PersonalShopHaveBought; // 0x1F0
	private uint m_PersonalShopIdentifier; // 0x1F4
	private UIDetailTipsInGameController m_DetailTipsCtrl; // 0x1F8

	// Properties
	private uint PersonalShopIdentifier { get; set; }

	// Methods

	// RVA: 0x2119A2C Offset: 0x2119A2C VA: 0x2119A2C
	private uint get_PersonalShopIdentifier() { }

	// RVA: 0x2119A8C Offset: 0x2119A8C VA: 0x2119A8C
	private void set_PersonalShopIdentifier(uint value) { }

	// RVA: 0x2119AF4 Offset: 0x2119AF4 VA: 0x2119AF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2119BA0 Offset: 0x2119BA0 VA: 0x2119BA0 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x2119D08 Offset: 0x2119D08 VA: 0x2119D08 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2119F78 Offset: 0x2119F78 VA: 0x2119F78
	private void OnShowPersonalShopHud(UiHudIngamePersonalShopShowHudContext ctx) { }

	// RVA: 0x211A0E8 Offset: 0x211A0E8 VA: 0x211A0E8
	private void OnPersonalShopTemporaryHide() { }

	// RVA: 0x211A16C Offset: 0x211A16C VA: 0x211A16C
	private void OnPersonalShopBoughtStateChanged(bool bought) { }

	// RVA: 0x211A34C Offset: 0x211A34C VA: 0x211A34C Slot: 59
	protected override void RegisterTypeSpecificContainerEvents() { }

	// RVA: 0x211A548 Offset: 0x211A548 VA: 0x211A548 Slot: 62
	protected override void OnExitShopMaskClicked() { }

	// RVA: 0x211A5D0 Offset: 0x211A5D0 VA: 0x211A5D0
	private void OnTitleHelpBtnPress(GameObject go, bool pressed) { }

	// RVA: 0x211A944 Offset: 0x211A944 VA: 0x211A944 Slot: 61
	protected override void AddTypeSpecificEventDelegates() { }

	// RVA: 0x211A2E4 Offset: 0x211A2E4 VA: 0x211A2E4
	private void UpdateBoughtStateInternal(bool bought) { }

	// RVA: 0x211A9A0 Offset: 0x211A9A0 VA: 0x211A9A0
	private void ResetAndUpdateBoughtState() { }

	// RVA: 0x211AB18 Offset: 0x211AB18 VA: 0x211AB18 Slot: 57
	protected override void OnInGameShopShow() { }

	// RVA: 0x211AF50 Offset: 0x211AF50 VA: 0x211AF50 Slot: 58
	protected override void OnInGameShopHide() { }

	// RVA: 0x211B154 Offset: 0x211B154 VA: 0x211B154 Slot: 63
	protected override void SetupTypeSpecificStaticContent() { }

	// RVA: 0x211B360 Offset: 0x211B360 VA: 0x211B360 Slot: 65
	internal override NOKHDOJBDMI BuildInGameShopBuyReqMessage() { }

	// RVA: 0x211B620 Offset: 0x211B620 VA: 0x211B620 Slot: 66
	protected virtual bool CheckCanShow() { }

	// RVA: 0x211B764 Offset: 0x211B764 VA: 0x211B764
	public void .ctor() { }

	// RVA: 0x211B9E8 Offset: 0x211B9E8 VA: 0x211B9E8
	private static void .cctor() { }

	// RVA: 0x211BA3C Offset: 0x211BA3C VA: 0x211BA3C
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x211BBA8 Offset: 0x211BBA8 VA: 0x211BBA8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x211BBAC Offset: 0x211BBAC VA: 0x211BBAC
	public void <>iFixBaseProxy_RegisterTypeSpecificContainerEvents() { }

	// RVA: 0x211BE5C Offset: 0x211BE5C VA: 0x211BE5C
	public void <>iFixBaseProxy_OnExitShopMaskClicked() { }

	// RVA: 0x211BF44 Offset: 0x211BF44 VA: 0x211BF44
	public void <>iFixBaseProxy_AddTypeSpecificEventDelegates() { }

	// RVA: 0x211BFEC Offset: 0x211BFEC VA: 0x211BFEC
	public void <>iFixBaseProxy_OnInGameShopShow() { }

	// RVA: 0x211C0B8 Offset: 0x211C0B8 VA: 0x211C0B8
	public void <>iFixBaseProxy_OnInGameShopHide() { }

	// RVA: 0x211C178 Offset: 0x211C178 VA: 0x211C178
	public void <>iFixBaseProxy_SetupTypeSpecificStaticContent() { }

	// RVA: 0x211C250 Offset: 0x211C250 VA: 0x211C250
	public NOKHDOJBDMI <>iFixBaseProxy_BuildInGameShopBuyReqMessage() { }
}
