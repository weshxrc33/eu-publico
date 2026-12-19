// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEventTemplate : UIBaseModel // TypeDefIndex: 25425
{

	// Fields
	public const string CDN_LANGUAGE_DEFAULT = "default";
	public const string LOBBY_ENTRANCE_CLICKED_KEY = "CustomEvent{0}_LobbyEntranceClicked";
	public Dictionary<uint, CustomEventOpenInfoDesc> DictUseTypeToOpenInfo; // 0x20
	[CompilerGenerated]
	private bool <HasResolvedOpenInfo>k__BackingField; // 0x28
	public Dictionary<uint, CustomEventOpenInfoDesc> DictUseTypeToAutoPopOpenInfo; // 0x30
	public Dictionary<uint, CustomEventOpenInfoDesc> DictUseTypeToWarmupOpenInfo; // 0x38
	public CustomEventOpenInfoDesc m_LobbyIconOpenInfo; // 0x40
	public readonly Dictionary<uint, Dictionary<uint, CustomEventEntranceDesc>> DictUseTypeToDictInPageEntrance; // 0x48
	private readonly List<BigEventTemplateIntroDesc> m_ListEntranceIntro; // 0x50
	private readonly Dictionary<BigEventTemplateCdnKey, CustomEventCDNDesc> m_DictCdn; // 0x58
	private readonly Dictionary<BigEventTemplateLocKey, CustomEventLocDesc> m_DictLoc; // 0x60
	private readonly Dictionary<uint, Dictionary<string, CustomEventTemplateDesc>> m_DictUseTypeToDictTempates; // 0x68
	public Dictionary<uint, List<BigEventTemplateTokenTips>> m_DictUseTypeToListTokenTips; // 0x70
	private readonly Dictionary<int, List<int>> m_DictRule; // 0x78
	private bool m_InitRuleConfigDict; // 0x80
	private readonly Dictionary<uint, Dictionary<int, BigEventTemplateRuleConfig>> m_DictUseTypeToDictRuleConfig; // 0x88
	private readonly Dictionary<uint, uint> m_DictEventIDToUseType; // 0x90
	private readonly Dictionary<uint, uint> m_UseTypeToTemplateTypeInfoDic; // 0x98
	public const int PropID_ProcessedOpenInfo = 2;
	public const int PropID_ExchangeStoreInfoUpdate = 4;
	public const int PropID_ExchangeStoreDescUpdate = 8;
	public const int PropID_ExchangeStorePurchaseFinished = 16;
	public const int PropID_TemplateTokenInfoInGame = 32;
	private const EActivity.SubType ACTIVITY_SUBTYPE = 1017;
	private const EActivity.SubType UGC_ACTIVITY_SUBTYPE = 2101;
	private const string PEAKDAY_OPENED_TIMESTAMP_KEY = "CustomEvent{0}_PeakDayOpenTimestamp";
	private Dictionary<uint, bool> m_ExchangeStoreDescFetched; // 0xA0
	private Dictionary<uint, bool> m_ExchangeStoreInfoFetched; // 0xA8
	private Dictionary<uint, CustomEventMatchResultTaskDesc> m_MatchResultTaskInfoDic; // 0xB0
	private Dictionary<uint, Dictionary<uint, CustomLimitedStoreAccountInfo>> m_DictUseTypeToDictExchangeStoreInfo; // 0xB8
	private Dictionary<uint, Dictionary<uint, CustomEventStoreDesc>> m_DictUseTypeToDictExchangeStoreDesc; // 0xC0
	private Dictionary<uint, Dictionary<uint, uint>> m_DictUseTypeToDictExchangeStoreTab; // 0xC8
	private Dictionary<uint, List<CustomEventStoreCommodityDesc>> m_DictUseTypeToExchangeStoreCommodityDesc; // 0xD0
	private Dictionary<uint, BigEventTemplateTokenInfos> m_DcitUseTypeToTokenId; // 0xD8
	public string PlayerPrefsKey_ExchangeStoreClassicTipsOnOff; // 0xE0
	public string PlayerPrefsKey_ExchangeStoreSpecialTipsOnOff; // 0xE8
	private List<CustomEventEntryDesc> m_CustomAutoEntryDesc; // 0xF0
	private Dictionary<uint, CustomEventLobbyIconDesc> m_CustomEventLobbyIconDesc; // 0xF8
	public const string NOTIFY_BIGEVENT_TEMPLATE_START = "NOTIFY_BIGEVENT_TEMPLATE_START_";
	public Queue<LocalNotificationManager.NotifyType> m_CanUseNotifyTypes; // 0x100
	public Dictionary<uint, uint> m_UsingNotifyTypes; // 0x108
	private Dictionary<uint, BigEventLocalMailDesc> m_BigEventTemplateLocalMailDic; // 0x110
	public const string PREF_BIGEVENTTEMPLATE_LOCAL_MAIL = "BigEventTemplate_LocalMail_{0}";
	private const uint MAIN_ENTRY_DESC_INDEX = 1;
	[CompilerGenerated]
	private EBigEventTemplateUseType <CurrentTemplateUseType>k__BackingField; // 0x118

	// Properties
	public bool HasResolvedOpenInfo { get; set; }
	public EBigEventTemplateUseType CurrentTemplateUseType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x46AD384 Offset: 0x46AD384 VA: 0x46AD384
	public bool get_HasResolvedOpenInfo() { }

	[CompilerGenerated]
	// RVA: 0x46AD38C Offset: 0x46AD38C VA: 0x46AD38C
	private void set_HasResolvedOpenInfo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x46AD394 Offset: 0x46AD394 VA: 0x46AD394
	public EBigEventTemplateUseType get_CurrentTemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x46AD39C Offset: 0x46AD39C VA: 0x46AD39C
	private void set_CurrentTemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x46AD3A4 Offset: 0x46AD3A4 VA: 0x46AD3A4
	public void SetTemplateUseType(EBigEventTemplateUseType useType) { }

	// RVA: 0x46AD404 Offset: 0x46AD404 VA: 0x46AD404 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46AD464 Offset: 0x46AD464 VA: 0x46AD464 Slot: 4
	public override void Init() { }

	// RVA: 0x46AD8E0 Offset: 0x46AD8E0 VA: 0x46AD8E0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46AD950 Offset: 0x46AD950 VA: 0x46AD950 Slot: 9
	public override void Logout(object[] data) { }

	[IDTag(0)]
	// RVA: 0x46AD9D0 Offset: 0x46AD9D0 VA: 0x46AD9D0
	public bool GetOpenInfoByUseType(EBigEventTemplateUseType useType, out CustomEventOpenInfoDesc openInfo) { }

	[IDTag(1)]
	// RVA: 0x46ADA7C Offset: 0x46ADA7C VA: 0x46ADA7C
	public bool GetOpenInfoByUseType(uint useType, out CustomEventOpenInfoDesc openInfo) { }

	// RVA: 0x46ADB28 Offset: 0x46ADB28 VA: 0x46ADB28
	public EBigEventTemplateType GetTemplateType(uint useType) { }

	// RVA: 0x46ADBE4 Offset: 0x46ADBE4 VA: 0x46ADBE4
	public uint GetEventId(uint useType) { }

	// RVA: 0x46ADCAC Offset: 0x46ADCAC VA: 0x46ADCAC
	public ECustomEvent.EventState GetEventState(EBigEventTemplateUseType useType) { }

	// RVA: 0x46ADDEC Offset: 0x46ADDEC VA: 0x46ADDEC
	public EBigEventTemplateLobbyIntroTimingType GetSatisfiedLobbyIntroTiming(uint useType) { }

	// RVA: 0x46AE33C Offset: 0x46AE33C VA: 0x46AE33C
	public string GetEventStateTimeStr(ECustomEvent.EventState eventState, EBigEventTemplateUseType useType) { }

	// RVA: 0x46AE0A8 Offset: 0x46AE0A8 VA: 0x46AE0A8
	public bool IsDuringEventStateTime(ECustomEvent.EventState eventState, EBigEventTemplateUseType useType) { }

	// RVA: 0x46AE65C Offset: 0x46AE65C VA: 0x46AE65C
	public CustomEventMatchResultTaskDesc GetCustomBigEventDailyActivitySubType(uint custom_event_id) { }

	// RVA: 0x46AE720 Offset: 0x46AE720 VA: 0x46AE720
	public bool IsDuringAutoOpenTime(uint useType) { }

	// RVA: 0x46AE820 Offset: 0x46AE820 VA: 0x46AE820
	public bool IsDuringAutoWarmUpTime(uint useType) { }

	// RVA: 0x46AE920 Offset: 0x46AE920 VA: 0x46AE920
	public bool IsDuringAutoOpenLobbyIconTime(uint custom_event_id) { }

	// RVA: 0x46AE9FC Offset: 0x46AE9FC VA: 0x46AE9FC
	public string GetStoreStartTimeStr(uint useType, uint storeType) { }

	// RVA: 0x46AE4C4 Offset: 0x46AE4C4 VA: 0x46AE4C4
	public uint GetEventStateStartTime(ECustomEvent.EventState eventState, uint useType) { }

	// RVA: 0x46AE590 Offset: 0x46AE590 VA: 0x46AE590
	public uint GetEventStateEndTime(ECustomEvent.EventState eventState, uint useType) { }

	// RVA: 0x46AEC10 Offset: 0x46AEC10 VA: 0x46AEC10
	public uint GetEventStateEstEndTime(ECustomEvent.EventState eventState, uint useType) { }

	// RVA: 0x46AECDC Offset: 0x46AECDC VA: 0x46AECDC
	public uint GetOpenInfoEndTime(uint useType) { }

	// RVA: 0x46AEDA4 Offset: 0x46AEDA4 VA: 0x46AEDA4
	public UIModelBigEvent.EBigEventEntranceState GetInPageEntranceState(uint useType, uint entranceType) { }

	// RVA: 0x46AEFE4 Offset: 0x46AEFE4 VA: 0x46AEFE4
	public CustomEventEntranceDesc GetInPageEntranceDescByEntranceID(uint useType, uint entranceId) { }

	// RVA: 0x46AF120 Offset: 0x46AF120 VA: 0x46AF120
	public List<CustomEventEntranceDesc> GetInPageEntranceDescListByUseType(uint useType) { }

	[IDTag(1)]
	// RVA: 0x46AF260 Offset: 0x46AF260 VA: 0x46AF260
	private string GetCdnUrl(string strCdnId) { }

	[IDTag(0)]
	// RVA: 0x46AF340 Offset: 0x46AF340 VA: 0x46AF340
	public string GetCdnUrl(uint cdnId) { }

	// RVA: 0x46AF400 Offset: 0x46AF400 VA: 0x46AF400
	private CustomEventCDNDesc GetCdnDesc(uint cdnId) { }

	// RVA: 0x46AF5F0 Offset: 0x46AF5F0 VA: 0x46AF5F0
	public void DownloadCdnSuccessCallBack() { }

	// RVA: 0x46AF6A8 Offset: 0x46AF6A8 VA: 0x46AF6A8
	public string GetCdnIdAndParseToUrlByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(1)]
	// RVA: 0x46AF908 Offset: 0x46AF908 VA: 0x46AF908
	private CustomEventLocDesc GetLocDesc(string strLocId) { }

	[IDTag(0)]
	// RVA: 0x46AF99C Offset: 0x46AF99C VA: 0x46AF99C
	public CustomEventLocDesc GetLocDesc(uint locId) { }

	[IDTag(0)]
	// RVA: 0x46AF778 Offset: 0x46AF778 VA: 0x46AF778
	public CustomEventTemplateDesc GetTemplateValue(uint useType, EBigEventTemplateConfigKey configKeyEnum) { }

	// RVA: 0x46AFB88 Offset: 0x46AFB88 VA: 0x46AFB88
	private bool GetBool(string Switch) { }

	// RVA: 0x46AFC88 Offset: 0x46AFC88 VA: 0x46AFC88
	public bool GetSwitchByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	// RVA: 0x46AFD3C Offset: 0x46AFD3C VA: 0x46AFD3C
	public bool GetSwitchShareByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(1)]
	// RVA: 0x46AFDF0 Offset: 0x46AFDF0 VA: 0x46AFDF0
	public CustomEventTemplateDesc GetTemplateValue(uint useType, string strKey) { }

	// RVA: 0x46AFF50 Offset: 0x46AFF50 VA: 0x46AFF50
	public uint GetPlayerActionLeftOrRight(uint useType, EBigEventTemplateConfigKey configKey) { }

	// RVA: 0x46AFFEC Offset: 0x46AFFEC VA: 0x46AFFEC
	public static void SetTextByLocConfig(UILabel uILabel, UIModelBigEventTemplate.LocStrWithColor stringConfig) { }

	[IDTag(0)]
	// RVA: 0x46B00F0 Offset: 0x46B00F0 VA: 0x46B00F0
	public UIModelBigEventTemplate.LocStrWithColor GetLocIdAndParseToStrByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(1)]
	// RVA: 0x46B0404 Offset: 0x46B0404 VA: 0x46B0404
	public UIModelBigEventTemplate.LocStrWithColor GetLocIdAndParseToStrByConfigKey(uint useType, string configKey) { }

	// RVA: 0x46B05D4 Offset: 0x46B05D4 VA: 0x46B05D4
	public string GetLocStrByConfigKey(uint useType, string configKey) { }

	// RVA: 0x46B072C Offset: 0x46B072C VA: 0x46B072C
	public UIModelBigEventTemplate.LocStrWithColor GetLocIdAndParseToStrByLocId(uint locId) { }

	// RVA: 0x46B02C0 Offset: 0x46B02C0 VA: 0x46B02C0
	private Color GetColorByString(string colorStr) { }

	[IDTag(1)]
	// RVA: 0x46B0878 Offset: 0x46B0878 VA: 0x46B0878
	public Color GetColorByConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(0)]
	// RVA: 0x46B092C Offset: 0x46B092C VA: 0x46B092C
	public Color GetColorByConfigKey(uint useType, string configKey) { }

	[IDTag(1)]
	// RVA: 0x46B09E0 Offset: 0x46B09E0 VA: 0x46B09E0
	public UIModelBigEventTemplate.LabelEffect GetLabelEffectConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(0)]
	// RVA: 0x46B0AC8 Offset: 0x46B0AC8 VA: 0x46B0AC8
	public UIModelBigEventTemplate.LabelEffect GetLabelEffectConfigKey(uint useType, string configKey) { }

	// RVA: 0x46B0CC0 Offset: 0x46B0CC0 VA: 0x46B0CC0
	public static void SetTextByLabelEffect(UILabel uILabel, UIModelBigEventTemplate.LabelEffect label_effect, bool isEffect1) { }

	[IDTag(1)]
	// RVA: 0x46B0E44 Offset: 0x46B0E44 VA: 0x46B0E44
	public UIModelBigEventTemplate.LabelGradient GetLabelGradientConfigKey(uint useType, EBigEventTemplateConfigKey configKey) { }

	[IDTag(0)]
	// RVA: 0x46B0F2C Offset: 0x46B0F2C VA: 0x46B0F2C
	public UIModelBigEventTemplate.LabelGradient GetLabelGradientConfigKey(uint useType, string configKey) { }

	// RVA: 0x46B10D0 Offset: 0x46B10D0 VA: 0x46B10D0
	public static void SetTextByLabelGradient(UILabel uILabel, UIModelBigEventTemplate.LabelGradient label_effect) { }

	// RVA: 0x46B1214 Offset: 0x46B1214 VA: 0x46B1214
	public string GetRedDotCdnUrl(uint useType) { }

	// RVA: 0x46B127C Offset: 0x46B127C VA: 0x46B127C
	public string GetEntranceBtnLabeBgCdnUrl(uint useType) { }

	// RVA: 0x46B12E4 Offset: 0x46B12E4 VA: 0x46B12E4
	public string GetPeakDayTimeStr(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B148C Offset: 0x46B148C VA: 0x46B148C
	public string GetPeakDayBubbleDateStr(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B184C Offset: 0x46B184C VA: 0x46B184C
	public Color GetPeakDayBubbleDateColor(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B18B4 Offset: 0x46B18B4 VA: 0x46B18B4
	public string GetPeakDayBubbleBgCdnUrl(uint useType) { }

	// RVA: 0x46B191C Offset: 0x46B191C VA: 0x46B191C
	public string GetPeakDayWndBgCdnUrl(uint useType) { }

	// RVA: 0x46B1984 Offset: 0x46B1984 VA: 0x46B1984
	public string GetPeakDayClaimedBtnCdnUrl(uint useType) { }

	// RVA: 0x46B19EC Offset: 0x46B19EC VA: 0x46B19EC
	public string GetPeakDayUnClaimedBtnCdnUrl(uint useType) { }

	// RVA: 0x46B1A54 Offset: 0x46B1A54 VA: 0x46B1A54
	public UIModelBigEventTemplate.LocStrWithColor GetPeakDayWndTitleStr(uint useType) { }

	// RVA: 0x46B1ABC Offset: 0x46B1ABC VA: 0x46B1ABC
	public Color GetPeakDayWndCloseColor(uint useType) { }

	// RVA: 0x46B1B24 Offset: 0x46B1B24 VA: 0x46B1B24
	public UIModelBigEventTemplate.LocStrWithColor GetPeakDayDescStr(uint useType, string peakDayStr) { }

	// RVA: 0x46B1BD8 Offset: 0x46B1BD8 VA: 0x46B1BD8
	public UIModelBigEventTemplate.LocStrWithColor GetPeakDayExpireDescStr(uint useType) { }

	// RVA: 0x46B1C40 Offset: 0x46B1C40 VA: 0x46B1C40
	public bool IsPeakDayStateClaimable(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B1CB0 Offset: 0x46B1CB0 VA: 0x46B1CB0
	public bool IsPeakDayOpenedToday(uint useType) { }

	// RVA: 0x46B1EC8 Offset: 0x46B1EC8 VA: 0x46B1EC8
	public void SavePeakDayOpenedToday(uint useType) { }

	// RVA: 0x46AE228 Offset: 0x46AE228 VA: 0x46AE228
	public UIModelBigEvent.EPeakDayState GetPeakDayState(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B1738 Offset: 0x46B1738 VA: 0x46B1738
	public ClientActivityDesc GetPeakDayDesc(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B2028 Offset: 0x46B2028 VA: 0x46B2028
	public Color GetCommonPreviewCloseColor(uint useType) { }

	// RVA: 0x46B2090 Offset: 0x46B2090 VA: 0x46B2090
	public string GetCommonPreviewBgCDNUrl(uint useType) { }

	// RVA: 0x46B20F8 Offset: 0x46B20F8 VA: 0x46B20F8
	public ShareSettingDesc GetShareSetting(uint useType) { }

	// RVA: 0x46B2334 Offset: 0x46B2334 VA: 0x46B2334
	public int GetMissionFinishedCount(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B2A5C Offset: 0x46B2A5C VA: 0x46B2A5C
	public bool IsMissionComplete(EBigEventTemplateUseType useType) { }

	[IDTag(0)]
	// RVA: 0x46B2938 Offset: 0x46B2938 VA: 0x46B2938
	public List<ClientActivityDesc> GetMissionList(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B2CA4 Offset: 0x46B2CA4 VA: 0x46B2CA4
	public List<ClientActivityDesc> GetUGCCustomMissionList() { }

	[IDTag(1)]
	// RVA: 0x46B2EB0 Offset: 0x46B2EB0 VA: 0x46B2EB0
	public List<ClientActivityDesc> GetMissionList(EEventType type, EBigEventTemplateUseType useType) { }

	// RVA: 0x46B1420 Offset: 0x46B1420 VA: 0x46B1420
	public EActivity.SubType GetActivitySubType(EBigEventTemplateUseType useType) { }

	// RVA: 0x46B2FDC Offset: 0x46B2FDC VA: 0x46B2FDC
	public UIModelBigEventTemplate.LocStrWithColor GetMissionWndTitleStr(uint useType) { }

	// RVA: 0x46B3044 Offset: 0x46B3044 VA: 0x46B3044
	public UIModelBigEventTemplate.LabelEffect GetMissionWndTitleLabelEffect1(uint useType) { }

	// RVA: 0x46B30C4 Offset: 0x46B30C4 VA: 0x46B30C4
	public UIModelBigEventTemplate.LabelEffect GetMissionWndTitleLabelEffect2(uint useType) { }

	// RVA: 0x46B3144 Offset: 0x46B3144 VA: 0x46B3144
	public UIModelBigEventTemplate.LabelGradient GetMissionWndTitleLabelGradient(uint useType) { }

	// RVA: 0x46B31C4 Offset: 0x46B31C4 VA: 0x46B31C4
	public string GetMissionWndBgCdnUrl(uint useType) { }

	// RVA: 0x46B322C Offset: 0x46B322C VA: 0x46B322C
	public string GetMissionWndTitleBGCdnUrl(uint useType) { }

	// RVA: 0x46B3294 Offset: 0x46B3294 VA: 0x46B3294
	public string GetMissionClaimedBtnCdnUrl(uint useType) { }

	// RVA: 0x46B32FC Offset: 0x46B32FC VA: 0x46B32FC
	public string GetMissionUnClaimBtnCdnUrl(uint useType) { }

	// RVA: 0x46B3364 Offset: 0x46B3364 VA: 0x46B3364
	public string GetMissionAllClaimedBtnCdnUrl(uint useType) { }

	// RVA: 0x46B33CC Offset: 0x46B33CC VA: 0x46B33CC
	public string GetMissionGotoBtnCdnUrl(uint useType) { }

	// RVA: 0x46B3434 Offset: 0x46B3434 VA: 0x46B3434
	public string GetMissionClaimBtnCdnUrl(uint useType) { }

	// RVA: 0x46B349C Offset: 0x46B349C VA: 0x46B349C
	public string GetMissionReceiveBtnCdnUrl(uint useType) { }

	// RVA: 0x46B3504 Offset: 0x46B3504 VA: 0x46B3504
	public Color GetMissionMissionAwardedColor(uint useType) { }

	// RVA: 0x46B356C Offset: 0x46B356C VA: 0x46B356C
	public Color GetMissionWndCloseColor(uint useType) { }

	// RVA: 0x46B35D4 Offset: 0x46B35D4 VA: 0x46B35D4
	public string GetMissionItemBgCdnUrl(uint useType) { }

	// RVA: 0x46B363C Offset: 0x46B363C VA: 0x46B363C
	public string GetMissionItemBg2CdnUrl(uint useType) { }

	// RVA: 0x46B36A4 Offset: 0x46B36A4 VA: 0x46B36A4
	public Color GetMissionDescColor(uint useType) { }

	// RVA: 0x46B370C Offset: 0x46B370C VA: 0x46B370C
	public Color GetMissionProcessColor(uint useType) { }

	// RVA: 0x46B3774 Offset: 0x46B3774 VA: 0x46B3774
	public string GetMissionSpecRedDotCdn(uint useType) { }

	// RVA: 0x46B37E4 Offset: 0x46B37E4 VA: 0x46B37E4
	public string GetMissionTokenLimitCharacterCdn(uint useType) { }

	// RVA: 0x46B384C Offset: 0x46B384C VA: 0x46B384C
	public string GetMissionTokenDialogKeyTokenCdn(uint useType) { }

	// RVA: 0x46B38B4 Offset: 0x46B38B4 VA: 0x46B38B4
	public string GetMissionTokenLimitKeyTokenCdn(uint useType) { }

	// RVA: 0x46B391C Offset: 0x46B391C VA: 0x46B391C
	public UIModelBigEventTemplate.LocStrWithColor GetMissionTokenLimitKeyDes(uint useType) { }

	// RVA: 0x46B3984 Offset: 0x46B3984 VA: 0x46B3984
	public UIModelBigEventTemplate.LocStrWithColor GetMissionTokenLimitKeyBR(uint useType) { }

	// RVA: 0x46B39EC Offset: 0x46B39EC VA: 0x46B39EC
	public UIModelBigEventTemplate.LocStrWithColor GetMissionTokenLimitKeyCS(uint useType) { }

	// RVA: 0x46B3A54 Offset: 0x46B3A54 VA: 0x46B3A54
	public UIModelBigEventTemplate.LocStrWithColor GetMissionTokenLimitKeyLW(uint useType) { }

	// RVA: 0x46B3ABC Offset: 0x46B3ABC VA: 0x46B3ABC
	public UIModelBigEventTemplate.LocStrWithColor GetGuideStepDesc(uint useType, EBigEventTemplateType templateType, uint step) { }

	// RVA: 0x46B3ED4 Offset: 0x46B3ED4 VA: 0x46B3ED4
	public string GetRuleWndBgCdnUrl(uint useType) { }

	// RVA: 0x46B3F3C Offset: 0x46B3F3C VA: 0x46B3F3C
	public bool GetRuleConfig(uint useType, EBigEventTemplateRulePopupWndType rulePopupWndType, out BigEventTemplateRuleConfig ruleConfig) { }

	// RVA: 0x46B4190 Offset: 0x46B4190 VA: 0x46B4190
	public string GetCommonRewardWndBgCdnUrl(uint useType) { }

	// RVA: 0x46B41F8 Offset: 0x46B41F8 VA: 0x46B41F8
	public UIModelBigEventTemplate.LocStrWithColor GetCommonRewardWndTitleLoc(uint useType) { }

	// RVA: 0x46B4260 Offset: 0x46B4260 VA: 0x46B4260
	public string GetCommonRewardWndRepurchaseBtnCdnUrl(uint useType) { }

	// RVA: 0x46B42C8 Offset: 0x46B42C8 VA: 0x46B42C8
	public Color GetCommonRewardWndRepurchaseLabelColor(uint useType) { }

	// RVA: 0x46B4330 Offset: 0x46B4330 VA: 0x46B4330
	public Color GetCommonRewardWndRepurchaseFreeColor(uint useType) { }

	// RVA: 0x46B4398 Offset: 0x46B4398 VA: 0x46B4398
	public Color GetCommonRewardWndRepurchaseCountDownLabelColor(uint useType) { }

	// RVA: 0x46B4400 Offset: 0x46B4400 VA: 0x46B4400
	public Color GetCommonRewardWndCurrencyLabelColor(uint useType) { }

	// RVA: 0x46B4468 Offset: 0x46B4468 VA: 0x46B4468
	public string GetCommonRewardWndOkBtnCdnUrl(uint useType) { }

	// RVA: 0x46B44D0 Offset: 0x46B44D0 VA: 0x46B44D0
	public Color GetCommonRewardWndOkBtnLabelColor(uint useType) { }

	// RVA: 0x46B4538 Offset: 0x46B4538 VA: 0x46B4538
	public string GetCommonRewardWndCancelBtnCdnUrl(uint useType) { }

	// RVA: 0x46B45A0 Offset: 0x46B45A0 VA: 0x46B45A0
	public Color GetCommonRewardWndCancelBtnLabelColor(uint useType) { }

	// RVA: 0x46B4608 Offset: 0x46B4608 VA: 0x46B4608
	public string GetCommonRewardWndOpenBtnCdnUrl(uint useType) { }

	// RVA: 0x46B4670 Offset: 0x46B4670 VA: 0x46B4670
	public Color GetCommonRewardWndOpenBtnLabelColor(uint useType) { }

	// RVA: 0x46B46D8 Offset: 0x46B46D8 VA: 0x46B46D8
	public string GetCommonRewardWndFastEquipBtnNormalCdnUrl(uint useType) { }

	// RVA: 0x46B4740 Offset: 0x46B4740 VA: 0x46B4740
	public Color GetCommonRewardWndFastEquipBtnLabelNormalColor(uint useType) { }

	// RVA: 0x46B47A8 Offset: 0x46B47A8 VA: 0x46B47A8
	public string GetCommonRewardWndFastEquipBtnDisableCdnUrl(uint useType) { }

	// RVA: 0x46B4810 Offset: 0x46B4810 VA: 0x46B4810
	public Color GetCommonRewardWndFastEquipBtnLabelDisableColor(uint useType) { }

	// RVA: 0x46B4878 Offset: 0x46B4878 VA: 0x46B4878
	public string GetCommonRewardWndChooseBtnCdnUrl(uint useType) { }

	// RVA: 0x46B48E0 Offset: 0x46B48E0 VA: 0x46B48E0
	public Color GetCommonRewardWndChooseBtnLabelColor(uint useType) { }

	// RVA: 0x46B4948 Offset: 0x46B4948 VA: 0x46B4948
	public string GetCommonRewardWndExchangeBtnCdnUrl(uint useType) { }

	// RVA: 0x46B49B0 Offset: 0x46B49B0 VA: 0x46B49B0
	public Color GetCommonRewardWndExchangeBtnLabelColor(uint useType) { }

	// RVA: 0x46B4A18 Offset: 0x46B4A18 VA: 0x46B4A18
	public string GetLobbyEntranceIconCdnUrl(uint useType) { }

	// RVA: 0x46B4B08 Offset: 0x46B4B08 VA: 0x46B4B08
	public uint GetLobbyEntranceIconCdnSize(uint useType) { }

	// RVA: 0x46B4BF0 Offset: 0x46B4BF0 VA: 0x46B4BF0
	public ResourceID GetLobbyEntranceEffectRes(uint useType) { }

	// RVA: 0x46B4D8C Offset: 0x46B4D8C VA: 0x46B4D8C
	public string GetLobbyEntranceIconMaskCdnUrl(uint useType) { }

	// RVA: 0x46B4E7C Offset: 0x46B4E7C VA: 0x46B4E7C
	public string GetTokenBgCdnUrl(uint useType) { }

	// RVA: 0x46B4EE4 Offset: 0x46B4EE4 VA: 0x46B4EE4
	public Color GetTokenColor(uint useType) { }

	// RVA: 0x46B4F4C Offset: 0x46B4F4C VA: 0x46B4F4C
	private void ProcessPreDownloadCDNUrls(CSGetCustomEventOpenInfoRes openInfos) { }

	// RVA: 0x46B53CC Offset: 0x46B53CC VA: 0x46B53CC
	private void ProcessAllLocalMailEntrances(List<BigEventLocalMailDesc> eventLocalMails) { }

	// RVA: 0x46B5954 Offset: 0x46B5954 VA: 0x46B5954
	public BigEventLocalMailDesc GetLocalMailDesc(uint emailId) { }

	// RVA: 0x46B5804 Offset: 0x46B5804 VA: 0x46B5804
	private MailInfo CreateBigEventTemplateLocalMailInfo(BigEventLocalMailDesc mailDesc, EMail.Status state) { }

	// RVA: 0x46B5A18 Offset: 0x46B5A18 VA: 0x46B5A18
	private void ProcessTokenTips() { }

	// RVA: 0x46B610C Offset: 0x46B610C VA: 0x46B610C
	public List<BigEventTemplateTokenTips> GetTokenTips(uint useType, uint id) { }

	// RVA: 0x46B62E0 Offset: 0x46B62E0 VA: 0x46B62E0
	public uint GetCustomEventTokenId(uint useType) { }

	// RVA: 0x46B63C0 Offset: 0x46B63C0 VA: 0x46B63C0
	public BigEventTemplateModeToken GetCustomEventTokenItem(uint useType, uint gameMode = 1) { }

	// RVA: 0x46B6500 Offset: 0x46B6500 VA: 0x46B6500
	public List<BigEventTemplateVFXDesc> GetVFXByConfigKey(uint useType, List<int> vfx_config_list) { }

	// RVA: 0x46B6950 Offset: 0x46B6950 VA: 0x46B6950
	private void ProcessDictUseTypeToTemplateType() { }

	// RVA: 0x46B6B50 Offset: 0x46B6B50 VA: 0x46B6B50
	private void ProcessLobbyEnrtranceIntro() { }

	// RVA: 0x46B70D0 Offset: 0x46B70D0 VA: 0x46B70D0
	public bool GetLobbyEffectShow(EBigEventTemplateLobbyIntroTimingType timing, bool v2 = false) { }

	// RVA: 0x46B741C Offset: 0x46B741C VA: 0x46B741C
	public string GetLobbyEntranceIntroLocKey(EBigEventTemplateLobbyIntroTimingType timing, bool v2 = false) { }

	// RVA: 0x46B778C Offset: 0x46B778C VA: 0x46B778C
	public string GetLobbyEntranceIntroCdnUrl(EBigEventTemplateLobbyIntroTimingType timing, bool v2 = false) { }

	// RVA: 0x46B7AFC Offset: 0x46B7AFC VA: 0x46B7AFC
	public List<CustomEventEntryDesc> GetCustomEventEntryDescs() { }

	// RVA: 0x46B7B54 Offset: 0x46B7B54 VA: 0x46B7B54
	public CustomEventLobbyIconDesc GetCustomEventLobbyIconDesc(uint custom_event_id) { }

	// RVA: 0x46B7C10 Offset: 0x46B7C10 VA: 0x46B7C10
	public Color GetLobbyEnterWndTimeColor(uint useType) { }

	// RVA: 0x46B7C78 Offset: 0x46B7C78 VA: 0x46B7C78
	public Color GetLobbyEnterWndCloseColor(uint useType) { }

	// RVA: 0x46B7CE0 Offset: 0x46B7CE0 VA: 0x46B7CE0
	public Color GetLobbyEnterWndArrowColor(uint useType) { }

	// RVA: 0x46B7D48 Offset: 0x46B7D48 VA: 0x46B7D48
	public Color GetLobbyEnterItemTimeColor(uint useType) { }

	// RVA: 0x46B7DB0 Offset: 0x46B7DB0 VA: 0x46B7DB0
	public Color GetLobbyEnterItemTitleColor(uint useType) { }

	// RVA: 0x46B7E18 Offset: 0x46B7E18 VA: 0x46B7E18
	public Color GetLobbyEnterItemNotifyColor(uint useType) { }

	// RVA: 0x46B7E80 Offset: 0x46B7E80 VA: 0x46B7E80
	public UIModelBigEventTemplate.LabelGradient GetLobbyEnterItemTimeGradient(uint useType) { }

	// RVA: 0x46B7F00 Offset: 0x46B7F00 VA: 0x46B7F00
	public string GetLobbyWarmUpTitleCDNUrl(uint useType) { }

	// RVA: 0x46B7F68 Offset: 0x46B7F68 VA: 0x46B7F68
	public string GetLobbyWarmUpBgCDNUrl(uint useType) { }

	// RVA: 0x46B7FD0 Offset: 0x46B7FD0 VA: 0x46B7FD0
	public string GetLobbyWarmUpLeftGifCDNUrl(uint useType) { }

	// RVA: 0x46B8038 Offset: 0x46B8038 VA: 0x46B8038
	public string GetLobbyWarmUpRightGifCDNUrl(uint useType) { }

	// RVA: 0x46B80A0 Offset: 0x46B80A0 VA: 0x46B80A0
	public string GetLobbyWarmUpCloseButtonCDNUrl(uint useType) { }

	// RVA: 0x46B8108 Offset: 0x46B8108 VA: 0x46B8108
	public UIModelBigEventTemplate.LocStrWithColor GetLobbyWarmUpDescLoc(uint useType) { }

	// RVA: 0x46B82D0 Offset: 0x46B82D0 VA: 0x46B82D0
	public string GetMainPageBgCdnUrl(uint useType) { }

	// RVA: 0x46B8338 Offset: 0x46B8338 VA: 0x46B8338
	public string GetMainPageTitleCdnUrl(uint useType) { }

	// RVA: 0x46B83A0 Offset: 0x46B83A0 VA: 0x46B83A0
	public string GetMainCloseCdnUrl(uint useType) { }

	// RVA: 0x46B8408 Offset: 0x46B8408 VA: 0x46B8408
	public Color GetMainPageCloseColor(uint useType) { }

	// RVA: 0x46B8470 Offset: 0x46B8470 VA: 0x46B8470
	public Color GetMainPageTimeColor(uint useType) { }

	// RVA: 0x46B84D8 Offset: 0x46B84D8 VA: 0x46B84D8
	public string GetMainRuleCdnUrl(uint useType) { }

	// RVA: 0x46B8540 Offset: 0x46B8540 VA: 0x46B8540
	public List<UIModelLobbyAds.AdInfo> GetMainPageCdnAds(uint useType) { }

	// RVA: 0x46B8C18 Offset: 0x46B8C18 VA: 0x46B8C18
	public string GetMainPageCdnAdsBgCdnUrl(uint useType) { }

	// RVA: 0x46B8C80 Offset: 0x46B8C80 VA: 0x46B8C80
	public Color GetGlobalProgressValueColor(uint useType) { }

	// RVA: 0x46B8CE8 Offset: 0x46B8CE8 VA: 0x46B8CE8
	public string GetGlobalProgressValueBgCdnUrl(uint useType) { }

	// RVA: 0x46B8D50 Offset: 0x46B8D50 VA: 0x46B8D50
	public string GetGlobalProgressShareBgCdnUrl(uint useType) { }

	// RVA: 0x46B8DB8 Offset: 0x46B8DB8 VA: 0x46B8DB8
	public string GetGlobalProgressShareAwardBgCdnUrl(uint useType) { }

	// RVA: 0x46B8E20 Offset: 0x46B8E20 VA: 0x46B8E20
	public string GetGlobalProgressShareBtnBgCdnUrl(uint useType) { }

	// RVA: 0x46B8E88 Offset: 0x46B8E88 VA: 0x46B8E88
	public string GetGlobalProgressAwardItemBgCdnUrl(uint useType) { }

	// RVA: 0x46B8EF0 Offset: 0x46B8EF0 VA: 0x46B8EF0
	public string GetGlobalProgressAwardCantClaimCdnUrl(uint useType) { }

	// RVA: 0x46B8F58 Offset: 0x46B8F58 VA: 0x46B8F58
	public Color GetGlobalProgressBarItemActiveColor(uint useType) { }

	// RVA: 0x46B8FC0 Offset: 0x46B8FC0 VA: 0x46B8FC0
	public Color GetGlobalProgressBarItemDisactiveColor(uint useType) { }

	// RVA: 0x46B9028 Offset: 0x46B9028 VA: 0x46B9028
	public Color GetPersonalProcessValueColor(uint useType) { }

	// RVA: 0x46B9090 Offset: 0x46B9090 VA: 0x46B9090
	public string GetPersonalProgressInfoBgCDNUrl(uint useType) { }

	// RVA: 0x46B90F8 Offset: 0x46B90F8 VA: 0x46B90F8
	public string GetPersonalProgressAwardItemBgCDNUrl(uint useType) { }

	// RVA: 0x46B9160 Offset: 0x46B9160 VA: 0x46B9160
	public string GetPersonalProgressBgCDNUrl(uint useType) { }

	// RVA: 0x46B91C8 Offset: 0x46B91C8 VA: 0x46B91C8
	public string GetPersonalProgressAwardNormalMarkBgCDNUrl(uint useType) { }

	// RVA: 0x46B9230 Offset: 0x46B9230 VA: 0x46B9230
	public string GetPersonalProgressAwardLightMarkBgCDNUrl(uint useType) { }

	// RVA: 0x46B9298 Offset: 0x46B9298 VA: 0x46B9298
	public string GetPersonalProgressShareButtonCDNUrl(uint useType) { }

	// RVA: 0x46B9300 Offset: 0x46B9300 VA: 0x46B9300
	public string GetPersonalProcessShareBubbleBgCDNUrl(uint useType) { }

	// RVA: 0x46B9368 Offset: 0x46B9368 VA: 0x46B9368
	public string GetPersonalProcessShareTextBgCDNUrl(uint useType) { }

	// RVA: 0x46B93D0 Offset: 0x46B93D0 VA: 0x46B93D0
	public Color GetPersonalProgressBarItemActiveColor(uint useType) { }

	// RVA: 0x46B9438 Offset: 0x46B9438 VA: 0x46B9438
	public Color GetPersonalProgressBarItemDisableColor(uint useType) { }

	// RVA: 0x46B94A0 Offset: 0x46B94A0 VA: 0x46B94A0
	public Color GetPersonalProcessShareTextColor(uint useType) { }

	// RVA: 0x46B9508 Offset: 0x46B9508 VA: 0x46B9508
	public string GetUGCGlobalRightTitleBgCdnUrl(uint useType) { }

	// RVA: 0x46B9570 Offset: 0x46B9570 VA: 0x46B9570
	public string GetUGCGlobalProgressCloseBtnCdnUrl(uint useType) { }

	// RVA: 0x46B95D8 Offset: 0x46B95D8 VA: 0x46B95D8
	public string GetUGCGlobalExchangeStoreCloseBtnCdnUrl(uint useType) { }

	// RVA: 0x46B9640 Offset: 0x46B9640 VA: 0x46B9640
	public string GetUGCGlobalMissionCloseBtnCdnUrl(uint useType) { }

	// RVA: 0x46B96A8 Offset: 0x46B96A8 VA: 0x46B96A8
	public string GetRuleWndCloseCdnUrl(uint useType) { }

	// RVA: 0x46B9710 Offset: 0x46B9710 VA: 0x46B9710
	public string GetGlobalProgressExchangeStoreBGCDNUrl(uint useType) { }

	// RVA: 0x46B9778 Offset: 0x46B9778 VA: 0x46B9778
	public string GetGlobalProgressExchangeStoreTitleCDNUrl(uint useType) { }

	// RVA: 0x46B97E0 Offset: 0x46B97E0 VA: 0x46B97E0
	public string GetGlobalProgressExchangeStoreToggle1BGCDNUrl(uint useType) { }

	// RVA: 0x46B9848 Offset: 0x46B9848 VA: 0x46B9848
	public string GetGlobalProgressExchangeStoreToggle1LogoCDNUrl(uint useType) { }

	// RVA: 0x46B98B0 Offset: 0x46B98B0 VA: 0x46B98B0
	public string GetGlobalProgressExchangeToggle1BGUnSelectCDNUrl(uint useType) { }

	// RVA: 0x46B9918 Offset: 0x46B9918 VA: 0x46B9918
	public string GetGlobalProgressExchangeStoreToggle2BGCDNUrl(uint useType) { }

	// RVA: 0x46B9980 Offset: 0x46B9980 VA: 0x46B9980
	public string GetGlobalProgressExchangeStoreToggle2LogoCDNUrl(uint useType) { }

	// RVA: 0x46B99E8 Offset: 0x46B99E8 VA: 0x46B99E8
	public string GetGlobalProgressExchangeToggle2BGUnSelectCDNUrl(uint useType) { }

	// RVA: 0x46B9A50 Offset: 0x46B9A50 VA: 0x46B9A50
	public string GetGlobalProgressExchangeStoreToggleLockBGCDNUrl(uint useType) { }

	// RVA: 0x46B9AB8 Offset: 0x46B9AB8 VA: 0x46B9AB8
	public string GetGlobalProgressExchangeStoreItemBGCDNUrl(uint useType) { }

	// RVA: 0x46B9B20 Offset: 0x46B9B20 VA: 0x46B9B20
	public string GetGlobalProgressExchangeStoreBtnBgCDNUrl(uint useType) { }

	// RVA: 0x46B9B88 Offset: 0x46B9B88 VA: 0x46B9B88
	public string GetUGCGlobalExchangeItemBtnBGCDNUrl(uint useType) { }

	// RVA: 0x46B9BF0 Offset: 0x46B9BF0 VA: 0x46B9BF0
	public Color GetExchangeStoreSelectColor(uint useType) { }

	// RVA: 0x46B9C58 Offset: 0x46B9C58 VA: 0x46B9C58
	public Color GetExchangeStoreUnSelectColor(uint useType) { }

	// RVA: 0x46B9CC0 Offset: 0x46B9CC0 VA: 0x46B9CC0
	public Color GetExchangeStoreLockedColor(uint useType) { }

	// RVA: 0x46B9D28 Offset: 0x46B9D28 VA: 0x46B9D28
	public Color GetUGCGlobalExchangeItemOwnedColor(uint useType) { }

	// RVA: 0x46B9D90 Offset: 0x46B9D90 VA: 0x46B9D90
	public Color GetExchangeStoreButtonColor(uint useType) { }

	// RVA: 0x46B9DF8 Offset: 0x46B9DF8 VA: 0x46B9DF8
	public Color GetExchangeStoreButtonDisableColor(uint useType) { }

	// RVA: 0x46B9E60 Offset: 0x46B9E60 VA: 0x46B9E60
	public Color GetExchangeStoreLimitColor(uint useType) { }

	// RVA: 0x46B9EC8 Offset: 0x46B9EC8 VA: 0x46B9EC8
	public Color GetExchangeStoreTimeColor(uint useType) { }

	// RVA: 0x46B9F30 Offset: 0x46B9F30 VA: 0x46B9F30
	public Color GetTokenLabelColor(uint useType) { }

	// RVA: 0x46B9F98 Offset: 0x46B9F98 VA: 0x46B9F98
	public bool GetExchangeStoreRedTips(uint storeType) { }

	// RVA: 0x46BA12C Offset: 0x46BA12C VA: 0x46BA12C
	private bool RefreshExchangeStoreItemRedTips(uint useType, EStoreTab storeType, ETipsType storeTipsType) { }

	// RVA: 0x46BA6F0 Offset: 0x46BA6F0 VA: 0x46BA6F0
	public bool GetExchangeStoreRedTipsState(uint useType) { }

	// RVA: 0x46BA784 Offset: 0x46BA784 VA: 0x46BA784
	public void RefreshExchangeStoreRedTips(uint useType) { }

	// RVA: 0x46BA804 Offset: 0x46BA804 VA: 0x46BA804
	public string GetExchangeStoreDateShowCdnUrl(uint useType) { }

	// RVA: 0x46BA86C Offset: 0x46BA86C VA: 0x46BA86C
	public List<CustomEventStoreCommodityDesc> GetExchangeStoreCommodityDescByUseType(uint useType) { }

	// RVA: 0x46BA928 Offset: 0x46BA928 VA: 0x46BA928
	public string GetEventLogPrefix(uint useType) { }

	// RVA: 0x46BA9F0 Offset: 0x46BA9F0 VA: 0x46BA9F0
	public bool IsLobbyEntranceTipsNeedShow(uint useType, out bool showRewardTips) { }

	// RVA: 0x46AD598 Offset: 0x46AD598 VA: 0x46AD598
	private void ClearCachedData() { }

	// RVA: 0x46BAD80 Offset: 0x46BAD80 VA: 0x46BAD80
	private void ProcessInPageEntrance(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BB148 Offset: 0x46BB148 VA: 0x46BB148
	private void ProcessTemplateComponents(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BB694 Offset: 0x46BB694 VA: 0x46BB694
	private void ProcessLocs(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BB900 Offset: 0x46BB900 VA: 0x46BB900
	private void ProcessCDN(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BBB6C Offset: 0x46BBB6C VA: 0x46BBB6C
	private void ProcessMatchResultRewardTask(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BBD70 Offset: 0x46BBD70 VA: 0x46BBD70
	private void ProcessEntryDesc(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BC0DC Offset: 0x46BC0DC VA: 0x46BC0DC
	private void ProcessLobbyIconDesc(CSGetCustomEventOpenInfoRes openInfoRes) { }

	// RVA: 0x46BC2E0 Offset: 0x46BC2E0 VA: 0x46BC2E0
	public string GetBigEventTemplateEntryDataTitle(CustomEventEntryDesc DescData) { }

	// RVA: 0x46BC508 Offset: 0x46BC508 VA: 0x46BC508
	public string GetBigEventTemplateLocalMailTitle(string localMailTitles) { }

	// RVA: 0x46B40B0 Offset: 0x46B40B0 VA: 0x46B40B0
	private void ProcessRuleConfig() { }

	// RVA: 0x46BC72C Offset: 0x46BC72C VA: 0x46BC72C
	private void ProgressRuleByRuleType(EBigEventTemplateRulePopupWndType rulePopupWndType) { }

	// RVA: 0x46BD294 Offset: 0x46BD294 VA: 0x46BD294
	public void RequestOpenInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x46BD524 Offset: 0x46BD524 VA: 0x46BD524
	public void RequestExchangeStoreInfo(uint useType, bool force = false) { }

	// RVA: 0x46BD82C Offset: 0x46BD82C VA: 0x46BD82C
	public void RequestExchangeStoreDesc(uint useType, bool force = false) { }

	// RVA: 0x46BDAE4 Offset: 0x46BDAE4 VA: 0x46BDAE4
	public void RequestExchangeStorePurchase(uint useType, CustomEventStoreCommodityDesc desc, uint cnt = 1) { }

	// RVA: 0x46BE01C Offset: 0x46BE01C VA: 0x46BE01C
	public void RequestGPExchangeStorePurchase(uint useType, CustomEventStoreCommodityDesc desc, UICommonRewardWndController.WndStyleEnum wndStyleEnum = 0, uint cnt = 1) { }

	[IDTag(1)]
	// RVA: 0x46BE570 Offset: 0x46BE570 VA: 0x46BE570
	public void RequestActivityAward(uint activityid, EBigEventTemplateType tempalteType, UICommonRewardWndController.WndStyleEnum style = 0) { }

	// RVA: 0x46BE9CC Offset: 0x46BE9CC VA: 0x46BE9CC
	public void RequestActivityAllAward(uint[] activityids, EBigEventTemplateType tempalteType, UICommonRewardWndController.WndStyleEnum style = 0) { }

	[IDTag(0)]
	// RVA: 0x46BE6D8 Offset: 0x46BE6D8 VA: 0x46BE6D8
	public void RequestActivityAward(uint[] activityid) { }

	// RVA: 0x46BEAFC Offset: 0x46BEAFC VA: 0x46BEAFC
	public void RequestTokenLimitedInGame(uint useType) { }

	// RVA: 0x46BED40 Offset: 0x46BED40 VA: 0x46BED40
	public UIModelBigEventTemplate.LocStrWithColor GetExchangeStoreClassicNameStr(uint useType) { }

	// RVA: 0x46BEDA8 Offset: 0x46BEDA8 VA: 0x46BEDA8
	public UIModelBigEventTemplate.LocStrWithColor GetExchangeStoreSpecialNameStr(uint useType) { }

	// RVA: 0x46BEE10 Offset: 0x46BEE10 VA: 0x46BEE10
	public bool IsOptionalCustomEventDownloaded(uint custom_event_id, bool show_pop = false) { }

	// RVA: 0x46BA5E4 Offset: 0x46BA5E4 VA: 0x46BA5E4
	public CustomLimitedStoreAccountInfo GetExchangeStoreAccountInfoByUseTypeAndSkuId(uint useType, uint skuId) { }

	// RVA: 0x46AEAF8 Offset: 0x46AEAF8 VA: 0x46AEAF8
	public CustomEventStoreDesc GetStoreDescByStoreType(uint useType, uint storeType) { }

	// RVA: 0x46BF1B0 Offset: 0x46BF1B0 VA: 0x46BF1B0
	public bool IsDuringOpenTimeByStoreType(uint useType, uint storeType) { }

	// RVA: 0x46BF290 Offset: 0x46BF290 VA: 0x46BF290
	public uint GetExchangeStoreTypeByStoreId(uint useType, uint storeId) { }

	// RVA: 0x46BF484 Offset: 0x46BF484 VA: 0x46BF484
	public bool GetExchangeStoreItemLockStateByStoreId(uint useType, uint storeId) { }

	// RVA: 0x46BF7DC Offset: 0x46BF7DC VA: 0x46BF7DC
	public void ChangeNotify(CustomEventEntryDesc entryDesc, bool state) { }

	// RVA: 0x46BFB90 Offset: 0x46BFB90 VA: 0x46BFB90
	private LocalNotificationManager.NotifyInfo GetNotifyInfo(LocalNotificationManager.NotifyType type, CustomEventEntryDesc entryDesc) { }

	// RVA: 0x46C002C Offset: 0x46C002C VA: 0x46C002C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x46C079C Offset: 0x46C079C VA: 0x46C079C
	private void <RequestOpenInfo>b__293_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x46C0F70 Offset: 0x46C0F70 VA: 0x46C0F70
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x46C0F78 Offset: 0x46C0F78 VA: 0x46C0F78
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46C0F80 Offset: 0x46C0F80 VA: 0x46C0F80
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LocStrWithColor // TypeDefIndex: 25415
{

	// Fields
	public string LocStr; // 0x10
	public Color LocColor; // 0x18

	// Methods

	// RVA: 0x46DC30C Offset: 0x46DC30C VA: 0x46DC30C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct LabelEffect // TypeDefIndex: 25416
{

	// Fields
	public bool isNull; // 0x0
	public UILabel.Effect effect; // 0x4
	public Color color; // 0x8
	public Vector2 distance; // 0x18
	public static UIModelBigEventTemplate.LabelEffect zero; // 0x0

	// Methods

	// RVA: 0x46DC360 Offset: 0x46DC360 VA: 0x46DC360
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct LabelGradient // TypeDefIndex: 25417
{

	// Fields
	public bool isNull; // 0x0
	public NGUIText.GradientType gradientType; // 0x4
	public Color gradientTop; // 0x8
	public Color gradientBottom; // 0x18
	public static UIModelBigEventTemplate.LabelGradient zero; // 0x0

	// Methods

	// RVA: 0x46DC40C Offset: 0x46DC40C VA: 0x46DC40C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25418
{

	// Fields
	public static readonly UIModelBigEventTemplate.<>c <>9; // 0x0
	public static Predicate<ClientActivityDesc> <>9__130_0; // 0x8
	public static Predicate<CustomEventEntryDesc> <>9__189_0; // 0x10
	public static Comparison<CustomEventEntryDesc> <>9__287_0; // 0x18
	public static Action<HttpErrorCode, object> <>9__300_0; // 0x20
	public static Func<string> <>9__311_1; // 0x28
	public static Func<int> <>9__311_3; // 0x30
	public static Func<string> <>9__311_4; // 0x38

	// Methods

	// RVA: 0x46DC46C Offset: 0x46DC46C VA: 0x46DC46C
	private static void .cctor() { }

	// RVA: 0x46DC4D0 Offset: 0x46DC4D0 VA: 0x46DC4D0
	public void .ctor() { }

	// RVA: 0x46DC4D8 Offset: 0x46DC4D8 VA: 0x46DC4D8
	internal bool <GetUGCCustomMissionList>b__130_0(ClientActivityDesc e) { }

	// RVA: 0x46DC50C Offset: 0x46DC50C VA: 0x46DC50C
	internal bool <ProcessPreDownloadCDNUrls>b__189_0(CustomEventEntryDesc x) { }

	// RVA: 0x46DC52C Offset: 0x46DC52C VA: 0x46DC52C
	internal int <ProcessEntryDesc>b__287_0(CustomEventEntryDesc a, CustomEventEntryDesc b) { }

	// RVA: 0x46DC590 Offset: 0x46DC590 VA: 0x46DC590
	internal void <RequestActivityAward>b__300_0(HttpErrorCode errorCode, object obj) { }

	// RVA: 0x46DC708 Offset: 0x46DC708 VA: 0x46DC708
	internal string <GetNotifyInfo>b__311_1() { }

	// RVA: 0x46DC774 Offset: 0x46DC774 VA: 0x46DC774
	internal int <GetNotifyInfo>b__311_3() { }

	// RVA: 0x46DC7D8 Offset: 0x46DC7D8 VA: 0x46DC7D8
	internal string <GetNotifyInfo>b__311_4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass294_0 // TypeDefIndex: 25419
{

	// Fields
	public UIModelBigEventTemplate <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x46DC854 Offset: 0x46DC854 VA: 0x46DC854
	public void .ctor() { }

	// RVA: 0x46DC85C Offset: 0x46DC85C VA: 0x46DC85C
	internal void <RequestExchangeStoreInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass295_0 // TypeDefIndex: 25420
{

	// Fields
	public UIModelBigEventTemplate <>4__this; // 0x10
	public uint useType; // 0x18
	public bool success; // 0x1C

	// Methods

	// RVA: 0x46DCBC8 Offset: 0x46DCBC8 VA: 0x46DCBC8
	public void .ctor() { }

	// RVA: 0x46DCBD0 Offset: 0x46DCBD0 VA: 0x46DCBD0
	internal void <RequestExchangeStoreDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass296_0 // TypeDefIndex: 25421
{

	// Fields
	public UIModelBigEventTemplate <>4__this; // 0x10
	public uint useType; // 0x18
	public CustomEventStoreCommodityDesc desc; // 0x20

	// Methods

	// RVA: 0x46DD304 Offset: 0x46DD304 VA: 0x46DD304
	public void .ctor() { }

	// RVA: 0x46DD30C Offset: 0x46DD30C VA: 0x46DD30C
	internal void <RequestExchangeStorePurchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass297_0 // TypeDefIndex: 25422
{

	// Fields
	public UIModelBigEventTemplate <>4__this; // 0x10
	public uint useType; // 0x18
	public CustomEventStoreCommodityDesc desc; // 0x20
	public UICommonRewardWndController.WndStyleEnum wndStyleEnum; // 0x28

	// Methods

	// RVA: 0x46DD4AC Offset: 0x46DD4AC VA: 0x46DD4AC
	public void .ctor() { }

	// RVA: 0x46DD4B4 Offset: 0x46DD4B4 VA: 0x46DD4B4
	internal void <RequestGPExchangeStorePurchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 25423
{

	// Fields
	public UIModelBigEventTemplate <>4__this; // 0x10
	public uint useType; // 0x18
	public uint token_id; // 0x1C

	// Methods

	// RVA: 0x46DD6FC Offset: 0x46DD6FC VA: 0x46DD6FC
	public void .ctor() { }

	// RVA: 0x46DD704 Offset: 0x46DD704 VA: 0x46DD704
	internal void <RequestTokenLimitedInGame>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass311_0 // TypeDefIndex: 25424
{

	// Fields
	public uint GoPos; // 0x10
	public string content; // 0x18

	// Methods

	// RVA: 0x46DDA84 Offset: 0x46DDA84 VA: 0x46DDA84
	public void .ctor() { }

	// RVA: 0x46DDA8C Offset: 0x46DDA8C VA: 0x46DDA8C
	internal string <GetNotifyInfo>b__0(object[] parameters) { }

	// RVA: 0x46DDB10 Offset: 0x46DDB10 VA: 0x46DDB10
	internal string <GetNotifyInfo>b__2() { }
}
