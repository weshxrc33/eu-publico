// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AdminAbuseMatchResultData // TypeDefIndex: 25271
{

	// Fields
	public ulong MatchId; // 0x10
	public ulong AccountId; // 0x18
	public bool IsAdminAbuseMatch; // 0x20
	public ulong GameMasterAccountId; // 0x28
	public string GameMasterName; // 0x30
	public int BonusRankPoints; // 0x38
	public bool CompletedBounty; // 0x3C
	public ulong BountyTargetAccountId; // 0x40
	public ulong BountyHunterAccountId; // 0x48
	public uint BountyRewardGems; // 0x50
	public readonly List<uint> BountyRewardItemIds; // 0x58
	public string MatchTime; // 0x60
	public List<AdminAbuseSharePlayerData> SharePlayers; // 0x68
	private readonly Dictionary<ulong, AdminAbusePlayerRewardData> m_RewardsByAccount; // 0x70

	// Properties
	public bool CanShare { get; }

	// Methods

	// RVA: 0x46132E0 Offset: 0x46132E0 VA: 0x46132E0
	public bool get_CanShare() { }

	// RVA: 0x4613340 Offset: 0x4613340 VA: 0x4613340
	public void SetRewards(ulong accountId, IList<AwardDesc> awards) { }

	// RVA: 0x4613430 Offset: 0x4613430 VA: 0x4613430
	public List<BaseItemInfo> GetRewards(ulong accountId) { }

	// RVA: 0x4613510 Offset: 0x4613510 VA: 0x4613510
	public bool HasRewards(ulong accountId) { }

	// RVA: 0x46135FC Offset: 0x46135FC VA: 0x46135FC
	public string GetBonusLabel() { }

	// RVA: 0x46136A0 Offset: 0x46136A0 VA: 0x46136A0
	public string GetGameMasterName() { }

	// RVA: 0x4613764 Offset: 0x4613764 VA: 0x4613764
	public string GetMissionLabel() { }

	// RVA: 0x4613844 Offset: 0x4613844 VA: 0x4613844
	public string GetShareLabel() { }

	// RVA: 0x46138F0 Offset: 0x46138F0 VA: 0x46138F0
	public void .ctor() { }
}
