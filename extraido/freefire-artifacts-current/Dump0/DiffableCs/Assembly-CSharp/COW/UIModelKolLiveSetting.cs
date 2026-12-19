// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelKolLiveSetting : UIBaseModel // TypeDefIndex: 26290
{

	// Fields
	public const uint PropID_Availability = 1;
	public const uint PropID_Settings = 2;
	public const uint PropID_WhiteList = 4;
	public const uint PropID_MaskEnabled = 8;
	private const string GetStreamerSettingsInfoCommand = "GetStreamerSettingsInfo";
	private const string UpdateStreamerSettingsInfoCommand = "UpdateStreamerSettingsInfo";
	private const string UpdateStreamerAllowlistCommand = "UpdateStreamerAllowlist";
	private readonly List<ulong> m_WhiteListAccountIds; // 0x20
	private readonly HashSet<ulong> m_WhiteListAccountIdSet; // 0x28
	private readonly Dictionary<ulong, FriendAccountInfo> m_WhiteListProfileCache; // 0x30
	private readonly HashSet<ulong> m_WhiteListProfileRequestsInFlight; // 0x38
	private readonly List<FriendAccountInfo> m_WhiteList; // 0x40
	private readonly List<FriendAccountInfo> m_FilteredWhiteList; // 0x48
	private readonly List<FriendAccountInfo> m_PlayerSearchResults; // 0x50
	private readonly HashSet<ulong> m_AddedAccountIds; // 0x58
	private StreamerSettingsInfo m_SettingsInfo; // 0x60
	private string m_WhiteListKeyword; // 0x68
	private string m_PlayerSearchKeyword; // 0x70
	private bool m_HasRequestedSettingsInfo; // 0x78
	private int m_LifecycleVersion; // 0x7C
	[CompilerGenerated]
	private bool <HasLoadedSettingsInfo>k__BackingField; // 0x80
	[CompilerGenerated]
	private bool <IsEligible>k__BackingField; // 0x81
	[CompilerGenerated]
	private bool <IsSettingsInfoRequesting>k__BackingField; // 0x82
	[CompilerGenerated]
	private bool <IsSettingsUpdateRequesting>k__BackingField; // 0x83
	[CompilerGenerated]
	private bool <IsAllowListUpdateRequesting>k__BackingField; // 0x84
	[CompilerGenerated]
	private bool <HasCompletedPlayerSearch>k__BackingField; // 0x85
	[CompilerGenerated]
	private bool <IsPlayerSearchRequesting>k__BackingField; // 0x86
	[CompilerGenerated]
	private bool <IsWhiteListRequesting>k__BackingField; // 0x87

	// Properties
	public bool HasLoadedSettingsInfo { get; set; }
	public bool IsEligible { get; set; }
	public bool IsSettingsInfoRequesting { get; set; }
	public bool IsSettingsUpdateRequesting { get; set; }
	public bool IsAllowListUpdateRequesting { get; set; }
	public bool HasCompletedPlayerSearch { get; set; }
	public bool IsPlayerSearchRequesting { get; set; }
	public bool IsWhiteListRequesting { get; set; }
	public int WhiteListCount { get; }
	public int MaxWhiteListCount { get; }
	public bool HasWhiteListSearchKeyword { get; }
	public bool CanShowLobbyEntrance { get; }
	public bool IsLiveMaskEnabled { get; }
	public bool IsFriendMaskEnabled { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4979860 Offset: 0x4979860 VA: 0x4979860
	public bool get_HasLoadedSettingsInfo() { }

	[CompilerGenerated]
	// RVA: 0x4979868 Offset: 0x4979868 VA: 0x4979868
	private void set_HasLoadedSettingsInfo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4979870 Offset: 0x4979870 VA: 0x4979870
	public bool get_IsEligible() { }

	[CompilerGenerated]
	// RVA: 0x4979878 Offset: 0x4979878 VA: 0x4979878
	private void set_IsEligible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4979880 Offset: 0x4979880 VA: 0x4979880
	public bool get_IsSettingsInfoRequesting() { }

	[CompilerGenerated]
	// RVA: 0x4979888 Offset: 0x4979888 VA: 0x4979888
	private void set_IsSettingsInfoRequesting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4979890 Offset: 0x4979890 VA: 0x4979890
	public bool get_IsSettingsUpdateRequesting() { }

	[CompilerGenerated]
	// RVA: 0x4979898 Offset: 0x4979898 VA: 0x4979898
	private void set_IsSettingsUpdateRequesting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x49798A0 Offset: 0x49798A0 VA: 0x49798A0
	public bool get_IsAllowListUpdateRequesting() { }

	[CompilerGenerated]
	// RVA: 0x49798A8 Offset: 0x49798A8 VA: 0x49798A8
	private void set_IsAllowListUpdateRequesting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x49798B0 Offset: 0x49798B0 VA: 0x49798B0
	public bool get_HasCompletedPlayerSearch() { }

	[CompilerGenerated]
	// RVA: 0x49798B8 Offset: 0x49798B8 VA: 0x49798B8
	private void set_HasCompletedPlayerSearch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x49798C0 Offset: 0x49798C0 VA: 0x49798C0
	public bool get_IsPlayerSearchRequesting() { }

	[CompilerGenerated]
	// RVA: 0x49798C8 Offset: 0x49798C8 VA: 0x49798C8
	private void set_IsPlayerSearchRequesting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x49798D0 Offset: 0x49798D0 VA: 0x49798D0
	public bool get_IsWhiteListRequesting() { }

	[CompilerGenerated]
	// RVA: 0x49798D8 Offset: 0x49798D8 VA: 0x49798D8
	private void set_IsWhiteListRequesting(bool value) { }

	// RVA: 0x49798E0 Offset: 0x49798E0 VA: 0x49798E0
	public int get_WhiteListCount() { }

	// RVA: 0x4979968 Offset: 0x4979968 VA: 0x4979968
	public int get_MaxWhiteListCount() { }

	// RVA: 0x49799C8 Offset: 0x49799C8 VA: 0x49799C8
	public bool get_HasWhiteListSearchKeyword() { }

	// RVA: 0x4979A34 Offset: 0x4979A34 VA: 0x4979A34
	public bool get_CanShowLobbyEntrance() { }

	// RVA: 0x4979ABC Offset: 0x4979ABC VA: 0x4979ABC
	public bool get_IsLiveMaskEnabled() { }

	// RVA: 0x4979D28 Offset: 0x4979D28 VA: 0x4979D28
	public bool get_IsFriendMaskEnabled() { }

	// RVA: 0x4979E24 Offset: 0x4979E24 VA: 0x4979E24
	public bool GetFriendMaskSetting() { }

	// RVA: 0x4979E88 Offset: 0x4979E88 VA: 0x4979E88
	public bool RequestFriendMaskUpdate(bool enabled) { }

	// RVA: 0x497A1B0 Offset: 0x497A1B0 VA: 0x497A1B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x497A210 Offset: 0x497A210 VA: 0x497A210
	public void RequestSettingsInfoOnce() { }

	// RVA: 0x4979BD0 Offset: 0x4979BD0 VA: 0x4979BD0
	public bool GetSetting(EKolLiveSettingOption option) { }

	// RVA: 0x497A5F8 Offset: 0x497A5F8 VA: 0x497A5F8
	public string GetFilteredText(string text, bool shouldMask = true) { }

	// RVA: 0x497A694 Offset: 0x497A694 VA: 0x497A694
	private static string FilterText(string text, bool mask) { }

	// RVA: 0x497A758 Offset: 0x497A758 VA: 0x497A758
	public bool ShouldMaskNickname(ulong accountId, bool isTeammate = false) { }

	// RVA: 0x497A8D4 Offset: 0x497A8D4 VA: 0x497A8D4
	public string GetFilteredNickname(string nickname, ulong accountId, bool isTeammate = false) { }

	// RVA: 0x497A964 Offset: 0x497A964 VA: 0x497A964
	public string GetFilteredAccountId(ulong accountId, bool shouldMask = true, string format = "{0}") { }

	// RVA: 0x497A808 Offset: 0x497A808 VA: 0x497A808
	public bool IsSelf(ulong accountId) { }

	// RVA: 0x497AA9C Offset: 0x497AA9C VA: 0x497AA9C
	public bool IsGroupMember(ulong accountId) { }

	// RVA: 0x497AB9C Offset: 0x497AB9C VA: 0x497AB9C
	public bool IsMatchTeammate(ulong accountId) { }

	// RVA: 0x497B014 Offset: 0x497B014 VA: 0x497B014
	private HMGPJFPFGNN GetMatchSelfPlayerID() { }

	// RVA: 0x497ACDC Offset: 0x497ACDC VA: 0x497ACDC
	public bool IsMatchPlayerTeammate(HMGPJFPFGNN playerId) { }

	// RVA: 0x497B374 Offset: 0x497B374 VA: 0x497B374
	public string GetFilteredMatchNickname(string nickname, HMGPJFPFGNN playerId) { }

	[IDTag(1)]
	// RVA: 0x497B530 Offset: 0x497B530 VA: 0x497B530
	public bool IsResultTeammate(TeammateStats player, MatchStats stats) { }

	[IDTag(0)]
	// RVA: 0x497B644 Offset: 0x497B644 VA: 0x497B644
	public bool IsResultTeammate(ulong accountId, MatchStats stats) { }

	// RVA: 0x4979EF8 Offset: 0x4979EF8 VA: 0x4979EF8
	public bool RequestSettingUpdate(EKolLiveSettingOption option, bool enabled) { }

	// RVA: 0x497BE44 Offset: 0x497BE44 VA: 0x497BE44
	public bool RequestAddWhiteListPlayer(ulong accountId) { }

	// RVA: 0x497C23C Offset: 0x497C23C VA: 0x497C23C
	public bool RequestRemoveWhiteListPlayer(ulong accountId) { }

	// RVA: 0x497C2AC Offset: 0x497C2AC VA: 0x497C2AC
	public bool CanAddWhiteListPlayer(ulong accountId) { }

	// RVA: 0x497C528 Offset: 0x497C528 VA: 0x497C528
	public List<FriendAccountInfo> GetFilteredWhiteList() { }

	// RVA: 0x497C5EC Offset: 0x497C5EC VA: 0x497C5EC
	public void SetWhiteListSearchKeyword(string keyword) { }

	// RVA: 0x497C8E4 Offset: 0x497C8E4 VA: 0x497C8E4
	public List<FriendAccountInfo> GetPlayerSearchResults() { }

	// RVA: 0x497C9A8 Offset: 0x497C9A8 VA: 0x497C9A8
	public List<FriendAccountInfo> GetRecommendedWhiteListPlayers() { }

	// RVA: 0x497CF88 Offset: 0x497CF88 VA: 0x497CF88
	public void BeginPlayerSearch(string keyword) { }

	// RVA: 0x497D068 Offset: 0x497D068 VA: 0x497D068
	public void SetPlayerSearchResults(IEnumerable<FriendAccountInfo> players, string keyword) { }

	// RVA: 0x497D15C Offset: 0x497D15C VA: 0x497D15C
	public void CompletePlayerSearchWithNoResult(string keyword) { }

	// RVA: 0x497D23C Offset: 0x497D23C VA: 0x497D23C
	public void ClearPlayerSearch() { }

	// RVA: 0x497C468 Offset: 0x497C468 VA: 0x497C468
	public bool IsPlayerAdded(ulong accountId) { }

	// RVA: 0x497D318 Offset: 0x497D318 VA: 0x497D318 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x497D5B0 Offset: 0x497D5B0 VA: 0x497D5B0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x497D618 Offset: 0x497D618 VA: 0x497D618 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x497D380 Offset: 0x497D380 VA: 0x497D380
	private void ResetState() { }

	// RVA: 0x497D678 Offset: 0x497D678 VA: 0x497D678
	private void ApplyGetSettingsResponse(CSGetStreamerSettingsInfoRes response) { }

	// RVA: 0x497DFD0 Offset: 0x497DFD0 VA: 0x497DFD0
	private void ApplySettingsInfo(StreamerSettingsInfo settingsInfo) { }

	// RVA: 0x497BEB4 Offset: 0x497BEB4 VA: 0x497BEB4
	private bool RequestWhiteListUpdate(ulong accountId, bool add) { }

	// RVA: 0x497B7E4 Offset: 0x497B7E4 VA: 0x497B7E4
	private CSUpdateStreamerSettingsInfoReq BuildSettingsUpdateRequest(EKolLiveSettingOption option, bool enabled) { }

	// RVA: 0x497A4F4 Offset: 0x497A4F4 VA: 0x497A4F4
	private bool HasBlockedType(EFriend.StreamerBlockedType blockedType) { }

	// RVA: 0x497E160 Offset: 0x497E160 VA: 0x497E160
	private static EFriend.StreamerBlockedType GetBlockedType(EKolLiveSettingOption option) { }

	// RVA: 0x497E0F8 Offset: 0x497E0F8 VA: 0x497E0F8
	private static bool IsValidBlockedType(EFriend.StreamerBlockedType blockedType) { }

	// RVA: 0x497D954 Offset: 0x497D954 VA: 0x497D954
	private void RebuildWhiteListAccountIds() { }

	// RVA: 0x497DB64 Offset: 0x497DB64 VA: 0x497DB64
	private void SyncWhiteListProfiles() { }

	// RVA: 0x497E3C8 Offset: 0x497E3C8 VA: 0x497E3C8
	private void CacheWhiteListProfile(AccountInfoBasic accountInfo) { }

	// RVA: 0x497E1C8 Offset: 0x497E1C8 VA: 0x497E1C8
	private void RebuildWhiteListFromCache() { }

	// RVA: 0x497C724 Offset: 0x497C724 VA: 0x497C724
	private void RebuildWhiteListFilter() { }

	// RVA: 0x497E4F4 Offset: 0x497E4F4 VA: 0x497E4F4
	private static bool MatchesAccountId(FriendAccountInfo player, string keyword) { }

	// RVA: 0x497CB2C Offset: 0x497CB2C VA: 0x497CB2C
	private static void AddUniquePlayers(List<FriendAccountInfo> target, IEnumerable<FriendAccountInfo> players) { }

	// RVA: 0x497D788 Offset: 0x497D788 VA: 0x497D788
	private static StreamerSettingsInfo CloneSettingsInfo(StreamerSettingsInfo source) { }

	// RVA: 0x497C66C Offset: 0x497C66C VA: 0x497C66C
	private static string NormalizeKeyword(string keyword) { }

	// RVA: 0x497E594 Offset: 0x497E594 VA: 0x497E594
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x497E7F0 Offset: 0x497E7F0 VA: 0x497E7F0
	private bool <GetRecommendedWhiteListPlayers>b__89_0(FriendAccountInfo player) { }

	// RVA: 0x497E808 Offset: 0x497E808 VA: 0x497E808
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x497E810 Offset: 0x497E810 VA: 0x497E810
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x497E818 Offset: 0x497E818 VA: 0x497E818
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 26286
{

	// Fields
	public int lifecycleVersion; // 0x10
	public UIModelKolLiveSetting <>4__this; // 0x18

	// Methods

	// RVA: 0x497E0F0 Offset: 0x497E0F0 VA: 0x497E0F0
	public void .ctor() { }

	// RVA: 0x497E820 Offset: 0x497E820 VA: 0x497E820
	internal void <RequestWhiteListUpdate>b__0(HttpErrorCode errorCode, object responseObject) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 26287
{

	// Fields
	public int lifecycleVersion; // 0x10
	public UIModelKolLiveSetting <>4__this; // 0x18
	public ulong[] requestedAccountIds; // 0x20

	// Methods

	// RVA: 0x497E3C0 Offset: 0x497E3C0 VA: 0x497E3C0
	public void .ctor() { }

	// RVA: 0x497EA0C Offset: 0x497EA0C VA: 0x497EA0C
	internal void <SyncWhiteListProfiles>b__0(List<AccountInfoBasic> accountInfos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 26288
{

	// Fields
	public int lifecycleVersion; // 0x10
	public UIModelKolLiveSetting <>4__this; // 0x18

	// Methods

	// RVA: 0x497A4EC Offset: 0x497A4EC VA: 0x497A4EC
	public void .ctor() { }

	// RVA: 0x497EBF4 Offset: 0x497EBF4 VA: 0x497EBF4
	internal void <RequestSettingsInfoOnce>b__0(HttpErrorCode errorCode, object responseObject) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 26289
{

	// Fields
	public int lifecycleVersion; // 0x10
	public UIModelKolLiveSetting <>4__this; // 0x18

	// Methods

	// RVA: 0x497B7DC Offset: 0x497B7DC VA: 0x497B7DC
	public void .ctor() { }

	// RVA: 0x497ED94 Offset: 0x497ED94 VA: 0x497ED94
	internal void <RequestSettingUpdate>b__0(HttpErrorCode errorCode, object responseObject) { }
}
