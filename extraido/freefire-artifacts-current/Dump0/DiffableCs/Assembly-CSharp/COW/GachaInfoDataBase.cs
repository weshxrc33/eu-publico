// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaInfoDataBase // TypeDefIndex: 25125
{

	// Fields
	[CompilerGenerated]
	private uint <GachaID>k__BackingField; // 0x10
	[CompilerGenerated]
	private ulong <NextFreeDrawTime>k__BackingField; // 0x18
	[CompilerGenerated]
	private GachaInfo <GachaInfo>k__BackingField; // 0x20
	[CompilerGenerated]
	private GachaDesc <GachaDesc>k__BackingField; // 0x28
	[CompilerGenerated]
	private ClientChestType <ChestType>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<uint> <AvatarList>k__BackingField; // 0x38
	[CompilerGenerated]
	private Dictionary<uint, List<GachaShowItem>> <RewardsPoolListDic>k__BackingField; // 0x40
	[CompilerGenerated]
	private Dictionary<uint, bool> <PrizePreOwnedDic>k__BackingField; // 0x48
	[CompilerGenerated]
	private HashSet<uint> <RemovedRewardsSet>k__BackingField; // 0x50
	[CompilerGenerated]
	private GachaShowItem <SuperGrandPrize>k__BackingField; // 0x58
	[CompilerGenerated]
	private GachaRuleInfo <GachaRule>k__BackingField; // 0x60
	[CompilerGenerated]
	private uint <SuperGrandPrizeItemId>k__BackingField; // 0x68
	[CompilerGenerated]
	private uint <SuperGrandPrizeItemNum>k__BackingField; // 0x6C
	[CompilerGenerated]
	private uint <SuperGrandPrizeItemDuration>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <FirstSuperGrandPrizeDrawCount>k__BackingField; // 0x74
	[CompilerGenerated]
	private uint <ExpectedSuperGrandPrizeDrawCount>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <GotFirstSuperGrandPrizeByExchange>k__BackingField; // 0x7C

	// Properties
	public uint GachaID { get; set; }
	public ulong NextFreeDrawTime { get; set; }
	public GachaInfo GachaInfo { get; set; }
	public GachaDesc GachaDesc { get; set; }
	public ClientChestType ChestType { get; set; }
	public List<uint> AvatarList { get; set; }
	public Dictionary<uint, List<GachaShowItem>> RewardsPoolListDic { get; set; }
	public Dictionary<uint, bool> PrizePreOwnedDic { get; set; }
	public HashSet<uint> RemovedRewardsSet { get; set; }
	public GachaShowItem SuperGrandPrize { get; set; }
	public GachaRuleInfo GachaRule { get; set; }
	public uint SuperGrandPrizeItemId { get; set; }
	public uint SuperGrandPrizeItemNum { get; set; }
	public uint SuperGrandPrizeItemDuration { get; set; }
	public int FirstSuperGrandPrizeDrawCount { get; set; }
	public uint ExpectedSuperGrandPrizeDrawCount { get; set; }
	public bool GotFirstSuperGrandPrizeByExchange { get; set; }
	public float LuckyPercent { get; }
	public bool HasFreeDraw { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45B74F0 Offset: 0x45B74F0 VA: 0x45B74F0
	public uint get_GachaID() { }

	[CompilerGenerated]
	// RVA: 0x45B74F8 Offset: 0x45B74F8 VA: 0x45B74F8
	protected void set_GachaID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45B7500 Offset: 0x45B7500 VA: 0x45B7500
	public ulong get_NextFreeDrawTime() { }

	[CompilerGenerated]
	// RVA: 0x45B7508 Offset: 0x45B7508 VA: 0x45B7508
	protected void set_NextFreeDrawTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x45B7510 Offset: 0x45B7510 VA: 0x45B7510
	public GachaInfo get_GachaInfo() { }

	[CompilerGenerated]
	// RVA: 0x45B7518 Offset: 0x45B7518 VA: 0x45B7518
	protected void set_GachaInfo(GachaInfo value) { }

	[CompilerGenerated]
	// RVA: 0x45B7520 Offset: 0x45B7520 VA: 0x45B7520
	public GachaDesc get_GachaDesc() { }

	[CompilerGenerated]
	// RVA: 0x45B7528 Offset: 0x45B7528 VA: 0x45B7528
	protected void set_GachaDesc(GachaDesc value) { }

	[CompilerGenerated]
	// RVA: 0x45B7530 Offset: 0x45B7530 VA: 0x45B7530
	public ClientChestType get_ChestType() { }

	[CompilerGenerated]
	// RVA: 0x45B7538 Offset: 0x45B7538 VA: 0x45B7538
	protected void set_ChestType(ClientChestType value) { }

	[CompilerGenerated]
	// RVA: 0x45B7540 Offset: 0x45B7540 VA: 0x45B7540
	public List<uint> get_AvatarList() { }

	[CompilerGenerated]
	// RVA: 0x45B7548 Offset: 0x45B7548 VA: 0x45B7548
	protected void set_AvatarList(List<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45B7550 Offset: 0x45B7550 VA: 0x45B7550
	public Dictionary<uint, List<GachaShowItem>> get_RewardsPoolListDic() { }

	[CompilerGenerated]
	// RVA: 0x45B7558 Offset: 0x45B7558 VA: 0x45B7558
	protected void set_RewardsPoolListDic(Dictionary<uint, List<GachaShowItem>> value) { }

	[CompilerGenerated]
	// RVA: 0x45B7560 Offset: 0x45B7560 VA: 0x45B7560
	public Dictionary<uint, bool> get_PrizePreOwnedDic() { }

	[CompilerGenerated]
	// RVA: 0x45B7568 Offset: 0x45B7568 VA: 0x45B7568
	protected void set_PrizePreOwnedDic(Dictionary<uint, bool> value) { }

	[CompilerGenerated]
	// RVA: 0x45B7570 Offset: 0x45B7570 VA: 0x45B7570
	public HashSet<uint> get_RemovedRewardsSet() { }

	[CompilerGenerated]
	// RVA: 0x45B7578 Offset: 0x45B7578 VA: 0x45B7578
	protected void set_RemovedRewardsSet(HashSet<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x45B7580 Offset: 0x45B7580 VA: 0x45B7580
	public GachaShowItem get_SuperGrandPrize() { }

	[CompilerGenerated]
	// RVA: 0x45B7588 Offset: 0x45B7588 VA: 0x45B7588
	protected void set_SuperGrandPrize(GachaShowItem value) { }

	[CompilerGenerated]
	// RVA: 0x45B7590 Offset: 0x45B7590 VA: 0x45B7590
	public GachaRuleInfo get_GachaRule() { }

	[CompilerGenerated]
	// RVA: 0x45B7598 Offset: 0x45B7598 VA: 0x45B7598
	protected void set_GachaRule(GachaRuleInfo value) { }

	[CompilerGenerated]
	// RVA: 0x45B75A0 Offset: 0x45B75A0 VA: 0x45B75A0
	public uint get_SuperGrandPrizeItemId() { }

	[CompilerGenerated]
	// RVA: 0x45B75A8 Offset: 0x45B75A8 VA: 0x45B75A8
	protected void set_SuperGrandPrizeItemId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45B75B0 Offset: 0x45B75B0 VA: 0x45B75B0
	public uint get_SuperGrandPrizeItemNum() { }

	[CompilerGenerated]
	// RVA: 0x45B75B8 Offset: 0x45B75B8 VA: 0x45B75B8
	protected void set_SuperGrandPrizeItemNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45B75C0 Offset: 0x45B75C0 VA: 0x45B75C0
	public uint get_SuperGrandPrizeItemDuration() { }

	[CompilerGenerated]
	// RVA: 0x45B75C8 Offset: 0x45B75C8 VA: 0x45B75C8
	protected void set_SuperGrandPrizeItemDuration(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45B75D0 Offset: 0x45B75D0 VA: 0x45B75D0
	public int get_FirstSuperGrandPrizeDrawCount() { }

	[CompilerGenerated]
	// RVA: 0x45B75D8 Offset: 0x45B75D8 VA: 0x45B75D8
	protected void set_FirstSuperGrandPrizeDrawCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x45B75E0 Offset: 0x45B75E0 VA: 0x45B75E0
	public uint get_ExpectedSuperGrandPrizeDrawCount() { }

	[CompilerGenerated]
	// RVA: 0x45B75E8 Offset: 0x45B75E8 VA: 0x45B75E8
	protected void set_ExpectedSuperGrandPrizeDrawCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45B75F0 Offset: 0x45B75F0 VA: 0x45B75F0
	public bool get_GotFirstSuperGrandPrizeByExchange() { }

	[CompilerGenerated]
	// RVA: 0x45B75F8 Offset: 0x45B75F8 VA: 0x45B75F8
	public void set_GotFirstSuperGrandPrizeByExchange(bool value) { }

	// RVA: 0x45B7600 Offset: 0x45B7600 VA: 0x45B7600
	public float get_LuckyPercent() { }

	// RVA: 0x45B7678 Offset: 0x45B7678 VA: 0x45B7678
	public bool get_HasFreeDraw() { }

	// RVA: 0x45B7730 Offset: 0x45B7730 VA: 0x45B7730
	public void ProcessInfoData(GachaInfo gachaInfo) { }

	// RVA: 0x45B78A8 Offset: 0x45B78A8 VA: 0x45B78A8 Slot: 4
	protected virtual void OnUpdateInfoData() { }

	// RVA: 0x45B7A38 Offset: 0x45B7A38 VA: 0x45B7A38 Slot: 5
	public virtual void UpdateByGachaResult(CSLotteryRes gachaResult, UIModelGacha.GachaDrawType drawType = 0) { }

	// RVA: 0x45B79D4 Offset: 0x45B79D4 VA: 0x45B79D4
	private void UpdateSuperGrandPrizeDrawInfo() { }

	// RVA: 0x45B7DE4 Offset: 0x45B7DE4 VA: 0x45B7DE4
	public void GotSuperGrandPrizeByExchange() { }

	// RVA: 0x45B7BE0 Offset: 0x45B7BE0 VA: 0x45B7BE0
	protected void UpdateRewardsRemoveState(uint[] rewardIds) { }

	// RVA: 0x45B7E64 Offset: 0x45B7E64 VA: 0x45B7E64
	public void InitLuckySpinState(uint chestId, uint subChestId) { }

	// RVA: 0x45B7D24 Offset: 0x45B7D24 VA: 0x45B7D24
	protected void UpdateLuckySpinState(bool isluckySpin) { }

	// RVA: 0x45B7F04 Offset: 0x45B7F04 VA: 0x45B7F04
	protected void ComposeExtraDesc(GachaDesc desc) { }

	// RVA: 0x45B8028 Offset: 0x45B8028 VA: 0x45B8028
	protected void ComposeShowReward(GachaDesc desc) { }

	// RVA: 0x45B8334 Offset: 0x45B8334 VA: 0x45B8334
	protected void ProcessGachaRule(GachaDesc desc) { }

	// RVA: 0x45B8910 Offset: 0x45B8910 VA: 0x45B8910
	public void InitFreeDraw(GachaFreeDrawInfo freeDraw) { }

	// RVA: 0x45B8A04 Offset: 0x45B8A04 VA: 0x45B8A04
	public void ResetGachaFreeDraw() { }

	// RVA: 0x45B7820 Offset: 0x45B7820 VA: 0x45B7820
	protected void UpdateFreeDrawByGachaInfo() { }

	// RVA: 0x45B8AC4 Offset: 0x45B8AC4 VA: 0x45B8AC4
	public bool UpdateFreeDrawByGachaResult(ulong nextFreeTime) { }

	// RVA: 0x45B8B58 Offset: 0x45B8B58 VA: 0x45B8B58
	public void ClearDescData() { }

	// RVA: 0x45B8C20 Offset: 0x45B8C20 VA: 0x45B8C20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 25124
{

	// Fields
	public string url; // 0x10
	public GachaInfoDataBase <>4__this; // 0x18

	// Methods

	// RVA: 0x45B88C8 Offset: 0x45B88C8 VA: 0x45B88C8
	public void .ctor() { }

	// RVA: 0x45B8C28 Offset: 0x45B8C28 VA: 0x45B8C28
	internal void <ProcessGachaRule>b__0() { }
}
