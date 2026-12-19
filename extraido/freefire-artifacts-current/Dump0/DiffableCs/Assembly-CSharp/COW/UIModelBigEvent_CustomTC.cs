// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_CustomTC : UIBaseModel // TypeDefIndex: 24711
{

	// Fields
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x20
	public const int PuzzleWight = 930;
	public const int PuzzleHight = 484;
	public const uint CirculateBoxId = 0;
	private const string ModelBigEvent_CustomTC_Animation = "ModelBigEventCustomTCAnimation{0}";
	private const string ModelBigEvent_CustomTC_AnimationFirstIn = "ModelBigEvent_CustomTC_AnimationFirstIn{0}";
	public const string GuideDecipherKey = "CustomTC_Guide_Decipher";
	public const string GuideMissionKey = "CustomTC_Guide_Mission";
	public const string GuideTutorialKey = "CustomTC_Guide_Tutorial";
	[CompilerGenerated]
	private uint <CustomEventId>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <CurrentPiece>k__BackingField; // 0x2C
	[CompilerGenerated]
	private uint <CurrentProgress>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <MaxProgress>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <AnimationSwitch>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <MaxPieceId>k__BackingField; // 0x3C
	[CompilerGenerated]
	private uint <PieceRow>k__BackingField; // 0x40
	[CompilerGenerated]
	private uint <PieceCloumn>k__BackingField; // 0x44
	[CompilerGenerated]
	private uint <FreeCount>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <GuildDeipherShow>k__BackingField; // 0x4C
	[CompilerGenerated]
	private bool <GuildMissionShow>k__BackingField; // 0x4D
	[CompilerGenerated]
	private bool <HasCustomTCInfo>k__BackingField; // 0x4E
	private bool m_HasCustomTCRedRequest; // 0x4F
	private bool m_HasServerCustomTCRed; // 0x50
	private uint m_CurrentUseType; // 0x54
	[CompilerGenerated]
	private CustomTCConstantDesc <Constant>k__BackingField; // 0x58
	private Dictionary<uint, CustomTCPieceInfo> m_PieceDict; // 0x60
	private List<CSCustomTCMainRes.RewardInfo> m_UnreceiveRewards; // 0x68
	[CompilerGenerated]
	private bool <IsDecoding>k__BackingField; // 0x70
	public const int PropID_CustomTCInfoRefresh = 2;
	public const int PropID_CustomTCDecode = 4;
	public const int PropID_CustomTCRewardRefresh = 8;
	public const int PropID_CustomTCRedRefresh = 16;

	// Properties
	public uint CustomEventId { get; set; }
	public uint CurrentPiece { get; set; }
	public uint CurrentProgress { get; set; }
	public uint MaxProgress { get; set; }
	public bool AnimationSwitch { get; set; }
	public uint MaxPieceId { get; set; }
	public uint PieceRow { get; set; }
	public uint PieceCloumn { get; set; }
	public uint FreeCount { get; set; }
	public bool GuildDeipherShow { get; set; }
	public bool GuildMissionShow { get; set; }
	public bool HasCustomTCInfo { get; set; }
	public CustomTCConstantDesc Constant { get; set; }
	public Dictionary<uint, CustomTCPieceInfo> PiecesDict { get; }
	public List<CSCustomTCMainRes.RewardInfo> UnclaimedRewards { get; }
	public bool IsDecoding { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44BAF80 Offset: 0x44BAF80 VA: 0x44BAF80
	public uint get_CustomEventId() { }

	[CompilerGenerated]
	// RVA: 0x44BAF88 Offset: 0x44BAF88 VA: 0x44BAF88
	private void set_CustomEventId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAF90 Offset: 0x44BAF90 VA: 0x44BAF90
	public uint get_CurrentPiece() { }

	[CompilerGenerated]
	// RVA: 0x44BAF98 Offset: 0x44BAF98 VA: 0x44BAF98
	private void set_CurrentPiece(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFA0 Offset: 0x44BAFA0 VA: 0x44BAFA0
	public uint get_CurrentProgress() { }

	[CompilerGenerated]
	// RVA: 0x44BAFA8 Offset: 0x44BAFA8 VA: 0x44BAFA8
	private void set_CurrentProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFB0 Offset: 0x44BAFB0 VA: 0x44BAFB0
	public uint get_MaxProgress() { }

	[CompilerGenerated]
	// RVA: 0x44BAFB8 Offset: 0x44BAFB8 VA: 0x44BAFB8
	private void set_MaxProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFC0 Offset: 0x44BAFC0 VA: 0x44BAFC0
	public bool get_AnimationSwitch() { }

	[CompilerGenerated]
	// RVA: 0x44BAFC8 Offset: 0x44BAFC8 VA: 0x44BAFC8
	private void set_AnimationSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFD0 Offset: 0x44BAFD0 VA: 0x44BAFD0
	public uint get_MaxPieceId() { }

	[CompilerGenerated]
	// RVA: 0x44BAFD8 Offset: 0x44BAFD8 VA: 0x44BAFD8
	private void set_MaxPieceId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFE0 Offset: 0x44BAFE0 VA: 0x44BAFE0
	public uint get_PieceRow() { }

	[CompilerGenerated]
	// RVA: 0x44BAFE8 Offset: 0x44BAFE8 VA: 0x44BAFE8
	private void set_PieceRow(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BAFF0 Offset: 0x44BAFF0 VA: 0x44BAFF0
	public uint get_PieceCloumn() { }

	[CompilerGenerated]
	// RVA: 0x44BAFF8 Offset: 0x44BAFF8 VA: 0x44BAFF8
	private void set_PieceCloumn(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BB000 Offset: 0x44BB000 VA: 0x44BB000
	public uint get_FreeCount() { }

	[CompilerGenerated]
	// RVA: 0x44BB008 Offset: 0x44BB008 VA: 0x44BB008
	private void set_FreeCount(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BB010 Offset: 0x44BB010 VA: 0x44BB010
	public bool get_GuildDeipherShow() { }

	[CompilerGenerated]
	// RVA: 0x44BB018 Offset: 0x44BB018 VA: 0x44BB018
	public void set_GuildDeipherShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44BB020 Offset: 0x44BB020 VA: 0x44BB020
	public bool get_GuildMissionShow() { }

	[CompilerGenerated]
	// RVA: 0x44BB028 Offset: 0x44BB028 VA: 0x44BB028
	public void set_GuildMissionShow(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44BB030 Offset: 0x44BB030 VA: 0x44BB030
	public bool get_HasCustomTCInfo() { }

	[CompilerGenerated]
	// RVA: 0x44BB038 Offset: 0x44BB038 VA: 0x44BB038
	public void set_HasCustomTCInfo(bool value) { }

	[CompilerGenerated]
	// RVA: 0x44BB040 Offset: 0x44BB040 VA: 0x44BB040
	public CustomTCConstantDesc get_Constant() { }

	[CompilerGenerated]
	// RVA: 0x44BB048 Offset: 0x44BB048 VA: 0x44BB048
	private void set_Constant(CustomTCConstantDesc value) { }

	// RVA: 0x44BB050 Offset: 0x44BB050 VA: 0x44BB050
	public Dictionary<uint, CustomTCPieceInfo> get_PiecesDict() { }

	// RVA: 0x44BACC0 Offset: 0x44BACC0 VA: 0x44BACC0
	public List<CSCustomTCMainRes.RewardInfo> get_UnclaimedRewards() { }

	[CompilerGenerated]
	// RVA: 0x44BB0A8 Offset: 0x44BB0A8 VA: 0x44BB0A8
	public bool get_IsDecoding() { }

	[CompilerGenerated]
	// RVA: 0x44BB0B0 Offset: 0x44BB0B0 VA: 0x44BB0B0
	private void set_IsDecoding(bool value) { }

	// RVA: 0x44BB0B8 Offset: 0x44BB0B8 VA: 0x44BB0B8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44BB118 Offset: 0x44BB118 VA: 0x44BB118 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x44BB258 Offset: 0x44BB258 VA: 0x44BB258 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44BB2D0 Offset: 0x44BB2D0 VA: 0x44BB2D0 Slot: 4
	public override void Init() { }

	// RVA: 0x44BB190 Offset: 0x44BB190 VA: 0x44BB190
	private void ClearCachedData() { }

	// RVA: 0x44BB39C Offset: 0x44BB39C VA: 0x44BB39C
	public bool HasTutorialTips() { }

	// RVA: 0x44BB5E4 Offset: 0x44BB5E4 VA: 0x44BB5E4
	public void SetTutorialTips() { }

	// RVA: 0x44BB6F0 Offset: 0x44BB6F0 VA: 0x44BB6F0
	public void RequestCustomTCInfos(uint useType) { }

	// RVA: 0x44BB930 Offset: 0x44BB930 VA: 0x44BB930
	public void RequestDecodeCustomTCPiece(uint useType) { }

	// RVA: 0x44BBF30 Offset: 0x44BBF30 VA: 0x44BBF30
	public void RequestCustomTCReward(uint piece) { }

	// RVA: 0x44BC16C Offset: 0x44BC16C VA: 0x44BC16C
	public void RequestCustomTCRedPoint(uint useType) { }

	// RVA: 0x44BBDF4 Offset: 0x44BBDF4 VA: 0x44BBDF4
	public bool TokenEnoughDecodePiece(uint useType) { }

	// RVA: 0x44BC4A4 Offset: 0x44BC4A4 VA: 0x44BC4A4
	public bool IsLobbyEntranceTipsNeedShow(uint useType, out bool showRewardTips) { }

	// RVA: 0x44BC700 Offset: 0x44BC700 VA: 0x44BC700
	public bool NeedShowOpenAnimation() { }

	// RVA: 0x44BC820 Offset: 0x44BC820 VA: 0x44BC820
	public void SetBigEventAnimationOpen() { }

	// RVA: 0x44BC92C Offset: 0x44BC92C VA: 0x44BC92C
	public bool NeedShowFirstAnimationIn() { }

	// RVA: 0x44BCA38 Offset: 0x44BCA38 VA: 0x44BCA38
	public void SetBigEventAnimationFirstInOpen() { }

	// RVA: 0x44BCB44 Offset: 0x44BCB44 VA: 0x44BCB44
	public bool IsPuzzleMaskOpen() { }

	// RVA: 0x44BC580 Offset: 0x44BC580 VA: 0x44BC580
	public bool HasUnreceivedReward() { }

	// RVA: 0x44BCCF0 Offset: 0x44BCCF0 VA: 0x44BCCF0
	public uint GetCurrentPieceConsume() { }

	// RVA: 0x44BCDD4 Offset: 0x44BCDD4 VA: 0x44BCDD4
	private void AddUnclaimedRewards(uint pieceId, uint rewardAmount) { }

	// RVA: 0x44BD060 Offset: 0x44BD060 VA: 0x44BD060
	private void RemoveUnclaimedRewards(uint pieceId) { }

	// RVA: 0x44BD178 Offset: 0x44BD178 VA: 0x44BD178
	public CSCustomTCMainRes.RewardInfo GetUnclaimedRewards(uint pieceId) { }

	// RVA: 0x44BD328 Offset: 0x44BD328 VA: 0x44BD328
	public BaseItemInfo GetRepeatRewardBaseItemInfo() { }

	// RVA: 0x44BC3B0 Offset: 0x44BC3B0 VA: 0x44BC3B0
	public CustomTCPieceInfo GetPieceDesc(uint pieceId) { }

	// RVA: 0x44BD4B4 Offset: 0x44BD4B4 VA: 0x44BD4B4
	public string GetNoTokenWndBgCDNUrl(uint useType) { }

	// RVA: 0x44BD524 Offset: 0x44BD524 VA: 0x44BD524
	public string GetMainCloseBgCdnUrl(uint useType) { }

	// RVA: 0x44BD594 Offset: 0x44BD594 VA: 0x44BD594
	public string GetTCTextureCdnUrl(uint useType) { }

	// RVA: 0x44BD604 Offset: 0x44BD604 VA: 0x44BD604
	public string GetTCShareImageCdnUrl(uint useType) { }

	// RVA: 0x44BD674 Offset: 0x44BD674 VA: 0x44BD674
	public string GeTCTextureMaskCdnCdnUrl(uint useType) { }

	// RVA: 0x44BD6E4 Offset: 0x44BD6E4 VA: 0x44BD6E4
	public string GeTCTextureMaskLineUrl(uint useType) { }

	// RVA: 0x44BD754 Offset: 0x44BD754 VA: 0x44BD754
	public string GeTCTextureMaskFrameUrl(uint useType) { }

	// RVA: 0x44BD7C4 Offset: 0x44BD7C4 VA: 0x44BD7C4
	public string GetTCRewardPreviewBtnCdnUrl(uint useType) { }

	// RVA: 0x44BD834 Offset: 0x44BD834 VA: 0x44BD834
	public string GetTCDecipherBtnCdnUrl(uint useType) { }

	// RVA: 0x44BD8A4 Offset: 0x44BD8A4 VA: 0x44BD8A4
	public string GetTCShareBtnCdnUrl(uint useType) { }

	// RVA: 0x44BD914 Offset: 0x44BD914 VA: 0x44BD914
	public string GetTCShareRewardCdnUrl(uint useType) { }

	// RVA: 0x44BD984 Offset: 0x44BD984 VA: 0x44BD984
	public string GetTCCirculateBoxBgCdnUrl(uint useType) { }

	// RVA: 0x44BD9F4 Offset: 0x44BD9F4 VA: 0x44BD9F4
	public string GetTCCirculateBoxItemCdnUrl(uint useType) { }

	// RVA: 0x44BDA64 Offset: 0x44BDA64 VA: 0x44BDA64
	public string GetTCCirculateBoxProgressCdnUrl(uint useType) { }

	// RVA: 0x44BDAD4 Offset: 0x44BDAD4 VA: 0x44BDAD4
	public string GetTCCirculateBoxTipsBgUrl(uint useType) { }

	// RVA: 0x44BDB44 Offset: 0x44BDB44 VA: 0x44BDB44
	public string GetTCCirculateBoxRedCdnUrl(uint useType) { }

	// RVA: 0x44BDBB4 Offset: 0x44BDBB4 VA: 0x44BDBB4
	public string GetTCDecodingProgressBgUrl(uint useType) { }

	// RVA: 0x44BDC24 Offset: 0x44BDC24 VA: 0x44BDC24
	public string GetTCDecodingProgressBg2Url(uint useType) { }

	// RVA: 0x44BDC94 Offset: 0x44BDC94 VA: 0x44BDC94
	public string GetTCPieceRewardSelectedCdnUrl(uint useType) { }

	// RVA: 0x44BDD04 Offset: 0x44BDD04 VA: 0x44BDD04
	public string GetTCRewardPreviewBgUrl(uint useType) { }

	// RVA: 0x44BDD74 Offset: 0x44BDD74 VA: 0x44BDD74
	public string GetTCRewardsOverviewBgUrl(uint useType) { }

	// RVA: 0x44BDDE4 Offset: 0x44BDDE4 VA: 0x44BDDE4
	public string GetTCRewardsOverviewListBgUrl(uint useType) { }

	// RVA: 0x44BDE54 Offset: 0x44BDE54 VA: 0x44BDE54
	public string GetTCDecodingProgressTipsUrl(uint useType) { }

	// RVA: 0x44BDEC4 Offset: 0x44BDEC4 VA: 0x44BDEC4
	public string GetTCDecipheringAnimationBgUrl(uint useType) { }

	// RVA: 0x44BDF34 Offset: 0x44BDF34 VA: 0x44BDF34
	public string GetTCDecipheringAnimationTipsBgUrl(uint useType) { }

	// RVA: 0x44BDFA4 Offset: 0x44BDFA4 VA: 0x44BDFA4
	public string GetTCDecipheringAnimationCancelBtnUrl(uint useType) { }

	// RVA: 0x44BE014 Offset: 0x44BE014 VA: 0x44BE014
	public string GetTCPerfectDecipheringBgUrl(uint useType) { }

	// RVA: 0x44BE084 Offset: 0x44BE084 VA: 0x44BE084
	public string GetTCStartAnimationPrintBgUrl(uint useType) { }

	// RVA: 0x44BE0F4 Offset: 0x44BE0F4 VA: 0x44BE0F4
	public string GetTCStartAnimationPrintUrl(uint useType) { }

	// RVA: 0x44BE164 Offset: 0x44BE164 VA: 0x44BE164
	public string GetTCStartSuccessBgUrl(uint useType) { }

	// RVA: 0x44BE1D4 Offset: 0x44BE1D4 VA: 0x44BE1D4
	public string GetTCTeachingBubbleBgUrl(uint useType) { }

	// RVA: 0x44BE244 Offset: 0x44BE244 VA: 0x44BE244
	public Color GetCommonPreviewCloseColor(uint useType) { }

	// RVA: 0x44BE31C Offset: 0x44BE31C VA: 0x44BE31C
	public Color GetTCDecodingProgressLocColour(uint useType) { }

	// RVA: 0x44BE3F4 Offset: 0x44BE3F4 VA: 0x44BE3F4
	public Color GetTCDecodingProgressLocColour2(uint useType) { }

	// RVA: 0x44BE4CC Offset: 0x44BE4CC VA: 0x44BE4CC
	public Color GetTCDecipheringAnimationNumColor(uint useType) { }

	// RVA: 0x44BE5A4 Offset: 0x44BE5A4 VA: 0x44BE5A4
	public UIModelBigEventTemplate.LocStrWithColor GetNoTokenWndTitleDescLoc(uint useType) { }

	// RVA: 0x44BE67C Offset: 0x44BE67C VA: 0x44BE67C
	public UIModelBigEventTemplate.LocStrWithColor GetTCRewardsOverviewBgTitleLoc(uint useType) { }

	// RVA: 0x44BE754 Offset: 0x44BE754 VA: 0x44BE754
	public UIModelBigEventTemplate.LocStrWithColor GetTCRewardsOverviewListBgTitleLoc(uint useType) { }

	// RVA: 0x44BE82C Offset: 0x44BE82C VA: 0x44BE82C
	public UIModelBigEventTemplate.LocStrWithColor GetTCRewardPreviewBgTitleLoc(uint useType) { }

	// RVA: 0x44BE904 Offset: 0x44BE904 VA: 0x44BE904
	public UIModelBigEventTemplate.LocStrWithColor GetTCRewardPreviewBgDesLoc(uint useType) { }

	// RVA: 0x44BE9DC Offset: 0x44BE9DC VA: 0x44BE9DC
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecipherBtnLoc(uint useType) { }

	// RVA: 0x44BEAB4 Offset: 0x44BEAB4 VA: 0x44BEAB4
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecipherBtnFreeLoc(uint useType) { }

	// RVA: 0x44BEB8C Offset: 0x44BEB8C VA: 0x44BEB8C
	public UIModelBigEventTemplate.LocStrWithColor GetTCRewardPreviewBtnLoc(uint useType) { }

	// RVA: 0x44BEC64 Offset: 0x44BEC64 VA: 0x44BEC64
	public UIModelBigEventTemplate.LocStrWithColor GetTCCirculateBoxLoc(uint useType) { }

	// RVA: 0x44BED3C Offset: 0x44BED3C VA: 0x44BED3C
	public UIModelBigEventTemplate.LocStrWithColor TCCirculateBoxTipsLoc(uint useType) { }

	// RVA: 0x44BEE14 Offset: 0x44BEE14 VA: 0x44BEE14
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecodingProgressTipsTitleLoc(uint useType) { }

	// RVA: 0x44BEEEC Offset: 0x44BEEEC VA: 0x44BEEEC
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecodingProgressTipsDesLoc(uint useType) { }

	// RVA: 0x44BEFC4 Offset: 0x44BEFC4 VA: 0x44BEFC4
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecipheringAnimationTipsTitleLoc(uint useType) { }

	// RVA: 0x44BF09C Offset: 0x44BF09C VA: 0x44BF09C
	public UIModelBigEventTemplate.LocStrWithColor GetTCDecipheringAnimationCancelLoc(uint useType) { }

	// RVA: 0x44BF174 Offset: 0x44BF174 VA: 0x44BF174
	public UIModelBigEventTemplate.LocStrWithColor GetTCPerfectDecipheringLoc(uint useType) { }

	// RVA: 0x44BF24C Offset: 0x44BF24C VA: 0x44BF24C
	public UIModelBigEventTemplate.LocStrWithColor GetTCStartSuccessLoc(uint useType) { }

	// RVA: 0x44BF324 Offset: 0x44BF324 VA: 0x44BF324
	public UIModelBigEventTemplate.LocStrWithColor GetTCStartAnimationPrintLoc(uint useType) { }

	// RVA: 0x44BF3FC Offset: 0x44BF3FC VA: 0x44BF3FC
	public UIModelBigEventTemplate.LocStrWithColor GetTCTeachingBubbleLoc() { }

	// RVA: 0x44BF4C4 Offset: 0x44BF4C4 VA: 0x44BF4C4
	private bool GetResult(string str) { }

	// RVA: 0x44BF574 Offset: 0x44BF574 VA: 0x44BF574
	public bool ResetTempleVFXObject(GameObject vfxObj) { }

	// RVA: 0x44BF768 Offset: 0x44BF768 VA: 0x44BF768
	public ResourceID GetCirculateBoxVFX(uint useType) { }

	// RVA: 0x44BF94C Offset: 0x44BF94C VA: 0x44BF94C
	public ResourceID GetCirculateBoxRewardVFX(uint useType) { }

	// RVA: 0x44BFB30 Offset: 0x44BFB30 VA: 0x44BFB30
	public ResourceID GetTCDecipheringAnimationSuccessUIFX(uint useType) { }

	// RVA: 0x44BFD14 Offset: 0x44BFD14 VA: 0x44BFD14
	public ResourceID GetTCDecipheringAnimationUIFX(uint useType) { }

	// RVA: 0x44BFEF8 Offset: 0x44BFEF8 VA: 0x44BFEF8
	public ResourceID GetTCStartAnimationPrintUIFX(uint useType) { }

	// RVA: 0x44C00DC Offset: 0x44C00DC VA: 0x44C00DC
	public ResourceID GetTCStartSuccessUIFX(uint useType) { }

	// RVA: 0x44C02C0 Offset: 0x44C02C0 VA: 0x44C02C0
	public ResourceID GetTCStartOpenUIFX(uint useType) { }

	// RVA: 0x44C04A4 Offset: 0x44C04A4 VA: 0x44C04A4
	public ResourceID GetTCRewardPreviewUIFX(uint useType) { }

	// RVA: 0x44C0688 Offset: 0x44C0688 VA: 0x44C0688
	public ResourceID GetTCMainAnimationInUIFX(uint useType) { }

	// RVA: 0x44C08DC Offset: 0x44C08DC VA: 0x44C08DC
	public ResourceID GetTCMainAnimationFirstInUIFX(uint useType) { }

	// RVA: 0x44C0AC0 Offset: 0x44C0AC0 VA: 0x44C0AC0
	public ResourceID GetDecodingProgressUIFX(uint useType) { }

	// RVA: 0x44C0CA4 Offset: 0x44C0CA4 VA: 0x44C0CA4
	public ResourceID GetTCPieceTransitionUIFX(uint useType) { }

	// RVA: 0x44C0E88 Offset: 0x44C0E88 VA: 0x44C0E88
	public ResourceID GetTCMainBGUIFX(uint useType) { }

	// RVA: 0x44C106C Offset: 0x44C106C VA: 0x44C106C
	public ResourceID GetTCDecipherInSound(uint useType) { }

	// RVA: 0x44C1250 Offset: 0x44C1250 VA: 0x44C1250
	public ResourceID GetTCDecipherPerfectSound(uint useType) { }

	// RVA: 0x44C1434 Offset: 0x44C1434 VA: 0x44C1434
	public ResourceID GetTCDecipherSound(uint useType) { }

	// RVA: 0x44C1618 Offset: 0x44C1618 VA: 0x44C1618
	public ResourceID GetTCDecipherSuccessSound(uint useType) { }

	// RVA: 0x44C17FC Offset: 0x44C17FC VA: 0x44C17FC
	public ResourceID GetTCOpenInSound(uint useType) { }

	// RVA: 0x44C19E0 Offset: 0x44C19E0 VA: 0x44C19E0
	public ResourceID GetTCOpenSuccessSound(uint useType) { }

	// RVA: 0x44C1BC4 Offset: 0x44C1BC4 VA: 0x44C1BC4
	public ResourceID GetTCPieceUnlockSound(uint useType) { }

	// RVA: 0x44C1DA8 Offset: 0x44C1DA8 VA: 0x44C1DA8
	public ResourceID GetTCPieceProgressSound(uint useType) { }

	// RVA: 0x44C1F8C Offset: 0x44C1F8C VA: 0x44C1F8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44C206C Offset: 0x44C206C VA: 0x44C206C
	private void <RequestCustomTCInfos>b__85_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44C25E8 Offset: 0x44C25E8 VA: 0x44C25E8
	private void <RequestDecodeCustomTCPiece>b__86_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x44C2884 Offset: 0x44C2884 VA: 0x44C2884
	private void <RequestCustomTCRedPoint>b__88_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x44C297C Offset: 0x44C297C VA: 0x44C297C
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x44C2984 Offset: 0x44C2984 VA: 0x44C2984
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x44C298C Offset: 0x44C298C VA: 0x44C298C
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 24710
{

	// Fields
	public UIModelBigEvent_CustomTC <>4__this; // 0x10
	public uint piece; // 0x18

	// Methods

	// RVA: 0x44BC164 Offset: 0x44BC164 VA: 0x44BC164
	public void .ctor() { }

	// RVA: 0x44C2994 Offset: 0x44C2994 VA: 0x44C2994
	internal void <RequestCustomTCReward>b__0(HttpErrorCode errorCode, object res) { }
}
