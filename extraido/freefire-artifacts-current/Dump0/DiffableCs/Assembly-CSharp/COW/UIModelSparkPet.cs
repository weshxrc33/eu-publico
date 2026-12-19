// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSparkPet : UIBaseModel // TypeDefIndex: 27186
{

	// Fields
	[CompilerGenerated]
	private static bool <IsSparkPetDragging>k__BackingField; // 0x0
	private bool m_DailyFirstLoginFinish; // 0x1C
	private bool m_HasShownRecoveryUIFX; // 0x1D
	[CompilerGenerated]
	private SparkPetCustomInfoCache <PendingCustomInfo>k__BackingField; // 0x20
	[CompilerGenerated]
	private ExchangeChangeData <ClaimeLevelUpRewards>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <ShouldShowLuckyDrawAfterClaimLevelAward>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <SkipAutoFeatureUnlockPopup>k__BackingField; // 0x31
	public const uint PropID_SparkPetReady = 2;
	public const uint PropID_GetSparkPetDesc = 4;
	public const uint PropID_GetSparkPetInfo = 8;
	public const uint PropID_ClaimSparkPet = 16;
	public const uint PropID_ClaimLevelRewards = 32;
	public const uint PropID_SparkPetCustomInfoUpdate = 64;
	public const uint PropID_SetSparkCollab = 128;
	public const uint PropID_DrawSparkGachaPool = 256;
	public const uint PropID_SparkCollabCandidateUpdate = 512;
	public const uint PropID_SparkCollabReceivedRequestListUpdate = 1024;
	public const uint PropID_SparkCollabUnbindUpdate = 2048;
	public const uint PropID_SparkCollabBindSuccess = 4096;
	public const uint PropID_SparkPetAppearancePreviewUpdate = 8192;
	public const uint PropID_SparkCollabDisplayModeUpdate = 16384;
	private const uint ALL_STEP_READY = 12;
	public static float DAILY_DIALOGUE_EXISTTIME; // 0x4
	private uint m_ReadyFlag; // 0x34
	private CSVAsyncDataMap<uint, SparkPetConfig> m_SparkPetConfigDatas; // 0x38
	private CSVAsyncDataMap<uint, SparkDialogueConfig> m_SparkDialogueConfigDatas; // 0x40
	private CSVAsyncDataMap<uint, SparkDressUp> m_SparkDressUpDatas; // 0x48
	private CSVAsyncDataMap<uint, SparkTemper> m_SparkTemperDatas; // 0x50
	private CSVAsyncDataMap<uint, SparkDuoShareSetting> m_SparkDuoShareSettingDatas; // 0x58
	private readonly Dictionary<uint, SparkPetConfig> m_DicCombinePairingToSparkPetConfig; // 0x60
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x68
	private CSGetSparkDescRes m_SparkDesc; // 0x70
	private CSGetSparkInfoRes m_SparkInfo; // 0x78
	private readonly List<ulong> m_SparkCollabCandidateAccountIds; // 0x80
	private float m_LastSparkCollabCandidateRequestTime; // 0x88
	private float m_LastSparkCollabReceivedRequestsRequestTime; // 0x8C
	private float m_LastSparkCollabDisplayModeChangeTime; // 0x90
	private readonly Dictionary<ulong, float> m_SparkCollabSendRequestTimeByAccountId; // 0x98
	private readonly HashSet<ulong> m_PendingSparkCollabSendRequestAccountIds; // 0xA0
	private bool m_PendingSparkCollabBindSuccessRefresh; // 0xA8
	private readonly List<uint> m_ClientUnlockedColorIDs; // 0xB0
	private Dictionary<uint, uint> m_SparkFeatureUnlockLevel; // 0xB8
	private readonly Dictionary<uint, SparkLevelAwardDesc> m_DicLevelToLevelAwardDescs; // 0xC0
	private readonly Dictionary<uint, uint> m_DicLevelToStage; // 0xC8
	private readonly Dictionary<uint, SparkGradientConfigDesc> m_DicDaysToSparkGradientConfigDescs; // 0xD0
	private readonly List<SparkGradientConfigDesc> m_SortedSparkGradientConfigDescs; // 0xD8
	private SparkPetDisplaySettings m_SparkPetAvatarScriptableObject; // 0xE0
	private bool m_ForbidClickSparkPet; // 0xE8
	private readonly List<FriendAccountInfo> m_SparkPetBuddyApplicationInfoList; // 0xF0
	private bool m_HasShowLevelUp; // 0xF8
	private bool m_HasShownRecoveryAnimation; // 0xF9
	private const string PREF_KEY_STAGE_EVOLUTION_CLAIMED = "SparkPet_StageEvolution_Claimed_{0}_{1}";
	public const float STAGE_EVOLUTION_GUIDE_DELAY = 5;
	private const int SPARK_PET_LOCAL_NOTIFICATION_HOUR = 20;
	private const int SPARK_PET_LOCAL_NOTIFICATION_MINUTE = 0;
	private const int SPARK_PET_LOCAL_NOTIFICATION_SECOND = 0;
	private const int SPARK_PET_LOCAL_NOTIFICATION_TIMES = 1;
	private const float SPARK_COLLAB_LIST_REQUEST_CD_SECONDS = 60;
	private const float SPARK_COLLAB_SEND_REQUEST_CD_SECONDS = 60;
	private const float SPARK_COLLAB_DISPLAY_MODE_CHANGE_CD_SECONDS = 5;
	private static readonly string CMD_GET_SPARK_COLLAB_CANDIDATE; // 0x8
	private static readonly string CMD_SEND_SPARK_COLLAB; // 0x10
	private static readonly string CMD_RESPOND_SPARK_COLLAB; // 0x18
	private static readonly string CMD_GET_SPARK_COLLAB_RECV_REQ_LIST; // 0x20
	private static readonly string CMD_UNBIND_SPARK_COLLAB; // 0x28
	private static readonly string CMD_SEND_SPARK_COLLAB_RETURN_REMIND; // 0x30
	private static readonly string CMD_SET_SPARK_COLLAB_DISPLAY_MODE; // 0x38
	private bool isTest; // 0xFA
	private uint m_TestDuoSharePlayerSparkStage; // 0xFC
	private uint m_TestDuoShareBuddySparkStage; // 0x100
	public bool IsTestSparkPetDuoShare; // 0x104

	// Properties
	public static bool IsSparkPetDragging { get; set; }
	public CSGetSparkDescRes SparkDesc { get; }
	public CSGetSparkInfoRes SparkInfo { get; }
	public Dictionary<uint, uint> SparkFeatureUnlockLevel { get; }
	public SparkPetCustomInfoCache PendingCustomInfo { get; set; }
	public EFriend.SparkCollabDisplayMode CollabDisplayMode { get; }
	public List<ulong> SparkCollabCandidateAccountIds { get; }
	public uint SparkCollabUnbindCdUntil { get; set; }
	public ExchangeChangeData ClaimeLevelUpRewards { get; set; }
	public bool ShouldShowLuckyDrawAfterClaimLevelAward { get; set; }
	public bool SkipAutoFeatureUnlockPopup { get; set; }
	private Dictionary<uint, SparkPetConfig> DicCombinePairingToSparkPetInner { get; }
	public SparkPetDisplaySettings SparkPetAvatarScriptableObject { get; }
	private uint ReadyFlag { get; set; }
	public bool ForbidClickSparkPet { get; set; }
	public bool IsTest { get; set; }
	public List<FriendAccountInfo> SparkPetBuddyApplicationInfoList { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4D1899C Offset: 0x4D1899C VA: 0x4D1899C
	public static bool get_IsSparkPetDragging() { }

	[CompilerGenerated]
	// RVA: 0x4D18A18 Offset: 0x4D18A18 VA: 0x4D18A18
	public static void set_IsSparkPetDragging(bool value) { }

	// RVA: 0x4D18AA4 Offset: 0x4D18AA4 VA: 0x4D18AA4
	public CSGetSparkDescRes get_SparkDesc() { }

	// RVA: 0x4D18AFC Offset: 0x4D18AFC VA: 0x4D18AFC
	public CSGetSparkInfoRes get_SparkInfo() { }

	// RVA: 0x4D18B54 Offset: 0x4D18B54 VA: 0x4D18B54
	public Dictionary<uint, uint> get_SparkFeatureUnlockLevel() { }

	[CompilerGenerated]
	// RVA: 0x4D18BB4 Offset: 0x4D18BB4 VA: 0x4D18BB4
	public SparkPetCustomInfoCache get_PendingCustomInfo() { }

	[CompilerGenerated]
	// RVA: 0x4D18BBC Offset: 0x4D18BBC VA: 0x4D18BBC
	private void set_PendingCustomInfo(SparkPetCustomInfoCache value) { }

	// RVA: 0x4D18BC4 Offset: 0x4D18BC4 VA: 0x4D18BC4
	public EFriend.SparkCollabDisplayMode get_CollabDisplayMode() { }

	// RVA: 0x4D18C90 Offset: 0x4D18C90 VA: 0x4D18C90
	public List<ulong> get_SparkCollabCandidateAccountIds() { }

	// RVA: 0x4D18CF0 Offset: 0x4D18CF0 VA: 0x4D18CF0
	public uint get_SparkCollabUnbindCdUntil() { }

	// RVA: 0x4D18EF8 Offset: 0x4D18EF8 VA: 0x4D18EF8
	private void set_SparkCollabUnbindCdUntil(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4D18FE0 Offset: 0x4D18FE0 VA: 0x4D18FE0
	public ExchangeChangeData get_ClaimeLevelUpRewards() { }

	[CompilerGenerated]
	// RVA: 0x4D18FE8 Offset: 0x4D18FE8 VA: 0x4D18FE8
	public void set_ClaimeLevelUpRewards(ExchangeChangeData value) { }

	[CompilerGenerated]
	// RVA: 0x4D18FF0 Offset: 0x4D18FF0 VA: 0x4D18FF0
	public bool get_ShouldShowLuckyDrawAfterClaimLevelAward() { }

	[CompilerGenerated]
	// RVA: 0x4D18FF8 Offset: 0x4D18FF8 VA: 0x4D18FF8
	public void set_ShouldShowLuckyDrawAfterClaimLevelAward(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4D19000 Offset: 0x4D19000 VA: 0x4D19000
	public bool get_SkipAutoFeatureUnlockPopup() { }

	[CompilerGenerated]
	// RVA: 0x4D19008 Offset: 0x4D19008 VA: 0x4D19008
	public void set_SkipAutoFeatureUnlockPopup(bool value) { }

	// RVA: 0x4D19010 Offset: 0x4D19010 VA: 0x4D19010
	private Dictionary<uint, SparkPetConfig> get_DicCombinePairingToSparkPetInner() { }

	// RVA: 0x4D19514 Offset: 0x4D19514 VA: 0x4D19514
	public SparkPetDisplaySettings get_SparkPetAvatarScriptableObject() { }

	// RVA: 0x4D19720 Offset: 0x4D19720 VA: 0x4D19720
	private uint get_ReadyFlag() { }

	// RVA: 0x4D19778 Offset: 0x4D19778 VA: 0x4D19778
	private void set_ReadyFlag(uint value) { }

	// RVA: 0x4D19958 Offset: 0x4D19958 VA: 0x4D19958
	public bool get_ForbidClickSparkPet() { }

	// RVA: 0x4D199B0 Offset: 0x4D199B0 VA: 0x4D199B0
	public void set_ForbidClickSparkPet(bool value) { }

	// RVA: 0x4D19A18 Offset: 0x4D19A18 VA: 0x4D19A18
	public bool get_IsTest() { }

	// RVA: 0x4D19A78 Offset: 0x4D19A78 VA: 0x4D19A78
	public void set_IsTest(bool value) { }

	// RVA: 0x4D19AE0 Offset: 0x4D19AE0 VA: 0x4D19AE0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D19D58 Offset: 0x4D19D58 VA: 0x4D19D58 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D19DB8 Offset: 0x4D19DB8 VA: 0x4D19DB8 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4D19E28 Offset: 0x4D19E28 VA: 0x4D19E28 Slot: 4
	public override void Init() { }

	// RVA: 0x4D1A0BC Offset: 0x4D1A0BC VA: 0x4D1A0BC
	public List<FriendAccountInfo> get_SparkPetBuddyApplicationInfoList() { }

	// RVA: 0x4D1A11C Offset: 0x4D1A11C VA: 0x4D1A11C
	public void NotifySparkPetAppearancePreviewUpdate() { }

	// RVA: 0x4D19F80 Offset: 0x4D19F80 VA: 0x4D19F80
	private void EnsurePendingCustomInfoCache() { }

	// RVA: 0x4D18DF0 Offset: 0x4D18DF0 VA: 0x4D18DF0
	private string GetSparkCollabUnbindCDPrefsKey() { }

	// RVA: 0x4D19F00 Offset: 0x4D19F00 VA: 0x4D19F00
	private void LoadAllSparkPetConfigDatas() { }

	// RVA: 0x4D190C4 Offset: 0x4D190C4 VA: 0x4D190C4
	private void EnsureSparkPetConfigDatasLoaded() { }

	// RVA: 0x4D1A1C8 Offset: 0x4D1A1C8 VA: 0x4D1A1C8
	private void EnsureSparkDialogueConfigDatasLoaded() { }

	// RVA: 0x4D1A3A8 Offset: 0x4D1A3A8 VA: 0x4D1A3A8
	private void EnsureSparkDressUpDatasLoaded() { }

	// RVA: 0x4D1A588 Offset: 0x4D1A588 VA: 0x4D1A588
	private void EnsureSparkTemperDatasLoaded() { }

	// RVA: 0x4D1A770 Offset: 0x4D1A770 VA: 0x4D1A770
	private void EnsureSparkDuoShareSettingDatasLoaded() { }

	// RVA: 0x4D1A958 Offset: 0x4D1A958 VA: 0x4D1A958
	public bool TryGetSparkDuoSharePoses(uint playerStage, uint buddyStage, out string playerPose, out string buddyPose) { }

	// RVA: 0x4D1B0B8 Offset: 0x4D1B0B8 VA: 0x4D1B0B8
	public int GetTemperCount() { }

	// RVA: 0x4D1B150 Offset: 0x4D1B150 VA: 0x4D1B150
	public ResourceID GetTemperRes(ESparkPetTemper type) { }

	// RVA: 0x4D1B258 Offset: 0x4D1B258 VA: 0x4D1B258
	public static string GetLuckDrawQualityBgSpriteName(uint quality) { }

	// RVA: 0x4D1B434 Offset: 0x4D1B434 VA: 0x4D1B434
	public SparkPetConfig GetSparkPetConfigData(uint sparkPetID, uint stageID) { }

	// RVA: 0x4D1B5B8 Offset: 0x4D1B5B8 VA: 0x4D1B5B8
	public SparkDressUp GetSparkDressUpData(uint dressUpID) { }

	// RVA: 0x4D1B67C Offset: 0x4D1B67C VA: 0x4D1B67C
	public List<SparkDressUp> GetAllSparkDressUpData() { }

	// RVA: 0x4D1B970 Offset: 0x4D1B970 VA: 0x4D1B970
	public List<SparkDialogueConfig> GetAllSparkDialogueData() { }

	// RVA: 0x4D192A4 Offset: 0x4D192A4 VA: 0x4D192A4
	private void ProcessCombineDic() { }

	// RVA: 0x4D1B540 Offset: 0x4D1B540 VA: 0x4D1B540
	private uint GetCombinedPairing(uint sparkPetID, uint Stage) { }

	// RVA: 0x4D1BCA4 Offset: 0x4D1BCA4 VA: 0x4D1BCA4
	public bool HasShownRecoveryUIFX() { }

	// RVA: 0x4D1BD04 Offset: 0x4D1BD04 VA: 0x4D1BD04
	public void SetHasShownRecoveryUIFX(bool value) { }

	// RVA: 0x4D1BD6C Offset: 0x4D1BD6C VA: 0x4D1BD6C
	public uint GetCosmeticType(uint id) { }

	// RVA: 0x4D1BDDC Offset: 0x4D1BDDC VA: 0x4D1BDDC
	public bool IsReady() { }

	// RVA: 0x4D1BE7C Offset: 0x4D1BE7C VA: 0x4D1BE7C
	public uint GetEquippedCosmeticIDByType(uint type) { }

	// RVA: 0x4D1BF9C Offset: 0x4D1BF9C VA: 0x4D1BF9C
	public bool IsCosmeticUnlocked(uint id) { }

	// RVA: 0x4D1C068 Offset: 0x4D1C068 VA: 0x4D1C068
	public int GetRecoverDays(EFriend.SparkCondition state) { }

	// RVA: 0x4D1C264 Offset: 0x4D1C264 VA: 0x4D1C264
	public bool IsSparkPetClaimed() { }

	// RVA: 0x4D1C2C8 Offset: 0x4D1C2C8 VA: 0x4D1C2C8
	public bool IsShowInLobby() { }

	// RVA: 0x4D1C32C Offset: 0x4D1C32C VA: 0x4D1C32C
	public bool IsShowBuddy() { }

	// RVA: 0x4D1C420 Offset: 0x4D1C420 VA: 0x4D1C420
	public uint GetCurLevel() { }

	// RVA: 0x4D1C498 Offset: 0x4D1C498 VA: 0x4D1C498
	public bool IsSparkInfoGet() { }

	// RVA: 0x4D1C4F8 Offset: 0x4D1C4F8 VA: 0x4D1C4F8
	public uint GetLoginStreakDays() { }

	// RVA: 0x4D1C570 Offset: 0x4D1C570 VA: 0x4D1C570
	public uint GetCollabLoginStreakDays() { }

	// RVA: 0x4D1C5E8 Offset: 0x4D1C5E8 VA: 0x4D1C5E8
	public ulong GetCollabAccountID() { }

	// RVA: 0x4D1C658 Offset: 0x4D1C658 VA: 0x4D1C658
	public uint GetSparkCollabIntimacyLimit() { }

	// RVA: 0x4D1C6D8 Offset: 0x4D1C6D8 VA: 0x4D1C6D8
	public uint GetSparkpetCollabRandomNumLimit() { }

	// RVA: 0x4D1C758 Offset: 0x4D1C758 VA: 0x4D1C758
	public bool IsDailyFirstLogin() { }

	// RVA: 0x4D1C7D8 Offset: 0x4D1C7D8 VA: 0x4D1C7D8
	public void SetDailyFirstLoginFinish() { }

	// RVA: 0x4D1C834 Offset: 0x4D1C834 VA: 0x4D1C834
	public bool IsRecoveredFromDeadToActive() { }

	// RVA: 0x4D1C8AC Offset: 0x4D1C8AC VA: 0x4D1C8AC
	public bool IsRecoveredFromDormantToActive() { }

	// RVA: 0x4D1C924 Offset: 0x4D1C924 VA: 0x4D1C924
	public bool ShouldShowRecoveryAnimation() { }

	// RVA: 0x4D1CA1C Offset: 0x4D1CA1C VA: 0x4D1CA1C
	public void SetHasShownRecoveryAnimation(bool value) { }

	// RVA: 0x4D1CA7C Offset: 0x4D1CA7C VA: 0x4D1CA7C
	public bool IsRewardClaimed(uint levelId) { }

	// RVA: 0x4D1CBD4 Offset: 0x4D1CBD4 VA: 0x4D1CBD4
	public bool IsSparkGachaDrawAwardObtainedButNotUsed(uint levelId) { }

	// RVA: 0x4D1D124 Offset: 0x4D1D124 VA: 0x4D1D124
	public ESparkPetStage GetSparkStage(uint level) { }

	// RVA: 0x4D1D2D8 Offset: 0x4D1D2D8 VA: 0x4D1D2D8
	public uint GetStageUnlockLevel(ESparkPetStage stage) { }

	// RVA: 0x4D1D498 Offset: 0x4D1D498 VA: 0x4D1D498
	public ESparkPetStage GetSelfSparkStage() { }

	// RVA: 0x4D1D63C Offset: 0x4D1D63C VA: 0x4D1D63C
	public ESparkPetStage GetSelfAppearanceSparkStage() { }

	// RVA: 0x4D1D808 Offset: 0x4D1D808 VA: 0x4D1D808
	public ESparkPetStage GetCollabAppearanceSparkStage() { }

	// RVA: 0x4D1D880 Offset: 0x4D1D880 VA: 0x4D1D880
	public EFriend.SparkState GetSelfSparkState() { }

	// RVA: 0x4D1D8F8 Offset: 0x4D1D8F8 VA: 0x4D1D8F8
	public EFriend.SparkState GetSelfSparkDisplayState() { }

	// RVA: 0x4D1DA50 Offset: 0x4D1DA50 VA: 0x4D1DA50
	public bool IsSelfSparkStateActiveOrDormant() { }

	// RVA: 0x4D1DAD4 Offset: 0x4D1DAD4 VA: 0x4D1DAD4
	public bool IsSelfSparkStateExtinguished() { }

	// RVA: 0x4D1DB54 Offset: 0x4D1DB54 VA: 0x4D1DB54
	public EFriend.SparkState GetCollabSparkState() { }

	// RVA: 0x4D1DBCC Offset: 0x4D1DBCC VA: 0x4D1DBCC
	public List<SparkColorWheelDesc> GetSparkColorWheelDescs() { }

	// RVA: 0x4D1DE80 Offset: 0x4D1DE80 VA: 0x4D1DE80
	public SparkColorWheelDesc GetSparkColorWheelDesc(uint colorID) { }

	// RVA: 0x4D1E0F8 Offset: 0x4D1E0F8 VA: 0x4D1E0F8
	public bool TryGetSparkColorIDByItemID(uint itemID, out uint colorID) { }

	// RVA: 0x4D1E320 Offset: 0x4D1E320 VA: 0x4D1E320
	public bool IsSparkAppearanceItem(uint itemID) { }

	// RVA: 0x4D1E390 Offset: 0x4D1E390 VA: 0x4D1E390
	public bool EquipSparkAppearanceItemToPending(uint itemID) { }

	// RVA: 0x4D1E6DC Offset: 0x4D1E6DC VA: 0x4D1E6DC
	public uint GetDefaultSparkColorID() { }

	// RVA: 0x4D1E8D8 Offset: 0x4D1E8D8 VA: 0x4D1E8D8
	public bool IsSparkColorUnlocked(uint colorID) { }

	// RVA: 0x4D1EA14 Offset: 0x4D1EA14 VA: 0x4D1EA14
	private bool IsClientSparkColorUnlocked(uint colorID) { }

	// RVA: 0x4D1EB64 Offset: 0x4D1EB64 VA: 0x4D1EB64
	private void InitClientUnlockedSparkColors() { }

	// RVA: 0x4D1EC30 Offset: 0x4D1EC30 VA: 0x4D1EC30
	private bool AddClientUnlockedSparkColor(uint colorID) { }

	// RVA: 0x4D17768 Offset: 0x4D17768 VA: 0x4D17768
	public static uint NormalizeSparkColorID(uint colorID) { }

	// RVA: 0x4D1EDE0 Offset: 0x4D1EDE0 VA: 0x4D1EDE0
	public bool TryGetSparkColorResourceIndex(uint colorID, out int colorResourceIndex) { }

	// RVA: 0x4D1F024 Offset: 0x4D1F024 VA: 0x4D1F024
	public uint GetSelfSparkColorID() { }

	// RVA: 0x4D1F1C4 Offset: 0x4D1F1C4 VA: 0x4D1F1C4
	public uint GetCollabSparkColorID() { }

	// RVA: 0x4D1F240 Offset: 0x4D1F240 VA: 0x4D1F240
	public uint GetSparkColorIDBySparkInfo(SparkInfo sparkInfo) { }

	// RVA: 0x4D1F2C0 Offset: 0x4D1F2C0 VA: 0x4D1F2C0
	public uint GetPendingSparkColorID() { }

	// RVA: 0x4D1F0A0 Offset: 0x4D1F0A0 VA: 0x4D1F0A0
	private uint GetAvailableSparkColorID(uint colorID) { }

	// RVA: 0x4D1EE98 Offset: 0x4D1EE98 VA: 0x4D1EE98
	private SparkColorWheelDesc GetAvailableSparkColorWheelDesc(uint colorID) { }

	// RVA: 0x4D1F384 Offset: 0x4D1F384 VA: 0x4D1F384
	public ResourceID GetStageProfileRes(ESparkPetStage stage) { }

	// RVA: 0x4D1F450 Offset: 0x4D1F450 VA: 0x4D1F450
	public bool HasCollabSpark() { }

	// RVA: 0x4D1F4D0 Offset: 0x4D1F4D0 VA: 0x4D1F4D0
	public bool HasSelfSpark() { }

	// RVA: 0x4D1F5F8 Offset: 0x4D1F5F8 VA: 0x4D1F5F8
	public uint[] GetSelfAppearanceItemIds() { }

	// RVA: 0x4D1F820 Offset: 0x4D1F820 VA: 0x4D1F820
	public uint[] GetCollabAppearanceItemIds() { }

	// RVA: 0x4D1FA08 Offset: 0x4D1FA08 VA: 0x4D1FA08
	public uint[] GetAppearanceItemIdBySparkInfo(SparkInfo sparkInfo) { }

	// RVA: 0x4D1FBCC Offset: 0x4D1FBCC VA: 0x4D1FBCC
	public void InitializePendingCustomInfo() { }

	// RVA: 0x4D1FC94 Offset: 0x4D1FC94 VA: 0x4D1FC94
	public uint[] GetAwardsToClaim() { }

	// RVA: 0x4D200DC Offset: 0x4D200DC VA: 0x4D200DC
	public ulong GetCumulativeExpUpToLevel(uint targetLevel) { }

	// RVA: 0x4D202A4 Offset: 0x4D202A4 VA: 0x4D202A4
	public SparkGradientConfigDesc GetSparkGradientConfigDescByLoginDays(uint loginDays) { }

	// RVA: 0x4D203E8 Offset: 0x4D203E8 VA: 0x4D203E8
	public int GetSparkGradientConfigTierIndexByLoginDays(uint loginDays) { }

	// RVA: 0x4D20530 Offset: 0x4D20530 VA: 0x4D20530
	public bool GetIsSelfFeatureUnlocked(EFriend.SparkFeatureUnlockType featureUnlockType) { }

	// RVA: 0x4D206F4 Offset: 0x4D206F4 VA: 0x4D206F4
	public bool GetIsFeatureUnlocked(SparkInfo sparkInfo, EFriend.SparkFeatureUnlockType featureUnlockType) { }

	// RVA: 0x4D1D028 Offset: 0x4D1D028 VA: 0x4D1D028
	public SparkLevelAwardDesc GetLevelAwardDescs(uint level) { }

	// RVA: 0x4D207EC Offset: 0x4D207EC VA: 0x4D207EC
	public bool IsShowLevelUpVFX() { }

	// RVA: 0x4D20874 Offset: 0x4D20874 VA: 0x4D20874
	public void SetHasShowLevelUp(bool hasShowLevelUp) { }

	// RVA: 0x4D208DC Offset: 0x4D208DC VA: 0x4D208DC
	public bool HasPendingStageEvolution() { }

	// RVA: 0x4D20B28 Offset: 0x4D20B28 VA: 0x4D20B28
	public void SetStageEvolutionFinished() { }

	// RVA: 0x4D209DC Offset: 0x4D209DC VA: 0x4D209DC
	private string GetStageEvolutionPrefKey(uint stage) { }

	// RVA: 0x4D20CD0 Offset: 0x4D20CD0 VA: 0x4D20CD0
	public uint GetTestDuoSharePlayerSparkStage() { }

	// RVA: 0x4D20D28 Offset: 0x4D20D28 VA: 0x4D20D28
	public uint GetTestDuoShareBuddySparkStage() { }

	// RVA: 0x4D20D80 Offset: 0x4D20D80 VA: 0x4D20D80
	public bool HasTestDuoShareSparkStages() { }

	// RVA: 0x4D20E0C Offset: 0x4D20E0C VA: 0x4D20E0C
	public void SetTestDuoShareSparkStages(uint playerStage, uint buddyStage) { }

	// RVA: 0x4D20E90 Offset: 0x4D20E90 VA: 0x4D20E90
	public string GetShareDescKeyByLoginDays(uint loginDays, bool isSingle = true) { }

	// RVA: 0x4D20F60 Offset: 0x4D20F60 VA: 0x4D20F60
	public string GetCollabPlayerName() { }

	// RVA: 0x4D21090 Offset: 0x4D21090 VA: 0x4D21090
	private string FormatStageAppearanceItems(List<SparkStageAppearance> stageItems) { }

	// RVA: 0x4D21558 Offset: 0x4D21558 VA: 0x4D21558
	public void RequestSparkPetDesc(LoadingType loadingType = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4D217D8 Offset: 0x4D217D8 VA: 0x4D217D8
	public void RequestSparkPetInfo(LoadingType loadingType = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0, bool forceRefresh = false, bool is_login = false) { }

	// RVA: 0x4D21A74 Offset: 0x4D21A74 VA: 0x4D21A74
	public void RequestClaimSparkPet() { }

	// RVA: 0x4D21CC8 Offset: 0x4D21CC8 VA: 0x4D21CC8
	private bool HasClaimGachaDrawAward(uint[] levels) { }

	// RVA: 0x4D21D98 Offset: 0x4D21D98 VA: 0x4D21D98
	public void RequestClaimLevelAward(uint[] levels, Action<bool, CSClaimSparkLevelAwardRes> callback) { }

	// RVA: 0x4D22070 Offset: 0x4D22070 VA: 0x4D22070
	public void RequestSetSparkCustomInfo(Action callback) { }

	// RVA: 0x4D226E0 Offset: 0x4D226E0 VA: 0x4D226E0
	private bool IsInSparkCollabListRequestCD(float lastRequestTime) { }

	// RVA: 0x4D227D4 Offset: 0x4D227D4 VA: 0x4D227D4
	public void RequestSparkCollabCandidates(Action<bool> callback) { }

	// RVA: 0x4D22AC8 Offset: 0x4D22AC8 VA: 0x4D22AC8
	public void RequestSendSparkCollabReturnRemind(ulong peerAccountId, Action<bool> callback) { }

	// RVA: 0x4D22DB8 Offset: 0x4D22DB8 VA: 0x4D22DB8
	public bool IsSparkCollabDisplayModeChangeInCD() { }

	// RVA: 0x4D22E24 Offset: 0x4D22E24 VA: 0x4D22E24
	public int GetSparkCollabDisplayModeChangeCDRemainSeconds() { }

	// RVA: 0x4D22F6C Offset: 0x4D22F6C VA: 0x4D22F6C
	public void RequestSetSparkCollabDisplayMode(EFriend.SparkCollabDisplayMode mode, ulong selectedAccountId = 0, Action<bool> callback) { }

	// RVA: 0x4D23338 Offset: 0x4D23338 VA: 0x4D23338
	private void EnableCollabSparkDisplayByDefault() { }

	// RVA: 0x4D2340C Offset: 0x4D2340C VA: 0x4D2340C
	public bool RequestDrawSparkGachaPool() { }

	// RVA: 0x4D23678 Offset: 0x4D23678 VA: 0x4D23678
	private void ProcessDrawSparkGachaPoolReward(SparkGachaPoolRewardInfo reward) { }

	// RVA: 0x4D237A0 Offset: 0x4D237A0 VA: 0x4D237A0
	private void RequestSyncSparkUnlockedColors(uint colorID) { }

	// RVA: 0x4D23AC4 Offset: 0x4D23AC4 VA: 0x4D23AC4
	public void RescheduleLocalNotifications() { }

	// RVA: 0x4D241A4 Offset: 0x4D241A4 VA: 0x4D241A4
	private void ScheduleSparkPetLocalNotification(LocalNotificationManager.NotifyType notifyType, int firstDay) { }

	// RVA: 0x4D24468 Offset: 0x4D24468 VA: 0x4D24468
	private int GetSparkPetLocalNotificationFirstDay(int firstDay) { }

	// RVA: 0x4D245C0 Offset: 0x4D245C0 VA: 0x4D245C0
	public void .ctor() { }

	// RVA: 0x4D24984 Offset: 0x4D24984 VA: 0x4D24984
	private static void .cctor() { }

	// RVA: 0x4D24B4C Offset: 0x4D24B4C VA: 0x4D24B4C
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4D24B54 Offset: 0x4D24B54 VA: 0x4D24B54
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4D24B5C Offset: 0x4D24B5C VA: 0x4D24B5C
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27176
{

	// Fields
	public static readonly UIModelSparkPet.<>c <>9; // 0x0
	public static Func<SparkPetConfig, uint> <>9__119_0; // 0x8
	public static Func<SparkDialogueConfig, uint> <>9__120_0; // 0x10
	public static Func<SparkDressUp, uint> <>9__121_0; // 0x18
	public static Func<SparkTemper, uint> <>9__122_0; // 0x20
	public static Func<SparkDuoShareSetting, uint> <>9__123_0; // 0x28
	public static Converter<uint, string> <>9__215_0; // 0x30
	public static Comparison<SparkGradientConfigDesc> <>9__216_1; // 0x38
	public static Action<HttpErrorCode, object> <>9__231_0; // 0x40

	// Methods

	// RVA: 0x4D24B64 Offset: 0x4D24B64 VA: 0x4D24B64
	private static void .cctor() { }

	// RVA: 0x4D24BC8 Offset: 0x4D24BC8 VA: 0x4D24BC8
	public void .ctor() { }

	// RVA: 0x4D24BD0 Offset: 0x4D24BD0 VA: 0x4D24BD0
	internal uint <EnsureSparkPetConfigDatasLoaded>b__119_0(SparkPetConfig value) { }

	// RVA: 0x4D24BEC Offset: 0x4D24BEC VA: 0x4D24BEC
	internal uint <EnsureSparkDialogueConfigDatasLoaded>b__120_0(SparkDialogueConfig value) { }

	// RVA: 0x4D24C08 Offset: 0x4D24C08 VA: 0x4D24C08
	internal uint <EnsureSparkDressUpDatasLoaded>b__121_0(SparkDressUp value) { }

	// RVA: 0x4D24C24 Offset: 0x4D24C24 VA: 0x4D24C24
	internal uint <EnsureSparkTemperDatasLoaded>b__122_0(SparkTemper value) { }

	// RVA: 0x4D24C40 Offset: 0x4D24C40 VA: 0x4D24C40
	internal uint <EnsureSparkDuoShareSettingDatasLoaded>b__123_0(SparkDuoShareSetting value) { }

	// RVA: 0x4D24C60 Offset: 0x4D24C60 VA: 0x4D24C60
	internal string <FormatStageAppearanceItems>b__215_0(uint x) { }

	// RVA: 0x4D24C88 Offset: 0x4D24C88 VA: 0x4D24C88
	internal int <RequestSparkPetDesc>b__216_1(SparkGradientConfigDesc left, SparkGradientConfigDesc right) { }

	// RVA: 0x4D24CB4 Offset: 0x4D24CB4 VA: 0x4D24CB4
	internal void <RequestSyncSparkUnlockedColors>b__231_0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_0 // TypeDefIndex: 27177
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4D24CB8 Offset: 0x4D24CB8 VA: 0x4D24CB8
	public void .ctor() { }

	// RVA: 0x4D24CC0 Offset: 0x4D24CC0 VA: 0x4D24CC0
	internal void <RequestSparkPetDesc>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_0 // TypeDefIndex: 27178
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4D256F4 Offset: 0x4D256F4 VA: 0x4D256F4
	public void .ctor() { }

	// RVA: 0x4D256FC Offset: 0x4D256FC VA: 0x4D256FC
	internal void <RequestSparkPetInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_0 // TypeDefIndex: 27179
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4D25974 Offset: 0x4D25974 VA: 0x4D25974
	public void .ctor() { }

	// RVA: 0x4D2597C Offset: 0x4D2597C VA: 0x4D2597C
	internal void <RequestClaimSparkPet>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 27180
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18
	public uint[] levels; // 0x20
	public Action<bool, CSClaimSparkLevelAwardRes> callback; // 0x28

	// Methods

	// RVA: 0x4D25B84 Offset: 0x4D25B84 VA: 0x4D25B84
	public void .ctor() { }

	// RVA: 0x4D25B8C Offset: 0x4D25B8C VA: 0x4D25B8C
	internal void <RequestClaimLevelAward>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass221_0 // TypeDefIndex: 27181
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18
	public Action callback; // 0x20

	// Methods

	// RVA: 0x4D25D60 Offset: 0x4D25D60 VA: 0x4D25D60
	public void .ctor() { }

	// RVA: 0x4D25D68 Offset: 0x4D25D68 VA: 0x4D25D68
	internal void <RequestSetSparkCustomInfo>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass223_0 // TypeDefIndex: 27182
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4D260B4 Offset: 0x4D260B4 VA: 0x4D260B4
	public void .ctor() { }

	// RVA: 0x4D260BC Offset: 0x4D260BC VA: 0x4D260BC
	internal void <RequestSparkCollabCandidates>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass224_0 // TypeDefIndex: 27183
{

	// Fields
	public ulong peerAccountId; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4D26280 Offset: 0x4D26280 VA: 0x4D26280
	public void .ctor() { }

	// RVA: 0x4D26288 Offset: 0x4D26288 VA: 0x4D26288
	internal void <RequestSendSparkCollabReturnRemind>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass227_0 // TypeDefIndex: 27184
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4D26448 Offset: 0x4D26448 VA: 0x4D26448
	public void .ctor() { }

	// RVA: 0x4D26450 Offset: 0x4D26450 VA: 0x4D26450
	internal void <RequestSetSparkCollabDisplayMode>b__0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass229_0 // TypeDefIndex: 27185
{

	// Fields
	public UIModelSparkPet <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4D26664 Offset: 0x4D26664 VA: 0x4D26664
	public void .ctor() { }

	// RVA: 0x4D2666C Offset: 0x4D2666C VA: 0x4D2666C
	internal void <RequestDrawSparkGachaPool>b__0(HttpErrorCode err, object res) { }
}
