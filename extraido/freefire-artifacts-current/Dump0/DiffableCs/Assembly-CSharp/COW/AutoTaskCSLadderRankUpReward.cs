// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskCSLadderRankUpReward : AutoPopupTask // TypeDefIndex: 14546
{

	// Fields
	private List<LadderLevelData> m_CSRankUpRewardList; // 0x10
	private bool isCSDone; // 0x18
	private string rankName; // 0x20
	private ResourceID RankIconRes; // 0x28
	private uint rank; // 0x2C
	private OptionalRewardRankInfoWndCfg m_CurrentCfg; // 0x30
	private int m_RankDataIndex; // 0x38

	// Methods

	// RVA: 0x1650458 Offset: 0x1650458 VA: 0x1650458 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x16504B0 Offset: 0x16504B0 VA: 0x16504B0 Slot: 5
	public override bool Do() { }

	// RVA: 0x1650D74 Offset: 0x1650D74 VA: 0x1650D74 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x16506F8 Offset: 0x16506F8 VA: 0x16506F8
	private void ShowCSLadderRankUpReward() { }

	// RVA: 0x1650F0C Offset: 0x1650F0C VA: 0x1650F0C
	private void OnLadderRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x1650FE4 Offset: 0x1650FE4 VA: 0x1650FE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14545
{

	// Fields
	public static readonly AutoTaskCSLadderRankUpReward.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__10_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__10_1; // 0x10

	// Methods

	// RVA: 0x16510E0 Offset: 0x16510E0 VA: 0x16510E0
	private static void .cctor() { }

	// RVA: 0x1651144 Offset: 0x1651144 VA: 0x1651144
	public void .ctor() { }

	// RVA: 0x165114C Offset: 0x165114C VA: 0x165114C
	internal BaseItemInfo <ShowCSLadderRankUpReward>b__10_0(AwardDesc item) { }

	// RVA: 0x16511D4 Offset: 0x16511D4 VA: 0x16511D4
	internal CommonRewardItemInfo <ShowCSLadderRankUpReward>b__10_1(BaseItemInfo item) { }
}
