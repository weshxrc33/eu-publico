// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EPChallengeData // TypeDefIndex: 11448
{

	// Fields
	protected BaseItemInfo[] RewardLst; // 0x10
	public string ChallengeDesc; // 0x18
	public uint EPEventID; // 0x20
	public uint ChallengeId; // 0x24
	public int TargetValue; // 0x28
	public int TargetValue2; // 0x2C
	public uint AwardID; // 0x30
	public int AwardNum; // 0x34
	public uint AwardTime; // 0x38
	public int SpecialChallenge; // 0x3C
	public uint Group; // 0x40
	public EInventory.AwardType AwardType; // 0x44
	public ChallengeType ChallengeType; // 0x48
	public byte CountType; // 0x49
	public byte DisplayType; // 0x4A
	public bool isTeamWork; // 0x4B
	public bool isEPOnly; // 0x4C
	public string GoPos; // 0x50
	public uint condition1Type; // 0x58
	public uint condition2Type; // 0x5C
	protected bool hasProcessRewardList; // 0x60
	public bool IsRankTask; // 0x61

	// Methods

	// RVA: 0x4881538 Offset: 0x4881538 VA: 0x4881538 Slot: 4
	protected virtual void DoCreateRewardList() { }

	// RVA: 0x4881674 Offset: 0x4881674 VA: 0x4881674
	protected BaseItemInfo CreateAwardInfo() { }

	// RVA: 0x4881764 Offset: 0x4881764 VA: 0x4881764
	public BaseItemInfo[] GetRewardLst() { }

	// RVA: 0x48817BC Offset: 0x48817BC VA: 0x48817BC
	public static EPChallengeData op_Implicit(EPWeeklyQuestData weekData) { }

	// RVA: 0x4881934 Offset: 0x4881934 VA: 0x4881934
	public void .ctor() { }
}
