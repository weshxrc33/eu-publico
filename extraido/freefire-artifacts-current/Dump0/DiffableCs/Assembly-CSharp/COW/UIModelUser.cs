// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelUser : UIBaseModel // TypeDefIndex: 27411
{

	// Fields
	[CompilerGenerated]
	private POAALEBDLMC <UserLoginData>k__BackingField; // 0x20
	[CompilerGenerated]
	private ulong <AccountID>k__BackingField; // 0x28
	[CompilerGenerated]
	private ulong <RegisterTime>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <Nickname>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <Role>k__BackingField; // 0x40
	[CompilerGenerated]
	private uint <RoleInfoRevision>k__BackingField; // 0x44
	private long m_AppliedRoleInfoSendOrder; // 0x48
	private List<AccountRoleInfo> m_RoleInfos; // 0x50
	[CompilerGenerated]
	private bool <IsNewVersionPlayer>k__BackingField; // 0x58
	[CompilerGenerated]
	private ulong <ClanID>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <ClanName>k__BackingField; // 0x68
	[CompilerGenerated]
	private uint <UserCoins>k__BackingField; // 0x70
	private int m_UserGems; // 0x74
	private uint m_PaidLevel; // 0x78
	private EAntiAddiction.AgeState m_AgeState; // 0x7C
	private EAccount.NewbieChoice m_NewbieChoice; // 0x80
	public bool IsGetShowedGuideIds; // 0x84
	private HashSet<uint> m_ShowedSystemGuideIdsSet; // 0x88
	private HashSet<uint> m_ShowedInGameGuideIdsSet; // 0x90
	private HashSet<uint> m_ShowedGuideRedPointsSet; // 0x98
	private HashSet<uint> m_NeedUpdateInGameGuideIdsSet; // 0xA0
	private HashSet<uint> m_NeedUpdateInLobbyGuideIdsSet; // 0xA8
	private bool m_IsFakeLevelUpWindowHasShow; // 0xB0
	private const string KeyDoneSinglePlayerForceTutorialGame = "DoneSinglePlayerForceTutorialGame";
	public bool DoneSinglePlayerForceTutorialGameDuringStartup; // 0xB1
	private bool m_NeedShowLevelUpWindow; // 0xB2
	private bool m_CloseLevelUpWindow; // 0xB3
	private List<RegionIDMapping> m_RegionList; // 0xB8
	[CompilerGenerated]
	private bool <HasElitePass>k__BackingField; // 0xC0
	[CompilerGenerated]
	private uint <BadgeItemId>k__BackingField; // 0xC4
	[CompilerGenerated]
	private uint <BadgeItemCount>k__BackingField; // 0xC8
	[CompilerGenerated]
	private uint <EmulatorScore>k__BackingField; // 0xCC
	private EPresence.AccountSocialStatus m_SocialStatus; // 0xD0
	private ulong m_LastRequestSetStatusTime; // 0xD8
	public const uint SetStatusCD = 3;
	private Dictionary<uint, float> m_LastBlockTimeDict; // 0xE0
	private List<uint> m_UserTags; // 0xE8
	private bool m_HasShowLevelUp; // 0xF0
	public const uint PropID_ResourceUpdate = 2;
	public const uint PropID_UserProfileUpdate = 4;
	public const uint PropID_UserRenameError = 8;
	public const uint PropID_UserRenameSuccess = 16;
	public const uint PropID_UserLevelUp = 32;
	public const uint PropID_CheckCdKeyError = 64;
	public const uint PropID_CheckEmailError = 128;
	public const uint PropID_CheckCdKeySuccess = 256;
	public const uint PropID_SocialStatusSetSuccess = 512;
	public const uint PropID_UserLevelUpWndClose = 1024;
	public const uint PropID_UserLevelUpAfter = 2048;
	private const string CharacterSet = "a0bcdefg1hjkm2npqrs3tuv456789wxy";
	private const string EncKey = "QDENCRYPTKEY";
	private const string NewPlayerFakeLevelUp = "NewPlayerFakeLevelUpInLevel2";
	private const string KeyCraftlandPromotionRegisterFlow = "CraftlandPromotionRegisterFlow";
	private const string KeyCraftlandPromotionRegisterPopup = "CraftlandPromotionRegisterPopup";
	private const string KeyCraftlandPromotionRegisterResult = "CraftlandPromotionRegisterResult";
	private const string KeyCraftlandPromotionRegisterWorkshopCode = "CraftlandPromotionRegisterWorkshopCode";
	private const string CraftlandPromotionDeepLinkWorkshopCodeParam = "map_code";
	private string m_CraftlandPromotionDeepLinkWorkshopCode; // 0xF8
	private string m_CraftlandPromotionRegionCacheCountry; // 0x100
	private string m_CraftlandPromotionRegionCacheConfig; // 0x108
	private bool m_CraftlandPromotionRegionCacheEnabled; // 0x110
	private static string RegisterPlayerPrefKey; // 0x0

	// Properties
	public POAALEBDLMC UserLoginData { get; set; }
	public ulong AccountID { get; set; }
	public ulong RegisterTime { get; set; }
	public string Nickname { get; set; }
	public uint Role { get; set; }
	public uint RoleInfoRevision { get; set; }
	public bool IsNewVersionPlayer { get; set; }
	public ulong ClanID { get; set; }
	public string ClanName { get; set; }
	public uint UserCoins { get; set; }
	public int UserGems { get; set; }
	public uint PaidLevel { get; }
	public uint UserLevel { get; set; }
	public EAntiAddiction.AgeState AgeState { get; set; }
	public uint UserExp { get; set; }
	public EAccount.NewbieChoice NewbieChoice { get; }
	public HashSet<uint> ShowedSystemGuideIdsSet { get; set; }
	public HashSet<uint> ShowedInGameGuideIdsSet { get; set; }
	public HashSet<uint> ShowedGuideRedPointsSet { get; set; }
	public HashSet<uint> NeedUpdateInGameGuideIdsSet { get; set; }
	public HashSet<uint> NeedUpdateInLobbyGuideIdsSet { get; set; }
	public bool NeedShowLevelUpWindow { get; set; }
	public bool CloseLevelUpWindow { get; set; }
	public List<RegionIDMapping> RegionList { get; }
	public bool HasElitePass { get; set; }
	public uint BadgeItemId { get; set; }
	public uint BadgeItemCount { get; set; }
	public uint EmulatorScore { get; set; }
	public EPresence.AccountSocialStatus SocialStatus { get; set; }
	public ulong LastRequestSetStatusTime { get; }
	public bool ReadyToSetSocialStatus { get; }
	public bool IsAutoAccpetInvitation { get; }
	public bool HasShowLevelUp { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4DBD298 Offset: 0x4DBD298 VA: 0x4DBD298
	public POAALEBDLMC get_UserLoginData() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2A0 Offset: 0x4DBD2A0 VA: 0x4DBD2A0
	public void set_UserLoginData(POAALEBDLMC value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2A8 Offset: 0x4DBD2A8 VA: 0x4DBD2A8
	public ulong get_AccountID() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2B0 Offset: 0x4DBD2B0 VA: 0x4DBD2B0
	private void set_AccountID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2B8 Offset: 0x4DBD2B8 VA: 0x4DBD2B8
	public ulong get_RegisterTime() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2C0 Offset: 0x4DBD2C0 VA: 0x4DBD2C0
	private void set_RegisterTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2C8 Offset: 0x4DBD2C8 VA: 0x4DBD2C8
	public string get_Nickname() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2D0 Offset: 0x4DBD2D0 VA: 0x4DBD2D0
	private void set_Nickname(string value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2D8 Offset: 0x4DBD2D8 VA: 0x4DBD2D8
	public uint get_Role() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2E0 Offset: 0x4DBD2E0 VA: 0x4DBD2E0
	private void set_Role(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2E8 Offset: 0x4DBD2E8 VA: 0x4DBD2E8
	public uint get_RoleInfoRevision() { }

	[CompilerGenerated]
	// RVA: 0x4DBD2F0 Offset: 0x4DBD2F0 VA: 0x4DBD2F0
	private void set_RoleInfoRevision(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD2F8 Offset: 0x4DBD2F8 VA: 0x4DBD2F8
	public bool get_IsNewVersionPlayer() { }

	[CompilerGenerated]
	// RVA: 0x4DBD300 Offset: 0x4DBD300 VA: 0x4DBD300
	public void set_IsNewVersionPlayer(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD308 Offset: 0x4DBD308 VA: 0x4DBD308
	public ulong get_ClanID() { }

	[CompilerGenerated]
	// RVA: 0x4DBD310 Offset: 0x4DBD310 VA: 0x4DBD310
	private void set_ClanID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD318 Offset: 0x4DBD318 VA: 0x4DBD318
	public string get_ClanName() { }

	[CompilerGenerated]
	// RVA: 0x4DBD320 Offset: 0x4DBD320 VA: 0x4DBD320
	private void set_ClanName(string value) { }

	[CompilerGenerated]
	// RVA: 0x4DBD328 Offset: 0x4DBD328 VA: 0x4DBD328
	public uint get_UserCoins() { }

	[CompilerGenerated]
	// RVA: 0x4DBD330 Offset: 0x4DBD330 VA: 0x4DBD330
	private void set_UserCoins(uint value) { }

	// RVA: 0x4DBD338 Offset: 0x4DBD338 VA: 0x4DBD338
	public int get_UserGems() { }

	// RVA: 0x4DBD390 Offset: 0x4DBD390 VA: 0x4DBD390
	private void set_UserGems(int value) { }

	// RVA: 0x4DBD3F0 Offset: 0x4DBD3F0 VA: 0x4DBD3F0
	public uint get_PaidLevel() { }

	// RVA: 0x4DBD450 Offset: 0x4DBD450 VA: 0x4DBD450
	public uint get_UserLevel() { }

	// RVA: 0x4DBD4C0 Offset: 0x4DBD4C0 VA: 0x4DBD4C0
	private void set_UserLevel(uint value) { }

	// RVA: 0x4DBD5D8 Offset: 0x4DBD5D8 VA: 0x4DBD5D8
	public EAntiAddiction.AgeState get_AgeState() { }

	// RVA: 0x4DBD630 Offset: 0x4DBD630 VA: 0x4DBD630
	public void set_AgeState(EAntiAddiction.AgeState value) { }

	// RVA: 0x4DBD6FC Offset: 0x4DBD6FC VA: 0x4DBD6FC
	public uint get_UserExp() { }

	// RVA: 0x4DBD75C Offset: 0x4DBD75C VA: 0x4DBD75C
	public void set_UserExp(uint value) { }

	// RVA: 0x4DBD7C4 Offset: 0x4DBD7C4 VA: 0x4DBD7C4
	public EAccount.NewbieChoice get_NewbieChoice() { }

	// RVA: 0x4DBD81C Offset: 0x4DBD81C VA: 0x4DBD81C
	public HashSet<uint> get_ShowedSystemGuideIdsSet() { }

	// RVA: 0x4DBD874 Offset: 0x4DBD874 VA: 0x4DBD874
	public void set_ShowedSystemGuideIdsSet(HashSet<uint> value) { }

	// RVA: 0x4DBD8E4 Offset: 0x4DBD8E4 VA: 0x4DBD8E4
	public HashSet<uint> get_ShowedInGameGuideIdsSet() { }

	// RVA: 0x4DBD93C Offset: 0x4DBD93C VA: 0x4DBD93C
	public void set_ShowedInGameGuideIdsSet(HashSet<uint> value) { }

	// RVA: 0x4DBD9AC Offset: 0x4DBD9AC VA: 0x4DBD9AC
	public HashSet<uint> get_ShowedGuideRedPointsSet() { }

	// RVA: 0x4DBDA0C Offset: 0x4DBDA0C VA: 0x4DBDA0C
	public void set_ShowedGuideRedPointsSet(HashSet<uint> value) { }

	// RVA: 0x4DBDA7C Offset: 0x4DBDA7C VA: 0x4DBDA7C
	public HashSet<uint> get_NeedUpdateInGameGuideIdsSet() { }

	// RVA: 0x4DBDAD4 Offset: 0x4DBDAD4 VA: 0x4DBDAD4
	public void set_NeedUpdateInGameGuideIdsSet(HashSet<uint> value) { }

	// RVA: 0x4DBDB44 Offset: 0x4DBDB44 VA: 0x4DBDB44
	public HashSet<uint> get_NeedUpdateInLobbyGuideIdsSet() { }

	// RVA: 0x4DBDB9C Offset: 0x4DBDB9C VA: 0x4DBDB9C
	public void set_NeedUpdateInLobbyGuideIdsSet(HashSet<uint> value) { }

	// RVA: 0x4DBDC0C Offset: 0x4DBDC0C VA: 0x4DBDC0C
	public void SetNewbieChoice(EAccount.NewbieChoice choice) { }

	// RVA: 0x4DBDC6C Offset: 0x4DBDC6C VA: 0x4DBDC6C
	public bool IsNewPlayerOrFPSPlayerAfaterOB46() { }

	// RVA: 0x4DBDD2C Offset: 0x4DBDD2C VA: 0x4DBDD2C
	public bool IsNewPlayerAfterOB46() { }

	// RVA: 0x4DBDDC8 Offset: 0x4DBDDC8 VA: 0x4DBDDC8
	public bool IsLimitQuickNext() { }

	// RVA: 0x4DBDEF8 Offset: 0x4DBDEF8 VA: 0x4DBDEF8
	public LevelEntranceDataManager.LockStatusType IsShowEntranceByLevel(uint entrancetype) { }

	// RVA: 0x4DBE1CC Offset: 0x4DBE1CC VA: 0x4DBE1CC
	public uint GetShowEntranceUnLockLevelByGoPos(uint gopos, bool IsV2 = true) { }

	// RVA: 0x4DBE3FC Offset: 0x4DBE3FC VA: 0x4DBE3FC
	public bool HaveDoneSinglePlayerForceTutorialGame() { }

	// RVA: 0x4DBE4FC Offset: 0x4DBE4FC VA: 0x4DBE4FC
	public void DoneSinglePlayerForceTutorialGame() { }

	// RVA: 0x4DBE8B0 Offset: 0x4DBE8B0 VA: 0x4DBE8B0
	public bool IsVeteranNewbieType() { }

	// RVA: 0x4DBE950 Offset: 0x4DBE950 VA: 0x4DBE950
	public bool EnableSinglePlayerForceTutorialGame() { }

	// RVA: 0x4DBEC30 Offset: 0x4DBEC30 VA: 0x4DBEC30
	public bool EnableForceTutorialSound() { }

	// RVA: 0x4DBEC94 Offset: 0x4DBEC94 VA: 0x4DBEC94
	public bool EnableBRTutorialSafeZonePopUp() { }

	// RVA: 0x4DBECF8 Offset: 0x4DBECF8 VA: 0x4DBECF8
	public bool IsLastGameSinglePlayerForceTutorialGame() { }

	// RVA: 0x4DBED94 Offset: 0x4DBED94 VA: 0x4DBED94
	public bool get_NeedShowLevelUpWindow() { }

	// RVA: 0x4DBEDEC Offset: 0x4DBEDEC VA: 0x4DBEDEC
	public void set_NeedShowLevelUpWindow(bool value) { }

	// RVA: 0x4DBEE4C Offset: 0x4DBEE4C VA: 0x4DBEE4C
	public bool get_CloseLevelUpWindow() { }

	// RVA: 0x4DBEEA4 Offset: 0x4DBEEA4 VA: 0x4DBEEA4
	public void set_CloseLevelUpWindow(bool value) { }

	// RVA: 0x4DBEF60 Offset: 0x4DBEF60 VA: 0x4DBEF60
	public List<RegionIDMapping> get_RegionList() { }

	[CompilerGenerated]
	// RVA: 0x4DBEFC0 Offset: 0x4DBEFC0 VA: 0x4DBEFC0
	public bool get_HasElitePass() { }

	[CompilerGenerated]
	// RVA: 0x4DBEFC8 Offset: 0x4DBEFC8 VA: 0x4DBEFC8
	private void set_HasElitePass(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4DBEFD0 Offset: 0x4DBEFD0 VA: 0x4DBEFD0
	public uint get_BadgeItemId() { }

	[CompilerGenerated]
	// RVA: 0x4DBEFD8 Offset: 0x4DBEFD8 VA: 0x4DBEFD8
	private void set_BadgeItemId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DBEFE0 Offset: 0x4DBEFE0 VA: 0x4DBEFE0
	public uint get_BadgeItemCount() { }

	[CompilerGenerated]
	// RVA: 0x4DBEFE8 Offset: 0x4DBEFE8 VA: 0x4DBEFE8
	private void set_BadgeItemCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DBEFF0 Offset: 0x4DBEFF0 VA: 0x4DBEFF0
	public uint get_EmulatorScore() { }

	[CompilerGenerated]
	// RVA: 0x4DBEFF8 Offset: 0x4DBEFF8 VA: 0x4DBEFF8
	public void set_EmulatorScore(uint value) { }

	// RVA: 0x4DBF000 Offset: 0x4DBF000 VA: 0x4DBF000
	public EPresence.AccountSocialStatus get_SocialStatus() { }

	// RVA: 0x4DBF058 Offset: 0x4DBF058 VA: 0x4DBF058
	public void set_SocialStatus(EPresence.AccountSocialStatus value) { }

	// RVA: 0x4DBF114 Offset: 0x4DBF114 VA: 0x4DBF114
	public ulong get_LastRequestSetStatusTime() { }

	// RVA: 0x4DBF174 Offset: 0x4DBF174 VA: 0x4DBF174
	public bool get_ReadyToSetSocialStatus() { }

	// RVA: 0x4DBF220 Offset: 0x4DBF220 VA: 0x4DBF220
	public bool get_IsAutoAccpetInvitation() { }

	// RVA: 0x4DBF2C0 Offset: 0x4DBF2C0 VA: 0x4DBF2C0
	public bool get_HasShowLevelUp() { }

	// RVA: 0x4DBF318 Offset: 0x4DBF318 VA: 0x4DBF318
	public void set_HasShowLevelUp(bool value) { }

	// RVA: 0x4DBF378 Offset: 0x4DBF378 VA: 0x4DBF378 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DBF3D8 Offset: 0x4DBF3D8 VA: 0x4DBF3D8
	public bool IsLogin() { }

	// RVA: 0x4DBF478 Offset: 0x4DBF478 VA: 0x4DBF478
	public byte GetRegionIDByName(string regionName) { }

	// RVA: 0x4DBF6A8 Offset: 0x4DBF6A8 VA: 0x4DBF6A8 Slot: 7
	public override void LoginOffline() { }

	// RVA: 0x4DBF804 Offset: 0x4DBF804 VA: 0x4DBF804 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4DC0308 Offset: 0x4DC0308 VA: 0x4DC0308 Slot: 9
	public override void Logout(object[] data) { }

	[IDTag(1)]
	// RVA: 0x4DC04D0 Offset: 0x4DC04D0 VA: 0x4DC04D0
	public uint GetNotificationPopUpDuration(ENotificationPopUpType type) { }

	[IDTag(0)]
	// RVA: 0x4DC0644 Offset: 0x4DC0644 VA: 0x4DC0644
	public uint GetNotificationPopUpDuration(NotifyIDType type) { }

	[IDTag(1)]
	// RVA: 0x4DC0778 Offset: 0x4DC0778 VA: 0x4DC0778
	public bool IsAllowNotificationPopUp(ENotificationPopUpType type) { }

	[IDTag(0)]
	// RVA: 0x4DC08EC Offset: 0x4DC08EC VA: 0x4DC08EC
	public bool IsAllowNotificationPopUp(NotifyIDType type) { }

	// RVA: 0x4DC0AD0 Offset: 0x4DC0AD0 VA: 0x4DC0AD0
	public void UpdateLevelUpInfo(AccountLevelUpInfo levelUpInfo) { }

	// RVA: 0x4DC0D68 Offset: 0x4DC0D68 VA: 0x4DC0D68
	public void AfterMatch(MatchIncome inData) { }

	// RVA: 0x4DC0F30 Offset: 0x4DC0F30 VA: 0x4DC0F30
	public bool CheckNeedFakeLevelUpInLevel2() { }

	[IDTag(1)]
	// RVA: 0x4DC11F8 Offset: 0x4DC11F8 VA: 0x4DC11F8
	public void BlockLobbyNotificationPopUp(ENotificationPopUpType type) { }

	[IDTag(0)]
	// RVA: 0x4DC1354 Offset: 0x4DC1354 VA: 0x4DC1354
	public void BlockLobbyNotificationPopUp(NotifyIDType type) { }

	// RVA: 0x4DC1440 Offset: 0x4DC1440 VA: 0x4DC1440
	public void AfterQuestBackpack(AccountWallet wData) { }

	[IDTag(1)]
	// RVA: 0x4DC1504 Offset: 0x4DC1504 VA: 0x4DC1504
	public void RefreshUserResource(uint coins, int gems) { }

	[IDTag(0)]
	// RVA: 0x4DC17F4 Offset: 0x4DC17F4 VA: 0x4DC17F4
	public void RefreshUserResource(uint coins, int gems, int primeGems, long primeGemsExpireTime) { }

	// RVA: 0x4DC15EC Offset: 0x4DC15EC VA: 0x4DC15EC
	private void OnUserResourceRefreshed(uint coins, int gems) { }

	// RVA: 0x4DC18F8 Offset: 0x4DC18F8 VA: 0x4DC18F8
	public void CheckWeeklyCoins(uint coinsOutGameWeekly) { }

	// RVA: 0x4DC1B10 Offset: 0x4DC1B10 VA: 0x4DC1B10
	public void SetClanID(ulong clanid) { }

	// RVA: 0x4DC1F80 Offset: 0x4DC1F80 VA: 0x4DC1F80
	public void UserRename(string new_name, bool useCard) { }

	// RVA: 0x4DC21F4 Offset: 0x4DC21F4 VA: 0x4DC21F4
	public void CheckCdKey(string email, string key) { }

	// RVA: 0x4DC00B8 Offset: 0x4DC00B8 VA: 0x4DC00B8
	private void ResetRoleInfos() { }

	// RVA: 0x4DC2418 Offset: 0x4DC2418 VA: 0x4DC2418
	public bool ApplyRoleInfoResponse(AccountInfoBasic basicInfo, ulong accountID, uint roleInfoRevision, long sendOrder) { }

	// RVA: 0x4DC27E0 Offset: 0x4DC27E0 VA: 0x4DC27E0
	private static List<AccountRoleInfo> CopyRoleInfos(List<AccountRoleInfo> source) { }

	// RVA: 0x4DC2B60 Offset: 0x4DC2B60 VA: 0x4DC2B60
	public void UpdateUserRole(AccountRoleInfo roleInfo) { }

	// RVA: 0x4DC25B4 Offset: 0x4DC25B4 VA: 0x4DC25B4
	private void ApplyRoleInfoSnapshot(uint roles, List<AccountRoleInfo> infos, bool notifyRoleChanged = true) { }

	// RVA: 0x4DC3000 Offset: 0x4DC3000 VA: 0x4DC3000
	private void UpdateRoleInfoCache(AccountPersonalShowInfo data) { }

	// RVA: 0x4DC30DC Offset: 0x4DC30DC VA: 0x4DC30DC
	public bool IsUGCUser() { }

	// RVA: 0x4DC3138 Offset: 0x4DC3138 VA: 0x4DC3138
	public int GetUserGameDays() { }

	// RVA: 0x4DC3234 Offset: 0x4DC3234 VA: 0x4DC3234
	public void RequestSetSocialStatus(EPresence.AccountSocialStatus socialStatus) { }

	// RVA: 0x4DC3350 Offset: 0x4DC3350 VA: 0x4DC3350
	public void RequestUserTags(HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4DC3570 Offset: 0x4DC3570 VA: 0x4DC3570
	public bool IsTagExist(uint tarGetTag) { }

	// RVA: 0x4DC0174 Offset: 0x4DC0174 VA: 0x4DC0174
	private void ResizeResolutionByRegion(string region) { }

	// RVA: 0x4DC36B0 Offset: 0x4DC36B0 VA: 0x4DC36B0
	public string GetAccountIdEnc() { }

	// RVA: 0x4DC3BB8 Offset: 0x4DC3BB8 VA: 0x4DC3BB8
	private string GetDynamicKey(int idx) { }

	// RVA: 0x4DC3714 Offset: 0x4DC3714 VA: 0x4DC3714
	public string ULongEncryption(ulong ori) { }

	// RVA: 0x4DC3DC0 Offset: 0x4DC3DC0 VA: 0x4DC3DC0
	public void SaveCraftlandPromotionRegisterFlow(ulong accountId = 0) { }

	// RVA: 0x4DC4180 Offset: 0x4DC4180 VA: 0x4DC4180
	public bool IsCraftlandPromotionRegisterRegionEnabled() { }

	// RVA: 0x4DC4310 Offset: 0x4DC4310 VA: 0x4DC4310
	private static bool ContainsRegion(string regionList, string region) { }

	// RVA: 0x4DC451C Offset: 0x4DC451C VA: 0x4DC451C
	public bool TryGetCraftlandPromotionRegisterWorkshopCode(out string workshopCode) { }

	// RVA: 0x4DC3FB8 Offset: 0x4DC3FB8 VA: 0x4DC3FB8
	public bool TryGetCraftlandPromotionRegisterDeepLinkWorkshopCode(out string workshopCode) { }

	// RVA: 0x4DC4668 Offset: 0x4DC4668 VA: 0x4DC4668
	public bool IsCraftlandPromotionRegisterSwitchOpen() { }

	// RVA: 0x4DC46FC Offset: 0x4DC46FC VA: 0x4DC46FC
	public bool IsCraftlandPromotionRegisterFlowWithoutSwitch() { }

	// RVA: 0x4DC4778 Offset: 0x4DC4778 VA: 0x4DC4778
	public uint GetRegisterSourceTypeWithoutSwitch() { }

	// RVA: 0x4DBE9C8 Offset: 0x4DBE9C8 VA: 0x4DBE9C8
	public bool IsCraftlandPromotionRegisterFlow() { }

	// RVA: 0x4DBE078 Offset: 0x4DBE078 VA: 0x4DBE078
	private bool IsCraftlandPromotionRegisterEntranceUnlocked(uint entrancetype) { }

	// RVA: 0x4DC493C Offset: 0x4DC493C VA: 0x4DC493C
	public bool IsCraftlandPromotionRegisterFlowCompleted() { }

	// RVA: 0x4DC4A8C Offset: 0x4DC4A8C VA: 0x4DC4A8C
	public bool IsCraftlandPromotionRegisterNewBieGuide() { }

	// RVA: 0x4DC4BDC Offset: 0x4DC4BDC VA: 0x4DC4BDC
	public bool NeedShowCraftlandPromotionRegisterPopup() { }

	// RVA: 0x4DC4844 Offset: 0x4DC4844 VA: 0x4DC4844
	private UIModelUser.CraftlandPromotionRegisterResult GetCraftlandPromotionRegisterResult() { }

	// RVA: 0x4DC4C34 Offset: 0x4DC4C34 VA: 0x4DC4C34
	private void SetCraftlandPromotionRegisterResult(UIModelUser.CraftlandPromotionRegisterResult result) { }

	// RVA: 0x4DC4D3C Offset: 0x4DC4D3C VA: 0x4DC4D3C
	public void SkipCraftlandPromotionRegisterFlow() { }

	// RVA: 0x4DC4D98 Offset: 0x4DC4D98 VA: 0x4DC4D98
	public void CompleteCraftlandPromotionRegisterFlow() { }

	// RVA: 0x4DC4FAC Offset: 0x4DC4FAC VA: 0x4DC4FAC
	public void SaveLocalNewbieVeteranChoice(EAccount.NewbieChoice registerCheckNewbieVeteran) { }

	// RVA: 0x4DC5078 Offset: 0x4DC5078 VA: 0x4DC5078
	public EAccount.NewbieChoice ReadLocalNewbieVeteranChoice() { }

	// RVA: 0x4DC5130 Offset: 0x4DC5130 VA: 0x4DC5130
	public bool IsNeedSinglePlayerForceTutorial() { }

	// RVA: 0x4DC522C Offset: 0x4DC522C VA: 0x4DC522C
	public bool HaveCompleteSinglePlayerForceTutorial() { }

	// RVA: 0x4DC5288 Offset: 0x4DC5288 VA: 0x4DC5288
	public bool IsNeedTutorialCS() { }

	// RVA: 0x4DC5340 Offset: 0x4DC5340 VA: 0x4DC5340
	public bool IsNeedClassicCS() { }

	// RVA: 0x4DC53F8 Offset: 0x4DC53F8 VA: 0x4DC53F8
	public bool IsTutorialCSFirst() { }

	// RVA: 0x4DC54AC Offset: 0x4DC54AC VA: 0x4DC54AC
	public bool IsNeedTutorialBR() { }

	// RVA: 0x4DC5564 Offset: 0x4DC5564 VA: 0x4DC5564
	public bool IsNeedFirstGuideMatch() { }

	// RVA: 0x4DC4E1C Offset: 0x4DC4E1C VA: 0x4DC4E1C
	public void SaveRegisterFlow(UIModelUser.RegisterFlowBit bit, ulong accountId = 0) { }

	// RVA: 0x4DC561C Offset: 0x4DC561C VA: 0x4DC561C
	public void SetZeroRegisterFlow(ulong accountId = 0, UIModelUser.RegisterFlowBit[] bits) { }

	// RVA: 0x4DBEB0C Offset: 0x4DBEB0C VA: 0x4DBEB0C
	public bool ReadRegisterFlow(UIModelUser.RegisterFlowBit bit) { }

	// RVA: 0x4DC5888 Offset: 0x4DC5888 VA: 0x4DC5888
	public void AddShowedGuideIds(HashSet<uint> showedGuideIdSet, uint[] guideIds) { }

	// RVA: 0x4DC59B4 Offset: 0x4DC59B4 VA: 0x4DC59B4
	public void AddShowedGuideId(HashSet<uint> showedGuideIdSet, uint guideId) { }

	// RVA: 0x4DC5A6C Offset: 0x4DC5A6C VA: 0x4DC5A6C
	public void UpdateInGameGuideIdsEachGame() { }

	// RVA: 0x4DC62F8 Offset: 0x4DC62F8 VA: 0x4DC62F8
	public void SetLobbyGuidesBackendFlagByOldPref() { }

	// RVA: 0x4DC63E0 Offset: 0x4DC63E0 VA: 0x4DC63E0
	public bool GetBackendFlag(uint guideId, bool isInGame) { }

	// RVA: 0x4DC6570 Offset: 0x4DC6570 VA: 0x4DC6570
	public bool GetGuideRedPointFlag(uint guideId) { }

	// RVA: 0x4DC6630 Offset: 0x4DC6630 VA: 0x4DC6630
	public void RequestGuideShowedFlag(HttpManager.EHttpChannel channel, Action<bool> onFinished) { }

	// RVA: 0x4DC5B28 Offset: 0x4DC5B28 VA: 0x4DC5B28
	public void RequestSetGuideShowedFlag(bool isInGame, uint[] guideIds) { }

	// RVA: 0x4DC6888 Offset: 0x4DC6888 VA: 0x4DC6888
	public void RequestSetGuideRedPointFlag(uint[] guideIds) { }

	// RVA: 0x4DC6E50 Offset: 0x4DC6E50 VA: 0x4DC6E50
	public void .ctor() { }

	// RVA: 0x4DC7070 Offset: 0x4DC7070 VA: 0x4DC7070
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4DC70DC Offset: 0x4DC70DC VA: 0x4DC70DC
	private void <UserRename>b__179_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4DC74B8 Offset: 0x4DC74B8 VA: 0x4DC74B8
	private void <CheckCdKey>b__180_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x4DC77C8 Offset: 0x4DC77C8 VA: 0x4DC77C8
	private void <RequestUserTags>b__190_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x4DC79D8 Offset: 0x4DC79D8 VA: 0x4DC79D8
	public void <>iFixBaseProxy_LoginOffline() { }

	// RVA: 0x4DC79E0 Offset: 0x4DC79E0 VA: 0x4DC79E0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4DC79E8 Offset: 0x4DC79E8 VA: 0x4DC79E8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CraftlandPromotionRegisterResult // TypeDefIndex: 27403
{

	// Fields
	public int value__; // 0x0
	public const UIModelUser.CraftlandPromotionRegisterResult None = 0;
	public const UIModelUser.CraftlandPromotionRegisterResult Skipped = 1;
	public const UIModelUser.CraftlandPromotionRegisterResult Completed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERegisterSourceType // TypeDefIndex: 27404
{

	// Fields
	public int value__; // 0x0
	public const UIModelUser.ERegisterSourceType Normal = 1;
	public const UIModelUser.ERegisterSourceType CraftlandPromotion = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RegisterFlowBit // TypeDefIndex: 27405
{

	// Fields
	public int value__; // 0x0
	public const UIModelUser.RegisterFlowBit RegisterComplete = 0;
	public const UIModelUser.RegisterFlowBit IsClassicBROpen = 1;
	public const UIModelUser.RegisterFlowBit IsTutorialBROpen = 2;
	public const UIModelUser.RegisterFlowBit IsTutorialCSOpen = 3;
	public const UIModelUser.RegisterFlowBit BRClassicFinish = 4;
	public const UIModelUser.RegisterFlowBit BRTutorialFinish = 5;
	public const UIModelUser.RegisterFlowBit EnteredCSTutorialMode = 6;
	public const UIModelUser.RegisterFlowBit EnteredCSMode = 7;
	public const UIModelUser.RegisterFlowBit CSPopUpFinishedByAfterBR = 8;
	public const UIModelUser.RegisterFlowBit CSPopUpFinishedByModelChoice = 9;
	public const UIModelUser.RegisterFlowBit IsSinglePlayerForceTutorialOpen = 10;
	public const UIModelUser.RegisterFlowBit SinglePlayerForceTutorialFinish = 11;
	public const UIModelUser.RegisterFlowBit CSTutorialABTest = 12;
	public const UIModelUser.RegisterFlowBit CSTutorialSelectModeABTest = 13;
	public const UIModelUser.RegisterFlowBit TutorialSound = 14;
	public const UIModelUser.RegisterFlowBit ForceTutorialBasicPopUp = 15;
	public const UIModelUser.RegisterFlowBit BRTutorialSafeZonePopUp = 16;
	public const UIModelUser.RegisterFlowBit BRTutorialABTest = 17;
	public const UIModelUser.RegisterFlowBit CSRankSelect = 18;
	public const UIModelUser.RegisterFlowBit IsCSFirst = 19;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27406
{

	// Fields
	public static readonly UIModelUser.<>c <>9; // 0x0
	public static Converter<string, int> <>9__93_0; // 0x8
	public static TCPParameters.KickByServerMsgDeserializer <>9__162_0; // 0x10
	public static Converter<uint, string> <>9__245_0; // 0x18
	public static Converter<uint, string> <>9__246_0; // 0x20

	// Methods

	// RVA: 0x4DC79F0 Offset: 0x4DC79F0 VA: 0x4DC79F0
	private static void .cctor() { }

	// RVA: 0x4DC7A54 Offset: 0x4DC7A54 VA: 0x4DC7A54
	public void .ctor() { }

	// RVA: 0x4DC7A5C Offset: 0x4DC7A5C VA: 0x4DC7A5C
	internal int <DoneSinglePlayerForceTutorialGame>b__93_0(string s) { }

	// RVA: 0x4DC7A68 Offset: 0x4DC7A68 VA: 0x4DC7A68
	internal EAccount.Proto <Login>b__162_0(TCPMsgPacket packet) { }

	// RVA: 0x4DC7E78 Offset: 0x4DC7E78 VA: 0x4DC7E78
	internal string <RequestSetGuideShowedFlag>b__245_0(uint id) { }

	// RVA: 0x4DC7EA0 Offset: 0x4DC7EA0 VA: 0x4DC7EA0
	internal string <RequestSetGuideRedPointFlag>b__246_0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass191_0 // TypeDefIndex: 27407
{

	// Fields
	public uint tarGetTag; // 0x10

	// Methods

	// RVA: 0x4DC36A8 Offset: 0x4DC36A8 VA: 0x4DC36A8
	public void .ctor() { }

	// RVA: 0x4DC7EC8 Offset: 0x4DC7EC8 VA: 0x4DC7EC8
	internal bool <IsTagExist>b__0(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 27408
{

	// Fields
	public ulong account; // 0x10
	public UIModelUser <>4__this; // 0x18
	public Action<bool> onFinished; // 0x20

	// Methods

	// RVA: 0x4DC6878 Offset: 0x4DC6878 VA: 0x4DC6878
	public void .ctor() { }

	// RVA: 0x4DC7ED8 Offset: 0x4DC7ED8 VA: 0x4DC7ED8
	internal void <RequestGuideShowedFlag>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass245_0 // TypeDefIndex: 27409
{

	// Fields
	public bool isInGame; // 0x10
	public UIModelUser <>4__this; // 0x18
	public CSUpdateGuideOfNewPlayerReq req; // 0x20

	// Methods

	// RVA: 0x4DC6880 Offset: 0x4DC6880 VA: 0x4DC6880
	public void .ctor() { }

	// RVA: 0x4DC8104 Offset: 0x4DC8104 VA: 0x4DC8104
	internal void <RequestSetGuideShowedFlag>b__1(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 27410
{

	// Fields
	public CSUpdateGuideOfNewPlayerReq req; // 0x10
	public UIModelUser <>4__this; // 0x18

	// Methods

	// RVA: 0x4DC6E48 Offset: 0x4DC6E48 VA: 0x4DC6E48
	public void .ctor() { }

	// RVA: 0x4DC8240 Offset: 0x4DC8240 VA: 0x4DC8240
	internal void <RequestSetGuideRedPointFlag>b__1(HttpErrorCode errorCode, object obj) { }
}
