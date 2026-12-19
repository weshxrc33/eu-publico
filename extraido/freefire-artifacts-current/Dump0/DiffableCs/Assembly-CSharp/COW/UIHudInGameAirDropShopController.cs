// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameAirDropShopController : UIHudInGameShopBaseController // TypeDefIndex: 21506
{

	// Fields
	private bool m_ShopItemInited; // 0xE4
	private HPNFKCFLLDJ m_ChoosedItemInfo; // 0xE8
	private int m_CurBagCapacity; // 0xF0
	private int m_MaxBagCapacity; // 0xF4
	private Dictionary<uint, UIHudInGameShopCategoryController> m_Categorys; // 0xF8
	private uint m_TipDelayCall; // 0x100

	// Methods

	// RVA: 0x35E6A0C Offset: 0x35E6A0C VA: 0x35E6A0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x35E6AB8 Offset: 0x35E6AB8 VA: 0x35E6AB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35E7360 Offset: 0x35E7360 VA: 0x35E7360 Slot: 59
	protected override void OnTokenChanged(int data) { }

	// RVA: 0x35E7464 Offset: 0x35E7464 VA: 0x35E7464 Slot: 58
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x35E7648 Offset: 0x35E7648 VA: 0x35E7648 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35E7CCC Offset: 0x35E7CCC VA: 0x35E7CCC
	protected void OnShowHud(bool s) { }

	// RVA: 0x35E7D64 Offset: 0x35E7D64 VA: 0x35E7D64 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35E81D0 Offset: 0x35E81D0 VA: 0x35E81D0
	private void InitShopItems() { }

	// RVA: 0x35E89F8 Offset: 0x35E89F8 VA: 0x35E89F8
	private void RefreshShopItems(bool isAddItem) { }

	// RVA: 0x35E8730 Offset: 0x35E8730 VA: 0x35E8730
	private void GetOwnerInfo(ref int tokenCount, ref int curBagCapacity, ref int maxBagCapacity) { }

	// RVA: 0x35E8EB4 Offset: 0x35E8EB4 VA: 0x35E8EB4 Slot: 62
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x35E95C8 Offset: 0x35E95C8 VA: 0x35E95C8 Slot: 64
	protected override void OnCloseBtnClick() { }

	// RVA: 0x35E963C Offset: 0x35E963C VA: 0x35E963C
	private void OnCoinBtnClick() { }

	// RVA: 0x35E99AC Offset: 0x35E99AC VA: 0x35E99AC
	private void OnCapacityBtnClick() { }

	// RVA: 0x35E80A0 Offset: 0x35E80A0 VA: 0x35E80A0
	private void ClearSelected() { }

	// RVA: 0x35E9CF4 Offset: 0x35E9CF4 VA: 0x35E9CF4 Slot: 61
	protected override void OnItemSelected(UiHudIngameShopItemSelectedContext ctx) { }

	// RVA: 0x35E9E58 Offset: 0x35E9E58 VA: 0x35E9E58
	private void OnLocalPlayerBeHurt(int weaponDataID) { }

	// RVA: 0x35E9EE8 Offset: 0x35E9EE8 VA: 0x35E9EE8
	private void OnLocalPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x35E9F64 Offset: 0x35E9F64 VA: 0x35E9F64
	private void OnBuyResultSync(int ret) { }

	// RVA: 0x35E9FCC Offset: 0x35E9FCC VA: 0x35E9FCC
	private void OnBagCapacityChanged(bool data) { }

	// RVA: 0x35E88F0 Offset: 0x35E88F0 VA: 0x35E88F0
	private void UpdateBagCapacityText() { }

	// RVA: 0x35EA0C8 Offset: 0x35EA0C8 VA: 0x35EA0C8
	private void OnShopDiscount() { }

	// RVA: 0x35EA204 Offset: 0x35EA204 VA: 0x35EA204
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x35EA34C Offset: 0x35EA34C VA: 0x35EA34C
	private void <OnCoinBtnClick>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x35EA3DC Offset: 0x35EA3DC VA: 0x35EA3DC
	private void <OnCapacityBtnClick>b__19_0() { }

	// RVA: 0x35EA46C Offset: 0x35EA46C VA: 0x35EA46C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35EA470 Offset: 0x35EA470 VA: 0x35EA470
	public void <>iFixBaseProxy_OnTokenChanged(int P0) { }

	// RVA: 0x35EA588 Offset: 0x35EA588 VA: 0x35EA588
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x35EA630 Offset: 0x35EA630 VA: 0x35EA630
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35EA634 Offset: 0x35EA634 VA: 0x35EA634
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35EA638 Offset: 0x35EA638 VA: 0x35EA638
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x35EA6E0 Offset: 0x35EA6E0 VA: 0x35EA6E0
	public void <>iFixBaseProxy_OnCloseBtnClick() { }

	// RVA: 0x35EA788 Offset: 0x35EA788 VA: 0x35EA788
	public void <>iFixBaseProxy_OnItemSelected(UiHudIngameShopItemSelectedContext P0) { }
}
