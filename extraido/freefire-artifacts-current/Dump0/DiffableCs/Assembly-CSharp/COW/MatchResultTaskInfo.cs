// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchResultTaskInfo // TypeDefIndex: 24913
{

	// Fields
	public uint claimReqID; // 0x10
	public uint status; // 0x14
	public uint currentValue; // 0x18
	public uint currentValue2; // 0x1C
	public uint beforeValue; // 0x20
	public uint beforeValue2; // 0x24
	public int targetValue; // 0x28
	public int targetValue2; // 0x2C
	public string challengeDesc; // 0x30
	public byte countType; // 0x38
	public byte displayType; // 0x39
	public bool isTeamWork; // 0x3A
	public bool needTransTime; // 0x3B
	public bool needTransTime2; // 0x3C
	public MatchResultTaskType taskType; // 0x40
	public string titleText; // 0x48
	public List<BaseItemInfo> awardList; // 0x50
	public uint activeness; // 0x58
	public uint weekId; // 0x5C
	public ChallengeType challengeType; // 0x60
	public bool isHasProgressInMatch; // 0x61
	public bool isRankTask; // 0x62
	public string iconCdnUrl; // 0x68
	public bool subGroup; // 0x70
	public ulong CountDownTime; // 0x78

	// Methods

	// RVA: 0x453F974 Offset: 0x453F974 VA: 0x453F974
	public void .ctor(uint claimReqID, uint status, uint currentValue, uint currentValue2, uint beforeValue, uint beforeValue2, int targetValue, int targetValue2, string challengeDesc, byte countType, byte displayType, bool isTeamWork, bool needTransTime, bool needTransTime2, MatchResultTaskType taskType, List<BaseItemInfo> awardList, ChallengeType challengeType, bool isRankTask) { }

	// RVA: 0x455127C Offset: 0x455127C VA: 0x455127C
	public void .ctor(uint awardID, uint state, uint curValue, uint beforeVal, int targetVal, string desc, MatchResultTaskType taskType, List<BaseItemInfo> awardList, uint activeness) { }

	// RVA: 0x4551324 Offset: 0x4551324 VA: 0x4551324
	public void .ctor(uint awardID, uint state, uint curValue, uint beforeVal, int targetVal, string desc, MatchResultTaskType taskType, List<BaseItemInfo> awardList) { }

	// RVA: 0x45405BC Offset: 0x45405BC VA: 0x45405BC
	public void .ctor(uint state, uint curValue, uint beforeVal, int targetVal, string desc, MatchResultTaskType taskType, List<BaseItemInfo> awardList, ChallengeType challengeType) { }

	// RVA: 0x45513C0 Offset: 0x45513C0 VA: 0x45513C0
	public void .ctor(ClientActivityDesc desc, ActivityClientInfo oldInfo, ActivityUpdateInfo newInfo, MatchResultTaskType taskType, bool isHasProgressInMatch) { }

	// RVA: 0x454281C Offset: 0x454281C VA: 0x454281C
	public void .ctor() { }
}
