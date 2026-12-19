// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultItemBaseController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17881
{

	// Fields
	protected List<int> m_InfoTypeList; // 0xC8
	protected int[] m_InfoTypeForUGC; // 0xD0
	protected TeammateStats m_TeammateStats; // 0xD8
	protected TeamTotalStats m_TeamTotalStats; // 0xE0
	protected MatchStats m_MatchStats; // 0x100
	[CompilerGenerated]
	private MatchStats <LiveMaskMatchStats>k__BackingField; // 0x108
	protected MatchIncome m_MatchIncome; // 0x110
	private bool m_ShowVisitorToHideLike; // 0x118
	protected List<uint> m_ShowAttributes; // 0x120
	private Action<List<uint>> m_ShowAttributeAction; // 0x128
	protected List<IngameFeedbackData> m_IngameFeedbackDataList; // 0x130
	protected List<GameObject> m_BadgeGameObjects; // 0x138
	[CompilerGenerated]
	private ulong <TargetAccountID>k__BackingField; // 0x140
	protected string LockRegion; // 0x148
	private HMGPJFPFGNN m_TargetPlayerID; // 0x150
	private string m_TargetName; // 0x168
	private uint m_HeadPic; // 0x170
	private ulong m_MatchID; // 0x178
	private uint m_GroupMode; // 0x180
	private uint m_GameMode; // 0x184
	private uint m_MatchMode; // 0x188
	protected EMatchResultPageType m_PageType; // 0x18C
	protected bool m_HasBanner; // 0x190
	public Func<ulong, ExtraPlayerDataForMatchResult> GetExtraPlayerDataForMatchResultDelegate; // 0x198
	public Func<ulong, string, ExtraPlayerDataForMatchResult> GetExtraPlayerDataIncludingBotForMatchResultDelegate; // 0x1A0
	[CompilerGenerated]
	private ExtraPlayerDataForMatchResult <ExtraPlayerData>k__BackingField; // 0x1A8
	protected bool AutoShowAddFriendAfterLike; // 0x1B0
	protected bool IsMvp; // 0x1B1
	protected bool IsWin; // 0x1B2
	protected bool IsShowToxic; // 0x1B3
	protected UIButton m_VisitorBtn; // 0x1B8
	protected UIButton m_AddFriendBtn; // 0x1C0
	protected UIButton m_ReportBtn; // 0x1C8
	protected UIButton m_BlockBtn; // 0x1D0
	protected UIButton m_InviteBtn; // 0x1D8
	protected GameObject m_TryInviteIcon; // 0x1E0
	protected GameObject m_FinishInviteIcon; // 0x1E8
	protected UILabel m_LikeNum; // 0x1F0
	private GameObject m_LikeIcon; // 0x1F8
	private UIButton m_ProfileBtn; // 0x200
	private GameObject m_NormalRoot; // 0x208
	private GameObject m_DataRoot; // 0x210
	private GameObject m_FakeBg; // 0x218
	private UIEffectSprite m_BannerBg; // 0x220
	protected UIButton m_LikeBtn; // 0x228
	private GameObject m_LikeVFX; // 0x230
	private UIButton m_AvatarAttributeEntryBtn; // 0x238
	private GameObject m_AddFriendTips; // 0x240
	private UIButton m_TipsButton; // 0x248
	private string m_TargetClientVersion; // 0x250
	private uint m_TargetClientType; // 0x258
	protected GameObject SelfBG; // 0x260
	protected GameObject WinMVPGrade; // 0x268
	protected GameObject FailMVPGrade; // 0x270
	protected UILabel NormalGrade; // 0x278
	protected UISprite FailMVPSprite; // 0x280
	protected GameObject ToxicChecked; // 0x288
	private PresenceInfo m_CachedTargetPresence; // 0x290
	private ulong m_PendingInviteTargetAccountID; // 0x298

	// Properties
	public MatchStats LiveMaskMatchStats { get; set; }
	protected bool MaskLiveResultName { get; }
	public ulong TargetAccountID { get; set; }
	public ExtraPlayerDataForMatchResult ExtraPlayerData { get; set; }
	public bool HasLike { get; }
	protected UIButton VisitorBtn { set; }
	protected UIButton AddFriendBtn { set; }
	protected UIButton ReportBtn { set; }
	protected UIButton BlockBtn { set; }
	protected UIButton InviteBtn { set; }
	protected GameObject TryInviteIcon { set; }
	protected GameObject FinishInviteIcon { set; }
	protected UILabel LikeNum { set; }
	protected GameObject LikeIcon { set; }
	protected UIButton ProfileBtn { set; }
	protected GameObject NormalRoot { set; }
	protected GameObject DataRoot { set; }
	protected GameObject FakeBg { set; }
	protected UIEffectSprite BannerBg { set; }
	protected UIButton LikeBtn { set; }
	protected GameObject LikeVFX { set; }
	protected UIButton AvatarAttributeEntryBtn { set; }
	protected GameObject AddFriendTips { set; }
	protected UIButton TipsButton { set; }
	public string TargetName { get; set; }
	public string TargetClientVersion { get; set; }
	public uint TargetClientType { get; set; }
	public uint HeadPic { get; set; }
	public HMGPJFPFGNN TargetPlayerID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x24A9734 Offset: 0x24A9734 VA: 0x24A9734
	public MatchStats get_LiveMaskMatchStats() { }

	[CompilerGenerated]
	// RVA: 0x24A973C Offset: 0x24A973C VA: 0x24A973C
	public void set_LiveMaskMatchStats(MatchStats value) { }

	// RVA: 0x24A9748 Offset: 0x24A9748 VA: 0x24A9748
	protected bool get_MaskLiveResultName() { }

	// RVA: 0x24A98B0 Offset: 0x24A98B0 VA: 0x24A98B0
	public void SetTeamTotalStats(TeamTotalStats value) { }

	[CompilerGenerated]
	// RVA: 0x24A994C Offset: 0x24A994C VA: 0x24A994C
	public ulong get_TargetAccountID() { }

	[CompilerGenerated]
	// RVA: 0x24A9954 Offset: 0x24A9954 VA: 0x24A9954
	protected void set_TargetAccountID(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x24A995C Offset: 0x24A995C VA: 0x24A995C
	public ExtraPlayerDataForMatchResult get_ExtraPlayerData() { }

	[CompilerGenerated]
	// RVA: 0x24A9964 Offset: 0x24A9964 VA: 0x24A9964
	protected void set_ExtraPlayerData(ExtraPlayerDataForMatchResult value) { }

	// RVA: 0x24A9970 Offset: 0x24A9970 VA: 0x24A9970
	public bool get_HasLike() { }

	// RVA: 0x24A99DC Offset: 0x24A99DC VA: 0x24A99DC
	protected void set_VisitorBtn(UIButton value) { }

	// RVA: 0x24A9B48 Offset: 0x24A9B48 VA: 0x24A9B48
	protected void set_AddFriendBtn(UIButton value) { }

	// RVA: 0x24A9C58 Offset: 0x24A9C58 VA: 0x24A9C58
	protected void set_ReportBtn(UIButton value) { }

	// RVA: 0x24A9D68 Offset: 0x24A9D68 VA: 0x24A9D68
	protected void set_BlockBtn(UIButton value) { }

	// RVA: 0x24A9E78 Offset: 0x24A9E78 VA: 0x24A9E78
	protected void set_InviteBtn(UIButton value) { }

	// RVA: 0x24A9FE8 Offset: 0x24A9FE8 VA: 0x24A9FE8
	protected void set_TryInviteIcon(GameObject value) { }

	// RVA: 0x24AA058 Offset: 0x24AA058 VA: 0x24AA058
	protected void set_FinishInviteIcon(GameObject value) { }

	// RVA: 0x24AA0C8 Offset: 0x24AA0C8 VA: 0x24AA0C8
	protected void set_LikeNum(UILabel value) { }

	// RVA: 0x24AA158 Offset: 0x24AA158 VA: 0x24AA158
	protected void set_LikeIcon(GameObject value) { }

	// RVA: 0x24AA1C8 Offset: 0x24AA1C8 VA: 0x24AA1C8
	protected void set_ProfileBtn(UIButton value) { }

	// RVA: 0x24AA384 Offset: 0x24AA384 VA: 0x24AA384
	protected void set_NormalRoot(GameObject value) { }

	// RVA: 0x24AA3F4 Offset: 0x24AA3F4 VA: 0x24AA3F4
	protected void set_DataRoot(GameObject value) { }

	// RVA: 0x24AA464 Offset: 0x24AA464 VA: 0x24AA464
	protected void set_FakeBg(GameObject value) { }

	// RVA: 0x24AA4D4 Offset: 0x24AA4D4 VA: 0x24AA4D4
	protected void set_BannerBg(UIEffectSprite value) { }

	// RVA: 0x24AA544 Offset: 0x24AA544 VA: 0x24AA544
	protected void set_LikeBtn(UIButton value) { }

	// RVA: 0x24AA658 Offset: 0x24AA658 VA: 0x24AA658
	protected void set_LikeVFX(GameObject value) { }

	// RVA: 0x24AA6DC Offset: 0x24AA6DC VA: 0x24AA6DC
	protected void set_AvatarAttributeEntryBtn(UIButton value) { }

	// RVA: 0x24AA7EC Offset: 0x24AA7EC VA: 0x24AA7EC
	protected void set_AddFriendTips(GameObject value) { }

	// RVA: 0x24AA870 Offset: 0x24AA870 VA: 0x24AA870
	protected void set_TipsButton(UIButton value) { }

	// RVA: 0x24AA980 Offset: 0x24AA980 VA: 0x24AA980
	public string get_TargetName() { }

	// RVA: 0x24AA9E0 Offset: 0x24AA9E0 VA: 0x24AA9E0
	public void set_TargetName(string value) { }

	// RVA: 0x24AAA48 Offset: 0x24AAA48 VA: 0x24AAA48
	public string get_TargetClientVersion() { }

	// RVA: 0x24AAAA8 Offset: 0x24AAAA8 VA: 0x24AAAA8
	public void set_TargetClientVersion(string value) { }

	// RVA: 0x24AAB10 Offset: 0x24AAB10 VA: 0x24AAB10
	public uint get_TargetClientType() { }

	// RVA: 0x24AAB70 Offset: 0x24AAB70 VA: 0x24AAB70
	public void set_TargetClientType(uint value) { }

	// RVA: 0x24AABD0 Offset: 0x24AABD0 VA: 0x24AABD0
	public uint get_HeadPic() { }

	// RVA: 0x24AAC30 Offset: 0x24AAC30 VA: 0x24AAC30
	public void set_HeadPic(uint value) { }

	// RVA: 0x24AAC90 Offset: 0x24AAC90 VA: 0x24AAC90
	public HMGPJFPFGNN get_TargetPlayerID() { }

	// RVA: 0x24AAD04 Offset: 0x24AAD04 VA: 0x24AAD04
	public void set_TargetPlayerID(HMGPJFPFGNN value) { }

	[IDTag(0)]
	// RVA: 0x24AAD90 Offset: 0x24AAD90 VA: 0x24AAD90
	public void SetInfoTypeList(List<int> list) { }

	[IDTag(1)]
	// RVA: 0x24AADF8 Offset: 0x24AADF8 VA: 0x24AADF8
	public void SetInfoTypeList(int[] arr) { }

	[IDTag(0)]
	// RVA: 0x24AAE68 Offset: 0x24AAE68 VA: 0x24AAE68 Slot: 66
	public virtual void SetPlayerData(TeammateStats stats, bool single) { }

	[IDTag(1)]
	// RVA: 0x24AB324 Offset: 0x24AB324 VA: 0x24AB324 Slot: 67
	public virtual void SetPlayerData(UGCPlayerStats stats, bool single) { }

	// RVA: 0x24AB1CC Offset: 0x24AB1CC VA: 0x24AB1CC
	public void SetPlayerLikedCount(uint count) { }

	// RVA: 0x24AB5BC Offset: 0x24AB5BC VA: 0x24AB5BC
	public bool HideLikeIcon() { }

	// RVA: 0x24AB678 Offset: 0x24AB678 VA: 0x24AB678
	public void ShowLikeIcon(bool show) { }

	// RVA: 0x24AB798 Offset: 0x24AB798 VA: 0x24AB798 Slot: 68
	public virtual void ShowAddFriendButton(bool show) { }

	// RVA: 0x24ABA08 Offset: 0x24ABA08 VA: 0x24ABA08 Slot: 69
	public virtual void ShowReportButton(bool show) { }

	// RVA: 0x24ABC88 Offset: 0x24ABC88 VA: 0x24ABC88 Slot: 70
	public virtual void ShowReportOrBlockButton(bool show) { }

	// RVA: 0x24ABFB8 Offset: 0x24ABFB8 VA: 0x24ABFB8 Slot: 71
	public virtual void ShowBlockButton(bool show) { }

	// RVA: 0x24AC290 Offset: 0x24AC290 VA: 0x24AC290 Slot: 72
	public virtual void ShowInviteButton(bool show) { }

	// RVA: 0x24AC57C Offset: 0x24AC57C VA: 0x24AC57C
	private int SortSpectator(SpectatorInteractionInfo a, SpectatorInteractionInfo b) { }

	// RVA: 0x24AC814 Offset: 0x24AC814 VA: 0x24AC814
	public void InitShowVisitorToHideLike(uint gameMode, uint matchMode) { }

	// RVA: 0x24AC8F4 Offset: 0x24AC8F4 VA: 0x24AC8F4 Slot: 73
	public virtual void ShowVisitorContainer(bool show) { }

	// RVA: 0x24ACA70 Offset: 0x24ACA70 VA: 0x24ACA70 Slot: 74
	public virtual void ShowLikeContainer(bool show) { }

	// RVA: 0x24ACDCC Offset: 0x24ACDCC VA: 0x24ACDCC Slot: 75
	public virtual void ShowLike(bool show) { }

	// RVA: 0x24ACF4C Offset: 0x24ACF4C VA: 0x24ACF4C
	public void ShowAvatarAttributeEntry(uint[] showAttributesArray, Action<List<uint>> OnClickAction) { }

	// RVA: 0x24AD06C Offset: 0x24AD06C VA: 0x24AD06C Slot: 76
	protected virtual void OnClickShowAvatarAttribute() { }

	// RVA: 0x24AD1F0 Offset: 0x24AD1F0 VA: 0x24AD1F0 Slot: 77
	public virtual void SetGradeInfo(bool isMVP, bool win, string gradeTxt = "", bool hideScroe = false, bool isToxic = false) { }

	// RVA: 0x24AD50C Offset: 0x24AD50C VA: 0x24AD50C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24AD804 Offset: 0x24AD804 VA: 0x24AD804 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	[IDTag(0)]
	// RVA: 0x24AD87C Offset: 0x24AD87C VA: 0x24AD87C Slot: 78
	protected virtual void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24AD8F8 Offset: 0x24AD8F8 VA: 0x24AD8F8 Slot: 79
	public virtual void OnSetMatchData(MatchStats stats) { }

	// RVA: 0x24AD98C Offset: 0x24AD98C VA: 0x24AD98C Slot: 80
	public virtual void OnSetMatchIncome(MatchIncome income) { }

	// RVA: 0x24AD9FC Offset: 0x24AD9FC VA: 0x24AD9FC Slot: 81
	public virtual void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x24ADB98 Offset: 0x24ADB98 VA: 0x24ADB98
	public void TryResetInviteStateIfCDExpired() { }

	// RVA: 0x24ADD50 Offset: 0x24ADD50 VA: 0x24ADD50 Slot: 82
	protected virtual void UpdateBannerVisbility() { }

	// RVA: 0x24ADEDC Offset: 0x24ADEDC VA: 0x24ADEDC Slot: 83
	protected virtual void UpdateBannerInfo(uint bannerID) { }

	[IDTag(1)]
	// RVA: 0x24AE0A8 Offset: 0x24AE0A8 VA: 0x24AE0A8 Slot: 84
	protected virtual void OnSetPlayerData(UGCPlayerStats playerStats, bool single) { }

	[IDTag(1)]
	// RVA: 0x24AE120 Offset: 0x24AE120 VA: 0x24AE120
	protected void UpdateInfoData(UIHudMatchResultItemProgressBar bar, TeammateStats player, int index) { }

	// RVA: 0x24AE480 Offset: 0x24AE480 VA: 0x24AE480
	protected void UpdateIconData(UISprite sprite, int index) { }

	[IDTag(0)]
	// RVA: 0x24AE730 Offset: 0x24AE730 VA: 0x24AE730
	protected void UpdateInfoData(UILabel infoTxt, TeammateStats player, int index) { }

	// RVA: 0x24AF85C Offset: 0x24AF85C VA: 0x24AF85C
	protected void UpdateInfoDataForUGC(UILabel label, int index, UGCPlayerStats playerStats) { }

	// RVA: 0x24AF9A0 Offset: 0x24AF9A0 VA: 0x24AF9A0 Slot: 85
	protected virtual void OnClickVisitorBtn() { }

	// RVA: 0x24AFC48 Offset: 0x24AFC48 VA: 0x24AFC48 Slot: 86
	protected virtual void OnClickAddFriendBtn() { }

	// RVA: 0x24AFF50 Offset: 0x24AFF50 VA: 0x24AFF50 Slot: 87
	protected virtual void OnClickBlockBtn() { }

	// RVA: 0x24B0014 Offset: 0x24B0014 VA: 0x24B0014 Slot: 88
	protected virtual void OnClickInviteBtn() { }

	// RVA: 0x24B025C Offset: 0x24B025C VA: 0x24B025C
	private void RequestTargetPresenceAndInvite() { }

	// RVA: 0x24B0350 Offset: 0x24B0350 VA: 0x24B0350
	private ulong[] GetAllPlayerAccountIds() { }

	// RVA: 0x24B04B4 Offset: 0x24B04B4 VA: 0x24B04B4
	private void OnMatchResultInvitePresenceNtf(MatchResultInvitePresenceNtfContext ctx) { }

	// RVA: 0x24B0648 Offset: 0x24B0648 VA: 0x24B0648
	private void ProcessInviteWithGroupId(ulong targetGroupId) { }

	// RVA: 0x24B09E0 Offset: 0x24B09E0 VA: 0x24B09E0
	private void ClickJoinGroup(ulong targetGroupId) { }

	// RVA: 0x24B0BC0 Offset: 0x24B0BC0 VA: 0x24B0BC0
	private void ClickInvite() { }

	// RVA: 0x24B0DE8 Offset: 0x24B0DE8 VA: 0x24B0DE8
	private void CreateGroupAndInvite(UIModelGroup modelGroup) { }

	// RVA: 0x24B1180 Offset: 0x24B1180 VA: 0x24B1180
	private void SendSettlementInviteLog(int opType) { }

	// RVA: 0x24B1310 Offset: 0x24B1310 VA: 0x24B1310 Slot: 89
	protected virtual void OnProfileBtnClicked() { }

	// RVA: 0x24B156C Offset: 0x24B156C VA: 0x24B156C Slot: 90
	protected virtual void OnClickReportBtn() { }

	// RVA: 0x24B19E8 Offset: 0x24B19E8 VA: 0x24B19E8 Slot: 91
	protected virtual void OnClickTipsBtn() { }

	// RVA: 0x24B1AC4 Offset: 0x24B1AC4 VA: 0x24B1AC4
	public void DisableAddFriendTipsExternal() { }

	// RVA: 0x24B1BA0 Offset: 0x24B1BA0 VA: 0x24B1BA0
	public void OnClickLikeBtn(MatchLikeSource likeSource) { }

	// RVA: 0x24B2070 Offset: 0x24B2070 VA: 0x24B2070 Slot: 92
	protected virtual void SetIsSelf(bool self) { }

	// RVA: 0x24B21C8 Offset: 0x24B21C8 VA: 0x24B21C8 Slot: 93
	protected virtual void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x24B23CC Offset: 0x24B23CC VA: 0x24B23CC
	private void OnAddFriendRecommendClick(ulong accountID) { }

	// RVA: 0x24B253C Offset: 0x24B253C VA: 0x24B253C
	private void OnAddMatchBlackList(ulong accountID) { }

	// RVA: 0x24B2680 Offset: 0x24B2680 VA: 0x24B2680
	private void OnGetMatchBlackListCount(UiGetMatchblacklistcountContext ctx) { }

	// RVA: 0x24B2D1C Offset: 0x24B2D1C VA: 0x24B2D1C
	public void BeforeScreenShot() { }

	// RVA: 0x24B2E10 Offset: 0x24B2E10 VA: 0x24B2E10
	public void SetReportData(ulong matchId, uint groupId, uint gameMode, uint matchMode) { }

	// RVA: 0x24B2EB4 Offset: 0x24B2EB4 VA: 0x24B2EB4
	private void OnIngameAddFriendConfirmed(ulong accountId) { }

	[IDTag(1)]
	// RVA: 0x24AE268 Offset: 0x24AE268 VA: 0x24AE268
	public void SetMatchResultPlayerInfoData(UIHudMatchResultItemProgressBar bar, TeammateStats player, EMatchResultPlayerInfoType type) { }

	// RVA: 0x24B2F5C Offset: 0x24B2F5C VA: 0x24B2F5C
	protected void BadgeBtnClick() { }

	[IDTag(0)]
	// RVA: 0x24AE878 Offset: 0x24AE878 VA: 0x24AE878
	public static void SetMatchResultPlayerInfoData(UILabel label, TeammateStats player, EMatchResultPlayerInfoType type, MatchIncome income) { }

	// RVA: 0x24B31C0 Offset: 0x24B31C0 VA: 0x24B31C0 Slot: 94
	public virtual void CloseReportAndBlock() { }

	// RVA: 0x24B327C Offset: 0x24B327C VA: 0x24B327C Slot: 95
	protected virtual void OnCreditReportInfoGet() { }

	// RVA: 0x24B3478 Offset: 0x24B3478 VA: 0x24B3478 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x24B354C Offset: 0x24B354C VA: 0x24B354C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x24B35D8 Offset: 0x24B35D8 VA: 0x24B35D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24B3740 Offset: 0x24B3740 VA: 0x24B3740
	private void <set_LikeBtn>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x24B3748 Offset: 0x24B3748 VA: 0x24B3748
	private bool <OnMatchResultInvitePresenceNtf>b__166_0(PresenceInfo p) { }

	[CompilerGenerated]
	// RVA: 0x24B376C Offset: 0x24B376C VA: 0x24B376C
	private void <ClickJoinGroup>b__168_0() { }

	[CompilerGenerated]
	// RVA: 0x24B3774 Offset: 0x24B3774 VA: 0x24B3774
	private void <ClickInvite>b__169_0() { }

	[CompilerGenerated]
	// RVA: 0x24B3834 Offset: 0x24B3834 VA: 0x24B3834
	private void <CreateGroupAndInvite>b__170_0() { }

	// RVA: 0x24B38F4 Offset: 0x24B38F4 VA: 0x24B38F4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass181_0 // TypeDefIndex: 17879
{

	// Fields
	public UIHudMatchResultItemBaseController <>4__this; // 0x10
	public uint gameMode; // 0x18
	public uint matchMode; // 0x1C
	public ulong matchId; // 0x20

	// Methods

	// RVA: 0x24B38FC Offset: 0x24B38FC VA: 0x24B38FC
	public void .ctor() { }

	// RVA: 0x24B3904 Offset: 0x24B3904 VA: 0x24B3904
	internal void <OnGetMatchBlackListCount>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass187_0 // TypeDefIndex: 17880
{

	// Fields
	public TeammateStats player; // 0x10

	// Methods

	// RVA: 0x24B3998 Offset: 0x24B3998 VA: 0x24B3998
	public void .ctor() { }

	// RVA: 0x24B39A0 Offset: 0x24B39A0 VA: 0x24B39A0
	internal bool <SetMatchResultPlayerInfoData>b__0(GuildWarPointParamDesc x) { }
}
