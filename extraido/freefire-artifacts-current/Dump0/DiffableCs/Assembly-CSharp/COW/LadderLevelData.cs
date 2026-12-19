// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LadderLevelData // TypeDefIndex: 11614
{

	// Fields
	public int Rank; // 0x10
	public int RankSortID; // 0x14
	public string RankName; // 0x18
	public int LowerBound; // 0x20
	public int UpperBound; // 0x24
	public List<AwardDesc> AchieveAwardItemList; // 0x28
	public uint RankYearChestNum; // 0x30
	public uint CallsignGroupID; // 0x34
	public AwardDesc FirstRankRewardItem; // 0x38
	public uint RewardedRankSort; // 0x40
	public bool IsShowFirstRankReward; // 0x44
	public ResourceID IconRes; // 0x48
	public ResourceID BigIconRes; // 0x4C
	public ResourceID LobbyIconRes; // 0x50
	public ResourceID LadderSeasonRes; // 0x54
	public ResourceID FullScreenRankUpRes; // 0x58
	public string FullScreenRankUpClipName; // 0x60
	public string FullScreenRankUpCrossModeClipName; // 0x68
	public int RankAnimationSwitch; // 0x70
	public int RankGroup; // 0x74
	public int LobbyIconVFX; // 0x78
	public bool IsPlayerLevel; // 0x7C
	public bool IsCurrentPlayerRankHigherThenRank; // 0x7D
	public bool IsShowNotClaimLight; // 0x7E
	public uint CachedMaxRank; // 0x80
	public int RankMasterLevel; // 0x84
	public uint RankMasterUpperBound; // 0x88
	public string RankMasterText; // 0x90
	public bool IsReachGrandMasterLevel; // 0x98
	public uint RankStage; // 0x9C
	public uint StarCount; // 0xA0
	public ResourceID ColorResource; // 0xA4
	public ResourceID LadderIconUIFXRes; // 0xA8
	public bool HasClaimedResetMatchReward; // 0xAC
	public uint SeasonResetRank; // 0xB0
	public JAOINJHFCPM RankMatchMode; // 0xB4
	public int PreviewRewardListCount; // 0xB8
	public ResourceID CrossMatchModeIconRes; // 0xBC
	public ResourceID CrossMatchModeUIFXRes; // 0xC0
	public string RankDetailedName; // 0xC8
	public string SuperBigIconCDN; // 0xD0
	public ResourceID LadderSuperBigIconUIFXRes; // 0xD8

	// Methods

	// RVA: 0x4CA97E4 Offset: 0x4CA97E4 VA: 0x4CA97E4
	public void .ctor(RankData rank_data) { }

	// RVA: 0x4CA99E0 Offset: 0x4CA99E0 VA: 0x4CA99E0
	public void .ctor(CSRankData rank_data) { }

	// RVA: 0x4CA9BC4 Offset: 0x4CA9BC4 VA: 0x4CA9BC4
	public void .ctor(PeriodicRankData rank_data) { }

	// RVA: 0x4CA9D54 Offset: 0x4CA9D54 VA: 0x4CA9D54
	public void .ctor(HippoCrisisRankData rank_data) { }

	// RVA: 0x4CA9EEC Offset: 0x4CA9EEC VA: 0x4CA9EEC
	public void .ctor(CSPeakRankData rank_data) { }
}
