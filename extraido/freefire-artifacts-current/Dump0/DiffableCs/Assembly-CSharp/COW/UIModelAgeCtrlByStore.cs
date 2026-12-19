// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAgeCtrlByStore : UIBaseModel // TypeDefIndex: 25284
{

	// Fields
	public const uint PropID_ProceedToLobby = 2;
	public const uint PropID_ManuallyRevalidated = 4;
	private const string PLAYER_PREFS_KEY_US_AGE_VERIFICATION_TIME = "AgeCtrlByStore_USAgeVerificationTime_{0}";
	private const string PLAYER_PREFS_KEY_US_AGE_VERIFICATION_ERROR_TIME = "AgeCtrlByStore_USAgeVerificationErrorTime_{0}";
	private UIModelAgeCtrlByStore.StrategyPerAgeRange[] _AgeCtrlStrategies; // 0x20
	private bool _PolicyConfigError; // 0x28
	private UIModelAgeCtrlByStore.ValidationScenario _ValidationScenario; // 0x2C
	private bool _ProceedOnUnavailable; // 0x30
	private readonly Dictionary<ulong, CSGetFriendAgeCtrlByStoreInfoRes> _FriendAgeCtrlInfoCache; // 0x38
	private readonly HashSet<ulong> _RequestingFriendAgeCtrlInfo; // 0x40
	private List<AgePolicyPreCheckDesc> _PrecheckCfg; // 0x48
	private List<AgePolicyConfigDesc> _PolicyCfg; // 0x50
	private int[] _AgeGates; // 0x58

	// Properties
	public UserAgeMgr.AgeResult CachedAgeResult { get; }
	private ulong UserAgeVerificationErrorNextRetryTimeStamp { get; }

	// Methods

	// RVA: 0x46139D0 Offset: 0x46139D0 VA: 0x46139D0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4613A30 Offset: 0x4613A30 VA: 0x4613A30
	public UserAgeMgr.AgeResult get_CachedAgeResult() { }

	// RVA: 0x4613DDC Offset: 0x4613DDC VA: 0x4613DDC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4614000 Offset: 0x4614000 VA: 0x4614000
	private static void ClearCachedAgeResultAndResetSDKPrivacy() { }

	// RVA: 0x4614110 Offset: 0x4614110 VA: 0x4614110
	public void SetPrecheckCfg(List<AgePolicyPreCheckDesc> agePolicyPreCheckDescs) { }

	// RVA: 0x4614178 Offset: 0x4614178 VA: 0x4614178
	public void SetAgePolicyCfg(List<AgePolicyConfigDesc> agePolicyConfigDescs) { }

	// RVA: 0x46141E8 Offset: 0x46141E8 VA: 0x46141E8
	private static UIModelAgeCtrlByStore.StrategyPerAgeRange[] ParseAgeCtrlStrategies(string strategies) { }

	// RVA: 0x46154FC Offset: 0x46154FC VA: 0x46154FC
	private static JSONNode GetJsonFieldIgnoreCase(JSONNode obj, string fieldName) { }

	// RVA: 0x461563C Offset: 0x461563C VA: 0x461563C
	private static UserAgeMgr.AgeRange ParseAgeRange(JSONNode obj) { }

	// RVA: 0x4615BC0 Offset: 0x4615BC0 VA: 0x4615BC0
	private static Nullable<UIModelAgeCtrlByStore.Feature> ParseFeature(string featureStr) { }

	// RVA: 0x4615E34 Offset: 0x4615E34 VA: 0x4615E34
	private static Nullable<UIModelAgeCtrlByStore.StrategyPerAgeRange.Policy> ParsePolicy(string policyStr) { }

	// RVA: 0x4616134 Offset: 0x4616134 VA: 0x4616134
	private static int[] CalculateAgeGates(UIModelAgeCtrlByStore.StrategyPerAgeRange[] strategies) { }

	// RVA: 0x46164E0 Offset: 0x46164E0 VA: 0x46164E0
	public void CheckAgeCtrl() { }

	// RVA: 0x461720C Offset: 0x461720C VA: 0x461720C
	public bool CanShowUSAgeVerificationEntry() { }

	// RVA: 0x4617290 Offset: 0x4617290 VA: 0x4617290
	public bool ManuallyRevalidate() { }

	// RVA: 0x461662C Offset: 0x461662C VA: 0x461662C
	private bool TryBeginValidation(UIModelAgeCtrlByStore.ValidationScenario scenario) { }

	// RVA: 0x4617374 Offset: 0x4617374 VA: 0x4617374
	public bool CanManuallyRevalidate() { }

	// RVA: 0x4616E20 Offset: 0x4616E20 VA: 0x4616E20
	private void NotifyValidationCompleted(bool succeeded = true) { }

	// RVA: 0x4613F98 Offset: 0x4613F98 VA: 0x4613F98
	private void AbortValidation() { }

	// RVA: 0x4617C34 Offset: 0x4617C34 VA: 0x4617C34
	private static bool ContainedIn(string user, string cfg) { }

	// RVA: 0x46167C4 Offset: 0x46167C4 VA: 0x46167C4
	private string GetMinorPolicyFromPrecheckCfg() { }

	// RVA: 0x4617E90 Offset: 0x4617E90 VA: 0x4617E90
	private bool GetPolicyFromCfg(string policy_name, out AgePolicyConfigDesc cfgByPolicyName, out AgePolicyConfigDesc cfgByRegionAndCountry) { }

	// RVA: 0x4618B60 Offset: 0x4618B60 VA: 0x4618B60
	private bool ProcessPolicyCfg(AgePolicyConfigDesc policyDesc) { }

	// RVA: 0x4618D7C Offset: 0x4618D7C VA: 0x4618D7C
	public bool CanUseBindEmail() { }

	// RVA: 0x4618DF8 Offset: 0x4618DF8 VA: 0x4618DF8
	private bool CanUseUSBindEmail() { }

	// RVA: 0x4617850 Offset: 0x4617850 VA: 0x4617850
	private bool IsUSAgeVerificationCooldownExpired() { }

	// RVA: 0x4619404 Offset: 0x4619404 VA: 0x4619404
	private ulong get_UserAgeVerificationErrorNextRetryTimeStamp() { }

	// RVA: 0x4617A20 Offset: 0x4617A20 VA: 0x4617A20
	private bool IsUSAgeVerificationErrorCooldownExpired() { }

	// RVA: 0x4619898 Offset: 0x4619898 VA: 0x4619898
	private void ClearUSAgeVerificationErrorCooldown() { }

	// RVA: 0x46199FC Offset: 0x46199FC VA: 0x46199FC
	private void RecordUSAgeVerificationErrorTime() { }

	// RVA: 0x4619C0C Offset: 0x4619C0C VA: 0x4619C0C
	private void RecordUSAgeVerificationErrorTimeIfNeeded() { }

	// RVA: 0x4619C84 Offset: 0x4619C84 VA: 0x4619C84
	public void RecordUSAgeVerificationTime() { }

	// RVA: 0x46192D4 Offset: 0x46192D4 VA: 0x46192D4
	private string GetUSAgeVerificationTimeKey() { }

	// RVA: 0x4619768 Offset: 0x4619768 VA: 0x4619768
	private string GetUSAgeVerificationErrorTimeKey() { }

	// RVA: 0x4618E54 Offset: 0x4618E54 VA: 0x4618E54
	public bool CanUseFeature(UIModelAgeCtrlByStore.Feature feature) { }

	// RVA: 0x461A43C Offset: 0x461A43C VA: 0x461A43C
	public bool CanFriendUseCommsChat(ulong friendId) { }

	// RVA: 0x461A888 Offset: 0x461A888 VA: 0x461A888
	private static bool CanFriendUseFeature(CSGetFriendAgeCtrlByStoreInfoRes friendInfo, EAntiAddiction.AgeCtrlFeature feature) { }

	// RVA: 0x461A544 Offset: 0x461A544 VA: 0x461A544
	private void RequestFriendAgeCtrlByStoreInfo(ulong friendId) { }

	// RVA: 0x4619D98 Offset: 0x4619D98 VA: 0x4619D98
	private bool CanMinorUseFeature(UserAgeMgr.AgeRange ageRange, UIModelAgeCtrlByStore.Feature feature) { }

	// RVA: 0x461AA84 Offset: 0x461AA84 VA: 0x461AA84
	private static bool AllowMismatchingAgeThresholds() { }

	// RVA: 0x4616FC8 Offset: 0x4616FC8 VA: 0x4616FC8
	private void PrecheckWithServer(string minor_policy) { }

	// RVA: 0x461AB38 Offset: 0x461AB38 VA: 0x461AB38
	private void HandlePrecheckResult(string minor_policy, CSAccountAgeCtrlByStoreInfoRes ageCtrlByStoreInfo) { }

	// RVA: 0x461BB7C Offset: 0x461BB7C VA: 0x461BB7C
	private void CacheAgeResultFromServer(CSAccountAgeCtrlByStoreInfoRes ageCtrlByStoreInfo) { }

	// RVA: 0x461C318 Offset: 0x461C318 VA: 0x461C318
	private void ApplyTrackabilityByAgeResult() { }

	// RVA: 0x461BD44 Offset: 0x461BD44 VA: 0x461BD44
	private void ApplyTrackabilityAfterPolicyConfigError() { }

	// RVA: 0x461CC94 Offset: 0x461CC94 VA: 0x461CC94
	private void HandlePrecheckMinor_iOS(CSAccountAgeCtrlByStoreInfoRes info, AgePolicyConfigDesc desc) { }

	// RVA: 0x4617670 Offset: 0x4617670 VA: 0x4617670
	private bool CallAgeCtrlAPI() { }

	// RVA: 0x461D8FC Offset: 0x461D8FC VA: 0x461D8FC
	private void _CallAgeCtrlAPI() { }

	// RVA: 0x461DB30 Offset: 0x461DB30 VA: 0x461DB30
	private void HandleAgeCtrlAPIResult_iOS(UserAgeMgr.AgeResult ageResult) { }

	// RVA: 0x461E284 Offset: 0x461E284 VA: 0x461E284
	private void HandleAgeCtrlAPIResult(UserAgeMgr.AgeResult ageResult) { }

	// RVA: 0x461C264 Offset: 0x461C264 VA: 0x461C264
	private static bool ShouldProceedOnUndisclosed() { }

	// RVA: 0x461C684 Offset: 0x461C684 VA: 0x461C684
	private static string GetInstallIDFromAgeResult(UserAgeMgr.AgeResult ageResult) { }

	// RVA: 0x461C6E4 Offset: 0x461C6E4 VA: 0x461C6E4
	private void NotifyServerWithAgeCtrlAPIResult(UserAgeMgr.AgeResult ageResult, string installID) { }

	// RVA: 0x461D2EC Offset: 0x461D2EC VA: 0x461D2EC
	private bool MaybePromptWhenBannedByStrategy(int minAgeToPlay) { }

	// RVA: 0x461D7A8 Offset: 0x461D7A8 VA: 0x461D7A8
	private void PromptToRetryAgeCtrlAPI(string content) { }

	// RVA: 0x461D660 Offset: 0x461D660 VA: 0x461D660
	private void PromptManualAgeCtrlAPIError() { }

	// RVA: 0x461E764 Offset: 0x461E764 VA: 0x461E764
	private void PromptToQuit(string content) { }

	// RVA: 0x461BEE8 Offset: 0x461BEE8 VA: 0x461BEE8
	private void PromptUserBlockedByAgeCtrl(string content, string buttonText, ulong countdownSecs = 0, Action onClick) { }

	// RVA: 0x461E904 Offset: 0x461E904 VA: 0x461E904
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x461E9EC Offset: 0x461E9EC VA: 0x461E9EC
	private void <MaybePromptWhenBannedByStrategy>b__72_0() { }

	[CompilerGenerated]
	// RVA: 0x461E9F0 Offset: 0x461E9F0 VA: 0x461E9F0
	private void <PromptToRetryAgeCtrlAPI>b__73_0() { }

	[CompilerGenerated]
	// RVA: 0x461E9F4 Offset: 0x461E9F4 VA: 0x461E9F4
	private void <PromptManualAgeCtrlAPIError>b__74_0() { }

	// RVA: 0x461E9FC Offset: 0x461E9FC VA: 0x461E9FC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ValidationScenario // TypeDefIndex: 25272
{

	// Fields
	public int value__; // 0x0
	public const UIModelAgeCtrlByStore.ValidationScenario None = 0;
	public const UIModelAgeCtrlByStore.ValidationScenario AutomaticallyAfterLogin = 1;
	public const UIModelAgeCtrlByStore.ValidationScenario ManuallyInSettings = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Feature // TypeDefIndex: 25273
{

	// Fields
	public int value__; // 0x0
	public const UIModelAgeCtrlByStore.Feature Analytics = 0;
	public const UIModelAgeCtrlByStore.Feature AppsFlyer = 1;
	public const UIModelAgeCtrlByStore.Feature Track = 2;
	public const UIModelAgeCtrlByStore.Feature Login = 3;
	public const UIModelAgeCtrlByStore.Feature Comms_Voice = 4;
	public const UIModelAgeCtrlByStore.Feature Comms_Chat = 5;
	public const UIModelAgeCtrlByStore.Feature Bind_Email = 6;
	public const UIModelAgeCtrlByStore.Feature Platform_Nickname = 7;
	public const UIModelAgeCtrlByStore.Feature Platform_Portrait = 8;
	public const UIModelAgeCtrlByStore.Feature Profile_SNS = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class AgeResultStorage // TypeDefIndex: 25275
{

	// Fields
	private const string PLAYER_PREFS_KEY_AGE_RESULT = "AgeCtrlByStore_AgeResult";
	private static UserAgeMgr.AgeResult _CachedResult; // 0x0
	private static UIModelAgeCtrlByStore.AgeResultStorage.AgeResultRecord _CachedRecord; // 0x8
	private static bool _HasLoaded; // 0x10

	// Methods

	// RVA: 0x4613A84 Offset: 0x4613A84 VA: 0x4613A84
	public static UserAgeMgr.AgeResult Get() { }

	// RVA: 0x461D0A0 Offset: 0x461D0A0 VA: 0x461D0A0
	public static void Set(UserAgeMgr.AgeResult result, ulong userID = 0, bool synced = true, ulong validationTimestamp = 0) { }

	// RVA: 0x461B8E4 Offset: 0x461B8E4 VA: 0x461B8E4
	public static bool TryGetUnsyncedResultForUser(ulong userID, ulong serverValidationTimestamp, out UserAgeMgr.AgeResult result, out ulong localValidationTimestamp) { }

	// RVA: 0x461BA70 Offset: 0x461BA70 VA: 0x461BA70
	public static bool TryGetResultForUser(ulong userID, out UserAgeMgr.AgeResult result, out ulong validationTimestamp) { }

	// RVA: 0x461EA88 Offset: 0x461EA88 VA: 0x461EA88
	public static void MarkSyncedForUser(ulong userID) { }

	// RVA: 0x461EA0C Offset: 0x461EA0C VA: 0x461EA0C
	private static bool CanSyncResult(UserAgeMgr.AgeResult result) { }

	// RVA: 0x461E534 Offset: 0x461E534 VA: 0x461E534
	public static void SetLocalVerificationResult(UserAgeMgr.AgeResult result, ulong userID) { }

	// RVA: 0x46140B8 Offset: 0x46140B8 VA: 0x46140B8
	public static void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AgeResultRecord // TypeDefIndex: 25274
{

	// Fields
	public ulong UserID; // 0x10
	public ulong ValidationTimestamp; // 0x18
	public bool Synced; // 0x20
	public int Status; // 0x24
	public int MinAge; // 0x28
	public int MaxAge; // 0x2C
	public string ErrorCode; // 0x30
	public string ErrorMessage; // 0x38
	public UserAgeMgr.AgeResult.iOS_Details iOS; // 0x40

	// Methods

	// RVA: 0x461EA04 Offset: 0x461EA04 VA: 0x461EA04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StrategyPerAgeRange // TypeDefIndex: 25277
{

	// Fields
	public UserAgeMgr.AgeRange Range; // 0x10
	public Dictionary<int, int> Details; // 0x18
	public string[] Policies; // 0x20
	public static readonly Dictionary<string, UIModelAgeCtrlByStore.StrategyPerAgeRange> PREDEFINED_STRATEGIES; // 0x0
	public static readonly Dictionary<string, UserAgeMgr.AgeRange> PREDEFINED_AGE_RANGES; // 0x8

	// Methods

	// RVA: 0x46160A8 Offset: 0x46160A8 VA: 0x46160A8
	public void .ctor() { }

	// RVA: 0x461EB94 Offset: 0x461EB94 VA: 0x461EB94
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Policy // TypeDefIndex: 25276
{

	// Fields
	public int value__; // 0x0
	public const UIModelAgeCtrlByStore.StrategyPerAgeRange.Policy Allow = 0;
	public const UIModelAgeCtrlByStore.StrategyPerAgeRange.Policy Verify = 1;
	public const UIModelAgeCtrlByStore.StrategyPerAgeRange.Policy Ban = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25278
{

	// Fields
	public static readonly UIModelAgeCtrlByStore.<>c <>9; // 0x0
	public static Converter<UIModelAgeCtrlByStore.StrategyPerAgeRange, int> <>9__29_0; // 0x8
	public static Converter<int, string> <>9__29_1; // 0x10
	public static Action <>9__75_0; // 0x18

	// Methods

	// RVA: 0x461F27C Offset: 0x461F27C VA: 0x461F27C
	private static void .cctor() { }

	// RVA: 0x461F2E0 Offset: 0x461F2E0 VA: 0x461F2E0
	public void .ctor() { }

	// RVA: 0x461F2E8 Offset: 0x461F2E8 VA: 0x461F2E8
	internal int <CalculateAgeGates>b__29_0(UIModelAgeCtrlByStore.StrategyPerAgeRange s) { }

	// RVA: 0x461F310 Offset: 0x461F310 VA: 0x461F310
	internal string <CalculateAgeGates>b__29_1(int g) { }

	// RVA: 0x461F338 Offset: 0x461F338 VA: 0x461F338
	internal void <PromptToQuit>b__75_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 25279
{

	// Fields
	public string user; // 0x10

	// Methods

	// RVA: 0x4617E48 Offset: 0x4617E48 VA: 0x4617E48
	public void .ctor() { }

	// RVA: 0x461F404 Offset: 0x461F404 VA: 0x461F404
	internal bool <ContainedIn>b__0(string cfgElement) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 25280
{

	// Fields
	public UIModelAgeCtrlByStore <>4__this; // 0x10
	public ulong friendId; // 0x18

	// Methods

	// RVA: 0x461AA7C Offset: 0x461AA7C VA: 0x461AA7C
	public void .ctor() { }

	// RVA: 0x461F458 Offset: 0x461F458 VA: 0x461F458
	internal void <RequestFriendAgeCtrlByStoreInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 25281
{

	// Fields
	public UIModelAgeCtrlByStore <>4__this; // 0x10
	public string minor_policy; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x461AB30 Offset: 0x461AB30 VA: 0x461AB30
	public void .ctor() { }

	// RVA: 0x461F6AC Offset: 0x461F6AC VA: 0x461F6AC
	internal void <PrecheckWithServer>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x461FB5C Offset: 0x461FB5C VA: 0x461FB5C
	internal void <PrecheckWithServer>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 25282
{

	// Fields
	public UIModelAgeCtrlByStore <>4__this; // 0x10
	public string minor_policy; // 0x18

	// Methods

	// RVA: 0x461B8DC Offset: 0x461B8DC VA: 0x461B8DC
	public void .ctor() { }

	// RVA: 0x461FB7C Offset: 0x461FB7C VA: 0x461FB7C
	internal void <HandlePrecheckResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 25283
{

	// Fields
	public ulong submittingUserID; // 0x10
	public UserAgeMgr.AgeResult ageResult; // 0x18
	public UIModelAgeCtrlByStore <>4__this; // 0x20
	public EAntiAddiction.AgeCtrlResult result; // 0x28

	// Methods

	// RVA: 0x461E75C Offset: 0x461E75C VA: 0x461E75C
	public void .ctor() { }

	// RVA: 0x461FB9C Offset: 0x461FB9C VA: 0x461FB9C
	internal void <NotifyServerWithAgeCtrlAPIResult>b__0(HttpErrorCode errorCode, object res) { }
}
