// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UIProfileUtil // TypeDefIndex: 24493
{

	// Fields
	public static Color Online_ColorOrange; // 0x0
	public static Color Online_ColorGreen; // 0x10
	public static Color Busy_ColorBlue; // 0x20
	public static Color OfflineWithoutMask_Color; // 0x30
	public static Color OfflineWithMask_Color; // 0x40
	public static Color LevelLimit_Color; // 0x50
	public const uint BTN_COLOR_YELLOW = 285147319;
	public const uint BTN_COLOR_GRAY = 285180546;
	public const uint BG_COLOR_GRAY = 285169752;
	public const uint PROFILE_NICKNAME_OFFLINE_GRAY_COLOR = 285182859;
	public const uint PROFILE_NICKNAME_CREATOR_COLOR = 535887829;
	public const uint PROFILE_NICKNAME_CREATOR_GRADIENT_TOP = 285201918;
	public const uint PROFILE_NICKNAME_CREATOR_GRADIENT_BOTTOM = 285187037;
	public const uint PROFILE_NICKNAME_CREATOR_SHADOW_1 = 184549631;
	public const uint PROFILE_NICKNAME_CREATOR_SHADOW_2 = 275120176;
	private static readonly Color PROFILE_NICKNAME_DEFAULT_COLOR; // 0x60
	public const uint UI_HideClanName = 1;
	public const uint UI_HideLevel = 2;
	public const uint UI_ShowRank = 4;
	public const uint UI_ShowOnline = 8;
	public const uint UI_GrayOffline = 16;
	public const uint UI_ShowPlatformIcon = 32;
	public const uint UI_ShowElitePass = 64;
	public const uint UI_ShowCSRank = 128;
	public const uint UI_ShowBtnPinIcon = 256;
	public const uint UI_ForceShowBRRank = 512;
	public const uint UI_ShowPeriodicRank = 1024;
	public const uint UI_ShowGameModeAndInGameTime = 2048;
	public const uint UI_ShowRecommandReson = 4096;
	public const uint UI_ShowFloatingWindowRecommandReson = 8192;
	public const uint UI_ShowCompatibleLoginStatus = 16384;
	public const uint UI_ShowOfflineMask = 32768;
	public const uint UI_ForceNoRank = 65536;
	public const uint UI_ShowSocialHighlight = 131072;
	public const uint UI_ShowSocialStatus = 262144;
	public const uint UI_ShowLevelInfo = 524288;
	public const uint UI_ShowLobbyProfileTip = 1048576;
	public const uint UI_ShowInGroupAndInSocialArea = 4194304;
	public const uint UI_ShowClanRecommendState = 8388608;
	public const uint UI_ShowSeasonReplayDesc = 16777216;
	public const uint UI_ShowPrimeBadge = 33554432;
	public const uint UI_HideLeaderboardTitle = 67108864;
	public const uint UI_HideCallSign = 134217728;
	public const string DEFAULT_HEADICON = "Icon_face_normal";
	public const string DEFAULT_BRIEF_BANNER = "Icon_callsign_briefbg_default";
	public const string DEFAULT_BANNER = "Icon_callsign_basebg_default";
	public const string DEFAULT_STOREBG_BANNER = "Icon_callsign_storebg_default";
	public const string DEFAULT_PIN = "FF_UI_Pin_Currency";
	private static ResourceID m_NewVaultEmoteSlotResourceID; // 0x70
	private static ResourceID m_LobbyEmoteSlotResourceID; // 0x74
	private const uint DEFAULT_HEADPIC_RAEL_ID = 0;
	public const int NORMAL_EMOTESLOT_CNT = 8;
	private static readonly Dictionary<uint, int> AccountPresenceSortOrder; // 0x78

	// Properties
	public static int MAX_EMOTESLOT_CNT { get; }
	public static ResourceID NewVaultEmoteSlotResourceID { get; }
	public static ResourceID LobbyEmoteSlotResourceID { get; }

	// Methods

	// RVA: 0x4406F78 Offset: 0x4406F78 VA: 0x4406F78
	public static int get_MAX_EMOTESLOT_CNT() { }

	// RVA: 0x4407030 Offset: 0x4407030 VA: 0x4407030
	public static ResourceID get_NewVaultEmoteSlotResourceID() { }

	// RVA: 0x44070DC Offset: 0x44070DC VA: 0x44070DC
	public static ResourceID get_LobbyEmoteSlotResourceID() { }

	// RVA: 0x4407188 Offset: 0x4407188 VA: 0x4407188
	public static void ApplyUnifiedNameStyle(BaseProfileInfo profileInfo, UILabel label, bool isUGCScene = false, bool grayOffline = false, bool isBanned = false, bool enableCreatorColor = false) { }

	// RVA: 0x4407A58 Offset: 0x4407A58 VA: 0x4407A58
	public static void ApplyCreatorOnlyNameStyle(UILabel label, uint creatorLevel, bool disableNameColor) { }

	// RVA: 0x4407414 Offset: 0x4407414 VA: 0x4407414
	private static void ApplyPlainNameStyle(UILabel label, Color targetColor) { }

	// RVA: 0x4407898 Offset: 0x4407898 VA: 0x4407898
	private static bool TryApplyPrimeNameStyle(UILabel label, BaseProfileInfo profileInfo) { }

	// RVA: 0x4407658 Offset: 0x4407658 VA: 0x4407658
	private static void InitCreatorLvNickNameShowState(UILabel label, bool isCreatorLvEnabled) { }

	[IDTag(1)]
	// RVA: 0x4407560 Offset: 0x4407560 VA: 0x4407560
	private static bool ShouldUseCreatorNameColor(BaseProfileInfo profileInfo) { }

	[IDTag(0)]
	// RVA: 0x4407D90 Offset: 0x4407D90 VA: 0x4407D90
	private static bool ShouldUseCreatorNameColor(ulong accountId) { }

	[IDTag(1)]
	// RVA: 0x4407CC4 Offset: 0x4407CC4 VA: 0x4407CC4
	private static bool IsCreatorNameColorEnabled(WorkshopAccountSummaryInfo workshopSummaryInfo) { }

	[IDTag(0)]
	// RVA: 0x4407BD4 Offset: 0x4407BD4 VA: 0x4407BD4
	private static bool IsCreatorNameColorEnabled(uint creatorLevel, bool disableNameColor) { }

	// RVA: 0x4407EFC Offset: 0x4407EFC VA: 0x4407EFC
	public static void SetLobbyEmoteSlotResourceID(bool isBP) { }

	// RVA: 0x4408010 Offset: 0x4408010 VA: 0x4408010
	public static void SetNewVaultEmoteSlotResourceID(bool isBP) { }

	// RVA: 0x4408124 Offset: 0x4408124 VA: 0x4408124
	public static int ComparePresence(EPresence.AccountPresence a, EPresence.AccountPresence b) { }

	// RVA: 0x44082AC Offset: 0x44082AC VA: 0x44082AC
	public static string GetPlatformIconByType(AccountExternalPlatform platform) { }

	[IDTag(2)]
	// RVA: 0x44083B8 Offset: 0x44083B8 VA: 0x44083B8
	public static void SetHeadPic(UISprite m_HeadIcon, uint iid, bool asyncEffect = false, bool needEffect = true) { }

	[IDTag(1)]
	// RVA: 0x4409240 Offset: 0x4409240 VA: 0x4409240
	public static void SetHeadPic(UISprite m_HeadIcon, uint iid, ulong accountId, string externalIcon, EAccount.ExternalIconStatus externalIconStatus, EAccount.ExternalIconShowType externalIconShowType, bool asyncEffect = false) { }

	[IDTag(3)]
	// RVA: 0x440937C Offset: 0x440937C VA: 0x440937C
	public static void SetHeadPic(UISprite m_HeadIcon, uint iid, ulong accountId, ExternalIconInfo externalIconInfo) { }

	[IDTag(0)]
	// RVA: 0x44084D4 Offset: 0x44084D4 VA: 0x44084D4
	public static void SetHeadPic(UISprite m_HeadIcon, HeadPicData data, bool isDownloadIconCovered = false, bool valutSelectDefault = false, bool requestChangeDefault = false, bool useAsyncEffect = false, bool needEffect = true, Action<bool> onAvatarReady) { }

	// RVA: 0x44094E8 Offset: 0x44094E8 VA: 0x44094E8
	public static void SetPinPic(UISprite pinIcon, uint pinId, bool isBigIcon) { }

	// RVA: 0x44096B8 Offset: 0x44096B8 VA: 0x44096B8
	public static void SetBannerWithResourceID(UISprite m_Banner, BannerData data, bool isDownloadIconCovered = false, bool needResetRot = false, bool needEffect = true, bool useAsyncEffect = false) { }

	// RVA: 0x4409C30 Offset: 0x4409C30 VA: 0x4409C30
	public static void SetBanner(UISprite m_Banner, uint bannerId, bool needEffect = true, bool useAsyncEffect = false) { }

	[IDTag(0)]
	// RVA: 0x4409D34 Offset: 0x4409D34 VA: 0x4409D34
	public static void UpdateHeadPicOrPortraitUrl(UISprite headIcon, UINetworkTexture headTexture, BaseProfileInfo data, GameObject fakeImage, bool requestChangeDefault = false) { }

	[IDTag(1)]
	// RVA: 0x440A06C Offset: 0x440A06C VA: 0x440A06C
	public static void UpdateHeadPicOrPortraitUrl(UISprite headIcon, UINetworkTexture headTexture, GroupRecruitTeamMemberInfo memberInfo, GameObject fakeImage) { }

	// RVA: 0x440A2EC Offset: 0x440A2EC VA: 0x440A2EC
	public static string BlurNickName(string nickName) { }

	// RVA: 0x440A4D4 Offset: 0x440A4D4 VA: 0x440A4D4
	public static string MaskString(string str) { }

	// RVA: 0x440A660 Offset: 0x440A660 VA: 0x440A660
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 24492
{

	// Fields
	public UISprite m_HeadIcon; // 0x10
	public UITexture uiTexture; // 0x18
	public UINetworkTexture uiNetworkTexture; // 0x20
	public bool requestChangeDefault; // 0x28
	public Action<bool> onAvatarReady; // 0x30

	// Methods

	// RVA: 0x44094E0 Offset: 0x44094E0 VA: 0x44094E0
	public void .ctor() { }

	// RVA: 0x440A8D8 Offset: 0x440A8D8 VA: 0x440A8D8
	internal void <SetHeadPic>b__0() { }
}
