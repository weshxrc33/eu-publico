// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskHippoCrisisLadderRankReward : AutoPopupTask // TypeDefIndex: 14565
{

	// Fields
	private List<LadderLevelData> m_RankUpRewardList; // 0x10
	private bool isHCDone; // 0x18
	private string rankName; // 0x20
	private ResourceID RankIconRes; // 0x28
	private uint rank; // 0x2C
	private OptionalRewardRankInfoWndCfg m_CurrentCfg; // 0x30
	private int m_RankDataIndex; // 0x38

	// Methods

	// RVA: 0x1657028 Offset: 0x1657028 VA: 0x1657028 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x1657080 Offset: 0x1657080 VA: 0x1657080 Slot: 5
	public override bool Do() { }

	// RVA: 0x1657744 Offset: 0x1657744 VA: 0x1657744 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x16572C8 Offset: 0x16572C8 VA: 0x16572C8
	private void ShowHCLadderRankUpReward() { }

	// RVA: 0x16578DC Offset: 0x16578DC VA: 0x16578DC
	private void OnLadderRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x16579B4 Offset: 0x16579B4 VA: 0x16579B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14564
{

	// Fields
	public static readonly AutoTaskHippoCrisisLadderRankReward.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__10_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__10_1; // 0x10

	// Methods

	// RVA: 0x1657AB0 Offset: 0x1657AB0 VA: 0x1657AB0
	private static void .cctor() { }

	// RVA: 0x1657B14 Offset: 0x1657B14 VA: 0x1657B14
	public void .ctor() { }

	// RVA: 0x1657B1C Offset: 0x1657B1C VA: 0x1657B1C
	internal BaseItemInfo <ShowHCLadderRankUpReward>b__10_0(AwardDesc item) { }

	// RVA: 0x1657BA4 Offset: 0x1657BA4 VA: 0x1657BA4
	internal CommonRewardItemInfo <ShowHCLadderRankUpReward>b__10_1(BaseItemInfo item) { }
}
