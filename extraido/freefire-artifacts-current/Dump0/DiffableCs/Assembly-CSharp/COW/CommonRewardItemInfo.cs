// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonRewardItemInfo // TypeDefIndex: 20196
{

	// Fields
	public BaseItemInfo m_OriInfo; // 0x10
	public BaseItemInfo m_EchInfo; // 0x18
	public BaseItemInfo m_EchInfo2; // 0x20
	public CSSharedItemData m_ItemData; // 0x28
	public uint m_Order; // 0x30
	public bool IsDropUpBuffed; // 0x34
	public bool IsSpecialLegendToken; // 0x35
	public uint m_GachaId; // 0x38
	public uint m_GachaShowItemId; // 0x3C
	public bool IsGacha; // 0x40
	public bool IsGachaRewardRemoved; // 0x41
	public bool IsGachaGrandPrize; // 0x42
	public GachaLuckyData m_GachaLuckyData; // 0x48
	public uint m_PermanentBeforeValue; // 0x50
	public uint m_PermanentAfterValue; // 0x54
	public bool m_IsLevelUpSpecialReward; // 0x58
	public int m_SortIndex; // 0x5C
	public bool m_IsComplimentary; // 0x60
	public bool m_IsBonusIndicator; // 0x61
	public bool m_IsCurrenyRefund; // 0x62
	public bool m_IsHippoCrisisItem; // 0x63
	public bool m_IsGachaExchange; // 0x64
	public bool m_IsDrawShopExchange; // 0x65
	public bool m_IsGachaAutoOpenBundle; // 0x66
	public bool m_IsGachaBundleAutoOpened; // 0x67
	public bool m_IsOpenedByAutoOpenTreasureBox; // 0x68
	public bool m_IsBeforeBundleOpen; // 0x69
	public bool m_IsDrawShopLimitedAndNormalItem; // 0x6A
	public ESharedGacha.RareType m_IchisTier; // 0x6C
	public uint m_source_item_id; // 0x70
	public CommonRewardItemInfo.RewardLevel rewardLevel; // 0x74

	// Properties
	public int SourceType { get; }
	public int TimeLimitDataType { get; }

	// Methods

	// RVA: 0x2FB04B0 Offset: 0x2FB04B0 VA: 0x2FB04B0
	public CommonRewardItemInfo DeepCopy() { }

	// RVA: 0x2FB062C Offset: 0x2FB062C VA: 0x2FB062C
	public int get_SourceType() { }

	// RVA: 0x2FB073C Offset: 0x2FB073C VA: 0x2FB073C
	public int get_TimeLimitDataType() { }

	// RVA: 0x2FB07C8 Offset: 0x2FB07C8 VA: 0x2FB07C8
	public static CommonRewardItemInfo.RewardLevel CalRewardLevelRange(uint level) { }

	[IDTag(1)]
	// RVA: 0x2FB083C Offset: 0x2FB083C VA: 0x2FB083C
	public static CommonRewardItemInfo op_Implicit(ExchangedAward awardItem) { }

	[IDTag(4)]
	// RVA: 0x2FB0C20 Offset: 0x2FB0C20 VA: 0x2FB0C20
	public static CommonRewardItemInfo op_Implicit(ExchangedAwardTCP awardItem) { }

	// RVA: 0x2FB0DB8 Offset: 0x2FB0DB8 VA: 0x2FB0DB8
	public static CommonRewardItemInfo GetRewardInfoWithLaunchTagData(ExchangedAward awardItem, List<ItemTagInfo> tagList) { }

	[IDTag(2)]
	// RVA: 0x2FB1018 Offset: 0x2FB1018 VA: 0x2FB1018
	public static CommonRewardItemInfo op_Implicit(Item item) { }

	[IDTag(0)]
	// RVA: 0x2FB1154 Offset: 0x2FB1154 VA: 0x2FB1154
	public static CommonRewardItemInfo op_Implicit(BaseItemInfo itemInfo) { }

	[IDTag(5)]
	// RVA: 0x2FB1260 Offset: 0x2FB1260 VA: 0x2FB1260
	public static CommonRewardItemInfo op_Implicit(AwardItemInfo itemInfo) { }

	[IDTag(3)]
	// RVA: 0x2FB136C Offset: 0x2FB136C VA: 0x2FB136C
	public static CommonRewardItemInfo op_Implicit(OptionalBundleShowData itemInfo) { }

	[IDTag(6)]
	// RVA: 0x2FB14B0 Offset: 0x2FB14B0 VA: 0x2FB14B0
	public static CommonRewardItemInfo op_Implicit(HippoCrisisOutGameItemUIData itemInfo) { }

	// RVA: 0x2FB0F98 Offset: 0x2FB0F98 VA: 0x2FB0F98
	public bool CanExchang() { }

	// RVA: 0x2FB0624 Offset: 0x2FB0624 VA: 0x2FB0624
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RewardLevel // TypeDefIndex: 20194
{

	// Fields
	public int value__; // 0x0
	public const CommonRewardItemInfo.RewardLevel NONE = 0;
	public const CommonRewardItemInfo.RewardLevel FIRST = 1;
	public const CommonRewardItemInfo.RewardLevel SECOND = 2;
	public const CommonRewardItemInfo.RewardLevel THIRD = 3;
	public const CommonRewardItemInfo.RewardLevel FOURTH = 4;
	public const CommonRewardItemInfo.RewardLevel FIFTH = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 20195
{

	// Fields
	public ExchangedAward awardItem; // 0x10

	// Methods

	// RVA: 0x2FB0F90 Offset: 0x2FB0F90 VA: 0x2FB0F90
	public void .ctor() { }

	// RVA: 0x2FB15E4 Offset: 0x2FB15E4 VA: 0x2FB15E4
	internal bool <GetRewardInfoWithLaunchTagData>b__0(ItemTagInfo x) { }
}
