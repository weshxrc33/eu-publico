// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaDoubleWheelInfo : GachaPackageInfoData // TypeDefIndex: 25138
{

	// Fields
	public uint TotalRound; // 0x84
	public uint CurrentRound; // 0x88
	public List<GachaShowItem> CurrentRoundCommonRewards; // 0x90
	public List<GachaShowItem> GrandPrizes; // 0x98
	public List<uint> CurrentRoundRemovedRewards; // 0xA0
	public List<uint> RemovedGrandPrizes; // 0xA8
	public GachaShowItem Key; // 0xB0
	public uint LuckySpinCount; // 0xB8
	public uint NewRemovedCommonReward; // 0xBC
	public uint NewRemovedGrandPrize; // 0xC0
	public uint GrandPrizeSequence; // 0xC4
	public uint ComplimentarySpins; // 0xC8
	public List<GachaShowItem> ComplimentaryRewards; // 0xD0
	public uint CurrencyRefund; // 0xD8
	public List<uint> CarouselModelList; // 0xE0

	// Properties
	public uint OwnedPrizeCount { get; }
	public bool IsFinished { get; }

	// Methods

	// RVA: 0x45BCB80 Offset: 0x45BCB80 VA: 0x45BCB80
	public void ClearCache() { }

	// RVA: 0x45BCC34 Offset: 0x45BCC34 VA: 0x45BCC34
	public uint get_OwnedPrizeCount() { }

	// RVA: 0x45BCF44 Offset: 0x45BCF44 VA: 0x45BCF44
	public bool get_IsFinished() { }

	// RVA: 0x45BCFB4 Offset: 0x45BCFB4 VA: 0x45BCFB4 Slot: 7
	protected override void OnProcessDescData(GachaDesc gachaRes) { }

	// RVA: 0x45BD580 Offset: 0x45BD580 VA: 0x45BD580 Slot: 4
	protected override void OnUpdateInfoData() { }

	// RVA: 0x45BE03C Offset: 0x45BE03C VA: 0x45BE03C Slot: 5
	public override void UpdateByGachaResult(CSLotteryRes gachaResult, UIModelGacha.GachaDrawType drawType = 0) { }

	// RVA: 0x45BDC20 Offset: 0x45BDC20 VA: 0x45BDC20
	private void RefreshCurrentRoundCommonRewards() { }

	// RVA: 0x45BED38 Offset: 0x45BED38 VA: 0x45BED38
	public uint LimitPurchaseCurCnt() { }

	// RVA: 0x45BEFA0 Offset: 0x45BEFA0 VA: 0x45BEFA0
	public uint LimitPurchaseCnt() { }

	// RVA: 0x45BF1E4 Offset: 0x45BF1E4 VA: 0x45BF1E4
	public uint GetOriginalOneBuyPrice() { }

	// RVA: 0x45BF3A8 Offset: 0x45BF3A8 VA: 0x45BF3A8
	public uint GetLimitOneBuyPrice() { }

	// RVA: 0x45BF56C Offset: 0x45BF56C VA: 0x45BF56C
	public uint GetMultiSpinsCount() { }

	// RVA: 0x45BF678 Offset: 0x45BF678 VA: 0x45BF678
	public uint GetOriginalMultiBuyPrice() { }

	// RVA: 0x45BF8A0 Offset: 0x45BF8A0 VA: 0x45BF8A0
	public uint GetLimitMultiBuyPrice() { }

	// RVA: 0x45BFAC8 Offset: 0x45BFAC8 VA: 0x45BFAC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x45BFC38 Offset: 0x45BFC38 VA: 0x45BFC38
	private bool <LimitPurchaseCurCnt>b__24_0(ClientDoubleWheelPrice x) { }

	[CompilerGenerated]
	// RVA: 0x45BFC5C Offset: 0x45BFC5C VA: 0x45BFC5C
	private bool <LimitPurchaseCnt>b__25_0(ClientDoubleWheelPrice x) { }

	[CompilerGenerated]
	// RVA: 0x45BFC80 Offset: 0x45BFC80 VA: 0x45BFC80
	private bool <GetOriginalOneBuyPrice>b__26_0(ClientDoubleWheelPrice x) { }

	[CompilerGenerated]
	// RVA: 0x45BFCA4 Offset: 0x45BFCA4 VA: 0x45BFCA4
	private bool <GetLimitOneBuyPrice>b__27_0(ClientDoubleWheelPrice x) { }

	[CompilerGenerated]
	// RVA: 0x45BFCC8 Offset: 0x45BFCC8 VA: 0x45BFCC8
	private bool <GetOriginalMultiBuyPrice>b__29_0(ClientDoubleWheelPrice x) { }

	[CompilerGenerated]
	// RVA: 0x45BFCEC Offset: 0x45BFCEC VA: 0x45BFCEC
	private bool <GetLimitMultiBuyPrice>b__30_0(ClientDoubleWheelPrice x) { }

	// RVA: 0x45BFD10 Offset: 0x45BFD10 VA: 0x45BFD10
	public void <>iFixBaseProxy_OnProcessDescData(GachaDesc P0) { }

	// RVA: 0x45BFD70 Offset: 0x45BFD70 VA: 0x45BFD70
	public void <>iFixBaseProxy_OnUpdateInfoData() { }

	// RVA: 0x45BFD74 Offset: 0x45BFD74 VA: 0x45BFD74
	public void <>iFixBaseProxy_UpdateByGachaResult(CSLotteryRes P0, UIModelGacha.GachaDrawType P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 25131
{

	// Fields
	public GachaShowItem prize; // 0x10

	// Methods

	// RVA: 0x45BCF3C Offset: 0x45BCF3C VA: 0x45BCF3C
	public void .ctor() { }

	// RVA: 0x45BFD78 Offset: 0x45BFD78 VA: 0x45BFD78
	internal bool <get_OwnedPrizeCount>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 25132
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45BDC18 Offset: 0x45BDC18 VA: 0x45BDC18
	public void .ctor() { }

	// RVA: 0x45BFD9C Offset: 0x45BFD9C VA: 0x45BFD9C
	internal bool <OnUpdateInfoData>b__0(GachaShowItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_1 // TypeDefIndex: 25133
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45BE034 Offset: 0x45BE034 VA: 0x45BE034
	public void .ctor() { }

	// RVA: 0x45BFDC0 Offset: 0x45BFDC0 VA: 0x45BFDC0
	internal bool <OnUpdateInfoData>b__1(GachaShowItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 25134
{

	// Fields
	public CSLotteryRes gachaResult; // 0x10

	// Methods

	// RVA: 0x45BED18 Offset: 0x45BED18 VA: 0x45BED18
	public void .ctor() { }

	// RVA: 0x45BFDE4 Offset: 0x45BFDE4 VA: 0x45BFDE4
	internal bool <UpdateByGachaResult>b__0(GachaShowItem x) { }

	// RVA: 0x45BFE28 Offset: 0x45BFE28 VA: 0x45BFE28
	internal bool <UpdateByGachaResult>b__1(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_1 // TypeDefIndex: 25135
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45BED20 Offset: 0x45BED20 VA: 0x45BED20
	public void .ctor() { }

	// RVA: 0x45BFE6C Offset: 0x45BFE6C VA: 0x45BFE6C
	internal bool <UpdateByGachaResult>b__2(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_2 // TypeDefIndex: 25136
{

	// Fields
	public uint lastRound; // 0x10
	public Predicate<ClientDoubleWheelPrice> <>9__3; // 0x18

	// Methods

	// RVA: 0x45BED28 Offset: 0x45BED28 VA: 0x45BED28
	public void .ctor() { }

	// RVA: 0x45BFE90 Offset: 0x45BFE90 VA: 0x45BFE90
	internal bool <UpdateByGachaResult>b__3(ClientDoubleWheelPrice x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_3 // TypeDefIndex: 25137
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x45BED30 Offset: 0x45BED30 VA: 0x45BED30
	public void .ctor() { }

	// RVA: 0x45BFEB4 Offset: 0x45BFEB4 VA: 0x45BFEB4
	internal bool <UpdateByGachaResult>b__4(GachaShowItem item) { }

	// RVA: 0x45BFED8 Offset: 0x45BFED8 VA: 0x45BFED8
	internal bool <UpdateByGachaResult>b__5(GachaShowItem item) { }
}
