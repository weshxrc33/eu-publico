// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BooyahPassBaseItemData // TypeDefIndex: 24747
{

	// Fields
	public bool IsPP; // 0x10
	public EPTarget_Status BaseItemStatus; // 0x14
	public BooyahPassBaseItemType BaseItemType; // 0x18
	public uint BaseItemIndex; // 0x1C
	public uint BaseItemGrade; // 0x20
	public uint ShowRewardPriority; // 0x24
	public AwardDesc AwardBaseItemDesc; // 0x28
	public ESpecialItemWithoutDataType SpecialBPPrivilegeType; // 0x30

	// Methods

	// RVA: 0x44D6358 Offset: 0x44D6358 VA: 0x44D6358
	public static BooyahPassBaseItemData DeepCopy(BooyahPassBaseItemData originData) { }

	// RVA: 0x44D64A4 Offset: 0x44D64A4 VA: 0x44D64A4
	public bool CanItemClaim() { }

	// RVA: 0x44D65B0 Offset: 0x44D65B0 VA: 0x44D65B0
	public bool IsItemLock() { }

	// RVA: 0x44D6688 Offset: 0x44D6688 VA: 0x44D6688
	public bool IsBigRewardBaseItem() { }

	// RVA: 0x44D66EC Offset: 0x44D66EC VA: 0x44D66EC
	public bool IsPrivilegeRewardItem() { }

	// RVA: 0x44D6750 Offset: 0x44D6750 VA: 0x44D6750
	public bool isPreviewRewardItem() { }

	// RVA: 0x44D67B0 Offset: 0x44D67B0 VA: 0x44D67B0
	public static List<BaseItemInfo> ConvertToAvailableRewardItemInfoList(List<BooyahPassBaseItemData> booyahPassBaseItemDataList, List<BaseItemInfo> result) { }

	// RVA: 0x44D6B28 Offset: 0x44D6B28 VA: 0x44D6B28
	public static List<BooyahPassBaseItemData> FilterOutPremiumItemData(List<BooyahPassBaseItemData> booyahPassBaseItemDataList) { }

	// RVA: 0x44D649C Offset: 0x44D649C VA: 0x44D649C
	public void .ctor() { }
}
