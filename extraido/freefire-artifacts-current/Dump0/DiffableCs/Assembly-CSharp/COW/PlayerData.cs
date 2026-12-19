// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PlayerData // TypeDefIndex: 27188
{

	// Fields
	public HMGPJFPFGNN id; // 0x10
	public ulong userId; // 0x28
	public uint level; // 0x30
	public byte gsTeamId; // 0x34
	public byte scTeamId; // 0x35
	public byte scMemberId; // 0x36
	public string nickname; // 0x38
	public string originalNickName; // 0x40
	public string teamname; // 0x48
	public string teamnameabbr; // 0x50
	public uint headicon; // 0x58
	public uint teamicon; // 0x5C
	public uint killCount; // 0x60
	public uint titleId; // 0x64
	public uint damage; // 0x68
	public bool isDead; // 0x6C
	public string area; // 0x70
	public uint deadCount; // 0x78
	public uint assistCount; // 0x7C
	public uint survival_time; // 0x80
	public uint avatarID; // 0x84
	public List<uint> clothes; // 0x88
	public List<AccountCollectionCustomItemInfo> customData; // 0x90
	public string SharerNickname; // 0x98
	public HashSet<uint> ClothEffectUnlockItems; // 0xA0
	public uint skinColor; // 0xA8
	public string ClanName; // 0xB0
	public uint ClanBadgeID; // 0xB8
	public uint ClanFrameId; // 0xBC
	public ulong ClanID; // 0xC0
	public uint showWeaponId; // 0xC8
	public uint transformerId; // 0xCC
	public uint groupAnimId; // 0xD0
	public uint BannerId; // 0xD4
	public int TeamIndex; // 0xD8
	public Vector3 lastPosition; // 0xDC
	public Vector3 lastForward; // 0xE8
	public Dictionary<uint, int> itemDic; // 0xF8
	public Player player; // 0x100
	public float headScale; // 0x108
	public uint headAvatarID; // 0x10C
	public int score; // 0x110
	public int factionId; // 0x114
	public uint likeCount; // 0x118
	public uint rank; // 0x11C
	public uint role; // 0x120
	public BadgeInfoInGame badgeInfoInGame; // 0x128
	public bool isSamoAI; // 0x130
	public uint footballGoal; // 0x134
	public uint footballAssist; // 0x138
	public uint knockdownCount; // 0x13C
	public uint healingAmount; // 0x140
	public uint resurrectTeammateCount; // 0x144
	public uint revivalCount; // 0x148
	public int tokenCount; // 0x14C
	public uint[] match_event_achievements; // 0x150
	public uint loadoutID; // 0x158
	public List<uint> originalSkill; // 0x160
	public InGameLeaderBoardTitleInfo inGameLeaderBoardTitleInfo; // 0x168
	public string externalIcon; // 0x170
	public EAccount.ExternalIconStatus externalIconStatus; // 0x178
	public EAccount.ExternalIconShowType externalIconShowType; // 0x17C
	public string LockRegion; // 0x180
	public uint peakRankPos; // 0x188
	public float CSRankRatingPoint; // 0x18C
	public float BRRankRatingPoint; // 0x190
	public bool IsTeamMvp; // 0x194
	public uint knockdownRealDamage; // 0x198
	public uint headShotKillCount; // 0x19C
	public uint AvatarFrameId; // 0x1A0
	public int CSPeakPoints; // 0x1A4
	public Dictionary<uint, uint> SF50BCareerInfoDict; // 0x1A8

	// Methods

	// RVA: 0x4D2751C Offset: 0x4D2751C VA: 0x4D2751C
	public static BaseProfileInfo op_Implicit(PlayerData playerDataInfo) { }

	// RVA: 0x4D27628 Offset: 0x4D27628 VA: 0x4D27628
	public void .ctor() { }
}
