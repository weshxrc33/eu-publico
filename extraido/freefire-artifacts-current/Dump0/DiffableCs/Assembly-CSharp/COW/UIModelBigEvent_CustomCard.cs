// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_CustomCard : UIBaseModel // TypeDefIndex: 24707
{

	// Fields
	[CompilerGenerated]
	private uint <CustomEventId>k__BackingField; // 0x1C
	[CompilerGenerated]
	private uint <CustomEventTokenId>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <HaveInitData>k__BackingField; // 0x24
	[CompilerGenerated]
	private uint <TokenConsume>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <CardReleaseLimit>k__BackingField; // 0x2C
	[CompilerGenerated]
	private uint <CardReleaseLimitSameTime>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <CardGiveLimit>k__BackingField; // 0x34
	[CompilerGenerated]
	private uint <CurrentFloor>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <CurrentReleaseCount>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <CurrentReleaseCountSameTime>k__BackingField; // 0x40
	[CompilerGenerated]
	private uint <CurrentGiveCount>k__BackingField; // 0x44
	private uint WishSettingCountSameTime; // 0x48
	private uint WishSettingCDSameTime; // 0x4C
	private uint CurrentWishSettingCountSameTime; // 0x50
	private ulong CurrentWishSettingTime; // 0x58
	public uint m_FreeNum; // 0x60
	[CompilerGenerated]
	private bool <ReceiveState>k__BackingField; // 0x64
	[CompilerGenerated]
	private bool <ProgressRewardState>k__BackingField; // 0x65
	[CompilerGenerated]
	private bool <FloorRewardState>k__BackingField; // 0x66
	[CompilerGenerated]
	private bool <SwitchWishShopFunc>k__BackingField; // 0x67
	[CompilerGenerated]
	private bool <SkipDrawAnim>k__BackingField; // 0x68
	private Dictionary<uint, List<BigEventTemplateTokenTips>> m_DictUseTypeToListTokenTips; // 0x70
	private List<CustomCardRewardDesc> mlistNormalFloorDesc; // 0x78
	private CustomCardRewardDesc loopFloorDesc; // 0x80
	private Dictionary<uint, CustomCard_CardData> mdicCardInfos; // 0x88
	private List<CustomCardProgressRewardData> mlistProgressRewards; // 0x90
	private List<AwardDesc> mlistJackpotRewards; // 0x98
	private List<CSCustomCardReleaseListRes.releaseCardInfo> mlistReleaseCards; // 0xA0
	private List<CSCustomCardReceiveListRes.receiveCardInfo> mlistReceiveCards; // 0xA8
	[CompilerGenerated]
	private bool <IsDrawing>k__BackingField; // 0xB0
	private List<UIModelBigEvent_CustomCard.CardWishData> m_CardWishDatas; // 0xB8
	public const int PropID_SettingInfoRefresh = 2;
	public const int PropID_MainInfoRefresh = 4;
	public const int PropID_CardListRefresh = 8;
	public const int PropID_FloorRefresh = 16;
	public const int PropID_ProgressRefresh = 32;
	public const int PropID_ReleaseListRefresh = 64;
	public const int PropID_ReceiveListRefresh = 128;
	public const int PropID_ShopListRefresh = 256;
	public const int PropID_JackpotRefresh = 512;
	public const int PropID_WishRefersh = 1024;
	public const int PropID_QueryReceiveListRefresh = 2048;
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xC0
	private const string TOKEN_NOT_ENOUGH = "T_38_ZP_CC_NOTOKEN";
	public const string CARD_FLOOR_NEED_TEXT = "T_38_ZP_CC_NEED";
	public const string CARD_FLOOR_NEED_TEXT2 = "T_38_ZP_CC_NEED2";
	public const string GIVE_TAB_LABEL = "T_38_ZP_CC_GIVETAB";
	public const string RECEIVE_TAB_LABEL = "T_38_ZP_CC_RECEIVETAB";
	public const string SHOP_TAB_LABEL = "T_38_ZP_CC_SHOPTAB";
	public const string GIVE_BUTTON_LABEL = "T_38_ZP_CC_GIVEBTN";
	public const string RECEIVE_BUTTON_LABEL = "T_38_ZP_CC_RECEIVEBTN";
	public const string GIVE_WND_LIMIT = "T_38_ZP_CC_EXCHANGELIMITDES";
	public const string SHOP_LIMIT_LABEL = "T_38_ZP_CC_EXCHANGEBUYTIPS";
	public const string SHOP_TOKEN_NOT_ENOUGH = "T_38_ZP_CC_EXCHANGENOWISH";
	public const string PURCHASE_CARD_SCUESS = "T_38_ZP_CC_PURCHASESCUESS";
	public const string RECEIVE_CARD_SCUESS = "T_38_ZP_CC_RECEIVESCUESS";
	public const string GIVE_WND_CARD_EMPTY = "T_40_YY_CC_GIVETAB_TIPS";
	public const string GIVE_WND_FRIEND_EMPTY = "TXT_OB9_ZC_NOFRIENDS";
	public const string DRAW_CARD_COOLDOWN_KEY = "T_ZP_C_BUTTONPROTECTION";
	public const uint DRAW_CARD_ONE = 1;
	public const uint DRAW_CARD_FIVE = 5;
	public const uint EXCHANGE_INDEX = 999;
	public const string GUIDE_STEP_KEY = "UIBigEvent_CustomCard{0}_Step_{1}";
	private const uint DRAW_CARD_COOLDOWN = 3;
	private long m_DrawCardPoint; // 0xC8

	// Properties
	public uint CustomEventId { get; set; }
	public uint CustomEventTokenId { get; set; }
	public bool HaveInitData { get; set; }
	public uint TokenConsume { get; set; }
	public uint CardReleaseLimit { get; set; }
	public uint CardReleaseLimitSameTime { get; set; }
	public uint CardGiveLimit { get; set; }
	public uint CurrentFloor { get; set; }
	public uint CurrentReleaseCount { get; set; }
	public int CurrentReleaseCountSameTime { get; set; }
	public uint CurrentGiveCount { get; set; }
	public bool FreeDraw { get; }
	public bool ReceiveState { get; set; }
	public bool ProgressRewardState { get; set; }
	public bool FloorRewardState { get; set; }
	public int CardCount { get; }
	public bool SwitchWishShopFunc { get; set; }
	public bool SkipDrawAnim { get; set; }
	public bool IsDrawing { get; set; }
	public bool IsLoopReward { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44ACFF8 Offset: 0x44ACFF8 VA: 0x44ACFF8
	public uint get_CustomEventId() { }

	[CompilerGenerated]
	// RVA: 0x44AD000 Offset: 0x44AD000 VA: 0x44AD000
	private void set_CustomEventId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD008 Offset: 0x44AD008 VA: 0x44AD008
	public uint get_CustomEventTokenId() { }

	[CompilerGenerated]
	// RVA: 0x44AD010 Offset: 0x44AD010 VA: 0x44AD010
	private void set_CustomEventTokenId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD018 Offset: 0x44AD018 VA: 0x44AD018
	public bool get_HaveInitData() { }

	[CompilerGenerated]
	// RVA: 0x44AD020 Offset: 0x44AD020 VA: 0x44AD020
	private void set_HaveInitData(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44AD028 Offset: 0x44AD028 VA: 0x44AD028
	public uint get_TokenConsume() { }

	[CompilerGenerated]
	// RVA: 0x44AD030 Offset: 0x44AD030 VA: 0x44AD030
	private void set_TokenConsume(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD038 Offset: 0x44AD038 VA: 0x44AD038
	public uint get_CardReleaseLimit() { }

	[CompilerGenerated]
	// RVA: 0x44AD040 Offset: 0x44AD040 VA: 0x44AD040
	private void set_CardReleaseLimit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD048 Offset: 0x44AD048 VA: 0x44AD048
	public uint get_CardReleaseLimitSameTime() { }

	[CompilerGenerated]
	// RVA: 0x44AD050 Offset: 0x44AD050 VA: 0x44AD050
	private void set_CardReleaseLimitSameTime(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD058 Offset: 0x44AD058 VA: 0x44AD058
	public uint get_CardGiveLimit() { }

	[CompilerGenerated]
	// RVA: 0x44AD060 Offset: 0x44AD060 VA: 0x44AD060
	private void set_CardGiveLimit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD068 Offset: 0x44AD068 VA: 0x44AD068
	public uint get_CurrentFloor() { }

	[CompilerGenerated]
	// RVA: 0x44AD070 Offset: 0x44AD070 VA: 0x44AD070
	private void set_CurrentFloor(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD078 Offset: 0x44AD078 VA: 0x44AD078
	public uint get_CurrentReleaseCount() { }

	[CompilerGenerated]
	// RVA: 0x44AD080 Offset: 0x44AD080 VA: 0x44AD080
	private void set_CurrentReleaseCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AD088 Offset: 0x44AD088 VA: 0x44AD088
	public int get_CurrentReleaseCountSameTime() { }

	[CompilerGenerated]
	// RVA: 0x44AD090 Offset: 0x44AD090 VA: 0x44AD090
	private void set_CurrentReleaseCountSameTime(int value) { }

	[CompilerGenerated]
	// RVA: 0x44AD098 Offset: 0x44AD098 VA: 0x44AD098
	public uint get_CurrentGiveCount() { }

	[CompilerGenerated]
	// RVA: 0x44AD0A0 Offset: 0x44AD0A0 VA: 0x44AD0A0
	private void set_CurrentGiveCount(uint value) { }

	// RVA: 0x44AD0A8 Offset: 0x44AD0A8 VA: 0x44AD0A8
	public bool get_FreeDraw() { }

	[CompilerGenerated]
	// RVA: 0x44AD108 Offset: 0x44AD108 VA: 0x44AD108
	public bool get_ReceiveState() { }

	[CompilerGenerated]
	// RVA: 0x44AD110 Offset: 0x44AD110 VA: 0x44AD110
	private void set_ReceiveState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44AD118 Offset: 0x44AD118 VA: 0x44AD118
	public bool get_ProgressRewardState() { }

	[CompilerGenerated]
	// RVA: 0x44AD120 Offset: 0x44AD120 VA: 0x44AD120
	private void set_ProgressRewardState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44AD128 Offset: 0x44AD128 VA: 0x44AD128
	public bool get_FloorRewardState() { }

	[CompilerGenerated]
	// RVA: 0x44AD130 Offset: 0x44AD130 VA: 0x44AD130
	private void set_FloorRewardState(bool value) { }

	// RVA: 0x44AD138 Offset: 0x44AD138 VA: 0x44AD138
	public int get_CardCount() { }

	[CompilerGenerated]
	// RVA: 0x44AD1CC Offset: 0x44AD1CC VA: 0x44AD1CC
	public bool get_SwitchWishShopFunc() { }

	[CompilerGenerated]
	// RVA: 0x44AD1D4 Offset: 0x44AD1D4 VA: 0x44AD1D4
	private void set_SwitchWishShopFunc(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44AD1DC Offset: 0x44AD1DC VA: 0x44AD1DC
	public bool get_SkipDrawAnim() { }

	[CompilerGenerated]
	// RVA: 0x44AD1E4 Offset: 0x44AD1E4 VA: 0x44AD1E4
	private void set_SkipDrawAnim(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44AD1EC Offset: 0x44AD1EC VA: 0x44AD1EC
	public bool get_IsDrawing() { }

	[CompilerGenerated]
	// RVA: 0x44AD1F4 Offset: 0x44AD1F4 VA: 0x44AD1F4
	private void set_IsDrawing(bool value) { }

	// RVA: 0x44AD1FC Offset: 0x44AD1FC VA: 0x44AD1FC
	public bool get_IsLoopReward() { }

	// RVA: 0x44AD29C Offset: 0x44AD29C VA: 0x44AD29C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44AD2FC Offset: 0x44AD2FC VA: 0x44AD2FC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x44AD5F4 Offset: 0x44AD5F4 VA: 0x44AD5F4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44AD66C Offset: 0x44AD66C VA: 0x44AD66C Slot: 4
	public override void Init() { }

	// RVA: 0x44AD374 Offset: 0x44AD374 VA: 0x44AD374
	private void ClearCachedData() { }

	// RVA: 0x44AD738 Offset: 0x44AD738 VA: 0x44AD738
	public void OpenCommonRewardWnd(List<CommonRewardItemInfo> list, bool draw = false, bool enableAnim = true, Action closeAction, AutoOpenBoxBundleData autoOpenBoxBundleData, string transferHint = "", bool enableMerge = true) { }

	// RVA: 0x44AD8CC Offset: 0x44AD8CC VA: 0x44AD8CC
	public void SyncCustomCardRedState(uint index, uint freeNum = 0, bool receiveState = false, bool progressRewardState = false, bool floorState = false) { }

	// RVA: 0x44ADAA8 Offset: 0x44ADAA8 VA: 0x44ADAA8
	public void SyncCustomCardReceiveState(uint card_id) { }

	// RVA: 0x44ADC50 Offset: 0x44ADC50 VA: 0x44ADC50
	private void InitCardWishData(uint count) { }

	// RVA: 0x44ADFC8 Offset: 0x44ADFC8 VA: 0x44ADFC8
	public void RequestCustomCardSetting(uint useType) { }

	// RVA: 0x44AE200 Offset: 0x44AE200 VA: 0x44AE200
	public void RequestCustomCardMainInfo() { }

	// RVA: 0x44AE3E4 Offset: 0x44AE3E4 VA: 0x44AE3E4
	public void RequestCustomCardDraw(uint useType, uint num) { }

	// RVA: 0x44AE930 Offset: 0x44AE930 VA: 0x44AE930
	public void RequestFloorReward() { }

	// RVA: 0x44AEB18 Offset: 0x44AEB18 VA: 0x44AEB18
	public void RequestSetCardWish(uint useType, uint id) { }

	// RVA: 0x44AED50 Offset: 0x44AED50 VA: 0x44AED50
	public void RequestCancelCardWish(uint useType, uint id) { }

	// RVA: 0x44AEF88 Offset: 0x44AEF88 VA: 0x44AEF88
	public void RequestProgressReward(uint id) { }

	// RVA: 0x44AF174 Offset: 0x44AF174 VA: 0x44AF174
	public void RequestReleaseList() { }

	// RVA: 0x44AF608 Offset: 0x44AF608 VA: 0x44AF608
	public void RequestGiveCard(uint useType, uint serial, uint card_id, ulong account_id) { }

	// RVA: 0x44AF9AC Offset: 0x44AF9AC VA: 0x44AF9AC
	public void RequestReceiveList() { }

	// RVA: 0x44AFB90 Offset: 0x44AFB90 VA: 0x44AFB90
	public void RequestReceiveCard(uint useType, uint serial) { }

	// RVA: 0x44AFDEC Offset: 0x44AFDEC VA: 0x44AFDEC
	public void RequestShopList() { }

	// RVA: 0x44AFFD0 Offset: 0x44AFFD0 VA: 0x44AFFD0
	public void RequestPurchageCard(uint id) { }

	// RVA: 0x44B01BC Offset: 0x44B01BC VA: 0x44B01BC
	public void RequestJackpotData() { }

	// RVA: 0x44B03A4 Offset: 0x44B03A4 VA: 0x44B03A4
	private void ProcessFloorAndProgressRewardState() { }

	// RVA: 0x44B08C4 Offset: 0x44B08C4 VA: 0x44B08C4
	private void ProcessCardDesc(List<CustomCardInfoDesc> list) { }

	// RVA: 0x44B0AFC Offset: 0x44B0AFC VA: 0x44B0AFC
	private void ProcessCardInfo(List<CustomCardInfo> list) { }

	// RVA: 0x44B0F54 Offset: 0x44B0F54 VA: 0x44B0F54
	private bool ResetCardWishData(uint id) { }

	// RVA: 0x44B1140 Offset: 0x44B1140 VA: 0x44B1140
	private bool AddCardWishData(uint id) { }

	// RVA: 0x44B140C Offset: 0x44B140C VA: 0x44B140C
	public List<UIModelBigEvent_CustomCard.CardWishData> GetCardWishDatas() { }

	// RVA: 0x44B1464 Offset: 0x44B1464 VA: 0x44B1464
	private CustomCard_CardData ProcessShopCardInfo(uint id, uint amount) { }

	// RVA: 0x44B1534 Offset: 0x44B1534 VA: 0x44B1534
	private void ProcessShopCardsInfo(List<CSCustomCardShopListRes.cardInfo> list) { }

	// RVA: 0x44B1704 Offset: 0x44B1704 VA: 0x44B1704
	private void ProcessProgressDesc(List<CustomCardProgressDesc> list) { }

	// RVA: 0x44B1998 Offset: 0x44B1998 VA: 0x44B1998
	private void SetCurrentFloor(uint floor) { }

	[IDTag(1)]
	// RVA: 0x44B1B80 Offset: 0x44B1B80 VA: 0x44B1B80
	private void ProcessProgressInfo(uint[] list) { }

	[IDTag(0)]
	// RVA: 0x44B1C1C Offset: 0x44B1C1C VA: 0x44B1C1C
	private CustomCardProgressRewardData ProcessProgressInfo(uint id) { }

	// RVA: 0x44B1E20 Offset: 0x44B1E20 VA: 0x44B1E20
	private void ProcessFloorDesc(List<CustomCardRewardDesc> list) { }

	// RVA: 0x44B2168 Offset: 0x44B2168 VA: 0x44B2168
	private int FloorDescCompareTo(CustomCardRewardDesc left, CustomCardRewardDesc right) { }

	// RVA: 0x44B21EC Offset: 0x44B21EC VA: 0x44B21EC
	public void ProcessTokenTips(uint useType) { }

	// RVA: 0x44B25A8 Offset: 0x44B25A8 VA: 0x44B25A8
	public List<BigEventTemplateTokenTips> GetTokenTips(uint useType, uint id) { }

	// RVA: 0x44B2694 Offset: 0x44B2694 VA: 0x44B2694
	public bool IsLobbyEntranceTipsNeedShow() { }

	// RVA: 0x44AC97C Offset: 0x44AC97C VA: 0x44AC97C
	public CustomCard_CardData GetCardInfo(uint id) { }

	// RVA: 0x44B2768 Offset: 0x44B2768 VA: 0x44B2768
	public uint GetCardCount(uint id) { }

	// RVA: 0x44B27D8 Offset: 0x44B27D8 VA: 0x44B27D8
	public bool GetJackpotData(out List<BaseItemInfo> normalRewards, out List<CustomCard_CardData> cardRewards) { }

	// RVA: 0x44B2BE8 Offset: 0x44B2BE8 VA: 0x44B2BE8
	public List<CustomCard_CardData> GetCurrentDisplayCards() { }

	// RVA: 0x44B2CBC Offset: 0x44B2CBC VA: 0x44B2CBC
	public CustomCardRewardDesc GetFloorDesc(uint floor) { }

	[IDTag(1)]
	// RVA: 0x44B2DA4 Offset: 0x44B2DA4 VA: 0x44B2DA4
	public List<BaseItemInfo> GetFloorReward() { }

	[IDTag(0)]
	// RVA: 0x44B2E00 Offset: 0x44B2E00 VA: 0x44B2E00
	public List<BaseItemInfo> GetFloorReward(uint floor) { }

	// RVA: 0x44B0680 Offset: 0x44B0680 VA: 0x44B0680
	public uint GetCurrentFloorCardConsume(uint card_id) { }

	// RVA: 0x44B2FC0 Offset: 0x44B2FC0 VA: 0x44B2FC0
	public List<CustomCardProgressRewardData> GetProgressRewardDatas() { }

	// RVA: 0x44B3018 Offset: 0x44B3018 VA: 0x44B3018
	public CSCustomCardReceiveListRes.receiveCardInfo GetReceiveCardInfo(uint id) { }

	// RVA: 0x44B3208 Offset: 0x44B3208 VA: 0x44B3208
	public List<CSCustomCardReleaseListRes.releaseCardInfo> GetReleaseList() { }

	// RVA: 0x44B3260 Offset: 0x44B3260 VA: 0x44B3260
	public string GetMainCloseBgCdnUrl(uint useType) { }

	// RVA: 0x44B32D0 Offset: 0x44B32D0 VA: 0x44B32D0
	public string GetWishSetupBgCdnUrl(uint useType) { }

	// RVA: 0x44B3340 Offset: 0x44B3340 VA: 0x44B3340
	public string GetGiveBtnBgCdnUrl(uint useType) { }

	// RVA: 0x44B33B0 Offset: 0x44B33B0 VA: 0x44B33B0
	public string GetGiveBtnBubbleCdnUrl(uint useType) { }

	// RVA: 0x44B3420 Offset: 0x44B3420 VA: 0x44B3420
	public string GetFloorRewardBoxCdnUrl(uint useType) { }

	// RVA: 0x44B3490 Offset: 0x44B3490 VA: 0x44B3490
	public string GetFloorRewardSmallBoxCdnUrl(uint useType) { }

	// RVA: 0x44B3500 Offset: 0x44B3500 VA: 0x44B3500
	public string GetFloorLoopRewardBoxCdnUrl(uint useType) { }

	// RVA: 0x44B3570 Offset: 0x44B3570 VA: 0x44B3570
	public string GetFloorLoopRewardSmallBoxCdnUrl(uint useType) { }

	// RVA: 0x44B35E0 Offset: 0x44B35E0 VA: 0x44B35E0
	public string GetProgressBackgroundCDNUrl(uint useType) { }

	// RVA: 0x44B3650 Offset: 0x44B3650 VA: 0x44B3650
	public string GetProgressForegroundCDNUrl(uint useType) { }

	// RVA: 0x44B36C0 Offset: 0x44B36C0 VA: 0x44B36C0
	public string GetProgressNodeBgCDNUrl(uint useType) { }

	// RVA: 0x44B3730 Offset: 0x44B3730 VA: 0x44B3730
	public string GetProgressNodeFloorBgCDNUrl(uint useType) { }

	// RVA: 0x44B37A0 Offset: 0x44B37A0 VA: 0x44B37A0
	public string GetProgressCurrentFloorBgCDNUrl(uint useType) { }

	// RVA: 0x44B3810 Offset: 0x44B3810 VA: 0x44B3810
	public string GetDrawOneBtnBgCDNUrl(uint useType) { }

	// RVA: 0x44B3880 Offset: 0x44B3880 VA: 0x44B3880
	public string GetDrawFiveBtnBgCDNUrl(uint useType) { }

	// RVA: 0x44B38F0 Offset: 0x44B38F0 VA: 0x44B38F0
	public string GetJackpotBtnBgCDNUrl(uint useType) { }

	// RVA: 0x44B3960 Offset: 0x44B3960 VA: 0x44B3960
	public string GetCommonPreviewBgCDNUrl(uint useType) { }

	// RVA: 0x44B39D0 Offset: 0x44B39D0 VA: 0x44B39D0
	public string GetJackpotPreviewMainBgCDNUrl(uint useType) { }

	// RVA: 0x44B3A40 Offset: 0x44B3A40 VA: 0x44B3A40
	public string GetJackpotPreviewTitleBgCDNUrl(uint useType) { }

	// RVA: 0x44B3AB0 Offset: 0x44B3AB0 VA: 0x44B3AB0
	public string GetJackpotPreviewCardTitleCDNUrl(uint useType) { }

	// RVA: 0x44B3B20 Offset: 0x44B3B20 VA: 0x44B3B20
	public string GetJackpotPreviewItemTitleCDNUrl(uint useType) { }

	// RVA: 0x44B3B90 Offset: 0x44B3B90 VA: 0x44B3B90
	public string GetCardExchangeWndMainBgCDNUrl(uint useType) { }

	// RVA: 0x44B3C00 Offset: 0x44B3C00 VA: 0x44B3C00
	public string GetCardExchangeWndTitleCDNUrl(uint useType) { }

	// RVA: 0x44B3C70 Offset: 0x44B3C70 VA: 0x44B3C70
	public string GetCardExchangeTabSelectedCDNUrl(uint useType) { }

	// RVA: 0x44B3CE0 Offset: 0x44B3CE0 VA: 0x44B3CE0
	public string GetCardExchangeTabUnSelectedCDNUrl(uint useType) { }

	// RVA: 0x44B3D50 Offset: 0x44B3D50 VA: 0x44B3D50
	public string GetCardListWndTitleCDNUrl(uint useType) { }

	// RVA: 0x44B3DC0 Offset: 0x44B3DC0 VA: 0x44B3DC0
	public string GetCardListWndRowBgCDNUrl(uint useType) { }

	// RVA: 0x44B3E30 Offset: 0x44B3E30 VA: 0x44B3E30
	public string GetCardListWndBtnLockCDNUrl(uint useType) { }

	// RVA: 0x44B3EA0 Offset: 0x44B3EA0 VA: 0x44B3EA0
	public string GetCardListWndBtnUnlockCDNUrl(uint useType) { }

	// RVA: 0x44B3F10 Offset: 0x44B3F10 VA: 0x44B3F10
	public string GetCardShopWndColBgCDNUrl(uint useType) { }

	// RVA: 0x44B3F80 Offset: 0x44B3F80 VA: 0x44B3F80
	public string GetCardShopWndBtnUnlockCDNUrl(uint useType) { }

	// RVA: 0x44B3FF0 Offset: 0x44B3FF0 VA: 0x44B3FF0
	public string GetNoTokenWndBgCDNUrl(uint useType) { }

	// RVA: 0x44B4060 Offset: 0x44B4060 VA: 0x44B4060
	public string GetMainCardDescBgCDNUrl(uint useType) { }

	// RVA: 0x44B40D0 Offset: 0x44B40D0 VA: 0x44B40D0
	public string GetCardProfileInfoBGCDNUrl(uint useType) { }

	// RVA: 0x44B4140 Offset: 0x44B4140 VA: 0x44B4140
	public string GetCardAddWishBGCDNUrl(uint useType) { }

	// RVA: 0x44B41B0 Offset: 0x44B41B0 VA: 0x44B41B0
	public string GetCardReceiveWndTopBGCDNUrl(uint useType) { }

	// RVA: 0x44B4220 Offset: 0x44B4220 VA: 0x44B4220
	public string GetCardReceiveWndBottomBGCDNUrl(uint useType) { }

	// RVA: 0x44B4290 Offset: 0x44B4290 VA: 0x44B4290
	public string GetWishSmallCardSelectedCDNUrl(uint useType) { }

	// RVA: 0x44B4300 Offset: 0x44B4300 VA: 0x44B4300
	public string GetWishSmallCardLabelBgCDNUrl(uint useType) { }

	// RVA: 0x44B4370 Offset: 0x44B4370 VA: 0x44B4370
	public Color GetCardFloorNeedColor(uint useType) { }

	// RVA: 0x44B4448 Offset: 0x44B4448 VA: 0x44B4448
	public UIModelBigEventTemplate.LocStrWithColor GetGiveBtnLoc(uint useType) { }

	// RVA: 0x44B4520 Offset: 0x44B4520 VA: 0x44B4520
	public UIModelBigEventTemplate.LocStrWithColor GetGiveBtnBubbleLoc(uint useType) { }

	// RVA: 0x44B45F8 Offset: 0x44B45F8 VA: 0x44B45F8
	public Color GetProgressNodeFloorLabelColor(uint useType) { }

	// RVA: 0x44B46D0 Offset: 0x44B46D0 VA: 0x44B46D0
	public Color GetProgressCurFloorLabelColor(uint useType) { }

	// RVA: 0x44B47A8 Offset: 0x44B47A8 VA: 0x44B47A8
	public UIModelBigEventTemplate.LocStrWithColor GetDrawOneBtnLabelLoc(uint useType) { }

	// RVA: 0x44B4880 Offset: 0x44B4880 VA: 0x44B4880
	public UIModelBigEventTemplate.LocStrWithColor GetDrawOneBtnFreeLabelLoc(uint useType) { }

	// RVA: 0x44B4958 Offset: 0x44B4958 VA: 0x44B4958
	public UIModelBigEventTemplate.LocStrWithColor GetDrawFiveBtnLabelLoc(uint useType) { }

	// RVA: 0x44B4A30 Offset: 0x44B4A30 VA: 0x44B4A30
	public Color GetJackpotBtnLabelColor(uint useType) { }

	// RVA: 0x44B4B08 Offset: 0x44B4B08 VA: 0x44B4B08
	public Color GetCommonPreviewCloseColor(uint useType) { }

	// RVA: 0x44B4BE0 Offset: 0x44B4BE0 VA: 0x44B4BE0
	public UIModelBigEventTemplate.LocStrWithColor GetFloorPreviewTitelLoc(uint useType) { }

	// RVA: 0x44B4CB8 Offset: 0x44B4CB8 VA: 0x44B4CB8
	public UIModelBigEventTemplate.LocStrWithColor GetCardFloorPreviewContentLoc(uint useType) { }

	// RVA: 0x44B4D90 Offset: 0x44B4D90 VA: 0x44B4D90
	public UIModelBigEventTemplate.LocStrWithColor GetProgressPreviewTitelLoc(uint useType) { }

	// RVA: 0x44B4E68 Offset: 0x44B4E68 VA: 0x44B4E68
	public UIModelBigEventTemplate.LocStrWithColor GetProgressPreviewContentLoc(uint useType) { }

	// RVA: 0x44B4F40 Offset: 0x44B4F40 VA: 0x44B4F40
	public UIModelBigEventTemplate.LocStrWithColor GetJackpotPreviewWndMainTitleColor(uint useType) { }

	// RVA: 0x44B5018 Offset: 0x44B5018 VA: 0x44B5018
	public UIModelBigEventTemplate.LocStrWithColor GetJackpotPreviewWndCardTitleColor(uint useType) { }

	// RVA: 0x44B50F0 Offset: 0x44B50F0 VA: 0x44B50F0
	public UIModelBigEventTemplate.LocStrWithColor GetJackpotPreviewWndItemTitleColor(uint useType) { }

	// RVA: 0x44B51C8 Offset: 0x44B51C8 VA: 0x44B51C8
	public UIModelBigEventTemplate.LocStrWithColor GetCardExchangeWndTitleLoc(uint useType) { }

	// RVA: 0x44B52A0 Offset: 0x44B52A0 VA: 0x44B52A0
	public Color GetCardExchangeTabSelectedColor(uint useType) { }

	// RVA: 0x44B5378 Offset: 0x44B5378 VA: 0x44B5378
	public Color GetCardExchangeTabUnSelectedColor(uint useType) { }

	// RVA: 0x44B5450 Offset: 0x44B5450 VA: 0x44B5450
	public string GetCardReceiveChatLoc(uint useType) { }

	// RVA: 0x44B5528 Offset: 0x44B5528 VA: 0x44B5528
	public string GetNoTokenWndTitleDescLoc(uint useType) { }

	// RVA: 0x44B5600 Offset: 0x44B5600 VA: 0x44B5600
	public string GetCardWishSettingLimitLoc(uint useType) { }

	// RVA: 0x44B56D4 Offset: 0x44B56D4 VA: 0x44B56D4
	public string GetCardWishSettingCancelLoc(uint useType) { }

	// RVA: 0x44B57AC Offset: 0x44B57AC VA: 0x44B57AC
	public string GetCardCardNotEnouchLoc(uint useType) { }

	// RVA: 0x44AF8D4 Offset: 0x44AF8D4 VA: 0x44AF8D4
	public string GetCardGiveLimitLoc(uint useType) { }

	// RVA: 0x44B5884 Offset: 0x44B5884 VA: 0x44B5884
	public string GetCardGiveSuccessLoc(uint useType) { }

	// RVA: 0x44B595C Offset: 0x44B595C VA: 0x44B595C
	public string GetCardGiveSuccessNotShopLoc(uint useType) { }

	// RVA: 0x44B5A34 Offset: 0x44B5A34 VA: 0x44B5A34
	public UIModelBigEventTemplate.LocStrWithColor GetCardExchangeWndWishCardGiveLoc(uint useType) { }

	// RVA: 0x44B5B0C Offset: 0x44B5B0C VA: 0x44B5B0C
	public UIModelBigEventTemplate.LocStrWithColor GetCardAddWishLoc(uint useType) { }

	// RVA: 0x44B5BE4 Offset: 0x44B5BE4 VA: 0x44B5BE4
	public UIModelBigEventTemplate.LocStrWithColor GetSelectWishCardTitleLoc(uint useType) { }

	// RVA: 0x44B5CBC Offset: 0x44B5CBC VA: 0x44B5CBC
	public UIModelBigEventTemplate.LocStrWithColor GetWishCardCountLoc(uint useType, uint count) { }

	// RVA: 0x44B5E1C Offset: 0x44B5E1C VA: 0x44B5E1C
	public UIModelBigEventTemplate.LocStrWithColor GetCardProfileInfoTitleLoc(uint useType) { }

	// RVA: 0x44B5EF4 Offset: 0x44B5EF4 VA: 0x44B5EF4
	public UIModelBigEventTemplate.LocStrWithColor GetCardGiveRecordLocLoc(uint useType, uint count) { }

	// RVA: 0x44B6054 Offset: 0x44B6054 VA: 0x44B6054
	private bool GetResult(string str) { }

	// RVA: 0x44B6104 Offset: 0x44B6104 VA: 0x44B6104
	public ResourceID GetFloorRewardBoxVFX(uint useType) { }

	// RVA: 0x44B62E8 Offset: 0x44B62E8 VA: 0x44B62E8
	public ResourceID GetFloorRewardSmallBoxVFX(uint useType) { }

	// RVA: 0x44B64CC Offset: 0x44B64CC VA: 0x44B64CC
	public ResourceID GetFloorRewardStageVFX(uint useType) { }

	// RVA: 0x44B66B0 Offset: 0x44B66B0 VA: 0x44B66B0
	public ResourceID GetFloorRewardBoxAppearVFX(uint useType) { }

	// RVA: 0x44B6894 Offset: 0x44B6894 VA: 0x44B6894
	public ResourceID GetFloorLoopRewardBoxAppearVFX(uint useType) { }

	// RVA: 0x44B6A78 Offset: 0x44B6A78 VA: 0x44B6A78
	public ResourceID GetFloorProgressVFX(uint useType) { }

	// RVA: 0x44B6C5C Offset: 0x44B6C5C VA: 0x44B6C5C
	public ResourceID GetCardAppearEffectVFX(uint useType) { }

	// RVA: 0x44B6E40 Offset: 0x44B6E40 VA: 0x44B6E40
	public ResourceID GetCardCombineEffectVFX(uint useType) { }

	// RVA: 0x44B7024 Offset: 0x44B7024 VA: 0x44B7024
	public ResourceID GetCardCombineSound(uint useType) { }

	// RVA: 0x44B7208 Offset: 0x44B7208 VA: 0x44B7208
	public ResourceID GetCardGiveBtnEffectVFX(uint useType) { }

	// RVA: 0x44B73EC Offset: 0x44B73EC VA: 0x44B73EC
	public ResourceID GetDrawOneBtnEffectVFX(uint useType) { }

	// RVA: 0x44B75D0 Offset: 0x44B75D0 VA: 0x44B75D0
	public ResourceID GetDrawFiveBtnEffectVFX(uint useType) { }

	// RVA: 0x44B77B4 Offset: 0x44B77B4 VA: 0x44B77B4
	public ResourceID GetCardMainStageLightEffectVFX(uint useType) { }

	// RVA: 0x44B7998 Offset: 0x44B7998 VA: 0x44B7998
	public ResourceID GetFloorFlyEffectVFX(uint useType) { }

	// RVA: 0x44B7B7C Offset: 0x44B7B7C VA: 0x44B7B7C
	public ResourceID GetFloorFlySound(uint useType) { }

	// RVA: 0x44B7D60 Offset: 0x44B7D60 VA: 0x44B7D60
	public ResourceID GetCardAddWishVFX(uint useType) { }

	// RVA: 0x44B7F44 Offset: 0x44B7F44 VA: 0x44B7F44
	public void ShowGoposPopupWindow(Type type) { }

	// RVA: 0x44B8270 Offset: 0x44B8270 VA: 0x44B8270
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44B83F8 Offset: 0x44B83F8 VA: 0x44B83F8
	private void <RequestCustomCardSetting>b__132_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8540 Offset: 0x44B8540 VA: 0x44B8540
	private void <RequestCustomCardMainInfo>b__133_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B86D8 Offset: 0x44B86D8 VA: 0x44B86D8
	private void <RequestCustomCardDraw>b__134_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B88D8 Offset: 0x44B88D8 VA: 0x44B88D8
	private void <RequestFloorReward>b__135_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8ABC Offset: 0x44B8ABC VA: 0x44B8ABC
	private void <RequestProgressReward>b__138_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8C4C Offset: 0x44B8C4C VA: 0x44B8C4C
	private void <RequestReleaseList>b__139_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8D6C Offset: 0x44B8D6C VA: 0x44B8D6C
	private void <RequestReceiveList>b__141_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8E8C Offset: 0x44B8E8C VA: 0x44B8E8C
	private void <RequestShopList>b__143_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B8F6C Offset: 0x44B8F6C VA: 0x44B8F6C
	private void <RequestPurchageCard>b__144_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44B9214 Offset: 0x44B9214 VA: 0x44B9214
	private void <RequestJackpotData>b__145_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x44B92F8 Offset: 0x44B92F8 VA: 0x44B92F8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x44B9300 Offset: 0x44B9300 VA: 0x44B9300
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x44B9308 Offset: 0x44B9308 VA: 0x44B9308
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CardWishData // TypeDefIndex: 24701
{

	// Fields
	[CompilerGenerated]
	private uint <id>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <index>k__BackingField; // 0x14

	// Properties
	public uint id { get; set; }
	public int index { get; set; }
	public bool Null { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44B9310 Offset: 0x44B9310 VA: 0x44B9310
	public uint get_id() { }

	[CompilerGenerated]
	// RVA: 0x44B9318 Offset: 0x44B9318 VA: 0x44B9318
	private void set_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44B9320 Offset: 0x44B9320 VA: 0x44B9320
	public int get_index() { }

	[CompilerGenerated]
	// RVA: 0x44B9328 Offset: 0x44B9328 VA: 0x44B9328
	private void set_index(int value) { }

	// RVA: 0x44B13AC Offset: 0x44B13AC VA: 0x44B13AC
	public bool get_Null() { }

	// RVA: 0x44ADF30 Offset: 0x44ADF30 VA: 0x44ADF30
	public void Clear() { }

	// RVA: 0x44B0EA0 Offset: 0x44B0EA0 VA: 0x44B0EA0
	public void SetWish(uint id, int index) { }

	// RVA: 0x44B9330 Offset: 0x44B9330 VA: 0x44B9330
	public static int CompareTo(UIModelBigEvent_CustomCard.CardWishData left, UIModelBigEvent_CustomCard.CardWishData right) { }

	// RVA: 0x44ADF28 Offset: 0x44ADF28 VA: 0x44ADF28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24702
{

	// Fields
	public static readonly UIModelBigEvent_CustomCard.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__142_1; // 0x8
	public static Converter<AwardDesc, BaseItemInfo> <>9__169_0; // 0x10

	// Methods

	// RVA: 0x44B954C Offset: 0x44B954C VA: 0x44B954C
	private static void .cctor() { }

	// RVA: 0x44B95B0 Offset: 0x44B95B0 VA: 0x44B95B0
	public void .ctor() { }

	// RVA: 0x44B95B8 Offset: 0x44B95B8 VA: 0x44B95B8
	internal CommonRewardItemInfo <RequestReceiveCard>b__142_1(BaseItemInfo item) { }

	// RVA: 0x44B95C4 Offset: 0x44B95C4 VA: 0x44B95C4
	internal BaseItemInfo <GetFloorReward>b__169_0(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 24703
{

	// Fields
	public UIModelBigEvent_CustomCard <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44B964C Offset: 0x44B964C VA: 0x44B964C
	public void .ctor() { }

	// RVA: 0x44B9654 Offset: 0x44B9654 VA: 0x44B9654
	internal void <RequestSetCardWish>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass137_0 // TypeDefIndex: 24704
{

	// Fields
	public UIModelBigEvent_CustomCard <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44B9928 Offset: 0x44B9928 VA: 0x44B9928
	public void .ctor() { }

	// RVA: 0x44B9930 Offset: 0x44B9930 VA: 0x44B9930
	internal void <RequestCancelCardWish>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass140_0 // TypeDefIndex: 24705
{

	// Fields
	public UIModelBigEvent_CustomCard <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44B9C00 Offset: 0x44B9C00 VA: 0x44B9C00
	public void .ctor() { }

	// RVA: 0x44B9C08 Offset: 0x44B9C08 VA: 0x44B9C08
	internal void <RequestGiveCard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 24706
{

	// Fields
	public UIModelBigEvent_CustomCard <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44B9F3C Offset: 0x44B9F3C VA: 0x44B9F3C
	public void .ctor() { }

	// RVA: 0x44B9F44 Offset: 0x44B9F44 VA: 0x44B9F44
	internal void <RequestReceiveCard>b__0(HttpErrorCode errorCode, object res) { }
}
