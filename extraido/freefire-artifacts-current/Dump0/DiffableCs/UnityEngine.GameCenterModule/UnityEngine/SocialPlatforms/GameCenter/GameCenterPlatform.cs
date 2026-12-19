// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.GameCenter
[NativeHeader("Modules/GameCenter/Public/GameCenterScriptingGlue.h")]
[RequiredByNativeCode]
public class GameCenterPlatform : ISocialPlatform // TypeDefIndex: 44318
{

	// Fields
	private static Action<bool, string> s_AuthenticateCallback; // 0x0
	private static AchievementDescription[] s_adCache; // 0x8
	private static UserProfile[] s_friends; // 0x10
	private static UserProfile[] s_users; // 0x18
	private static Action<bool> s_ResetAchievements; // 0x20
	private static LocalUser m_LocalUser; // 0x28
	private static List<GcLeaderboard> m_GcBoards; // 0x30

	// Properties
	public ILocalUser localUser { get; }

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DD2904 Offset: 0x8DD2904 VA: 0x8DD2904
	private static void ClearAchievementDescriptions(int size) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD2A0C Offset: 0x8DD2A0C VA: 0x8DD2A0C
	private static void SetAchievementDescription(GcAchievementDescriptionData data, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD2AEC Offset: 0x8DD2AEC VA: 0x8DD2AEC
	private static void SetAchievementDescriptionImage(Texture2D texture, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD2C1C Offset: 0x8DD2C1C VA: 0x8DD2C1C
	private static void TriggerAchievementDescriptionCallback(Action<IAchievementDescription[]> callback) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD2D3C Offset: 0x8DD2D3C VA: 0x8DD2D3C
	private static void AuthenticateCallbackWrapper(int result, string error) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD3068 Offset: 0x8DD3068 VA: 0x8DD3068
	private static void ClearFriends(int size) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD31E4 Offset: 0x8DD31E4 VA: 0x8DD31E4
	private static void SetFriends(GcUserProfileData data, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD3258 Offset: 0x8DD3258 VA: 0x8DD3258
	private static void SetFriendImage(Texture2D texture, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD340C Offset: 0x8DD340C VA: 0x8DD340C
	private static void TriggerFriendsCallbackWrapper(Action<bool> callback, int result) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD34EC Offset: 0x8DD34EC VA: 0x8DD34EC
	private static void AchievementCallbackWrapper(Action<IAchievement[]> callback, GcAchievementData[] result) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD368C Offset: 0x8DD368C VA: 0x8DD368C
	private static void ProgressCallbackWrapper(Action<bool> callback, bool success) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD36A8 Offset: 0x8DD36A8 VA: 0x8DD36A8
	private static void ScoreCallbackWrapper(Action<bool> callback, bool success) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD36C4 Offset: 0x8DD36C4 VA: 0x8DD36C4
	private static void ScoreLoaderCallbackWrapper(Action<IScore[]> callback, GcScoreData[] result) { }

	// RVA: 0x8DD37FC Offset: 0x8DD37FC VA: 0x8DD37FC Slot: 6
	private void UnityEngine.SocialPlatforms.ISocialPlatform.LoadFriends(ILocalUser user, Action<bool> callback) { }

	// RVA: 0x8DD3A5C Offset: 0x8DD3A5C VA: 0x8DD3A5C Slot: 4
	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool> callback) { }

	// RVA: 0x8DD3BB8 Offset: 0x8DD3BB8 VA: 0x8DD3BB8 Slot: 5
	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool, string> callback) { }

	// RVA: 0x8DD3C94 Offset: 0x8DD3C94 VA: 0x8DD3C94 Slot: 7
	public ILocalUser get_localUser() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD2E3C Offset: 0x8DD2E3C VA: 0x8DD2E3C
	private static void PopulateLocalUser() { }

	// RVA: 0x8DD4054 Offset: 0x8DD4054 VA: 0x8DD4054 Slot: 8
	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	// RVA: 0x8DD41AC Offset: 0x8DD41AC VA: 0x8DD41AC Slot: 9
	public void ReportProgress(string id, double progress, Action<bool> callback) { }

	// RVA: 0x8DD431C Offset: 0x8DD431C VA: 0x8DD431C Slot: 10
	public void LoadAchievements(Action<IAchievement[]> callback) { }

	// RVA: 0x8DD4474 Offset: 0x8DD4474 VA: 0x8DD4474 Slot: 11
	public void ReportScore(long score, string board, Action<bool> callback) { }

	// RVA: 0x8DD45D8 Offset: 0x8DD45D8 VA: 0x8DD45D8 Slot: 12
	public void LoadScores(string category, Action<IScore[]> callback) { }

	// RVA: 0x8DD4750 Offset: 0x8DD4750 VA: 0x8DD4750 Slot: 13
	public void LoadScores(ILeaderboard board, Action<bool> callback) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD4C98 Offset: 0x8DD4C98 VA: 0x8DD4C98
	private static void LeaderboardCallbackWrapper(Action<bool> callback, bool success) { }

	// RVA: 0x8DD4CB4 Offset: 0x8DD4CB4 VA: 0x8DD4CB4 Slot: 14
	public bool GetLoading(ILeaderboard board) { }

	// RVA: 0x8DD38E4 Offset: 0x8DD38E4 VA: 0x8DD38E4
	private bool VerifyAuthentication() { }

	// RVA: 0x8DD4FC8 Offset: 0x8DD4FC8 VA: 0x8DD4FC8 Slot: 15
	public void ShowAchievementsUI() { }

	// RVA: 0x8DD50AC Offset: 0x8DD50AC VA: 0x8DD50AC Slot: 16
	public void ShowLeaderboardUI() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD5190 Offset: 0x8DD5190 VA: 0x8DD5190
	private static void ClearUsers(int size) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD5280 Offset: 0x8DD5280 VA: 0x8DD5280
	private static void SetUser(GcUserProfileData data, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD52F4 Offset: 0x8DD52F4 VA: 0x8DD52F4
	private static void SetUserImage(Texture2D texture, int number) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD5368 Offset: 0x8DD5368 VA: 0x8DD5368
	private static void TriggerUsersCallbackWrapper(Action<IUserProfile[]> callback) { }

	// RVA: 0x8DD53E4 Offset: 0x8DD53E4 VA: 0x8DD53E4 Slot: 17
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }

	[RequiredByNativeCode]
	// RVA: 0x8DD32CC Offset: 0x8DD32CC VA: 0x8DD32CC
	private static void SafeSetUserImage(ref UserProfile[] array, Texture2D texture, int number) { }

	// RVA: 0x8DD3158 Offset: 0x8DD3158 VA: 0x8DD3158
	private static void SafeClearArray(ref UserProfile[] array, int size) { }

	// RVA: 0x8DD555C Offset: 0x8DD555C VA: 0x8DD555C Slot: 18
	public ILeaderboard CreateLeaderboard() { }

	// RVA: 0x8DD55B0 Offset: 0x8DD55B0 VA: 0x8DD55B0 Slot: 19
	public IAchievement CreateAchievement() { }

	[RequiredByNativeCode]
	// RVA: 0x8DD56A4 Offset: 0x8DD56A4 VA: 0x8DD56A4
	private static void TriggerResetAchievementCallback(bool result) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcLocalUser::GetInstance()")]
	// RVA: 0x8DD3C54 Offset: 0x8DD3C54 VA: 0x8DD3C54
	internal static void Authenticate() { }

	[StaticAccessor("GameCenter::GcLocalUser::GetInstance()")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , clippingSoftness = )]
	// RVA: 0x8DD3E94 Offset: 0x8DD3E94 VA: 0x8DD3E94
	internal static bool GetAuthenticated() { }

	[StaticAccessor("GameCenter")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , <Optional>k__BackingField = , , )]
	// RVA: 0x8DD3ED4 Offset: 0x8DD3ED4 VA: 0x8DD3ED4
	internal static string Internal_UserName() { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter")]
	// RVA: 0x8DD3F14 Offset: 0x8DD3F14 VA: 0x8DD3F14
	internal static string Internal_UserID() { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter")]
	// RVA: 0x8DD3F54 Offset: 0x8DD3F54 VA: 0x8DD3F54
	internal static string Internal_UserGameID() { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter")]
	// RVA: 0x8DD3F94 Offset: 0x8DD3F94 VA: 0x8DD3F94
	internal static string Internal_LegacyUserID() { }

	[StaticAccessor("GameCenter::GcLocalUser::GetInstance()")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , clippingSoftness = )]
	// RVA: 0x8DD3FD4 Offset: 0x8DD3FD4 VA: 0x8DD3FD4
	internal static bool GetIsUnderage() { }

	[StaticAccessor("GameCenter::GcLocalUser::GetInstance()")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , clippingSoftness = )]
	// RVA: 0x8DD4014 Offset: 0x8DD4014 VA: 0x8DD4014
	internal static Texture2D GetUserImage() { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcLocalUser::GetInstance()")]
	// RVA: 0x8DD3A0C Offset: 0x8DD3A0C VA: 0x8DD3A0C
	internal static void LoadFriends(object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcAchievementDescription")]
	[NativeMethod(Field = , swigCPtr = , circles = , ID = , System.Collections.Generic.IEnumerator<System.Object>.Current = )]
	// RVA: 0x8DD415C Offset: 0x8DD415C VA: 0x8DD415C
	internal static void InternalLoadAchievementDescriptions(object callback) { }

	[NativeMethod("LoadAchievements")]
	[StaticAccessor("GameCenter::GcAchievement")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , <Optional>k__BackingField = , , )]
	// RVA: 0x8DD4424 Offset: 0x8DD4424 VA: 0x8DD4424
	internal static void InternalLoadAchievements(object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[NativeMethod("ReportProgress")]
	[StaticAccessor("GameCenter::GcAchievement")]
	// RVA: 0x8DD42A4 Offset: 0x8DD42A4 VA: 0x8DD42A4
	internal static void InternalReportProgress(string id, double progress, object callback) { }

	[NativeMethod("ReportScore")]
	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcScore")]
	// RVA: 0x8DD456C Offset: 0x8DD456C VA: 0x8DD456C
	internal static void InternalReportScore(long score, string category, object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcScore")]
	[NativeMethod(Field = , swigCPtr = , circles = , ItemMaterialNode1 = , )]
	// RVA: 0x8DD46EC Offset: 0x8DD46EC VA: 0x8DD46EC
	internal static void InternalLoadScores(string category, object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[NativeMethod("ShowAchievementsUI")]
	[StaticAccessor("GameCenter::GcAchievementDescription")]
	// RVA: 0x8DD506C Offset: 0x8DD506C VA: 0x8DD506C
	internal static void Internal_ShowAchievementsUI() { }

	[NativeMethod("ShowLeaderboardUI")]
	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcLeaderboard")]
	// RVA: 0x8DD5150 Offset: 0x8DD5150 VA: 0x8DD5150
	internal static void Internal_ShowLeaderboardUI() { }

	[NativeMethod("LoadUsers")]
	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcLocalUser")]
	// RVA: 0x8DD54F8 Offset: 0x8DD54F8 VA: 0x8DD54F8
	internal static void Internal_LoadUsers(string[] userIds, object callback) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcAchievement")]
	// RVA: 0x8DD5768 Offset: 0x8DD5768 VA: 0x8DD5768
	internal static void ResetAllAchievements() { }

	[StaticAccessor("GameCenter::GcAchievement")]
	[NativeConditional(<IsFreeFunction>k__BackingField = , rightDoor = , <Optional>k__BackingField = , , )]
	// RVA: 0x8DD57A8 Offset: 0x8DD57A8 VA: 0x8DD57A8
	internal static void ShowDefaultAchievementBanner(bool value) { }

	// RVA: 0x8DD57F8 Offset: 0x8DD57F8 VA: 0x8DD57F8
	public static void ResetAllAchievements(Action<bool> callback) { }

	// RVA: 0x8DD5894 Offset: 0x8DD5894 VA: 0x8DD5894
	public static void ShowDefaultAchievementCompletionBanner(bool value) { }

	// RVA: 0x8DD5940 Offset: 0x8DD5940 VA: 0x8DD5940
	public static void ShowLeaderboardUI(string leaderboardID, TimeScope timeScope) { }

	[NativeConditional("ENABLE_GAMECENTER")]
	[StaticAccessor("GameCenter::GcLeaderboard")]
	[NativeMethod(Field = , m_ResID = , cloudEffectParent = , circles = , text = )]
	// RVA: 0x8DD59F8 Offset: 0x8DD59F8 VA: 0x8DD59F8
	internal static void ShowSpecificLeaderboardUI(string leaderboardID, int timeScope) { }

	// RVA: 0x8DD5A5C Offset: 0x8DD5A5C VA: 0x8DD5A5C
	public void .ctor() { }

	// RVA: 0x8DD5A64 Offset: 0x8DD5A64 VA: 0x8DD5A64
	private static void .cctor() { }
}

// Dll : UnityEngine.GameCenterModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 44317
{

	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x8DD3BB0 Offset: 0x8DD3BB0 VA: 0x8DD3BB0
	public void .ctor() { }

	// RVA: 0x8DD5B88 Offset: 0x8DD5B88 VA: 0x8DD5B88
	internal void <UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate>b__0(bool success, string error) { }
}
