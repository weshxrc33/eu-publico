// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskLadderRankUpReward : AutoPopupTask // TypeDefIndex: 14571
{

	// Fields
	private List<LadderLevelData> m_RankUpRewardList; // 0x10
	private bool isBRDone; // 0x18
	private string rankName; // 0x20
	private ResourceID RankIconRes; // 0x28
	private uint rank; // 0x2C
	private OptionalRewardRankInfoWndCfg m_CurrentCfg; // 0x30
	private int m_RankDataIndex; // 0x38

	// Methods

	// RVA: 0x165A544 Offset: 0x165A544 VA: 0x165A544 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x165A59C Offset: 0x165A59C VA: 0x165A59C Slot: 5
	public override bool Do() { }

	// RVA: 0x165AE60 Offset: 0x165AE60 VA: 0x165AE60 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x165A7E4 Offset: 0x165A7E4 VA: 0x165A7E4
	private void ShowBRLadderRankUpReward() { }

	// RVA: 0x165AFF8 Offset: 0x165AFF8 VA: 0x165AFF8
	private void OnLadderRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x165B0D0 Offset: 0x165B0D0 VA: 0x165B0D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14570
{

	// Fields
	public static readonly AutoTaskLadderRankUpReward.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__10_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__10_1; // 0x10

	// Methods

	// RVA: 0x165B1CC Offset: 0x165B1CC VA: 0x165B1CC
	private static void .cctor() { }

	// RVA: 0x165B230 Offset: 0x165B230 VA: 0x165B230
	public void .ctor() { }

	// RVA: 0x165B238 Offset: 0x165B238 VA: 0x165B238
	internal BaseItemInfo <ShowBRLadderRankUpReward>b__10_0(AwardDesc item) { }

	// RVA: 0x165B2C0 Offset: 0x165B2C0 VA: 0x165B2C0
	internal CommonRewardItemInfo <ShowBRLadderRankUpReward>b__10_1(BaseItemInfo item) { }
}
