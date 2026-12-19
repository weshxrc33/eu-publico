// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryEntryController : UIBaseController // TypeDefIndex: 21534
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_IIVFloatingLand = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	private UIHudInventoryEntryView m_View; // 0xB0
	public static readonly Color32 CommonColor; // 0x0
	public static readonly Color32 MaxColor; // 0x4
	public bool InventoryDisabled; // 0xB8
	private uint m_DelayCall; // 0xBC
	private uint m_UpgradeGemGetTypeDelayCall; // 0xC0
	private uint m_TransferItemGetEffectID; // 0xC4
	private UIHudLoadoutV3QuickUseController m_LoadoutV3QuickUseCtrl; // 0xC8

	// Methods

	// RVA: 0x361FEB4 Offset: 0x361FEB4 VA: 0x361FEB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x361FF60 Offset: 0x361FF60 VA: 0x361FF60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x362072C Offset: 0x362072C VA: 0x362072C
	private void InitIsNewUI() { }

	// RVA: 0x3620864 Offset: 0x3620864 VA: 0x3620864 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3620EA8 Offset: 0x3620EA8 VA: 0x3620EA8
	private void OnBtnInventoryClick() { }

	// RVA: 0x36210BC Offset: 0x36210BC VA: 0x36210BC
	private void OnAddLocalPlayer() { }

	// RVA: 0x3621120 Offset: 0x3621120 VA: 0x3621120
	private void OnCapacityRefresh(bool param = false) { }

	// RVA: 0x3621668 Offset: 0x3621668 VA: 0x3621668
	private void OnInventoryPickup(LGDPEFPFOBK ctx) { }

	// RVA: 0x36219DC Offset: 0x36219DC VA: 0x36219DC
	private void OnInventoryNoCapacityToPickup() { }

	// RVA: 0x3621B48 Offset: 0x3621B48 VA: 0x3621B48
	private void ShowTutoDropCamouflageOpenBag() { }

	// RVA: 0x3621CB4 Offset: 0x3621CB4 VA: 0x3621CB4
	private void OnInventoryUpdateLevel(uint level) { }

	// RVA: 0x3621E84 Offset: 0x3621E84 VA: 0x3621E84 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3622030 Offset: 0x3622030 VA: 0x3622030
	private void OnRichInventory() { }

	// RVA: 0x3622218 Offset: 0x3622218 VA: 0x3622218
	private void OnUpgradeGemGetType(bool isFragment) { }

	// RVA: 0x36223D8 Offset: 0x36223D8 VA: 0x36223D8
	private void OnEnableInventory(bool flag) { }

	// RVA: 0x3622478 Offset: 0x3622478 VA: 0x3622478
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x3622508 Offset: 0x3622508 VA: 0x3622508
	private void OnAmmoCountGuide() { }

	// RVA: 0x3620F54 Offset: 0x3620F54 VA: 0x3620F54
	private void RemoveAmmoCountGuide() { }

	// RVA: 0x3622670 Offset: 0x3622670 VA: 0x3622670
	private void OnTransferItemGet(uint resIcon) { }

	// RVA: 0x3620E2C Offset: 0x3620E2C VA: 0x3620E2C
	private void HideTransferEffect() { }

	// RVA: 0x3621720 Offset: 0x3621720 VA: 0x3621720
	private void CheckLoadoutV3QuickUse(LGDPEFPFOBK item) { }

	// RVA: 0x36228F0 Offset: 0x36228F0 VA: 0x36228F0
	public void .ctor() { }

	// RVA: 0x3622978 Offset: 0x3622978 VA: 0x3622978
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x36229DC Offset: 0x36229DC VA: 0x36229DC
	private void <OnRichInventory>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x3622A08 Offset: 0x3622A08 VA: 0x3622A08
	private void <OnUpgradeGemGetType>b__22_0() { }

	// RVA: 0x3622A94 Offset: 0x3622A94 VA: 0x3622A94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3622A9C Offset: 0x3622A9C VA: 0x3622A9C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3622AA4 Offset: 0x3622AA4 VA: 0x3622AA4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
