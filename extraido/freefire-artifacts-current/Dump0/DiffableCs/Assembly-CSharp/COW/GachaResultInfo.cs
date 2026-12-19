// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaResultInfo // TypeDefIndex: 25116
{

	// Fields
	public uint gachaId; // 0x10
	public bool hasBundleOpened; // 0x14
	public UIModelGacha.GachaDrawType gachaType; // 0x18
	public List<ExchangedAward> lotteries; // 0x20
	public List<ItemTagInfo> launchTagInfos; // 0x28
	public List<uint> showitemids; // 0x30
	public List<ExchangedAward> lotteriesExcludeBundleOpened; // 0x38
	public List<ExchangedAward> lotteriesBundleOpened; // 0x40
	public List<ExchangedAward_Gacha> lotteriesBeforeOpenBundle; // 0x48
	public List<ExchangedAward_Gacha> lotteriesAfterOpenBundle; // 0x50
	public bool hasSuperGrandPrize; // 0x58
	public bool isFirstSuperGrandPrize; // 0x59
	public uint grandPrizeCount; // 0x5C
	public Dictionary<uint, uint> removedPrizeIdToDrawCount; // 0x60
	public Dictionary<uint, float> removedPrizeIdToLuckyPoints; // 0x68
	public CompletionExtraRewardClaim completionClaim; // 0x70

	// Methods

	// RVA: 0x45AE8C0 Offset: 0x45AE8C0 VA: 0x45AE8C0
	public bool HasCompletionExtraReward() { }

	// RVA: 0x45AE978 Offset: 0x45AE978 VA: 0x45AE978
	public void ProcessGachaResultInfo1(uint chestID, UIModelGacha.GachaDrawType drawType, CSLotteryRes gachaResult) { }

	// RVA: 0x45AFF9C Offset: 0x45AFF9C VA: 0x45AFF9C
	public void ProcessGachaResultInfo2() { }

	// RVA: 0x45B0740 Offset: 0x45B0740 VA: 0x45B0740
	private bool IsGachaRewardRemoved(uint chestID, uint id) { }

	// RVA: 0x45B0948 Offset: 0x45B0948 VA: 0x45B0948
	private bool IsComplimentary(uint chestID, uint id) { }

	[IDTag(1)]
	// RVA: 0x45B0B10 Offset: 0x45B0B10 VA: 0x45B0B10
	internal static int CompareAwardList(ExchangedAward a, ExchangedAward b) { }

	[IDTag(0)]
	// RVA: 0x45B0D68 Offset: 0x45B0D68 VA: 0x45B0D68
	private int CompareAwardList(ExchangedAward_Gacha a, ExchangedAward_Gacha b) { }

	// RVA: 0x45B125C Offset: 0x45B125C VA: 0x45B125C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 25110
{

	// Fields
	public CSLotteryRes gachaResult; // 0x10

	// Methods

	// RVA: 0x45AFF3C Offset: 0x45AFF3C VA: 0x45AFF3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_1 // TypeDefIndex: 25111
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45AFF84 Offset: 0x45AFF84 VA: 0x45AFF84
	public void .ctor() { }

	// RVA: 0x45B13D8 Offset: 0x45B13D8 VA: 0x45B13D8
	internal bool <ProcessGachaResultInfo1>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_2 // TypeDefIndex: 25112
{

	// Fields
	public int i; // 0x10
	public GachaResultInfo.<>c__DisplayClass17_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x45AFF8C Offset: 0x45AFF8C VA: 0x45AFF8C
	public void .ctor() { }

	// RVA: 0x45B13FC Offset: 0x45B13FC VA: 0x45B13FC
	internal bool <ProcessGachaResultInfo1>b__1(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_3 // TypeDefIndex: 25113
{

	// Fields
	public int i; // 0x10
	public GachaResultInfo.<>c__DisplayClass17_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x45AFF94 Offset: 0x45AFF94 VA: 0x45AFF94
	public void .ctor() { }

	// RVA: 0x45B1454 Offset: 0x45B1454 VA: 0x45B1454
	internal bool <ProcessGachaResultInfo1>b__2(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 25114
{

	// Fields
	public GachaDoubleWheelInfo dwInfo; // 0x10

	// Methods

	// RVA: 0x45B0B00 Offset: 0x45B0B00 VA: 0x45B0B00
	public void .ctor() { }

	// RVA: 0x45B14AC Offset: 0x45B14AC VA: 0x45B14AC
	internal bool <IsGachaRewardRemoved>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 25115
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45B0B08 Offset: 0x45B0B08 VA: 0x45B0B08
	public void .ctor() { }

	// RVA: 0x45B14DC Offset: 0x45B14DC VA: 0x45B14DC
	internal bool <IsComplimentary>b__0(GachaShowItem x) { }
}
