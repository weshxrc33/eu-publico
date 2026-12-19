// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseItemInfo : IEventContext // TypeDefIndex: 24437
{

	// Fields
	public static BaseItemInfo[] EmptyArray; // 0x0
	public uint m_ID; // 0x10
	public string m_Name; // 0x18
	public int m_Type; // 0x20
	public ResourceID m_IconRes; // 0x24
	public ResourceID m_BigIconRes; // 0x28
	public uint m_Count; // 0x2C
	public EInventory.ItemStatus m_Status; // 0x30
	public uint m_DeltaTime; // 0x34
	public bool m_HideDeltaTime; // 0x38
	public bool m_IsFixedExpireTime; // 0x39
	public uint m_Quality; // 0x3C
	public string m_Description; // 0x40
	public bool m_IsBigEventBadge; // 0x48
	public bool m_IsLinkDebris; // 0x49
	public uint m_PermanentValue; // 0x4C
	public bool m_IsReward; // 0x50
	public bool m_IsLikeItem; // 0x51
	public bool m_IsBoxTag; // 0x52
	public bool m_IsBundleTag; // 0x53
	public ItemUtil.ItemShareType m_ShareType; // 0x54
	public bool m_ShowExtraContent; // 0x58
	public ESpecialItemWithoutDataType m_SpecialItemType; // 0x5C
	public string m_PreviewCDNUrl; // 0x60
	public uint m_LaunchTagSerialNumber; // 0x68
	public uint m_GachaShowItemId; // 0x6C
	public bool m_ShowItemCount; // 0x70
	public string m_FullScreenPreviewCDNUrl; // 0x78
	public ResourceID m_FullScreenPreviewBGVFXRes; // 0x80

	// Methods

	[IDTag(0)]
	// RVA: 0x43AFCB4 Offset: 0x43AFCB4 VA: 0x43AFCB4
	public static BaseItemInfo op_Implicit(AwardDesc awardItem) { }

	[IDTag(22)]
	// RVA: 0x43AFDD0 Offset: 0x43AFDD0 VA: 0x43AFDD0
	public static BaseItemInfo op_Implicit(CSLuckyWheelShopItemDesc awardItem) { }

	// RVA: 0x43A810C Offset: 0x43A810C VA: 0x43A810C
	public void .ctor(EInventory.AwardType type, uint quantity) { }

	// RVA: 0x43AFEF4 Offset: 0x43AFEF4 VA: 0x43AFEF4
	public void .ctor(uint quality, ResourceID resourceID, string name) { }

	// RVA: 0x43ACCA8 Offset: 0x43ACCA8 VA: 0x43ACCA8
	public void .ctor(ESpecialItemWithoutDataType type, uint count) { }

	// RVA: 0x43A75C0 Offset: 0x43A75C0 VA: 0x43A75C0
	public void .ctor(uint itemID, EInventory.AwardType type, uint count, uint effectTime = 0) { }

	// RVA: 0x43B002C Offset: 0x43B002C VA: 0x43B002C
	public void .ctor() { }

	[IDTag(13)]
	// RVA: 0x43B012C Offset: 0x43B012C VA: 0x43B012C
	public static BaseItemInfo op_Implicit(GachaShowItem item) { }

	[IDTag(8)]
	// RVA: 0x43B0208 Offset: 0x43B0208 VA: 0x43B0208
	public static BaseItemInfo op_Implicit(DrawShopPoolItemData item) { }

	[IDTag(2)]
	// RVA: 0x43A9254 Offset: 0x43A9254 VA: 0x43A9254
	public static BaseItemInfo op_Implicit(Item item) { }

	[IDTag(1)]
	// RVA: 0x43B02D8 Offset: 0x43B02D8 VA: 0x43B02D8
	public static BaseItemInfo op_Implicit(BundleShowData awardItem) { }

	[IDTag(3)]
	// RVA: 0x43B03D4 Offset: 0x43B03D4 VA: 0x43B03D4
	public static BaseItemInfo op_Implicit(OptionalBundleShowData awardItem) { }

	[IDTag(4)]
	// RVA: 0x43B04CC Offset: 0x43B04CC VA: 0x43B04CC
	public static BaseItemInfo op_Implicit(TreasureBoxShowData awardItem) { }

	[IDTag(7)]
	// RVA: 0x43B06BC Offset: 0x43B06BC VA: 0x43B06BC
	public static BaseItemInfo op_Implicit(StoreDesc storeDesc) { }

	[IDTag(14)]
	// RVA: 0x43B08A0 Offset: 0x43B08A0 VA: 0x43B08A0
	public static BaseItemInfo op_Implicit(DiscountStoreDesc discountDesc) { }

	[IDTag(18)]
	// RVA: 0x43B0A70 Offset: 0x43B0A70 VA: 0x43B0A70
	public static BaseItemInfo op_Implicit(StarterStoreItemDesc starterStoreDesc) { }

	[IDTag(17)]
	// RVA: 0x43B0C48 Offset: 0x43B0C48 VA: 0x43B0C48
	public static BaseItemInfo op_Implicit(PrimeStoreItemDesc primeStoreDesc) { }

	[IDTag(16)]
	// RVA: 0x43B0E28 Offset: 0x43B0E28 VA: 0x43B0E28
	public static BaseItemInfo op_Implicit(VeteranStoreDesc VeteranStoreDesc) { }

	[IDTag(15)]
	// RVA: 0x43B0FF4 Offset: 0x43B0FF4 VA: 0x43B0FF4
	public static BaseItemInfo op_Implicit(GiftItem giftItem) { }

	[IDTag(11)]
	// RVA: 0x43B11C4 Offset: 0x43B11C4 VA: 0x43B11C4
	public static BaseItemInfo op_Implicit(FlashStoreGoodsDesc exchangeItemDesc) { }

	[IDTag(12)]
	// RVA: 0x43B1398 Offset: 0x43B1398 VA: 0x43B1398
	public static BaseItemInfo op_Implicit(ExchangeStoreItemDesc exchangeItemDesc) { }

	[IDTag(5)]
	// RVA: 0x43B1568 Offset: 0x43B1568 VA: 0x43B1568
	public static BaseItemInfo op_Implicit(ClanDiamondAwardSettingDesc awardDesc) { }

	[IDTag(19)]
	// RVA: 0x43B17B8 Offset: 0x43B17B8 VA: 0x43B17B8
	public static BaseItemInfo op_Implicit(RelayMartShopDesc relayMartStoreItemDesc) { }

	[IDTag(20)]
	// RVA: 0x43B1984 Offset: 0x43B1984 VA: 0x43B1984
	public static BaseItemInfo op_Implicit(PetInfo petData) { }

	[IDTag(6)]
	// RVA: 0x43B1B38 Offset: 0x43B1B38 VA: 0x43B1B38
	public static BaseItemInfo op_Implicit(BigEventStoreCommodityDesc commodityDesc) { }

	[IDTag(10)]
	// RVA: 0x43B1D00 Offset: 0x43B1D00 VA: 0x43B1D00
	public static BaseItemInfo op_Implicit(WeaponSkinUpdateItemDesc weaponSkinItemDesc) { }

	[IDTag(21)]
	// RVA: 0x43B1EB8 Offset: 0x43B1EB8 VA: 0x43B1EB8
	public static BaseItemInfo op_Implicit(ChestSpecialExchangeDesc awardItem) { }

	[IDTag(9)]
	// RVA: 0x43B20A4 Offset: 0x43B20A4 VA: 0x43B20A4
	public static BaseItemInfo op_Implicit(DrawShopWheelExchangeDesc exchangeDesc) { }

	// RVA: 0x43AC028 Offset: 0x43AC028 VA: 0x43AC028
	public bool IsGold() { }

	// RVA: 0x43ABF44 Offset: 0x43ABF44 VA: 0x43ABF44
	public bool IsGem() { }

	// RVA: 0x43AC10C Offset: 0x43AC10C VA: 0x43AC10C
	public bool IsExp() { }

	// RVA: 0x43ACB7C Offset: 0x43ACB7C VA: 0x43ACB7C
	public bool IsLink() { }

	// RVA: 0x43B2288 Offset: 0x43B2288 VA: 0x43B2288
	public bool IsHippoCrisisItem() { }

	// RVA: 0x43B22EC Offset: 0x43B22EC VA: 0x43B22EC
	public string GetName() { }

	// RVA: 0x43B252C Offset: 0x43B252C VA: 0x43B252C
	public uint GetCount() { }

	// RVA: 0x43B258C Offset: 0x43B258C VA: 0x43B258C
	public string GetDescription() { }

	// RVA: 0x43ABFCC Offset: 0x43ABFCC VA: 0x43ABFCC
	public void SetGemId() { }

	// RVA: 0x43AC0B0 Offset: 0x43AC0B0 VA: 0x43AC0B0
	public void SetGoldId() { }

	// RVA: 0x43AC194 Offset: 0x43AC194 VA: 0x43AC194
	public void SetExpId() { }

	// RVA: 0x43B2788 Offset: 0x43B2788 VA: 0x43B2788
	public BaseItemInfo DeepCopy() { }

	// RVA: 0x43B28BC Offset: 0x43B28BC VA: 0x43B28BC
	private static void .cctor() { }
}
