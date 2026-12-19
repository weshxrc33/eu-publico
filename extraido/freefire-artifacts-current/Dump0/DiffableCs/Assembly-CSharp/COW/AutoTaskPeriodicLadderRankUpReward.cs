// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskPeriodicLadderRankUpReward : AutoPopupTask // TypeDefIndex: 14589
{

	// Fields
	private List<PeriodicRankData> m_PeriodicRankUpRewardList; // 0x10
	private bool isPeriodicDone; // 0x18
	private string rankName; // 0x20
	private ResourceID RankIconRes; // 0x28
	private uint rank; // 0x2C
	private OptionalRewardRankInfoWndCfg m_CurrentCfg; // 0x30

	// Methods

	// RVA: 0x1660408 Offset: 0x1660408 VA: 0x1660408 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x1660460 Offset: 0x1660460 VA: 0x1660460 Slot: 5
	public override bool Do() { }

	// RVA: 0x1660BB0 Offset: 0x1660BB0 VA: 0x1660BB0 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x16606A8 Offset: 0x16606A8 VA: 0x16606A8
	private void ShowPeriodicLadderRankUpReward() { }

	// RVA: 0x1660D48 Offset: 0x1660D48 VA: 0x1660D48
	private void OnLadderRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x1660E1C Offset: 0x1660E1C VA: 0x1660E1C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1660F18 Offset: 0x1660F18 VA: 0x1660F18
	private void <ShowPeriodicLadderRankUpReward>b__9_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14588
{

	// Fields
	public static readonly AutoTaskPeriodicLadderRankUpReward.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__9_1; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__9_2; // 0x10

	// Methods

	// RVA: 0x1660F88 Offset: 0x1660F88 VA: 0x1660F88
	private static void .cctor() { }

	// RVA: 0x1660FEC Offset: 0x1660FEC VA: 0x1660FEC
	public void .ctor() { }

	// RVA: 0x1660FF4 Offset: 0x1660FF4 VA: 0x1660FF4
	internal BaseItemInfo <ShowPeriodicLadderRankUpReward>b__9_1(AwardDesc item) { }

	// RVA: 0x166107C Offset: 0x166107C VA: 0x166107C
	internal CommonRewardItemInfo <ShowPeriodicLadderRankUpReward>b__9_2(BaseItemInfo item) { }
}
