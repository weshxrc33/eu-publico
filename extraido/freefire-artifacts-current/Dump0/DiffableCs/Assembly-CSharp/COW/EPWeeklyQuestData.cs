// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EPWeeklyQuestData // TypeDefIndex: 11450
{

	// Fields
	public BaseItemInfo[] AwardList; // 0x10
	public string ChallengeName; // 0x18
	public string ChallengeDesc; // 0x20
	public DateTime StartTime; // 0x28
	public uint QuestGroup; // 0x30
	public uint QuestId; // 0x34
	public uint EPEventId; // 0x38
	public uint TargetValue; // 0x3C
	public uint TargetValue2; // 0x40
	public uint AwardType; // 0x44
	public uint AwardId; // 0x48
	public uint AwardNum; // 0x4C
	public uint AwardTime; // 0x50
	public uint AwardType2; // 0x54
	public uint AwardId2; // 0x58
	public uint AwardNum2; // 0x5C
	public uint AwardTime2; // 0x60
	public uint AwardType3; // 0x64
	public uint AwardId3; // 0x68
	public uint AwardNum3; // 0x6C
	public uint AwardTime3; // 0x70
	public byte CountType; // 0x74
	public byte ConditionType; // 0x75
	public bool IsEPOnly; // 0x76
	public bool IsTeamWork; // 0x77
	public string GoPos; // 0x78
	public uint condition1Type; // 0x80
	public uint condition2Type; // 0x84
	private bool hasProcessAwardList; // 0x88
	public bool IsRankTask; // 0x89

	// Methods

	// RVA: 0x4881EF8 Offset: 0x4881EF8 VA: 0x4881EF8
	public void .ctor(ChallengeDesc challengeDesc) { }

	// RVA: 0x488193C Offset: 0x488193C VA: 0x488193C
	public BaseItemInfo[] GetRewardList() { }

	// RVA: 0x48820F0 Offset: 0x48820F0 VA: 0x48820F0
	private void CreatRewardList() { }
}
