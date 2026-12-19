// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelProfileCustom : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26857
{

	// Fields
	public const uint PropID_DataReady = 1;
	public const uint PropID_BigEventDataUpdate = 2;
	public const uint PropID_SocialMediaUpdate = 4;
	public const uint PropID_SparkPetDataUpdate = 8;
	public const uint PropID_KOLPrivilegeInfoUpdate = 16;
	private uint m_KOLRoleRevision; // 0x1C
	private bool m_HasKOLRoleInfos; // 0x20
	private readonly List<ProfileCustomPrivilegeIconData> m_KOLPrivilegeInfos; // 0x28
	public const ulong REQ_CD_SECONDS = 300;
	public const string FORMAT_HELPER = "{0}_{1}";
	private HashSet<int> m_ValidTabs; // 0x30
	private HashSet<int> m_ValidTemplate; // 0x38
	private Dictionary<ulong, List<ProfileCustomModuleData>> m_ClientData_Left; // 0x40
	private Dictionary<ulong, List<ProfileCustomModuleData>> m_ClientData_Right; // 0x48
	private Dictionary<ulong, ulong> m_ReqCD_Left; // 0x50
	private Dictionary<ulong, ulong> m_ReqCD_Right; // 0x58
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x60
	private List<ProfileCustomModuleData> m_SelfCache_Left; // 0x68
	private List<ProfileCustomModuleData> m_SelfCache_Right; // 0x70
	private bool m_CacheDirty_Left; // 0x78
	private bool m_CacheDirty_Right; // 0x79
	private ProfileCustomModuleData m_BigEventEquippedData; // 0x80
	private UIModelProfileCustom.PendingServerResponse m_PendingServerResponse_Left; // 0x88
	private UIModelProfileCustom.PendingServerResponse m_PendingServerResponse_Right; // 0x90
	private UIModelProfile m_ModelProfile; // 0x98
	private UIModelAchievement m_ModelAchievement; // 0xA0
	private UIModelInventory m_ModelInventory; // 0xA8
	private UIModelBooyahPass m_ModelBP; // 0xB0
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0xB8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xC0
	private UIModelWeaponPower m_ModelWeaponPower; // 0xC8
	private int m_RandomIndexForAutoFill; // 0xD0
	private Dictionary<ulong, GallerySocialMediaInfo> m_SocialMediaInfoDictServer; // 0xD8
	private Dictionary<uint, SocialProfileInfo> m_SelfMSDKProfileCache; // 0xE0
	private bool m_HasRequestedMSDKSocialMedia; // 0xE8
	private bool m_MSDKSocialMediaReady; // 0xE9
	private bool m_MSDKSocialMediaSuccess; // 0xEA
	private uint m_MSDKTimeoutHandle; // 0xEC
	public static readonly GalleryShow.SocialMediaType[] ALL_SOCIAL_MEDIA_TYPES; // 0x0

	// Properties
	private UIModelProfile ModelProfile { get; }
	private UIModelAchievement ModelAchievement { get; }
	private UIModelInventory ModelInventory { get; }
	private UIModelBooyahPass ModelBP { get; }
	private UIModelWeaponProficiency ModelWeaponProficiency { get; }
	private UIModelAreaLeaderBoard ModelAreaLeaderBoard { get; }
	private UIModelWeaponPower ModelWeaponPower { get; }
	public int RandomIndexForAutoFill { get; }
	public bool IsOccupationModuleEnabled { get; }

	// Methods

	// RVA: 0x4BF570C Offset: 0x4BF570C VA: 0x4BF570C
	private UIModelProfile get_ModelProfile() { }

	// RVA: 0x4BF57D8 Offset: 0x4BF57D8 VA: 0x4BF57D8
	private UIModelAchievement get_ModelAchievement() { }

	// RVA: 0x4BF58AC Offset: 0x4BF58AC VA: 0x4BF58AC
	private UIModelInventory get_ModelInventory() { }

	// RVA: 0x4BF5980 Offset: 0x4BF5980 VA: 0x4BF5980
	private UIModelBooyahPass get_ModelBP() { }

	// RVA: 0x4BF5A54 Offset: 0x4BF5A54 VA: 0x4BF5A54
	private UIModelWeaponProficiency get_ModelWeaponProficiency() { }

	// RVA: 0x4BF5B20 Offset: 0x4BF5B20 VA: 0x4BF5B20
	private UIModelAreaLeaderBoard get_ModelAreaLeaderBoard() { }

	// RVA: 0x4BF5BEC Offset: 0x4BF5BEC VA: 0x4BF5BEC
	private UIModelWeaponPower get_ModelWeaponPower() { }

	// RVA: 0x4BF5CC0 Offset: 0x4BF5CC0 VA: 0x4BF5CC0
	public int get_RandomIndexForAutoFill() { }

	// RVA: 0x4BF5D6C Offset: 0x4BF5D6C VA: 0x4BF5D6C Slot: 4
	public override void Init() { }

	// RVA: 0x4BF5DE0 Offset: 0x4BF5DE0 VA: 0x4BF5DE0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4BF5EBC Offset: 0x4BF5EBC VA: 0x4BF5EBC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BF5F1C Offset: 0x4BF5F1C VA: 0x4BF5F1C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BF6304 Offset: 0x4BF6304 VA: 0x4BF6304
	public bool CtrlEnumToCtrlType(ProfileCollectionItemTemplate ctrlType, out Type t) { }

	// RVA: 0x4BF6664 Offset: 0x4BF6664 VA: 0x4BF6664
	public bool CtrlEnumToCellSize(ProfileCollectionItemTemplate itemType, out Vector2Int cellSize) { }

	// RVA: 0x4BF67E8 Offset: 0x4BF67E8 VA: 0x4BF67E8
	public string GetIconByTab(ProfileCustomTab tab) { }

	// RVA: 0x4BF6A4C Offset: 0x4BF6A4C VA: 0x4BF6A4C
	public ProfileCustomTab GetTabByItemTemplate(ProfileCollectionItemTemplate ctrlType) { }

	// RVA: 0x4BF628C Offset: 0x4BF628C VA: 0x4BF628C
	private void ClearValidSet() { }

	// RVA: 0x4BF6AD8 Offset: 0x4BF6AD8 VA: 0x4BF6AD8
	public void ProcessValidSet(List<profileModuleSwitchDesc> list) { }

	[IDTag(1)]
	// RVA: 0x4BF7164 Offset: 0x4BF7164 VA: 0x4BF7164
	public bool IsValid(ProfileCustomTab tab) { }

	[IDTag(0)]
	// RVA: 0x4BF721C Offset: 0x4BF721C VA: 0x4BF721C
	public bool IsValid(ProfileCollectionItemTemplate ctrl) { }

	// RVA: 0x4BF739C Offset: 0x4BF739C VA: 0x4BF739C
	public bool IsKOLPrivilegeRole(uint role) { }

	// RVA: 0x4BF7400 Offset: 0x4BF7400 VA: 0x4BF7400
	private uint GetKOLPrivilegePriority(ProfileCustomPrivilegeIconData data) { }

	// RVA: 0x4BF7470 Offset: 0x4BF7470 VA: 0x4BF7470
	public void UpdateKOLRoleInfos(List<AccountRoleInfo> infos, uint previousRoles) { }

	// RVA: 0x4BF7834 Offset: 0x4BF7834 VA: 0x4BF7834
	private void ResolveKOLCountryName(ProfileCustomPrivilegeIconData data) { }

	// RVA: 0x4BF7994 Offset: 0x4BF7994 VA: 0x4BF7994
	public void UpdateKOLPrivilegeInfos(List<ProfileCustomPrivilegeIconData> infos, bool rolesChanged = false) { }

	// RVA: 0x4BF833C Offset: 0x4BF833C VA: 0x4BF833C
	public bool TryGetKOLPrivilegeExpireTime(ProfileCustomPrivilegeIconData data, out ulong expireTime) { }

	// RVA: 0x4BF854C Offset: 0x4BF854C VA: 0x4BF854C
	private static bool IsSameKOLPrivilege(ProfileCustomPrivilegeIconData left, ProfileCustomPrivilegeIconData right) { }

	// RVA: 0x4BF85F0 Offset: 0x4BF85F0 VA: 0x4BF85F0
	public List<ProfileCustomPrivilegeIconData> GetKOLPrivilegeCandidates() { }

	// RVA: 0x4BF87D4 Offset: 0x4BF87D4 VA: 0x4BF87D4
	private int CompareKOLPrivilegeIcons(ProfileCustomPrivilegeIconData left, ProfileCustomPrivilegeIconData right) { }

	// RVA: 0x4BF89A4 Offset: 0x4BF89A4 VA: 0x4BF89A4
	public bool CanUseKOLPrivilegeIcon(ProfileCustomModuleData module, bool isSelf) { }

	// RVA: 0x4BF8C48 Offset: 0x4BF8C48 VA: 0x4BF8C48
	public bool IsInvalidSelfKOLPrivilegeIcon(ProfileCustomModuleData module) { }

	// RVA: 0x4BF8CD8 Offset: 0x4BF8CD8 VA: 0x4BF8CD8
	public bool RemoveInvalidSelfKOLPrivilegeIcons(List<ProfileCustomModuleData> modules) { }

	// RVA: 0x4BF8114 Offset: 0x4BF8114 VA: 0x4BF8114
	private void OnSelfRolesChanged() { }

	// RVA: 0x4BF72EC Offset: 0x4BF72EC VA: 0x4BF72EC
	public bool get_IsOccupationModuleEnabled() { }

	// RVA: 0x4BF8EDC Offset: 0x4BF8EDC VA: 0x4BF8EDC
	private static ProfileCustomOccupationData CreateOccupationData(OccupationSeasonInfo selected, uint matchMode) { }

	// RVA: 0x4BF8FF0 Offset: 0x4BF8FF0 VA: 0x4BF8FF0
	public ProfileCustomOccupationData GetSelectedOccupationData(ulong accountID, uint matchMode) { }

	// RVA: 0x4BF9108 Offset: 0x4BF9108 VA: 0x4BF9108
	private void SyncSelfOccupationModuleData(List<ProfileCustomModuleData> modules) { }

	// RVA: 0x4BF30DC Offset: 0x4BF30DC VA: 0x4BF30DC
	public void RefreshSelectedOccupation() { }

	// RVA: 0x4BF60AC Offset: 0x4BF60AC VA: 0x4BF60AC
	private void ClearReqDatas() { }

	// RVA: 0x4BF945C Offset: 0x4BF945C VA: 0x4BF945C
	public void RequestCustomModuleData(ulong accountID, bool isLeft) { }

	// RVA: 0x4BF9DF8 Offset: 0x4BF9DF8 VA: 0x4BF9DF8
	private void SetPendingServerResponse(ulong accountID, CSGetPlayerGalleryInfoSettingRes rawData, bool isLeft) { }

	// RVA: 0x4BF9EA8 Offset: 0x4BF9EA8 VA: 0x4BF9EA8
	private void TryFlushPendingServerResponses() { }

	// RVA: 0x4BF9F10 Offset: 0x4BF9F10 VA: 0x4BF9F10
	private void FlushSinglePendingServerResponse(UIModelProfileCustom.PendingServerResponse pending) { }

	// RVA: 0x4BF9FD8 Offset: 0x4BF9FD8 VA: 0x4BF9FD8
	private void ProcessServerGalleryResponse(ulong accountID, CSGetPlayerGalleryInfoSettingRes rawData, bool isLeft) { }

	// RVA: 0x4BFC384 Offset: 0x4BFC384 VA: 0x4BFC384
	public void RequestUploadCacheWhenDirty() { }

	// RVA: 0x4BFD210 Offset: 0x4BFD210 VA: 0x4BFD210
	public void RequestUploadProfileCustomData(List<ProfileCustomModuleData> left, List<ProfileCustomModuleData> right) { }

	// RVA: 0x4BFC5FC Offset: 0x4BFC5FC VA: 0x4BFC5FC
	private void FilterInvalidItems(List<ProfileCustomModuleData> list) { }

	// RVA: 0x4BFD554 Offset: 0x4BFD554 VA: 0x4BFD554
	public void RequestSetBigEventCollectionCover(uint bigEventId, uint bigEventLevel) { }

	// RVA: 0x4BFEB18 Offset: 0x4BFEB18 VA: 0x4BFEB18
	private void RequestSetPlayerGalleryInfoSettingSingle(List<GalleryShowInfo> infoItems, Action failAction) { }

	// RVA: 0x4BFED58 Offset: 0x4BFED58 VA: 0x4BFED58
	private void ClearSelfCustomData() { }

	// RVA: 0x4BFEEBC Offset: 0x4BFEEBC VA: 0x4BFEEBC
	public List<ProfileCustomModuleData> GetPlayerCustomModuleData(ulong accountID, bool isLeft, bool selfUseCache = true) { }

	[IDTag(0)]
	// RVA: 0x4BFBF08 Offset: 0x4BFBF08 VA: 0x4BFBF08
	private bool SyncSelfSparkPetModuleData(List<ProfileCustomModuleData> moduleDataList) { }

	[IDTag(1)]
	// RVA: 0x4BFF2A4 Offset: 0x4BFF2A4 VA: 0x4BFF2A4
	private bool SyncSelfSparkPetModuleData() { }

	// RVA: 0x4BFF40C Offset: 0x4BFF40C VA: 0x4BFF40C Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4BFF568 Offset: 0x4BFF568 VA: 0x4BFF568 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4BFC164 Offset: 0x4BFC164 VA: 0x4BFC164
	public ProfileCustomModuleData GetSelfCustomBigEventModuleDataSingle(bool isForceGet = false, bool isLeft = false) { }

	// RVA: 0x4BFDA44 Offset: 0x4BFDA44 VA: 0x4BFDA44
	public ProfileCustomModuleData GetSelfCustomBigEventModuleData(bool isForceGet = false) { }

	// RVA: 0x4BFC9A0 Offset: 0x4BFC9A0 VA: 0x4BFC9A0
	private void ClientListToProtoList(List<ProfileCustomModuleData> left, List<ProfileCustomModuleData> right, List<GalleryShowInfo> protoDataList) { }

	// RVA: 0x4BFDAD4 Offset: 0x4BFDAD4 VA: 0x4BFDAD4
	private GalleryShow.InfoType CreateProtoItem(bool isLeft, ProfileCustomModuleData clientItem, out GalleryShowInfoItem protoItem) { }

	// RVA: 0x4BFA800 Offset: 0x4BFA800 VA: 0x4BFA800
	private BattleStatsInfo ProtoBRDataToClientBRData(CSPlayerRankingSeasonStatsRes res) { }

	// RVA: 0x4BFA920 Offset: 0x4BFA920 VA: 0x4BFA920
	private BattleStatsInfo ProfoCSDataToClientCSData(CSPlayerCSRankingSeasonStatsRes res) { }

	// RVA: 0x4BFAA70 Offset: 0x4BFAA70 VA: 0x4BFAA70
	private BattleStatsInfo ProfoCSPeakDataToClientCSData(PlayerCSPeakSeasonStats res) { }

	// RVA: 0x4BFAB8C Offset: 0x4BFAB8C VA: 0x4BFAB8C
	private ProfileCustomModuleData CreateClientData(ulong accountID, GalleryShow.InfoType infoType, GalleryShowInfoItem protoItem, List<BasicEPInfo> bpList, BattleStatsInfo brData, BattleStatsInfo csData, BattleStatsInfo csPeakData, CSGetAccountWeaponExpInfoRes weaponProficiency, List<AchievementEntryInfo> bigEventEntryInfo) { }

	// RVA: 0x4BFF6E0 Offset: 0x4BFF6E0 VA: 0x4BFF6E0
	private WeaponSkinBaseInfo CreateWeaponSkinItem(uint id) { }

	// RVA: 0x4BFF634 Offset: 0x4BFF634 VA: 0x4BFF634
	private TitleInfo CreateTitleInfo(uint id) { }

	// RVA: 0x4BFFEDC Offset: 0x4BFFEDC VA: 0x4BFFEDC
	private bool IsProficiencyV2(uint weaponID, uint exp, List<WeaponAwardInfo> res) { }

	// RVA: 0x4BFF78C Offset: 0x4BFF78C VA: 0x4BFF78C
	private ProfileCustomWeaponProficiencyData CreateProficiencyData(uint weaponID, CSGetAccountWeaponExpInfoRes res) { }

	// RVA: 0x4C00094 Offset: 0x4C00094 VA: 0x4C00094
	public EventLogger.EventTypeSetGallery.GalleryInfo[] GenerateLogInfos(List<ProfileCustomModuleData> leftList, List<ProfileCustomModuleData> rightList) { }

	// RVA: 0x4C004FC Offset: 0x4C004FC VA: 0x4C004FC
	private EventLogger.EventTypeSetGallery.GalleryInfo GetLogInfo(ProfileCustomModuleData data, bool isLeft) { }

	// RVA: 0x4BF8DDC Offset: 0x4BF8DDC VA: 0x4BF8DDC
	public void SetCacheDirtyFlag(Nullable<bool> leftDirty, Nullable<bool> rightDirty) { }

	// RVA: 0x4BF9350 Offset: 0x4BF9350 VA: 0x4BF9350
	private void ClearSocialMediaData() { }

	// RVA: 0x4BF99E0 Offset: 0x4BF99E0 VA: 0x4BF99E0
	public void RequestSocialMediaInfoFromMSDK() { }

	// RVA: 0x4C00E2C Offset: 0x4C00E2C VA: 0x4C00E2C
	private void OnMSDKSocialMediaTimeout() { }

	// RVA: 0x4BFA720 Offset: 0x4BFA720 VA: 0x4BFA720
	private void UpdateGallerySocialMediaInfoFromServer(ulong accountID, GallerySocialMediaInfo socialMediaInfo) { }

	// RVA: 0x4C01020 Offset: 0x4C01020 VA: 0x4C01020
	public void UpdateSelfSocialMediaInfoFromMSDK(SDKSocialMediaProfile.SocialMediaProfileData profileData, bool isBinding) { }

	// RVA: 0x4BFFB54 Offset: 0x4BFFB54 VA: 0x4BFFB54
	public GallerySocialMediaInfo GetGallerySocialMediaInfoByAccountID(ulong accountID) { }

	// RVA: 0x4C012D4 Offset: 0x4C012D4 VA: 0x4C012D4
	public Dictionary<GalleryShow.SocialMediaType, ProfileCustomSocialMediaData> GetSelfLinkedSocialMediaData(ulong accountID) { }

	// RVA: 0x4C01690 Offset: 0x4C01690 VA: 0x4C01690
	public ProfileCustomSocialMediaData GetSelfSocialMediaDataByPlatform(uint platform) { }

	// RVA: 0x4C01528 Offset: 0x4C01528 VA: 0x4C01528
	public ProfileCustomSocialMediaData CreateSocialMediaData(SocialProfileInfo profileInfo, GallerySocialMediaInfo socialMediaInfo) { }

	// RVA: 0x4C01894 Offset: 0x4C01894 VA: 0x4C01894
	public ProfileCustomSocialMediaData GetSocialMediaDataByType(GalleryShow.SocialMediaType type, GallerySocialMediaInfo socialMediaInfo) { }

	// RVA: 0x4C01A68 Offset: 0x4C01A68 VA: 0x4C01A68
	public void RequestBindSocialMedia(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4C0216C Offset: 0x4C0216C VA: 0x4C0216C
	public void RequestUnbindSocialMedia(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4C020DC Offset: 0x4C020DC VA: 0x4C020DC
	public int ConvertSocialMediaTypeToSDKPlatform(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4C00C54 Offset: 0x4C00C54 VA: 0x4C00C54
	public string GetPlatformName(int platform) { }

	// RVA: 0x4C023B8 Offset: 0x4C023B8 VA: 0x4C023B8
	private string GetErrorCodeName(int errorCode) { }

	// RVA: 0x4C0258C Offset: 0x4C0258C VA: 0x4C0258C
	public bool HasAnySupportedSocialMedia() { }

	// RVA: 0x4BFD49C Offset: 0x4BFD49C VA: 0x4BFD49C
	public bool IsSocialMediaTypSupported(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4C026D4 Offset: 0x4C026D4 VA: 0x4C026D4
	private ESwitch.SwitchFunc GetSocialMediaSwitchFunc(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4BFFA3C Offset: 0x4BFFA3C VA: 0x4BFFA3C
	public bool IsSocialMediaPlatformEnabled(GalleryShow.SocialMediaType mediaType) { }

	// RVA: 0x4C02768 Offset: 0x4C02768 VA: 0x4C02768
	private string FormatMSDKProfileLog(SDKSocialMediaProfile.SocialMediaProfileData profile) { }

	// RVA: 0x4C02B50 Offset: 0x4C02B50 VA: 0x4C02B50
	public void .ctor() { }

	// RVA: 0x4C02E08 Offset: 0x4C02E08 VA: 0x4C02E08
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4C02EA4 Offset: 0x4C02EA4 VA: 0x4C02EA4
	private void <RequestSocialMediaInfoFromMSDK>b__121_0(SDKSocialMediaProfile.ProfileInfoResult result) { }

	// RVA: 0x4C03468 Offset: 0x4C03468 VA: 0x4C03468
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4C03470 Offset: 0x4C03470 VA: 0x4C03470
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4C03478 Offset: 0x4C03478 VA: 0x4C03478
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDataSource // TypeDefIndex: 26839
{

	// Fields
	public int value__; // 0x0
	public const UIModelProfileCustom.EDataSource None = 0;
	public const UIModelProfileCustom.EDataSource CollectionBox = 1;
	public const UIModelProfileCustom.EDataSource LeftGrid = 2;
	public const UIModelProfileCustom.EDataSource RightGrid = 3;
	public const UIModelProfileCustom.EDataSource UGCProfile = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PendingServerResponse // TypeDefIndex: 26840
{

	// Fields
	public bool HasPending; // 0x10
	public ulong AccountID; // 0x18
	public CSGetPlayerGalleryInfoSettingRes RawData; // 0x20
	public bool IsLeft; // 0x28

	// Methods

	// RVA: 0x4C03480 Offset: 0x4C03480 VA: 0x4C03480
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProfileSocialMediaBindType // TypeDefIndex: 26841
{

	// Fields
	public int value__; // 0x0
	public const UIModelProfileCustom.ProfileSocialMediaBindType Unbind = 0;
	public const UIModelProfileCustom.ProfileSocialMediaBindType Bind = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 26842
{

	// Fields
	public uint weaponID; // 0x10

	// Methods

	// RVA: 0x4C03488 Offset: 0x4C03488 VA: 0x4C03488
	public void .ctor() { }

	// RVA: 0x4C03490 Offset: 0x4C03490 VA: 0x4C03490
	internal bool <IsProficiencyV2>b__0(WeaponAwardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 26843
{

	// Fields
	public uint weaponID; // 0x10

	// Methods

	// RVA: 0x4C034B4 Offset: 0x4C034B4 VA: 0x4C034B4
	public void .ctor() { }

	// RVA: 0x4C034BC Offset: 0x4C034BC VA: 0x4C034BC
	internal bool <CreateProficiencyData>b__0(WeaponExpInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 26844
{

	// Fields
	public UIModelProfileCustom <>4__this; // 0x10
	public string waitingCmd; // 0x18
	public string platformName; // 0x20
	public int platform; // 0x28

	// Methods

	// RVA: 0x4C034E0 Offset: 0x4C034E0 VA: 0x4C034E0
	public void .ctor() { }

	// RVA: 0x4C034E8 Offset: 0x4C034E8 VA: 0x4C034E8
	internal void <RequestBindSocialMedia>b__0(SDKSocialMediaProfile.LinkResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 26845
{

	// Fields
	public UIModelProfileCustom <>4__this; // 0x10
	public string waitingCmd; // 0x18
	public int platform; // 0x20

	// Methods

	// RVA: 0x4C03B04 Offset: 0x4C03B04 VA: 0x4C03B04
	public void .ctor() { }

	// RVA: 0x4C03B0C Offset: 0x4C03B0C VA: 0x4C03B0C
	internal void <RequestUnbindSocialMedia>b__0(SDKSocialMediaProfile.UnlinkResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 26846
{

	// Fields
	public uint roles; // 0x10

	// Methods

	// RVA: 0x4C0411C Offset: 0x4C0411C VA: 0x4C0411C
	public void .ctor() { }

	// RVA: 0x4C04124 Offset: 0x4C04124 VA: 0x4C04124
	internal bool <UpdateKOLPrivilegeInfos>b__0(ProfileCustomPrivilegeIconData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_1 // TypeDefIndex: 26847
{

	// Fields
	public ProfileCustomPrivilegeIconData info; // 0x10

	// Methods

	// RVA: 0x4C04148 Offset: 0x4C04148 VA: 0x4C04148
	public void .ctor() { }

	// RVA: 0x4C04150 Offset: 0x4C04150 VA: 0x4C04150
	internal bool <UpdateKOLPrivilegeInfos>b__1(ProfileCustomPrivilegeIconData existing) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_2 // TypeDefIndex: 26848
{

	// Fields
	public ProfileCustomPrivilegeIconData previous; // 0x10

	// Methods

	// RVA: 0x4C041C0 Offset: 0x4C041C0 VA: 0x4C041C0
	public void .ctor() { }

	// RVA: 0x4C041C8 Offset: 0x4C041C8 VA: 0x4C041C8
	internal bool <UpdateKOLPrivilegeInfos>b__2(ProfileCustomPrivilegeIconData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 26849
{

	// Fields
	public ProfileCustomPrivilegeIconData data; // 0x10

	// Methods

	// RVA: 0x4C042B8 Offset: 0x4C042B8 VA: 0x4C042B8
	public void .ctor() { }

	// RVA: 0x4C042C0 Offset: 0x4C042C0 VA: 0x4C042C0
	internal bool <TryGetKOLPrivilegeExpireTime>b__0(ProfileCustomPrivilegeIconData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 26850
{

	// Fields
	public UIModelProfileCustom <>4__this; // 0x10
	public uint roles; // 0x18

	// Methods

	// RVA: 0x4C04330 Offset: 0x4C04330 VA: 0x4C04330
	public void .ctor() { }

	// RVA: 0x4C04338 Offset: 0x4C04338 VA: 0x4C04338
	internal bool <GetKOLPrivilegeCandidates>b__0(ProfileCustomPrivilegeIconData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 26851
{

	// Fields
	public ProfileCustomPrivilegeIconData badge; // 0x10

	// Methods

	// RVA: 0x4C04388 Offset: 0x4C04388 VA: 0x4C04388
	public void .ctor() { }

	// RVA: 0x4C04390 Offset: 0x4C04390 VA: 0x4C04390
	internal bool <CanUseKOLPrivilegeIcon>b__0(ProfileCustomPrivilegeIconData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 26852
{

	// Fields
	public bool isSelf; // 0x10
	public UIModelProfileCustom <>4__this; // 0x18
	public ulong accountID; // 0x20
	public bool isLeft; // 0x28
	public string waitingCmd; // 0x30

	// Methods

	// RVA: 0x4C04400 Offset: 0x4C04400 VA: 0x4C04400
	public void .ctor() { }

	// RVA: 0x4C04408 Offset: 0x4C04408 VA: 0x4C04408
	internal void <RequestCustomModuleData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 26853
{

	// Fields
	public uint roleRevision; // 0x10
	public UIModelProfileCustom <>4__this; // 0x18

	// Methods

	// RVA: 0x4C04504 Offset: 0x4C04504 VA: 0x4C04504
	public void .ctor() { }

	// RVA: 0x4C0450C Offset: 0x4C0450C VA: 0x4C0450C
	internal void <RequestUploadCacheWhenDirty>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 26854
{

	// Fields
	public uint roleRevision; // 0x10
	public UIModelProfileCustom <>4__this; // 0x18

	// Methods

	// RVA: 0x4C04544 Offset: 0x4C04544 VA: 0x4C04544
	public void .ctor() { }

	// RVA: 0x4C0454C Offset: 0x4C0454C VA: 0x4C0454C
	internal void <RequestUploadProfileCustomData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 26855
{

	// Fields
	public UIModelProfileCustom <>4__this; // 0x10
	public ProfileCustomBigEventEquippedData data; // 0x18
	public uint oldBigEventId; // 0x20
	public uint oldBigEventLevel; // 0x24

	// Methods

	// RVA: 0x4C04614 Offset: 0x4C04614 VA: 0x4C04614
	public void .ctor() { }

	// RVA: 0x4C0461C Offset: 0x4C0461C VA: 0x4C0461C
	internal void <RequestSetBigEventCollectionCover>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 26856
{

	// Fields
	public Action failAction; // 0x10

	// Methods

	// RVA: 0x4C0478C Offset: 0x4C0478C VA: 0x4C0478C
	public void .ctor() { }

	// RVA: 0x4C04794 Offset: 0x4C04794 VA: 0x4C04794
	internal void <RequestSetPlayerGalleryInfoSettingSingle>b__0(HttpErrorCode errorCode, object res) { }
}
