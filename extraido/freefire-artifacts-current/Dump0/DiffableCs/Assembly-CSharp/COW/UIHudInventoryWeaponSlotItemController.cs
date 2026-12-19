// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryWeaponSlotItemController : UIInventoryItemControllerBase // TypeDefIndex: 21548
{

	// Fields
	protected UIHudInventoryWeaponSlotItemView m_View; // 0xE0
	private GameObject m_EmptyBG; // 0xE8
	private UIHudInventoryAttachmentSlotItemController[] m_Attachments; // 0xF0
	private UIHudInventoryAttachmentSlotItemController m_ActivitySlot; // 0xF8
	private StringBuilder m_Sb; // 0x100
	private bool m_EnergyWeaponEventsRegisterd; // 0x108
	private bool m_LastInfiniteReserveAmmo; // 0x109
	private uint m_ShowingSpriteWeaponId; // 0x10C
	private string m_LastUGCBackpackIcon; // 0x110
	private string m_LastRequestedUGCBackpackIcon; // 0x118
	private HIBNAJHCNIM m_UpgradeSlotType; // 0x120
	private bool m_CanGoldUpgrade; // 0x124
	private bool m_CanUpgrade; // 0x125
	private float m_UpgradeProgress; // 0x128
	private UIClickMask m_ClickMask; // 0x130
	private WeaponTermAssignData m_WeaponTermAssignData; // 0x138
	private WeaponSpecializationConfig m_WeaponSpecializationData; // 0x140
	private UIDetailTipsInGameController m_DetailTipsCtrl; // 0x148
	private HIBNAJHCNIM m_HelightSlot; // 0x150
	private VisualInstanceHolder[] m_BreathVFXHolder; // 0x158
	private GameObject[] m_BreathVFXArray; // 0x160
	private GameObject[] m_BtnRootArray; // 0x168
	private UIWidget[] m_BtnColArray; // 0x170
	private UIToggle[] m_BtnSlotArray; // 0x178
	private GameObject[] m_TipTxtArray; // 0x180
	private uint m_CurrentActivityAttachmentSlotId; // 0x188
	private bool ShowEighthInfiniteEffect; // 0x18C
	private GameObject m_replaceEffect; // 0x190
	private int m_LastShowLevel; // 0x198
	private ResourceID m_LastShowLevelResID; // 0x19C
	private List<UISprite> m_CustomLevelList; // 0x1A0

	// Methods

	// RVA: 0x3630D44 Offset: 0x3630D44 VA: 0x3630D44
	public static ResourceID GetResourceID() { }

	// RVA: 0x3630DF0 Offset: 0x3630DF0 VA: 0x3630DF0
	public static bool KillCamDontDestroy() { }

	// RVA: 0x3630E3C Offset: 0x3630E3C VA: 0x3630E3C Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x3630E9C Offset: 0x3630E9C VA: 0x3630E9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3631018 Offset: 0x3631018 VA: 0x3631018 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3632544 Offset: 0x3632544 VA: 0x3632544 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3632694 Offset: 0x3632694 VA: 0x3632694
	public UIInventoryItemDragDropContainer GetDragContatiner() { }

	// RVA: 0x36326FC Offset: 0x36326FC VA: 0x36326FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3632F04 Offset: 0x3632F04 VA: 0x3632F04
	private void RegisterEnergyWeaponEvents() { }

	// RVA: 0x3632B54 Offset: 0x3632B54 VA: 0x3632B54
	private void UnRegisterEnergyWeaponEvents() { }

	// RVA: 0x3633064 Offset: 0x3633064 VA: 0x3633064
	private void OnEnergyWeaponEnergyChange(UiWeaponEnergyChangeContext ctx) { }

	// RVA: 0x363363C Offset: 0x363363C VA: 0x363363C
	public void ShowHGGuid() { }

	// RVA: 0x3633884 Offset: 0x3633884 VA: 0x3633884
	private void Update() { }

	// RVA: 0x36330CC Offset: 0x36330CC VA: 0x36330CC
	public void RefreshWeaponAmmo() { }

	// RVA: 0x36339D0 Offset: 0x36339D0 VA: 0x36339D0
	private static string GetResolvedWeaponName(LLKBKJNHFAO weapon) { }

	// RVA: 0x3633AEC Offset: 0x3633AEC VA: 0x3633AEC
	public void RefreshDisplayName() { }

	// RVA: 0x3633D18 Offset: 0x3633D18 VA: 0x3633D18
	public void RefreshAttachmentState() { }

	// RVA: 0x36353EC Offset: 0x36353EC VA: 0x36353EC
	public void SetDrapDropType(KDPEMLEJPKM type, GameObject emptyBG) { }

	// RVA: 0x3635484 Offset: 0x3635484 VA: 0x3635484
	public void RefreshWeaponSprite() { }

	// RVA: 0x36357C0 Offset: 0x36357C0 VA: 0x36357C0
	private static string GetUGCBackpackIcon(LLKBKJNHFAO weapon) { }

	// RVA: 0x3635874 Offset: 0x3635874 VA: 0x3635874
	private void RefreshUGCBackpackIcon(string backpackIcon) { }

	// RVA: 0x36359F4 Offset: 0x36359F4 VA: 0x36359F4
	private void SetLevelEffect() { }

	// RVA: 0x3635BAC Offset: 0x3635BAC VA: 0x3635BAC
	private void OnWeaponTermChanged(uint uniqueNetID) { }

	// RVA: 0x3635C3C Offset: 0x3635C3C VA: 0x3635C3C
	private void RefreshAwakenTab() { }

	// RVA: 0x3635ED0 Offset: 0x3635ED0 VA: 0x3635ED0
	private void OnAwakenTabClick() { }

	// RVA: 0x363604C Offset: 0x363604C VA: 0x363604C
	private void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x36361E8 Offset: 0x36361E8 VA: 0x36361E8
	private void OnInventoryOpen() { }

	// RVA: 0x3636400 Offset: 0x3636400 VA: 0x3636400
	private void OnTermIconPressed(GameObject go) { }

	// RVA: 0x3632CB4 Offset: 0x3632CB4 VA: 0x3632CB4
	private void TryDestroyClickMask() { }

	// RVA: 0x3636660 Offset: 0x3636660 VA: 0x3636660
	private void OnClickMaskTriggered() { }

	// RVA: 0x36366C8 Offset: 0x36366C8 VA: 0x36366C8
	private void OnWeaponSpecializationChanged() { }

	// RVA: 0x3636730 Offset: 0x3636730 VA: 0x3636730
	private void UpdataeWeaponTermState() { }

	// RVA: 0x3636AC4 Offset: 0x3636AC4 VA: 0x3636AC4 Slot: 69
	public virtual void SetUIData(UIItem item) { }

	// RVA: 0x3638084 Offset: 0x3638084 VA: 0x3638084
	private void RefreshSkin() { }

	// RVA: 0x363821C Offset: 0x363821C VA: 0x363821C Slot: 60
	protected override bool HandleReleaseEvent(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x36387C4 Offset: 0x36387C4 VA: 0x36387C4 Slot: 58
	public override void OnDrapStart() { }

	// RVA: 0x36388BC Offset: 0x36388BC VA: 0x36388BC Slot: 59
	public override bool OnDrapRelease(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x3638A10 Offset: 0x3638A10 VA: 0x3638A10 Slot: 62
	public override UIToggle GetToggle() { }

	// RVA: 0x3638A78 Offset: 0x3638A78 VA: 0x3638A78 Slot: 63
	public override GameObject GetHighlightGO() { }

	// RVA: 0x3638AE0 Offset: 0x3638AE0 VA: 0x3638AE0 Slot: 64
	public override void SetHighlightGoActive(bool paramActive) { }

	// RVA: 0x3638BE0 Offset: 0x3638BE0 VA: 0x3638BE0 Slot: 65
	public override GameObject GetDragGO() { }

	// RVA: 0x3638C48 Offset: 0x3638C48 VA: 0x3638C48 Slot: 66
	public override GameObject GetNonDragGO() { }

	// RVA: 0x3638CB0 Offset: 0x3638CB0 VA: 0x3638CB0 Slot: 67
	public override GameObject GetDragRedGo() { }

	// RVA: 0x3638D18 Offset: 0x3638D18 VA: 0x3638D18
	public void UpdateReplaceState(LGDPEFPFOBK replacer) { }

	// RVA: 0x36390C0 Offset: 0x36390C0 VA: 0x36390C0
	public void RefreshGoldUpgradeStatus() { }

	// RVA: 0x363926C Offset: 0x363926C VA: 0x363926C
	public void RefreshWeaponUpgradeStatus() { }

	// RVA: 0x36394B8 Offset: 0x36394B8 VA: 0x36394B8
	public void UpgradeWeapon() { }

	// RVA: 0x36397E0 Offset: 0x36397E0 VA: 0x36397E0
	private void OnBtnCannotUpgradeClick() { }

	// RVA: 0x363996C Offset: 0x363996C VA: 0x363996C
	private void OnActivityAttachmentSlotBtnClick() { }

	[IDTag(1)]
	// RVA: 0x3639CD4 Offset: 0x3639CD4 VA: 0x3639CD4
	public void RefreshUpgradeEffect(bool isShow) { }

	[IDTag(0)]
	// RVA: 0x3632624 Offset: 0x3632624 VA: 0x3632624
	private void RefreshUpgradeEffect() { }

	// RVA: 0x3639D38 Offset: 0x3639D38 VA: 0x3639D38
	private void PlayerRealUpgradeEffect(int value) { }

	// RVA: 0x3639E20 Offset: 0x3639E20 VA: 0x3639E20
	public string GetAttachmentDesc() { }

	// RVA: 0x363A518 Offset: 0x363A518 VA: 0x363A518
	public void StopAttachmentTip() { }

	// RVA: 0x363A704 Offset: 0x363A704 VA: 0x363A704
	public bool IsAttachmentValid(EKGCLNDJDMO data) { }

	// RVA: 0x363A970 Offset: 0x363A970 VA: 0x363A970
	public void ShowVFXAttachment(EKGCLNDJDMO data) { }

	// RVA: 0x363ADF0 Offset: 0x363ADF0 VA: 0x363ADF0
	private void OnBtnSlotClick(HIBNAJHCNIM slot, bool isInitSet = false) { }

	// RVA: 0x363B118 Offset: 0x363B118 VA: 0x363B118
	public void EnableBtnSlot() { }

	// RVA: 0x363B250 Offset: 0x363B250 VA: 0x363B250
	public void DisableBtnSlot() { }

	// RVA: 0x363B388 Offset: 0x363B388 VA: 0x363B388
	private void OnEighthShowInfiniteItemRewardFlyEnd(uint type, bool show) { }

	// RVA: 0x3635354 Offset: 0x3635354 VA: 0x3635354
	private void RefreshEighthBg() { }

	// RVA: 0x3632364 Offset: 0x3632364 VA: 0x3632364
	private void InitEighthBg(bool clearFlag = true) { }

	// RVA: 0x3632408 Offset: 0x3632408 VA: 0x3632408
	private void RefreshShowEighthInfiniteEffect() { }

	// RVA: 0x36381BC Offset: 0x36381BC VA: 0x36381BC
	private void RefreshReinforceState() { }

	// RVA: 0x363B68C Offset: 0x363B68C VA: 0x363B68C
	private void OnWeaponReinforced(uint uniqueID) { }

	// RVA: 0x363B420 Offset: 0x363B420 VA: 0x363B420
	private void UpdateReinforceState() { }

	// RVA: 0x36379C4 Offset: 0x36379C4 VA: 0x36379C4
	public void RefreshWeaponCustomLevel(UIItem item) { }

	// RVA: 0x3632D38 Offset: 0x3632D38 VA: 0x3632D38
	private void ClearCustomLevel() { }

	// RVA: 0x363B74C Offset: 0x363B74C VA: 0x363B74C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x363B7FC Offset: 0x363B7FC VA: 0x363B7FC
	private void <OnUIReInit>b__31_0() { }

	// RVA: 0x363B944 Offset: 0x363B944 VA: 0x363B944
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x363B94C Offset: 0x363B94C VA: 0x363B94C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x363B954 Offset: 0x363B954 VA: 0x363B954
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x363B95C Offset: 0x363B95C VA: 0x363B95C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x363B964 Offset: 0x363B964 VA: 0x363B964
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x363B96C Offset: 0x363B96C VA: 0x363B96C
	public bool <>iFixBaseProxy_HandleReleaseEvent(UIInventoryItemDragDropContainer P0) { }

	// RVA: 0x363B974 Offset: 0x363B974 VA: 0x363B974
	public void <>iFixBaseProxy_OnDrapStart() { }

	// RVA: 0x363B97C Offset: 0x363B97C VA: 0x363B97C
	public bool <>iFixBaseProxy_OnDrapRelease(UIInventoryItemDragDropContainer P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 21544
{

	// Fields
	public UIToggle btn; // 0x10
	public HIBNAJHCNIM val; // 0x18
	public UIHudInventoryWeaponSlotItemController <>4__this; // 0x20

	// Methods

	// RVA: 0x363B984 Offset: 0x363B984 VA: 0x363B984
	public void .ctor() { }

	// RVA: 0x363B98C Offset: 0x363B98C VA: 0x363B98C
	internal void <OnUIReInit>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 21545
{

	// Fields
	public UIHudInventoryWeaponSlotItemController <>4__this; // 0x10
	public ResourceID resid; // 0x18

	// Methods

	// RVA: 0x363B9C0 Offset: 0x363B9C0 VA: 0x363B9C0
	public void .ctor() { }

	// RVA: 0x363B9C8 Offset: 0x363B9C8 VA: 0x363B9C8
	internal void <RefreshWeaponSprite>b__0(uint ticket, bool ret, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 21546
{

	// Fields
	public UIHudInventoryWeaponSlotItemController <>4__this; // 0x10
	public string backpackIcon; // 0x18

	// Methods

	// RVA: 0x363BBD8 Offset: 0x363BBD8 VA: 0x363BBD8
	public void .ctor() { }

	// RVA: 0x363BBE0 Offset: 0x363BBE0 VA: 0x363BBE0
	internal void <RefreshUGCBackpackIcon>b__0(UIAtlas atlas, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 21547
{

	// Fields
	public LLKBKJNHFAO pickupIconWeapon; // 0x10

	// Methods

	// RVA: 0x363BDC0 Offset: 0x363BDC0 VA: 0x363BDC0
	public void .ctor() { }

	// RVA: 0x363BDC8 Offset: 0x363BDC8 VA: 0x363BDC8
	internal string <SetUIData>b__0() { }
}
