// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAvatarProfile : UIBaseModel // TypeDefIndex: 25361
{

	// Fields
	public const uint PropID_AvatarListUpdate = 2;
	public const uint PropID_ProfileUpdate = 4;
	public const uint PropID_SkillUpdate = 8;
	public const uint PropID_UnlockProfile = 16;
	public const uint PropID_UnlockAvatar = 32;
	public const uint PropID_SkillSlotChange = 64;
	public const uint PropID_AvatarSelectionChanged = 128;
	public const uint PropID_UnLockSkillSlot = 256;
	public const uint PropID_UpgradeProfile = 512;
	public const uint PropID_ExchangeDebrisSuccess = 4096;
	public const uint PropID_LimitAvatarInfoChange = 8192;
	public const uint PropID_LimitAvatarExpire = 16384;
	public const uint PropID_GetAvatarProfileBatch = 32768;
	public const uint PropID_AvatarAwakenUpdate = 131072;
	public const uint PropID_SkillSlotChangeFailed = 262144;
	public const uint PropID_AvatarProficiencyUpdate = 524288;
	public const uint PropID_AvatarNewFlagUpadte = 1048576;
	public const uint PropID_AvatarListUpdateError = 4194304;
	public const string UPGRADECARDPREFIX = "UPGRADECARDPREFIX";
	public const string UPGRADECARDREDDOT = "UPGRADECARDREDDOT";
	private const uint UNIVERSAL_DEBRIS_ID = 272723634;
	public const uint DEFAULT_SELECT_AVATARID = 102000004;
	public uint m_CurrentUnlockAvatarID; // 0x1C
	public uint m_MaxAvatarProficiencyLevel; // 0x20
	[CompilerGenerated]
	private bool <AvatarNewFlagInBuild>k__BackingField; // 0x24
	private bool m_HaveRequestProficiencyInfo; // 0x25
	private Dictionary<uint, AvatarProficiencyLevelDesc> m_ProficiencyLevelDescDict; // 0x28
	private Dictionary<uint, List<AvatarProficiencyRewardDesc>> m_ProficiencyRewardDescDict; // 0x30
	private Dictionary<uint, AvatarProficiencyInfo> m_ProficiencyInfoDict; // 0x38
	private Dictionary<uint, AvatarTagData> m_AvatarTagDict; // 0x40
	private Dictionary<uint, uint> m_AvatarId2PreIdDict; // 0x48
	private Action accallback; // 0x50
	private List<uint> m_NewAvatarList; // 0x58
	private Dictionary<uint, AvatarProfile> m_AvatarProfileMap; // 0x60
	private List<uint> m_AvailableSkills; // 0x68
	public Dictionary<uint, AvatarSkill> AvatarSkillDataMap; // 0x70
	private List<AvatarProfileDataOverrided> m_AvatarProfileDescList; // 0x78
	private List<uint> m_HideAvatarList; // 0x80
	private List<uint> m_IpExpiredAvatarList; // 0x88
	private Dictionary<ulong, AvatarProfile> m_AccountAvatarDict; // 0x90
	private Dictionary<ulong, List<AccountCollectionCustomItemInfo>> m_AccountCollectionCustomDict; // 0x98
	private List<AvatarNewDesc> m_AvatarNewDescList; // 0xA0
	private List<uint> m_NewCharacterTipsAvatarIDList; // 0xA8
	private Dictionary<uint, bool> m_AvatarNewDescKeyCheckCacheDict; // 0xB0
	private const string NewCharacterGuideKey = "NEWCHARACTERGUIDEKEY";
	private const string NewCharacterTipsKey = "NEWCHARACTERTIPSKEY";
	private const string NewCharacterTipsLobbyKey = "NEWCHARACTERTIPSLOBBYKEY";
	private const string NewCharacterTipsBuildKey = "NEWCHARACTERBUILDKEY";
	private const string NewCharacterTipsBuildChooseAvatarSkillSideKey = "NEWCHARACTERBUILDCHOOSEAVATARSKILLSIDEKEY";
	private uint m_NewCharacterGuideCacheAvatarID; // 0xB8
	public bool IsNeedShowNewCharacterTipsForLobby; // 0xBC
	public bool IsNeedShowNewCharacterTipsForBuild; // 0xBD
	public bool IsNeedShowNewCharacterTipsForBuildChooseAvatarSkillSide; // 0xBE
	private AvatarProfile m_CurrentAvatar; // 0xC0
	private int m_UniversalDebrisCnt; // 0xC8
	private string Key; // 0xD0
	private bool m_NewBieAvatarGuide; // 0xD8
	private uint m_SuitIdCache; // 0xDC
	private Dictionary<uint, uint> m_OriAvatarIDToAwakenAvatarIdMap; // 0xE0
	private Dictionary<uint, AvatarAwaken> m_OriAvatarIDToAwakenInfoMap; // 0xE8
	private List<ulong> m_RunningRequestProfileAccountIDCache; // 0xF0
	public bool m_AllAvatarsDataReady; // 0xF8
	private Dictionary<uint, List<AvatarJumpDesc>> m_AvatarJumpDescDict; // 0x100
	private bool m_HasRequestedMyAvatarList; // 0x108
	[CompilerGenerated]
	private List<uint> <CacheExpireAvatarLst>k__BackingField; // 0x110

	// Properties
	public uint NewDefaultSelectAvatarID { get; }
	public uint NewDefaultSelectAvatarSkillId { get; }
	public bool AvatarNewFlagInBuild { get; set; }
	public bool HaveRequestProficiencyInfo { get; }
	public Dictionary<uint, AvatarProfile> AvatarProfileMap { get; }
	public List<uint> AvailableSkills { get; }
	public List<AvatarProfileDataOverrided> AvatarProfileDescList { get; }
	public uint NewCharacterGuideCacheAvatarID { get; set; }
	public AvatarProfile CurrentAvatar { get; set; }
	public int UniversalDebrisCnt { get; set; }
	public bool NewBieAvatarGuide { get; set; }
	public List<uint> CacheExpireAvatarLst { get; set; }

	// Methods

	// RVA: 0x467D588 Offset: 0x467D588 VA: 0x467D588
	public static bool IsAvatarAllowedInReview(uint avatarID) { }

	// RVA: 0x467D638 Offset: 0x467D638 VA: 0x467D638
	public uint GetReviewPageAvatarID(uint avatarID) { }

	// RVA: 0x467D6F8 Offset: 0x467D6F8 VA: 0x467D6F8
	public uint get_NewDefaultSelectAvatarID() { }

	// RVA: 0x467D7DC Offset: 0x467D7DC VA: 0x467D7DC
	public uint get_NewDefaultSelectAvatarSkillId() { }

	[CompilerGenerated]
	// RVA: 0x467DBF0 Offset: 0x467DBF0 VA: 0x467DBF0
	public bool get_AvatarNewFlagInBuild() { }

	[CompilerGenerated]
	// RVA: 0x467DBF8 Offset: 0x467DBF8 VA: 0x467DBF8
	public void set_AvatarNewFlagInBuild(bool value) { }

	// RVA: 0x467DC00 Offset: 0x467DC00 VA: 0x467DC00
	public bool get_HaveRequestProficiencyInfo() { }

	// RVA: 0x467DC58 Offset: 0x467DC58 VA: 0x467DC58
	public Dictionary<uint, AvatarProfile> get_AvatarProfileMap() { }

	// RVA: 0x467DCB0 Offset: 0x467DCB0 VA: 0x467DCB0
	public List<uint> get_AvailableSkills() { }

	// RVA: 0x467DD08 Offset: 0x467DD08 VA: 0x467DD08
	public List<AvatarProfileDataOverrided> get_AvatarProfileDescList() { }

	// RVA: 0x467DD60 Offset: 0x467DD60 VA: 0x467DD60
	public uint get_NewCharacterGuideCacheAvatarID() { }

	// RVA: 0x467DDC0 Offset: 0x467DDC0 VA: 0x467DDC0
	public void set_NewCharacterGuideCacheAvatarID(uint value) { }

	// RVA: 0x467DE28 Offset: 0x467DE28 VA: 0x467DE28
	public AvatarProfile get_CurrentAvatar() { }

	// RVA: 0x467DE80 Offset: 0x467DE80 VA: 0x467DE80
	public void set_CurrentAvatar(AvatarProfile value) { }

	// RVA: 0x467E030 Offset: 0x467E030 VA: 0x467E030
	public int get_UniversalDebrisCnt() { }

	// RVA: 0x467E090 Offset: 0x467E090 VA: 0x467E090
	public void set_UniversalDebrisCnt(int value) { }

	// RVA: 0x467E0F8 Offset: 0x467E0F8 VA: 0x467E0F8
	public bool get_NewBieAvatarGuide() { }

	// RVA: 0x467E158 Offset: 0x467E158 VA: 0x467E158
	public void set_NewBieAvatarGuide(bool value) { }

	// RVA: 0x467E244 Offset: 0x467E244 VA: 0x467E244 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x467E2A4 Offset: 0x467E2A4 VA: 0x467E2A4 Slot: 4
	public override void Init() { }

	// RVA: 0x467E374 Offset: 0x467E374 VA: 0x467E374 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x467E59C Offset: 0x467E59C VA: 0x467E59C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x467E834 Offset: 0x467E834 VA: 0x467E834
	private void InitData() { }

	// RVA: 0x467EA7C Offset: 0x467EA7C VA: 0x467EA7C
	public bool CheckIsOnlyAvatar(uint avatarid) { }

	// RVA: 0x467EB34 Offset: 0x467EB34 VA: 0x467EB34
	public bool CheckIsHideAvatar(uint avatarid) { }

	// RVA: 0x467EBD4 Offset: 0x467EBD4 VA: 0x467EBD4
	public bool IsIpExpiredAvatar(uint avatarid) { }

	// RVA: 0x467EC74 Offset: 0x467EC74 VA: 0x467EC74
	public uint GetAvatarIdBySkillId(uint _skillid) { }

	// RVA: 0x467ED24 Offset: 0x467ED24 VA: 0x467ED24
	public uint GetInvisibleAvatarId(uint avatarId) { }

	// RVA: 0x467EF30 Offset: 0x467EF30 VA: 0x467EF30
	public uint GetOriginIdByInvisibleAvatarId(uint avatarId) { }

	// RVA: 0x467F0EC Offset: 0x467F0EC VA: 0x467F0EC
	public uint GetInvisibleAvatarIdBySkillId(uint skillId) { }

	// RVA: 0x46794B8 Offset: 0x46794B8 VA: 0x46794B8
	public AvatarProfile GetAvatarProfile(uint avatarID) { }

	// RVA: 0x467F15C Offset: 0x467F15C VA: 0x467F15C
	public AvatarProfileDataOverrided GetAvatarProfileData(uint avatarID) { }

	// RVA: 0x467F37C Offset: 0x467F37C VA: 0x467F37C
	private void UpdateAvatarInfo(List<AvatarProfile> profiles) { }

	// RVA: 0x467FD90 Offset: 0x467FD90 VA: 0x467FD90
	private bool CheckHasTips(AvatarProfile profile) { }

	// RVA: 0x467FE48 Offset: 0x467FE48 VA: 0x467FE48
	public void SetVeteranLogs(bool changeCharacter = false) { }

	// RVA: 0x4680194 Offset: 0x4680194 VA: 0x4680194
	public void UpdateTips() { }

	// RVA: 0x468044C Offset: 0x468044C VA: 0x468044C
	private void UpdateSkillInfo(uint[] Skills) { }

	// RVA: 0x46805B0 Offset: 0x46805B0 VA: 0x46805B0
	public void UpdateDebrisCnt() { }

	// RVA: 0x46806D4 Offset: 0x46806D4 VA: 0x46806D4
	public void UpdateInfoByInventoryItems() { }

	// RVA: 0x4680EAC Offset: 0x4680EAC VA: 0x4680EAC
	public void RequestMyAvatarList(uint httpOp = 0, bool force = true, LoadingType loadingType = 0) { }

	// RVA: 0x46812AC Offset: 0x46812AC VA: 0x46812AC
	public void RequestSkillList(uint httpOp = 0) { }

	// RVA: 0x46814A4 Offset: 0x46814A4 VA: 0x46814A4
	public void RequestLoginGetProfile(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false, HttpManager.Priority priority = 0) { }

	// RVA: 0x46816C4 Offset: 0x46816C4 VA: 0x46816C4
	public void ProcessProfileDesc() { }

	// RVA: 0x4681E54 Offset: 0x4681E54 VA: 0x4681E54
	public void ProcessHideAvatars(CSGetHideAvatarRes res, LoadingType loadingType = 0) { }

	// RVA: 0x4681F34 Offset: 0x4681F34 VA: 0x4681F34
	public void ProcessNewAvatars(List<AvatarNewDesc> avatarNewDescs) { }

	// RVA: 0x4681FAC Offset: 0x4681FAC VA: 0x4681FAC
	private void SetNewCharacterTips() { }

	// RVA: 0x4682744 Offset: 0x4682744 VA: 0x4682744
	public void SetLobbyV2NewCharacterTips() { }

	// RVA: 0x4682848 Offset: 0x4682848 VA: 0x4682848
	public void MarkNewCharacterTips(uint avatarID) { }

	// RVA: 0x4682B98 Offset: 0x4682B98 VA: 0x4682B98
	public void MarkNewCharacterTipsForBuild() { }

	// RVA: 0x4682E64 Offset: 0x4682E64 VA: 0x4682E64
	public void MarkNewCharacterTipsForLobby() { }

	// RVA: 0x4683120 Offset: 0x4683120 VA: 0x4683120
	public void MarkNewCharacterTipsForBuildChooseAvatarSkillSide() { }

	// RVA: 0x46833DC Offset: 0x46833DC VA: 0x46833DC
	public uint CheckIsNeedNewCharacterGuide() { }

	// RVA: 0x46837A0 Offset: 0x46837A0 VA: 0x46837A0
	public void SetNewCharacterGuideKey(uint avatarID) { }

	// RVA: 0x4680618 Offset: 0x4680618 VA: 0x4680618
	private int GetUniversalDebrisCnt() { }

	// RVA: 0x467F998 Offset: 0x467F998 VA: 0x467F998
	public void ChangeSelectedAvatar(uint selectedAvatarID, bool callFromAvatarList = false, uint httpOp = 0, int planIndex = -1, bool needChangeSkill = false, bool replaceEquippedActiveSkill = false) { }

	// RVA: 0x468392C Offset: 0x468392C VA: 0x468392C
	public bool CheckUnlockManually(uint avatarID) { }

	// RVA: 0x4680BAC Offset: 0x4680BAC VA: 0x4680BAC
	public void RequestUnlockAvatarHiddenly(uint avatarID) { }

	// RVA: 0x4683A84 Offset: 0x4683A84 VA: 0x4683A84
	public void OnUnlockedNewAvatar(AvatarProfile avatar) { }

	// RVA: 0x4683BC0 Offset: 0x4683BC0 VA: 0x4683BC0
	public void OnUnlockedNewSkill(uint newSkillID) { }

	// RVA: 0x4684178 Offset: 0x4684178 VA: 0x4684178
	public bool HasNewAvatar() { }

	// RVA: 0x4684208 Offset: 0x4684208 VA: 0x4684208
	public void ClearNewAvatarShowList() { }

	// RVA: 0x4684298 Offset: 0x4684298 VA: 0x4684298
	public void ClearNewAvatarById(uint id) { }

	// RVA: 0x4684340 Offset: 0x4684340 VA: 0x4684340
	public bool CheckAavatarIsNew(uint id) { }

	// RVA: 0x46843E8 Offset: 0x46843E8 VA: 0x46843E8
	public void UpdateNewItem(Item[] newInventories) { }

	// RVA: 0x467F87C Offset: 0x467F87C VA: 0x467F87C
	public void UpdateAvatarEquippedSkills(AvatarProfile profileInfo) { }

	[CompilerGenerated]
	// RVA: 0x46846F8 Offset: 0x46846F8 VA: 0x46846F8
	public List<uint> get_CacheExpireAvatarLst() { }

	[CompilerGenerated]
	// RVA: 0x4684700 Offset: 0x4684700 VA: 0x4684700
	private void set_CacheExpireAvatarLst(List<uint> value) { }

	// RVA: 0x468470C Offset: 0x468470C VA: 0x468470C
	public void OnLimitAvatarChange(AvatarProfile profileRes, List<Item> rewards) { }

	// RVA: 0x468495C Offset: 0x468495C VA: 0x468495C
	public void OnLimitAvatarExpire(List<Item> expireItems) { }

	// RVA: 0x4684C80 Offset: 0x4684C80 VA: 0x4684C80
	private void ProcessExpireAvatar(AvatarProfile profile) { }

	// RVA: 0x4684CEC Offset: 0x4684CEC VA: 0x4684CEC
	public bool CheckHasAvatarExpire() { }

	// RVA: 0x4684E04 Offset: 0x4684E04 VA: 0x4684E04
	public List<uint> GetExpireAvatarLst() { }

	// RVA: 0x4685190 Offset: 0x4685190 VA: 0x4685190
	public bool IsOriSkillEmptyAvatar(uint avatarId) { }

	// RVA: 0x4685268 Offset: 0x4685268 VA: 0x4685268
	public bool IsAvatarExpire(uint avatarId) { }

	// RVA: 0x468538C Offset: 0x468538C VA: 0x468538C
	public bool CheckAvatarAvalible(uint avatarId) { }

	// RVA: 0x467DA74 Offset: 0x467DA74 VA: 0x467DA74
	public bool IsAwakenAvatar(uint avatarID) { }

	// RVA: 0x46854F0 Offset: 0x46854F0 VA: 0x46854F0
	public bool NeedShowSingleInAvatarList(uint avatarID) { }

	// RVA: 0x467DB14 Offset: 0x467DB14 VA: 0x467DB14
	public uint GetAwakenAvatarId(uint avatarid) { }

	// RVA: 0x46855D0 Offset: 0x46855D0 VA: 0x46855D0
	public void ProcessAvatarAwakenInfo(CSGetAvatarAwakenRes res) { }

	// RVA: 0x4685788 Offset: 0x4685788 VA: 0x4685788
	public uint GetExChangeAwakenAvatarID(uint avatarID) { }

	// RVA: 0x46858A8 Offset: 0x46858A8 VA: 0x46858A8
	public uint AwakenIdToOriId(uint awakenAvatarID) { }

	// RVA: 0x4684674 Offset: 0x4684674 VA: 0x4684674
	public uint GetOnlyOriginId(uint avatarid) { }

	// RVA: 0x467D900 Offset: 0x467D900 VA: 0x467D900
	public bool HasAwakenAvatar(uint avatarID) { }

	// RVA: 0x46825F0 Offset: 0x46825F0 VA: 0x46825F0
	public bool HasAvatar(uint id) { }

	// RVA: 0x4685AD8 Offset: 0x4685AD8 VA: 0x4685AD8
	public AvatarProfile GetAccountAvatarProfileById(ulong accountId) { }

	// RVA: 0x4685B94 Offset: 0x4685B94 VA: 0x4685B94
	public List<AccountCollectionCustomItemInfo> GetAccountCollectionCustomById(ulong accountId) { }

	// RVA: 0x4685C50 Offset: 0x4685C50 VA: 0x4685C50
	public void ClearProfileAccountIDCache() { }

	// RVA: 0x4685CE0 Offset: 0x4685CE0 VA: 0x4685CE0
	public void TryRequestAvatarProfile(List<ulong> accountIDList, uint httpOp = 0) { }

	// RVA: 0x4686668 Offset: 0x4686668 VA: 0x4686668
	private void BatchRequestAvatarProfileInCache() { }

	// RVA: 0x46862A0 Offset: 0x46862A0 VA: 0x46862A0
	public void RequestGeAvatarProfileBatch(List<ulong> accountIdList, uint httpOp = 0) { }

	// RVA: 0x4686A4C Offset: 0x4686A4C VA: 0x4686A4C
	public List<AvatarProfile> GetOwnedAvatarInfo() { }

	// RVA: 0x4686D24 Offset: 0x4686D24 VA: 0x4686D24
	public List<ResourceID> GetOwnedAvatarResourceId() { }

	// RVA: 0x4687004 Offset: 0x4687004 VA: 0x4687004
	public uint GetAwakenAvatarIdBySkillId(uint skillId) { }

	// RVA: 0x46870B0 Offset: 0x46870B0 VA: 0x46870B0
	public void ProcessAvatarJumpData(List<AvatarJumpDesc> AvatarJumpList) { }

	// RVA: 0x4687428 Offset: 0x4687428 VA: 0x4687428
	public string GetSkillJumpUrl(uint avatarId) { }

	// RVA: 0x4687784 Offset: 0x4687784 VA: 0x4687784
	public string GetVideoJumpUrl(uint avatarId) { }

	// RVA: 0x468784C Offset: 0x468784C VA: 0x468784C
	public string GetAvatarUGCTutorialUrl(uint avatarId) { }

	// RVA: 0x46874F0 Offset: 0x46874F0 VA: 0x46874F0
	private AvatarJumpDesc GetAvatarJumpDescData(uint avatarId) { }

	// RVA: 0x4687914 Offset: 0x4687914 VA: 0x4687914
	public void ProcessAvatarProficiencyInfos(List<AvatarProficiencyLevelDesc> levelDesc, List<AvatarProficiencyRewardDesc> rewardDescs) { }

	// RVA: 0x4687F4C Offset: 0x4687F4C VA: 0x4687F4C
	public List<AvatarProficiencyRewardDesc> GetAvatarProficiencyAwards(uint avatarId) { }

	// RVA: 0x4688140 Offset: 0x4688140 VA: 0x4688140
	public bool HaveNewProficiencyReward(uint avatar) { }

	// RVA: 0x46882DC Offset: 0x46882DC VA: 0x46882DC
	public bool ShowProficiencyNewRewardRedTipsInAvatarList(uint avatar) { }

	// RVA: 0x468845C Offset: 0x468845C VA: 0x468845C
	public void MarkProficiencyNewRewardRedTipsInAvatarList(uint avatar) { }

	// RVA: 0x46885EC Offset: 0x46885EC VA: 0x46885EC
	public bool HaveClaimableProficiencyReward(uint avatarId) { }

	// RVA: 0x4688C3C Offset: 0x4688C3C VA: 0x4688C3C
	public uint[] GetProficiencyLevelRange(uint level) { }

	// RVA: 0x4688D78 Offset: 0x4688D78 VA: 0x4688D78
	public uint GetProficiencyLevelByExp(uint exp) { }

	// RVA: 0x4688F8C Offset: 0x4688F8C VA: 0x4688F8C
	public uint GetAvatarProficiencyExp(uint avatarId) { }

	// RVA: 0x4688918 Offset: 0x4688918 VA: 0x4688918
	public uint GetAvatarProficiencyLevel(uint avatarId) { }

	// RVA: 0x4688B34 Offset: 0x4688B34 VA: 0x4688B34
	public AvatarProficiencyInfo GetAvatarProficiencyInfo(uint avatarId) { }

	// RVA: 0x46890B0 Offset: 0x46890B0 VA: 0x46890B0
	public bool IsProficiencyRewardClaimable(uint avatarId, uint awardLevel) { }

	// RVA: 0x4689390 Offset: 0x4689390 VA: 0x4689390
	public bool IsProficiencyRewardClaimed(uint avatarId, uint awardLevel) { }

	// RVA: 0x46880BC Offset: 0x46880BC VA: 0x46880BC
	public uint GetOriAvatarId(uint avatarId) { }

	// RVA: 0x4689508 Offset: 0x4689508 VA: 0x4689508
	public void ClaimAvatarProficiencyReward(uint avatarId, uint level, bool showRewardWnd = true) { }

	// RVA: 0x4689810 Offset: 0x4689810 VA: 0x4689810
	public void RequestAvatarProficiencyInfo(uint httpOp = 0, bool force = true, LoadingType loadingType = 0, bool needNotify = true) { }

	// RVA: 0x4689AFC Offset: 0x4689AFC VA: 0x4689AFC
	public void OnProficiencyInfoChanged(BatchProficiencyChangeNtf changedInfos) { }

	// RVA: 0x4689D88 Offset: 0x4689D88 VA: 0x4689D88
	public void LoadAvatarTagData() { }

	// RVA: 0x468A0F8 Offset: 0x468A0F8 VA: 0x468A0F8
	public AvatarTagData GetAvtarTagData(uint tagId) { }

	// RVA: 0x468A1BC Offset: 0x468A1BC VA: 0x468A1BC
	public bool IsSameAvtarTag(uint tagId, uint preTagId) { }

	// RVA: 0x468A2BC Offset: 0x468A2BC VA: 0x468A2BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x468A8BC Offset: 0x468A8BC VA: 0x468A8BC
	private bool <UpdateTips>b__109_0(AvatarProfile a) { }

	[CompilerGenerated]
	// RVA: 0x468A930 Offset: 0x468A930 VA: 0x468A930
	private void <RequestMyAvatarList>b__114_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x468AD50 Offset: 0x468AD50 VA: 0x468AD50
	private void <RequestSkillList>b__115_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x468AE40 Offset: 0x468AE40 VA: 0x468AE40
	private void <RequestLoginGetProfile>b__116_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x468B454 Offset: 0x468B454 VA: 0x468B454
	private void <RequestLoginGetProfile>b__116_1() { }

	// RVA: 0x468B46C Offset: 0x468B46C VA: 0x468B46C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x468B474 Offset: 0x468B474 VA: 0x468B474
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x468B47C Offset: 0x468B47C VA: 0x468B47C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25356
{

	// Fields
	public static readonly UIModelAvatarProfile.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__131_0; // 0x8
	public static Converter<Item, CommonRewardItemInfo> <>9__144_0; // 0x10
	public static Func<KeyValuePair<uint, uint>, uint> <>9__157_1; // 0x18
	public static Comparison<AvatarProficiencyRewardDesc> <>9__175_0; // 0x20
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__189_1; // 0x28

	// Methods

	// RVA: 0x468B484 Offset: 0x468B484 VA: 0x468B484
	private static void .cctor() { }

	// RVA: 0x468B4E8 Offset: 0x468B4E8 VA: 0x468B4E8
	public void .ctor() { }

	// RVA: 0x468B4F0 Offset: 0x468B4F0 VA: 0x468B4F0
	internal void <RequestUnlockAvatarHiddenly>b__131_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x468B4F4 Offset: 0x468B4F4 VA: 0x468B4F4
	internal CommonRewardItemInfo <OnLimitAvatarChange>b__144_0(Item item) { }

	// RVA: 0x468B500 Offset: 0x468B500 VA: 0x468B500
	internal uint <AwakenIdToOriId>b__157_1(KeyValuePair<uint, uint> e) { }

	// RVA: 0x468B540 Offset: 0x468B540 VA: 0x468B540
	internal int <ProcessAvatarProficiencyInfos>b__175_0(AvatarProficiencyRewardDesc a, AvatarProficiencyRewardDesc b) { }

	// RVA: 0x468B574 Offset: 0x468B574 VA: 0x468B574
	internal CommonRewardItemInfo <ClaimAvatarProficiencyReward>b__189_1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass157_0 // TypeDefIndex: 25357
{

	// Fields
	public uint awakenAvatarID; // 0x10

	// Methods

	// RVA: 0x468B580 Offset: 0x468B580 VA: 0x468B580
	public void .ctor() { }

	// RVA: 0x468B588 Offset: 0x468B588 VA: 0x468B588
	internal bool <AwakenIdToOriId>b__0(KeyValuePair<uint, uint> e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 25358
{

	// Fields
	public UIModelAvatarProfile <>4__this; // 0x10
	public List<ulong> reqIds; // 0x18

	// Methods

	// RVA: 0x468B5E0 Offset: 0x468B5E0 VA: 0x468B5E0
	public void .ctor() { }

	// RVA: 0x468B5E8 Offset: 0x468B5E8 VA: 0x468B5E8
	internal void <RequestGeAvatarProfileBatch>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass189_0 // TypeDefIndex: 25359
{

	// Fields
	public UIModelAvatarProfile <>4__this; // 0x10
	public uint avatarId; // 0x18
	public uint level; // 0x1C
	public bool showRewardWnd; // 0x20

	// Methods

	// RVA: 0x468BC40 Offset: 0x468BC40 VA: 0x468BC40
	public void .ctor() { }

	// RVA: 0x468BC48 Offset: 0x468BC48 VA: 0x468BC48
	internal void <ClaimAvatarProficiencyReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass190_0 // TypeDefIndex: 25360
{

	// Fields
	public UIModelAvatarProfile <>4__this; // 0x10
	public bool needNotify; // 0x18

	// Methods

	// RVA: 0x468C05C Offset: 0x468C05C VA: 0x468C05C
	public void .ctor() { }

	// RVA: 0x468C064 Offset: 0x468C064 VA: 0x468C064
	internal void <RequestAvatarProficiencyInfo>b__0(HttpErrorCode errorCode, object res) { }
}
