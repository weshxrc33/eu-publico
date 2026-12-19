// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenTowerCardPoolController : UIDrawShopUnlimitedCardPoolController // TypeDefIndex: 16569
{

	// Fields
	private UIModelDrawShop.EDrawShopTokenTowerType m_TowerType; // 0x1CC
	private UIModelDrawShop.EDrawShopTokenTowerType m_TowerCardPoolShowType; // 0x1D0

	// Methods

	// RVA: 0x1E35A60 Offset: 0x1E35A60 VA: 0x1E35A60
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E35B0C Offset: 0x1E35B0C VA: 0x1E35B0C Slot: 56
	protected override void SetCommonData(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x1E35DB0 Offset: 0x1E35DB0 VA: 0x1E35DB0 Slot: 63
	protected override bool TryGetGoodsInfo(uint goodsId, out BaseItemInfo itemInfo, out bool isRemove, out bool isRare, out UIModelDrawShop.RepeatChangeItemInfo repeatChangeInfo) { }

	// RVA: 0x1E360CC Offset: 0x1E360CC VA: 0x1E360CC Slot: 64
	protected override void OnTitleClick() { }

	// RVA: 0x1E36354 Offset: 0x1E36354 VA: 0x1E36354
	public uint GetTokenCount() { }

	// RVA: 0x1E3647C Offset: 0x1E3647C VA: 0x1E3647C Slot: 58
	protected override UIModelDrawShop.EDrawShopWheelCustomType GetCardPoolShowCustomType() { }

	// RVA: 0x1E364E0 Offset: 0x1E364E0 VA: 0x1E364E0 Slot: 67
	protected virtual UIModelDrawShop.EDrawShopTokenTowerType GetTowerType() { }

	// RVA: 0x1E365AC Offset: 0x1E365AC VA: 0x1E365AC Slot: 57
	protected override void CreatCardPoolShowUI() { }

	// RVA: 0x1E367A8 Offset: 0x1E367A8 VA: 0x1E367A8 Slot: 59
	protected override UIDrawShopCommonCardPoolShowController OpenCardPoolShowController(UIModelDrawShop.EDrawShopWheelCustomType customType = 0) { }

	// RVA: 0x1E36908 Offset: 0x1E36908 VA: 0x1E36908
	public void .ctor() { }

	// RVA: 0x1E36918 Offset: 0x1E36918 VA: 0x1E36918
	public void <>iFixBaseProxy_SetCommonData(UIModelDrawShop.DrawShopContentDataBase P0) { }

	// RVA: 0x1E36920 Offset: 0x1E36920 VA: 0x1E36920
	public bool <>iFixBaseProxy_TryGetGoodsInfo(uint P0, out BaseItemInfo P1, out bool P2, out bool P3, out UIModelDrawShop.RepeatChangeItemInfo P4) { }

	// RVA: 0x1E36928 Offset: 0x1E36928 VA: 0x1E36928
	public void <>iFixBaseProxy_OnTitleClick() { }

	// RVA: 0x1E36930 Offset: 0x1E36930 VA: 0x1E36930
	public UIModelDrawShop.EDrawShopWheelCustomType <>iFixBaseProxy_GetCardPoolShowCustomType() { }

	// RVA: 0x1E36938 Offset: 0x1E36938 VA: 0x1E36938
	public void <>iFixBaseProxy_CreatCardPoolShowUI() { }
}
