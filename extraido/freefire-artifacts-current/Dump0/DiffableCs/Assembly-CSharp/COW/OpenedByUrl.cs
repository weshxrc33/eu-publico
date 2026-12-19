// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class OpenedByUrl // TypeDefIndex: 27590
{

	// Fields
	public const string VERSION_KEY = "version";
	public const string ACTION_KEY = "action";
	private static bool _Inited; // 0x0
	public const string ACTION_GROUP_INVITE = "group_invite";
	public const string ACTION_LOBBY = "lobby";
	public const string ACTION_GACHA = "gacha";
	public const string ACTION_MAIL = "mail";
	public const string ACTION_CHARACTERS_NEW = "characters_new";
	public const string ACTION_ELITE_PASS = "elite_pass";
	public const string ACTION_REBATE_CARD = "rebate_card";
	public const string ACTION_IAP_BUNDLE = "iap_bundle";
	public const string ACTION_REUNION = "reunion";
	public const string ACTION_NAVIGATE = "navigate";
	public const string ACTION_INVITE_TO_CLAN = "locate_clan";
	public const string ACTION_INVITE_TO_ROOM = "locate_room";
	public const string ACTION_SUPERCAR = "supercar";
	public const string ACTION_CLANWAR_RECRUIT = "clanwar_recruit";
	public const string ACTION_UGC_MYWORKS = "ugc_myworks";
	public const string ACTION_UGC_MAPCODE = "ugc_mapdetail";
	public const string ACTION_HUD_SHARE = "hud_share";
	public const string ACTION_GROUP_REMIND = "group_remind";
	public const string ACTION_VETERAN_FRIEND_NOTIFY = "veteran_friend_notify";
	public const string ACTION_WEBVIEW = "webview";
	public const string ACTION_CLAN_MAIN_PAGE = "clan_main_page";
	public const string ACTION_SQUAD_TREASURE_TEAM_INFO = "squad_treasure_team_info";
	public const string ACTION_SQUAD_TREASURE_MAIN_PAGE = "squad_treasure_main_page";
	public const string ACTION_TOURNAMENT_SPECTATE = "tournament_spectate";
	public const string ACTION_VIEW_TOURNAMENT_PAGE = "view_tournament_page";
	public const string ACTION_TOURNAMENT_OFFLINE_PUSH = "tournament_offline_push";
	public const string ACTION_TOURNAMENT_OFFLINE_CHECKIN = "tournament_offline_checkin";
	public const string ACTION_CLANWAR_NOTIFY = "clanwar_notify";
	public const string ACTION_BIG_EVENT = "big_event";
	public const string ACTION_RELAY_MART = "relay_mart";
	public const string ACTION_SYSTEM_CALENDAR = "system_calendar";
	public const string ACTION_QRCODE_ADD_FRIEND = "qrcode_add_friend";
	public const string ACTION_QRCODE_ADD_CLAN = "qrcode_add_clan";
	public const string ACTION_QRCODE_GROUP_INVITE = "qrcode_group_invite";
	public const string ACTION_QRCODE_ROOM_INVITE = "qrcode_room_invite";
	public const string ACTION_QRCODE_ROOM_INVITE_LINK = "qrcode_room_invite_link";
	public const string ACTION_QRCODE_ROOM_PRESET = "qrcode_room_preset";
	private const string ROOM_SHARE_QRCODE_PREFIX = "FFR";
	private const string ROOM_PRESET_SHARE_QRCODE_PREFIX = "FFP";
	private const string ROOM_SHARE_QRCODE_VERSION = "1";
	private const char ROOM_SHARE_QRCODE_SEPARATOR = ':';
	private const int ROOM_SHARE_QRCODE_FIELD_COUNT = 4;
	private const int ROOM_PRESET_SHARE_QRCODE_FIELD_COUNT = 3;
	public const string ACTION_QRCODE_UGC_MAPCODE = "qrcode_ugc_mapdetail";
	public const string ACTION_QRCODE_SQUAD_TREASURE_TEAM_INFO = "qrcode_squad_treasure_team_info";
	public const string ACTION_FRIEND_INVITE = "friend_invite";
	public const string SHARE_TYPE_MAP = "map";
	public const string SHARE_TYPE_ACHIEVEMENT = "achievement";
	private static Dictionary<string, InterAppActionType> _ActionTypes; // 0x8
	private static readonly Dictionary<string, string> _WebUrlPathToDeepLinkAction; // 0x10
	private const string PLAYER_PREFS_KEY_NOTIFY_TYPES = "OpeneneWithLocalNotificationTypes";
	private static Dictionary<string, bool> _LoggedOpenedWithRmtNtfs; // 0x18
	private static Dictionary<string, bool> _LoggedEventPushLinkReturns; // 0x20
	private static List<UniversalLinkSettingDesc> _WebUrlToDeepLinks; // 0x28
	private static readonly AES.AESOption aesOption; // 0x30

	// Properties
	public static string URL { get; }
	public static Dictionary<int, int> OpenedWithLocalNotificationTypes { get; set; }

	// Methods

	// RVA: 0x4E59CDC Offset: 0x4E59CDC VA: 0x4E59CDC
	public static string get_URL() { }

	// RVA: 0x4E59D88 Offset: 0x4E59D88 VA: 0x4E59D88
	private static string DeepLinkUrl(string urlScheme) { }

	// RVA: 0x4E59E4C Offset: 0x4E59E4C VA: 0x4E59E4C
	private static void Log(string content) { }

	// RVA: 0x4E59EF4 Offset: 0x4E59EF4 VA: 0x4E59EF4
	public static string PrepareForGroupInvite(string url, string groupId, string region, string secretCode) { }

	// RVA: 0x4E5A16C Offset: 0x4E5A16C VA: 0x4E5A16C
	public static string PrepareForRebateCard() { }

	// RVA: 0x4E5A2A0 Offset: 0x4E5A2A0 VA: 0x4E5A2A0
	public static string PrepareForLobby() { }

	// RVA: 0x4E5A3D4 Offset: 0x4E5A3D4 VA: 0x4E5A3D4
	public static string PrepareForSystemCalendar(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4E5AC68 Offset: 0x4E5AC68 VA: 0x4E5AC68
	public static string PrepareForReunion(string url, string uid) { }

	// RVA: 0x4E5AE38 Offset: 0x4E5AE38 VA: 0x4E5AE38
	public static string PrepareForIAPBundle() { }

	// RVA: 0x4E5AF6C Offset: 0x4E5AF6C VA: 0x4E5AF6C
	public static string PrepareForNavigate(string url, uint pos, string param = "") { }

	// RVA: 0x4E5B2DC Offset: 0x4E5B2DC VA: 0x4E5B2DC
	public static string PrepareForInviteToClan(string url, string clanId) { }

	// RVA: 0x4E5B4AC Offset: 0x4E5B4AC VA: 0x4E5B4AC
	public static string PrepareForInviteToRoom(string url, int roomType, string roomId) { }

	// RVA: 0x4E5B6CC Offset: 0x4E5B6CC VA: 0x4E5B6CC
	public static string PrepareForInviteToJoinRoom(string url, int roomID, string roomQRCode) { }

	// RVA: 0x4E5B8EC Offset: 0x4E5B8EC VA: 0x4E5B8EC
	public static string PrepareForWorkshopDetail(string url, string mapcode, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0, ulong accountId = 0, string shareType = "") { }

	// RVA: 0x4E5BE0C Offset: 0x4E5BE0C VA: 0x4E5BE0C
	public static string PrepareDeepLinkForHudShare(string url, string shareCode, QRCodeGenerationChannel qRCodeGenerationChannel) { }

	// RVA: 0x4E5C054 Offset: 0x4E5C054 VA: 0x4E5C054
	public static string PrepareDeepLinkForGroupInvite(string url, string groupId, string region, string secretCode) { }

	// RVA: 0x4E5C2CC Offset: 0x4E5C2CC VA: 0x4E5C2CC
	public static string PrepareDeepLinkForGroupRemind(string url) { }

	// RVA: 0x4E5C40C Offset: 0x4E5C40C VA: 0x4E5C40C
	public static string PrepareDeepLinkForVeteranFriendNotify(string url) { }

	// RVA: 0x4E5C54C Offset: 0x4E5C54C VA: 0x4E5C54C
	public static string PrepareDeepLinkForWebView(string baseUrl, string webviewUrl, string style = "") { }

	// RVA: 0x4E5C7D4 Offset: 0x4E5C7D4 VA: 0x4E5C7D4
	public static string PrepareDeepLinkForClanMainPage(string url) { }

	// RVA: 0x4E5C914 Offset: 0x4E5C914 VA: 0x4E5C914
	public static string PrepareDeepLinkForClanWarNotify(string url) { }

	// RVA: 0x4E5CA5C Offset: 0x4E5CA5C VA: 0x4E5CA5C
	public static string PrepareDeepLinkForSquadTreasureMainPage(string url) { }

	// RVA: 0x4E5CB9C Offset: 0x4E5CB9C VA: 0x4E5CB9C
	public static string PrepareDeepLinkForSquadTreasureTeamInfo(string url, string groupId) { }

	// RVA: 0x4E5CD6C Offset: 0x4E5CD6C VA: 0x4E5CD6C
	public static string PrepareDeepLinkForRelayMart(string url, string discountCode) { }

	// RVA: 0x4E5CF3C Offset: 0x4E5CF3C VA: 0x4E5CF3C
	public static string PrepareDeepLinkForQRCodeAddFriend(string url, string accoutId, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5D1C8 Offset: 0x4E5D1C8 VA: 0x4E5D1C8
	public static string PrepareDeepLinkForQRCodeAddClan(string url, string clanId, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5D454 Offset: 0x4E5D454 VA: 0x4E5D454
	public static string PrepareDeepLinkForQRCodeGroupInvite(string url, string groupId, string qrSerectCode, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5D71C Offset: 0x4E5D71C VA: 0x4E5D71C
	public static string PrepareRoomShareQRCode(ulong roomId, string roomQRCode) { }

	// RVA: 0x4E5D980 Offset: 0x4E5D980 VA: 0x4E5D980
	public static string PrepareRoomPresetShareQRCode(string shareCode) { }

	// RVA: 0x4E5DAD0 Offset: 0x4E5DAD0 VA: 0x4E5DAD0
	public static string PrepareDeepLinkForQRCodeRoomInvite(string url, string roomId, string qrSerectCode, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5DD98 Offset: 0x4E5DD98 VA: 0x4E5DD98
	public static string PrepareDeepLinkForQRCodeRoomPreset(string url, string shareCode, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5E024 Offset: 0x4E5E024 VA: 0x4E5E024
	public static string PrepareDeepLinkForQRCodeSquadTreasureTeamInfo(string url, string groupId, string region, string lang, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4E5E2B0 Offset: 0x4E5E2B0 VA: 0x4E5E2B0
	public static string PrepareForFriendInvite(string url, string inviterUid) { }

	// RVA: 0x4E5A5F4 Offset: 0x4E5A5F4 VA: 0x4E5A5F4
	public static void Init() { }

	// RVA: 0x4E5E560 Offset: 0x4E5E560 VA: 0x4E5E560
	private static void ProcessFallback(string url) { }

	// RVA: 0x4E5E5B4 Offset: 0x4E5E5B4 VA: 0x4E5E5B4
	private static PlatformUtility.OpenedWith OverrideOpenedWith(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x4E5E904 Offset: 0x4E5E904 VA: 0x4E5E904
	private static string TranslateWebUrlToDeepLink(string webUrl) { }

	// RVA: 0x4E5F3A4 Offset: 0x4E5F3A4 VA: 0x4E5F3A4
	public static string TranslateWebUrlToDeepLinkForQRCode(string webUrl) { }

	// RVA: 0x4E5FA40 Offset: 0x4E5FA40 VA: 0x4E5FA40
	private static PlatformUtility.OpenedWith CollectOpenedWith() { }

	// RVA: 0x4E5FB24 Offset: 0x4E5FB24 VA: 0x4E5FB24
	private static PlatformUtility.OpenedWith MergeDeferredDeepLink(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x4E605D0 Offset: 0x4E605D0 VA: 0x4E605D0
	public static bool WillProcessOpenedWith() { }

	// RVA: 0x4E61078 Offset: 0x4E61078 VA: 0x4E61078
	public static InterAppAction PeekInterAppActionByOpenedWith() { }

	[IDTag(1)]
	// RVA: 0x4E6141C Offset: 0x4E6141C VA: 0x4E6141C
	public static InterAppAction PeekInterAppActionByUrl(string url) { }

	[IDTag(0)]
	// RVA: 0x4E614E4 Offset: 0x4E614E4 VA: 0x4E614E4
	private static InterAppAction PeekInterAppActionByUrl(string url, string deferredDeepLink) { }

	// RVA: 0x4E62040 Offset: 0x4E62040 VA: 0x4E62040
	public static void LogOpenedWith() { }

	// RVA: 0x4E631C8 Offset: 0x4E631C8 VA: 0x4E631C8
	private static string GetEventPushReturnFromUrl(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x4E633A8 Offset: 0x4E633A8 VA: 0x4E633A8
	private static bool TryGetEventPushReturnUrl(Dictionary<string, string> parameters, string key, out string url) { }

	// RVA: 0x4E634C0 Offset: 0x4E634C0 VA: 0x4E634C0
	private static string UriUnescapeEventPushReturnUrl(string url) { }

	// RVA: 0x4E629B0 Offset: 0x4E629B0 VA: 0x4E629B0
	public static Dictionary<int, int> get_OpenedWithLocalNotificationTypes() { }

	// RVA: 0x4E62DA8 Offset: 0x4E62DA8 VA: 0x4E62DA8
	public static void set_OpenedWithLocalNotificationTypes(Dictionary<int, int> value) { }

	// RVA: 0x4E6368C Offset: 0x4E6368C VA: 0x4E6368C
	public static void SetupWebUrlToDeepLinks(CSGetUniversalLinkSettingRes res) { }

	// RVA: 0x4E63AE8 Offset: 0x4E63AE8 VA: 0x4E63AE8
	public static void OnQueued() { }

	// RVA: 0x4E63BE4 Offset: 0x4E63BE4 VA: 0x4E63BE4
	public static void OnDone() { }

	// RVA: 0x4E63CD8 Offset: 0x4E63CD8 VA: 0x4E63CD8
	public static void ProcessOpenedWith() { }

	// RVA: 0x4E648F8 Offset: 0x4E648F8 VA: 0x4E648F8
	public static void ClearOpenedWith() { }

	// RVA: 0x4E60D60 Offset: 0x4E60D60 VA: 0x4E60D60
	private static bool WillProcessParams(OpenedWithParamsDelegate.OpenedWithParams parameters) { }

	// RVA: 0x4E641F0 Offset: 0x4E641F0 VA: 0x4E641F0
	private static void ProcessParams(OpenedWithParamsDelegate.OpenedWithParams parameters) { }

	// RVA: 0x4E61744 Offset: 0x4E61744 VA: 0x4E61744
	private static bool NormalizeWebUrlToDeepLinkUrl(string input, out string output) { }

	// RVA: 0x4E5EE88 Offset: 0x4E5EE88 VA: 0x4E5EE88
	private static string ExpandUGCMapDetailShortWebUrl(string webUrl) { }

	// RVA: 0x4E64BC4 Offset: 0x4E64BC4 VA: 0x4E64BC4
	private static Dictionary<string, string> ParseQueryParameters(string query) { }

	// RVA: 0x4E64ACC Offset: 0x4E64ACC VA: 0x4E64ACC
	private static string NormalizeRelativeWebPath(string path) { }

	// RVA: 0x4E5FFC8 Offset: 0x4E5FFC8 VA: 0x4E5FFC8
	private static bool GetDeferredDeepLink(out string rawDeferredDeepLink, out string actualDeepLink) { }

	// RVA: 0x4E60A5C Offset: 0x4E60A5C VA: 0x4E60A5C
	private static bool WillProcess(string url) { }

	// RVA: 0x4E64DF0 Offset: 0x4E64DF0 VA: 0x4E64DF0
	public static bool WillProcessWithAction(string url, Action CheckVersionFallback, OpenedByUrlProcessor.WillProcessDelegate WillProcessFallback) { }

	[IDTag(1)]
	// RVA: 0x4E64128 Offset: 0x4E64128 VA: 0x4E64128
	public static void Process(string url) { }

	[IDTag(0)]
	// RVA: 0x4E6465C Offset: 0x4E6465C VA: 0x4E6465C
	private static void Process(string url, string deferredDeepLink) { }

	// RVA: 0x4E5BC38 Offset: 0x4E5BC38 VA: 0x4E5BC38
	public static string EncodeAccountIdForAttribution(ulong accountId) { }

	// RVA: 0x4E650A0 Offset: 0x4E650A0 VA: 0x4E650A0
	private static bool IsValidAccountIdAttribution(string accountAttribution) { }

	// RVA: 0x4E65148 Offset: 0x4E65148 VA: 0x4E65148
	public static bool TryDecodeAccountIdForAttribution(string accountAttribution, out ulong accountId) { }

	// RVA: 0x4E5B1FC Offset: 0x4E5B1FC VA: 0x4E5B1FC
	public static string ToBase64(string str) { }

	// RVA: 0x4E65334 Offset: 0x4E65334 VA: 0x4E65334
	public static string FromBase64(string base64) { }

	// RVA: 0x4E5E488 Offset: 0x4E5E488 VA: 0x4E5E488
	public static string GetClientVersion() { }

	// RVA: 0x4E65408 Offset: 0x4E65408 VA: 0x4E65408
	public static bool CheckClientVersion(InterAppActionType actionType, InterAppAction action) { }

	// RVA: 0x4E65578 Offset: 0x4E65578 VA: 0x4E65578
	public static void OnCheckVersionFailed() { }

	// RVA: 0x4E65650 Offset: 0x4E65650 VA: 0x4E65650
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class DownloadUrls // TypeDefIndex: 27586
{

	// Fields
	public const string MAX = "https://itunes.apple.com/app/id1480516829";

	// Properties
	public static string STD { get; }

	// Methods

	// RVA: 0x4E68124 Offset: 0x4E68124 VA: 0x4E68124
	public static string get_STD() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class UniqueUrls // TypeDefIndex: 27587
{

	// Fields
	public const string STD = "freefireth://process";
	public const string MAX = "freefiremax://process";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27588
{

	// Fields
	public static readonly OpenedByUrl.<>c <>9; // 0x0
	public static Func<string, bool> <>9__89_0; // 0x8
	public static Func<KeyValuePair<string, string>, bool> <>9__118_1; // 0x10
	public static Func<KeyValuePair<string, string>, string> <>9__118_2; // 0x18
	public static Func<KeyValuePair<string, string>, string> <>9__119_0; // 0x20

	// Methods

	// RVA: 0x4E681A4 Offset: 0x4E681A4 VA: 0x4E681A4
	private static void .cctor() { }

	// RVA: 0x4E68208 Offset: 0x4E68208 VA: 0x4E68208
	public void .ctor() { }

	// RVA: 0x4E68210 Offset: 0x4E68210 VA: 0x4E68210
	internal bool <Init>b__89_0(string urlScheme) { }

	// RVA: 0x4E68230 Offset: 0x4E68230 VA: 0x4E68230
	internal bool <NormalizeWebUrlToDeepLinkUrl>b__118_1(KeyValuePair<string, string> pair) { }

	// RVA: 0x4E682A0 Offset: 0x4E682A0 VA: 0x4E682A0
	internal string <NormalizeWebUrlToDeepLinkUrl>b__118_2(KeyValuePair<string, string> pair) { }

	// RVA: 0x4E68358 Offset: 0x4E68358 VA: 0x4E68358
	internal string <ExpandUGCMapDetailShortWebUrl>b__119_0(KeyValuePair<string, string> pair) { }

	// RVA: 0x4E68410 Offset: 0x4E68410 VA: 0x4E68410
	internal void <.cctor>b__136_2(InterAppAction action) { }

	// RVA: 0x4E6860C Offset: 0x4E6860C VA: 0x4E6860C
	internal void <.cctor>b__136_3(InterAppAction action) { }

	// RVA: 0x4E68718 Offset: 0x4E68718 VA: 0x4E68718
	internal void <.cctor>b__136_4(InterAppAction action) { }

	// RVA: 0x4E68824 Offset: 0x4E68824 VA: 0x4E68824
	internal void <.cctor>b__136_5(InterAppAction action) { }

	// RVA: 0x4E6897C Offset: 0x4E6897C VA: 0x4E6897C
	internal void <.cctor>b__136_6(InterAppAction action) { }

	// RVA: 0x4E68A88 Offset: 0x4E68A88 VA: 0x4E68A88
	internal void <.cctor>b__136_7(InterAppAction action) { }

	// RVA: 0x4E68B94 Offset: 0x4E68B94 VA: 0x4E68B94
	internal void <.cctor>b__136_8(InterAppAction action) { }

	// RVA: 0x4E68CEC Offset: 0x4E68CEC VA: 0x4E68CEC
	internal void <.cctor>b__136_9(InterAppAction action) { }

	// RVA: 0x4E68DF8 Offset: 0x4E68DF8 VA: 0x4E68DF8
	internal void <.cctor>b__136_10(InterAppAction action) { }

	// RVA: 0x4E68F04 Offset: 0x4E68F04 VA: 0x4E68F04
	internal void <.cctor>b__136_11(InterAppAction action) { }

	// RVA: 0x4E69010 Offset: 0x4E69010 VA: 0x4E69010
	internal void <.cctor>b__136_12(InterAppAction action) { }

	// RVA: 0x4E6911C Offset: 0x4E6911C VA: 0x4E6911C
	internal void <.cctor>b__136_13(InterAppAction action) { }

	// RVA: 0x4E6934C Offset: 0x4E6934C VA: 0x4E6934C
	internal void <.cctor>b__136_14(InterAppAction action) { }

	// RVA: 0x4E694A4 Offset: 0x4E694A4 VA: 0x4E694A4
	internal void <.cctor>b__136_15(InterAppAction action) { }

	// RVA: 0x4E69618 Offset: 0x4E69618 VA: 0x4E69618
	internal void <.cctor>b__136_16(InterAppAction action) { }

	// RVA: 0x4E69770 Offset: 0x4E69770 VA: 0x4E69770
	internal void <.cctor>b__136_17(InterAppAction action) { }

	// RVA: 0x4E6987C Offset: 0x4E6987C VA: 0x4E6987C
	internal void <.cctor>b__136_18(InterAppAction action) { }

	// RVA: 0x4E69C00 Offset: 0x4E69C00 VA: 0x4E69C00
	internal void <.cctor>b__136_19(InterAppAction action) { }

	// RVA: 0x4E69ED0 Offset: 0x4E69ED0 VA: 0x4E69ED0
	internal void <.cctor>b__136_20(InterAppAction action) { }

	// RVA: 0x4E69FDC Offset: 0x4E69FDC VA: 0x4E69FDC
	internal void <.cctor>b__136_21(InterAppAction action) { }

	// RVA: 0x4E6A0E8 Offset: 0x4E6A0E8 VA: 0x4E6A0E8
	internal void <.cctor>b__136_22(InterAppAction action) { }

	// RVA: 0x4E6A270 Offset: 0x4E6A270 VA: 0x4E6A270
	internal void <.cctor>b__136_23(InterAppAction action) { }

	// RVA: 0x4E6A3C8 Offset: 0x4E6A3C8 VA: 0x4E6A3C8
	internal void <.cctor>b__136_24(InterAppAction action) { }

	// RVA: 0x4E6A520 Offset: 0x4E6A520 VA: 0x4E6A520
	internal void <.cctor>b__136_25(InterAppAction action) { }

	// RVA: 0x4E6A678 Offset: 0x4E6A678 VA: 0x4E6A678
	internal void <.cctor>b__136_26(InterAppAction action) { }

	// RVA: 0x4E6A784 Offset: 0x4E6A784 VA: 0x4E6A784
	internal void <.cctor>b__136_27(InterAppAction action) { }

	// RVA: 0x4E6A890 Offset: 0x4E6A890 VA: 0x4E6A890
	internal void <.cctor>b__136_28(InterAppAction action) { }

	// RVA: 0x4E6A99C Offset: 0x4E6A99C VA: 0x4E6A99C
	internal void <.cctor>b__136_29(InterAppAction action) { }

	// RVA: 0x4E6AAF4 Offset: 0x4E6AAF4 VA: 0x4E6AAF4
	internal void <.cctor>b__136_30(InterAppAction action) { }

	// RVA: 0x4E6AC4C Offset: 0x4E6AC4C VA: 0x4E6AC4C
	internal void <.cctor>b__136_31(InterAppAction action) { }

	// RVA: 0x4E6ADA4 Offset: 0x4E6ADA4 VA: 0x4E6ADA4
	internal void <.cctor>b__136_32(InterAppAction action) { }

	// RVA: 0x4E6AEFC Offset: 0x4E6AEFC VA: 0x4E6AEFC
	internal void <.cctor>b__136_33(InterAppAction action) { }

	// RVA: 0x4E6B0B4 Offset: 0x4E6B0B4 VA: 0x4E6B0B4
	internal void <.cctor>b__136_34(InterAppAction action) { }

	// RVA: 0x4E6B23C Offset: 0x4E6B23C VA: 0x4E6B23C
	internal void <.cctor>b__136_35(InterAppAction action) { }

	// RVA: 0x4E6B3C4 Offset: 0x4E6B3C4 VA: 0x4E6B3C4
	internal void <.cctor>b__136_36(InterAppAction action) { }

	// RVA: 0x4E6B51C Offset: 0x4E6B51C VA: 0x4E6B51C
	internal void <.cctor>b__136_37(InterAppAction action) { }

	// RVA: 0x4E6B674 Offset: 0x4E6B674 VA: 0x4E6B674
	internal void <.cctor>b__136_38(InterAppAction action) { }

	// RVA: 0x4E6B7CC Offset: 0x4E6B7CC VA: 0x4E6B7CC
	internal void <.cctor>b__136_39(InterAppAction action) { }

	// RVA: 0x4E6B8D8 Offset: 0x4E6B8D8 VA: 0x4E6B8D8
	internal void <.cctor>b__136_40(InterAppAction action) { }

	// RVA: 0x4E6BA60 Offset: 0x4E6BA60 VA: 0x4E6BA60
	internal string <.cctor>b__136_0(string path) { }

	// RVA: 0x4E6BA68 Offset: 0x4E6BA68 VA: 0x4E6BA68
	internal string <.cctor>b__136_1(string path) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 27589
{

	// Fields
	public string relativeWebPath; // 0x10

	// Methods

	// RVA: 0x4E6BAAC Offset: 0x4E6BAAC VA: 0x4E6BAAC
	public void .ctor() { }

	// RVA: 0x4E6BAB4 Offset: 0x4E6BAB4 VA: 0x4E6BAB4
	internal bool <NormalizeWebUrlToDeepLinkUrl>b__0(string path) { }
}
