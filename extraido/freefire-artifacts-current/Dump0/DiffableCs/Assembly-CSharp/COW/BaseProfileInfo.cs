// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BaseProfileInfo // TypeDefIndex: 24495
{

	// Fields
	public ulong AccountID; // 0x10
	public string Region; // 0x18
	public uint Level; // 0x20
	public string NickName; // 0x28
	public string OnlineState; // 0x30
	public string PortraitUrl; // 0x38
	public string PlatformIcon; // 0x40
	public string ExternalName; // 0x48
	public string GenderIcon; // 0x50
	public string ClanName; // 0x58
	public ulong ClanID; // 0x60
	public uint ClanBadgeID; // 0x68
	public uint ClanFrameId; // 0x6C
	public bool UseCustomClanBadge; // 0x70
	public string CustomClanBadge; // 0x78
	public uint Banner; // 0x80
	public uint HeadPic; // 0x84
	public int Rank; // 0x88
	public int RankPoint; // 0x8C
	public int PeakRankPos; // 0x90
	public int CSRank; // 0x94
	public int CSRankPoint; // 0x98
	public int CSPeakRankPos; // 0x9C
	public bool display_cs_peak_point; // 0xA0
	public uint cs_peak_tournament_rank_pos; // 0xA4
	public uint cs_peak_points; // 0xA8
	public int HCRank; // 0xAC
	public int HCRankPoints; // 0xB0
	public int HCProfit; // 0xB4
	public int HCPWorth; // 0xB8
	public bool is_cs_ranking_ban; // 0xBC
	public long Update_time; // 0xC0
	public uint GroupMemberCnt; // 0xC8
	public uint GroupMode; // 0xCC
	public uint skinColor; // 0xD0
	public uint AvatarID; // 0xD4
	public uint Social_Status; // 0xD8
	public string Workshop_MapName; // 0xE0
	public List<SocialHighLight> Social_Highlights; // 0xE8
	public SocialHighLight BR_Social_Highlight; // 0xF0
	public SocialHighLight CS_Social_Highlight; // 0xF8
	public SocialHighLight Common_Social_Highlight; // 0x100
	public LeaderboardTitleInfo Leaderboard_Title; // 0x108
	public List<uint> cloth; // 0x110
	public List<AccountCollectionCustomItemInfo> customData; // 0x118
	public string SharerNickname; // 0x120
	public List<uint> emotes; // 0x128
	public HashSet<uint> ClothEffectUnlockItems; // 0x130
	public EPresence.AccountPresence OnlineStatus; // 0x138
	public EPresence.SocialPresence SocialPresence; // 0x13C
	public EPresence.AccountCraftLandEditStatus CraftlandPresence; // 0x140
	public EGroup.PlayerDisplayState DisplayState; // 0x144
	public JAOINJHFCPM MatchMode; // 0x148
	public NDBAPALGBFN GameMode; // 0x14C
	public uint MapID; // 0x150
	public bool HasPveTalent; // 0x154
	public ulong RoomID; // 0x158
	public uint RoomType; // 0x160
	public uint RoomMember; // 0x164
	public uint RoomMaxMember; // 0x168
	public uint LootBox; // 0x16C
	public uint BackPack; // 0x170
	public uint Parachute; // 0x174
	public uint Skyboard; // 0x178
	public uint Flight; // 0x17C
	public uint Pin; // 0x180
	public uint Title; // 0x184
	public uint GroupAnim; // 0x188
	public uint Music; // 0x18C
	public uint QuickMsgVocal; // 0x190
	public bool IsBagShow; // 0x194
	public uint LoadingCard; // 0x198
	public IDictionary<uint, uint> Weapons; // 0x1A0
	public IDictionary<uint, uint> PVEWeaponSkins; // 0x1A8
	public Dictionary<uint, uint> VehicleSkins; // 0x1B0
	public Dictionary<uint, uint> EmoteSlots; // 0x1B8
	public uint EquipSuperEmoteId; // 0x1C0
	public uint RealSuperEmoteId; // 0x1C4
	public uint EquipFinishMoveId; // 0x1C8
	public uint RealFinishMoveId; // 0x1CC
	public uint EquipMVPInfoBoardId; // 0x1D0
	public uint EquipMVPHeadSignId; // 0x1D4
	public byte LastCSHonor; // 0x1D8
	public uint PeriodicSummaryLevel; // 0x1DC
	public bool ShowCreditLevelTips; // 0x1E0
	public Dictionary<uint, uint> Shows; // 0x1E8
	public uint EquipFinalShotId; // 0x1F0
	public Dictionary<uint, uint> SF50BCareerInfoDict; // 0x1F8
	[CompilerGenerated]
	private bool <IsBackpackDirty>k__BackingField; // 0x200
	public bool HasElitePass; // 0x201
	public uint EPBadgeId; // 0x204
	public uint EPBadgeCount; // 0x208
	public bool ShowCallsignRank; // 0x20C
	public long LastLoginAt; // 0x210
	public uint Role; // 0x218
	public ulong GroupId; // 0x220
	public uint TrainingTokenCnt; // 0x228
	public uint gamebagid; // 0x22C
	public uint hostTeamIndex; // 0x230
	public uint StreakWins; // 0x234
	public CNOPEOPDMJI SocialHallInfo; // 0x238
	public bool ShowBRRank; // 0x240
	public bool ShowCSRank; // 0x241
	public bool ShowBRRatingCertification; // 0x242
	public RankingCertificationSummary br_rating_certification; // 0x248
	public bool ShowCSRatingCertification; // 0x250
	public RankingCertificationSummary cs_rating_certification; // 0x258
	public ERecommandReason recommandReason; // 0x260
	public EClanInviteRecommendTier ClanRecommendTier; // 0x264
	public bool ClanRecommendIsGold; // 0x268
	public bool ClanRecommendIsSilver; // 0x269
	public bool ClanRecommendIsMvp; // 0x26A
	public double ClanRecommendScore; // 0x270
	public uint ClanRecommendKillCount; // 0x278
	public uint ClanRecommendRescueCount; // 0x27C
	public uint ClanRecommendReviveCount; // 0x280
	public InGameLeaderBoardTitleInfo InGameLeaderBoardTitleInfo; // 0x288
	public InGameLeaderBoardTitleInfo InGameShowLeaderBoardTitleInfo; // 0x290
	public List<InGameLeaderBoardTitleInfo> InGameLeaderBoardTitleInfos; // 0x298
	public bool IsFirstRankTitleReceive; // 0x2A0
	public bool IsFirstPeakTitleReceive; // 0x2A1
	public string externalIcon; // 0x2A8
	public EAccount.ExternalIconStatus externalIconStatus; // 0x2B0
	public EAccount.ExternalIconShowType externalIconShowType; // 0x2B4
	private Dictionary<uint, uint> m_CollectionAction; // 0x2B8
	public Dictionary<uint, uint> CurEquipSkillEffect; // 0x2C0
	public Dictionary<uint, uint> TempEquipSkillEffect; // 0x2C8
	public List<uint> IngameCollectionAction; // 0x2D0
	public string releaseVersion; // 0x2D8
	public bool IsShowClanIcon; // 0x2E0
	public byte BattleStyleID; // 0x2E1
	public uint LoadoutID; // 0x2E4
	public uint PetID; // 0x2E8
	public uint PetSkillID; // 0x2EC
	public uint IceWallModuleID; // 0x2F0
	public uint SAPDiscountWeaponId; // 0x2F4
	public bool Membership_state; // 0x2F8
	public string BooyahBountyTitle; // 0x300
	public PrimePrivilegeDetail PrimeInfo; // 0x308
	public BadgeInfo EquipBadgeInfo; // 0x310
	public uint AvatarFrameID; // 0x318
	public bool IsEquipPrimeAvatarFrame; // 0x31C
	public int CSPeakPoints; // 0x320
	public WorkshopAccountSummaryInfo Workshop_summary_info; // 0x328
	public uint EmulatorTag; // 0x330
	private List<uint> m_EquippedWeaponIDsForCDNPreLoad; // 0x338

	// Properties
	public bool IsBackpackDirty { get; set; }
	public string ReleaseVersion { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x440AC28 Offset: 0x440AC28 VA: 0x440AC28
	public bool get_IsBackpackDirty() { }

	[CompilerGenerated]
	// RVA: 0x440AC30 Offset: 0x440AC30 VA: 0x440AC30
	public void set_IsBackpackDirty(bool value) { }

	// RVA: 0x440AC38 Offset: 0x440AC38 VA: 0x440AC38
	public string get_ReleaseVersion() { }

	// RVA: 0x440ACE8 Offset: 0x440ACE8 VA: 0x440ACE8
	public void set_ReleaseVersion(string value) { }

	[IDTag(3)]
	// RVA: 0x440AD58 Offset: 0x440AD58 VA: 0x440AD58
	public static BaseProfileInfo op_Implicit(FriendAccountInfoData friendInfoData) { }

	[IDTag(0)]
	// RVA: 0x4406058 Offset: 0x4406058 VA: 0x4406058
	public static BaseProfileInfo op_Implicit(FriendAccountInfo friendInfo) { }

	[IDTag(5)]
	// RVA: 0x440B300 Offset: 0x440B300 VA: 0x440B300
	public static BaseProfileInfo op_Implicit(FriendInfo friendInfo) { }

	[IDTag(1)]
	// RVA: 0x440B440 Offset: 0x440B440 VA: 0x440B440
	public static BaseProfileInfo op_Implicit(AccountInfoBasic basicInfo) { }

	// RVA: 0x440BA24 Offset: 0x440BA24 VA: 0x440BA24
	public void .ctor(AccountInfoBasic basicInfo) { }

	// RVA: 0x440B6D4 Offset: 0x440B6D4 VA: 0x440B6D4
	private static void ProcessSocialHighlight(BaseProfileInfo info, List<SocialHighLight> socialhighlights) { }

	[IDTag(4)]
	// RVA: 0x44064C4 Offset: 0x44064C4 VA: 0x44064C4
	public static BaseProfileInfo op_Implicit(GroupMemberInfo basicInfo) { }

	[IDTag(2)]
	// RVA: 0x4406914 Offset: 0x4406914 VA: 0x4406914
	public static BaseProfileInfo op_Implicit(RoomPlayerInfo data) { }

	// RVA: 0x440BFC8 Offset: 0x440BFC8 VA: 0x440BFC8
	public void .ctor(POAALEBDLMC loginInfo) { }

	// RVA: 0x440C074 Offset: 0x440C074 VA: 0x440C074
	public void .ctor(UGCPlayerStats data) { }

	// RVA: 0x440C118 Offset: 0x440C118 VA: 0x440C118
	public void .ctor(TeammateStats data) { }

	[IDTag(6)]
	// RVA: 0x440C1D0 Offset: 0x440C1D0 VA: 0x440C1D0
	public static BaseProfileInfo op_Implicit(TextMsgReq chatMsg) { }

	// RVA: 0x440AE4C Offset: 0x440AE4C VA: 0x440AE4C
	public void .ctor() { }

	// RVA: 0x440C654 Offset: 0x440C654 VA: 0x440C654
	public void ResetMyWeapons() { }

	// RVA: 0x440CB64 Offset: 0x440CB64 VA: 0x440CB64
	public void ResetMyFinalShots() { }

	// RVA: 0x440CBBC Offset: 0x440CBBC VA: 0x440CBBC
	public void ResetMyVehicleSkins() { }

	// RVA: 0x440CD80 Offset: 0x440CD80 VA: 0x440CD80
	public void RefreshMyShows(uint[] arr) { }

	// RVA: 0x440CEE4 Offset: 0x440CEE4 VA: 0x440CEE4
	public void RefreshGameBagId(uint id) { }

	// RVA: 0x440CF44 Offset: 0x440CF44 VA: 0x440CF44
	public uint GetGameBagShowId() { }

	// RVA: 0x440CF9C Offset: 0x440CF9C VA: 0x440CF9C
	public uint GetShowWeapon() { }

	// RVA: 0x440D044 Offset: 0x440D044 VA: 0x440D044
	public uint GetShowTransformer() { }

	// RVA: 0x440D0EC Offset: 0x440D0EC VA: 0x440D0EC
	public uint GetGroupAnim() { }

	// RVA: 0x440D194 Offset: 0x440D194 VA: 0x440D194
	public void RefreshEmoteSlots(ChoosedEmotes _choosedEmote) { }

	// RVA: 0x440D3B4 Offset: 0x440D3B4 VA: 0x440D3B4
	public void ChangeEmoteSlots(CSGetSelectedItemsRes res) { }

	// RVA: 0x440D434 Offset: 0x440D434 VA: 0x440D434
	public void ChangeEquipSuperEmote(uint id) { }

	// RVA: 0x440D494 Offset: 0x440D494 VA: 0x440D494
	public void ChangeEquipSuperEmoteForSocialLobby(uint id) { }

	// RVA: 0x440D4F4 Offset: 0x440D4F4 VA: 0x440D4F4
	public void ChangeEquipFinishMove(uint id) { }

	// RVA: 0x440D554 Offset: 0x440D554 VA: 0x440D554
	public void ChangeEquipMVPInfoBoard(uint id) { }

	// RVA: 0x440D5B4 Offset: 0x440D5B4 VA: 0x440D5B4
	public void ChangeEquipMVPHeadSign(uint id) { }

	// RVA: 0x440D614 Offset: 0x440D614 VA: 0x440D614
	public uint GetUnEquipEmoteSlotIndex(uint _id) { }

	// RVA: 0x440D788 Offset: 0x440D788 VA: 0x440D788
	public List<uint> GetAllUnEquipEmoteSlot() { }

	// RVA: 0x440D9F4 Offset: 0x440D9F4 VA: 0x440D9F4
	public uint GetEmoteSlotIndex(uint id) { }

	// RVA: 0x440DB7C Offset: 0x440DB7C VA: 0x440DB7C
	public void ResetAllSlots() { }

	// RVA: 0x440DBF4 Offset: 0x440DBF4 VA: 0x440DBF4
	public void RefreshSlots(uint[] slots) { }

	// RVA: 0x440E0BC Offset: 0x440E0BC VA: 0x440E0BC
	public void RefreshFinalShots(uint[] finalshots) { }

	// RVA: 0x440E144 Offset: 0x440E144 VA: 0x440E144
	public void RefreshPveWeaponSkin(List<PveSlotInfo> slots) { }

	// RVA: 0x440E310 Offset: 0x440E310 VA: 0x440E310
	public uint GetEquipedAction(CSSharedItemDataManager.CollectionSubType collectionSubType) { }

	// RVA: 0x440E3CC Offset: 0x440E3CC VA: 0x440E3CC
	public void RefreshCollectionAction(uint[] actions) { }

	// RVA: 0x440E544 Offset: 0x440E544 VA: 0x440E544
	private void InitCollectionAction() { }

	// RVA: 0x440E654 Offset: 0x440E654 VA: 0x440E654
	public void ResetCollectionAction() { }

	// RVA: 0x440E760 Offset: 0x440E760 VA: 0x440E760
	public uint EmoteEquippedCount() { }

	// RVA: 0x440E8E0 Offset: 0x440E8E0 VA: 0x440E8E0
	public List<uint> GetEquipedEmoteIdList() { }

	// RVA: 0x440EB4C Offset: 0x440EB4C VA: 0x440EB4C
	public bool HasUnlockTailorEffectByItemID(uint itemID) { }

	// RVA: 0x440EBEC Offset: 0x440EBEC VA: 0x440EBEC
	public void RefreshCollectionSkillData(uint[] equipedSkillEffects) { }

	// RVA: 0x440EE38 Offset: 0x440EE38 VA: 0x440EE38
	public void RefreshTempSkillEffect() { }

	// RVA: 0x440F010 Offset: 0x440F010 VA: 0x440F010
	public bool InSceneEdit() { }
}
