// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudClanGuideMatchResultController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 21232
{

	// Fields
	private UIHudClanGuideMatchResultView m_View; // 0xF0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xF8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x100
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x108
	private UIModelMatch m_ModelMatch; // 0x110
	private LeaderBoardInfo m_BoardInfoBeforeMatchResult; // 0x118
	private bool m_PlyerEffectClanRank; // 0x120
	private MatchStats m_MatchStats; // 0x128
	private MatchIncome m_MatchIncome; // 0x130
	private LeaderBoardInfo m_CurLeaderBoardInfo; // 0x138

	// Methods

	// RVA: 0x34724FC Offset: 0x34724FC VA: 0x34724FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x34725A8 Offset: 0x34725A8 VA: 0x34725A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3472B74 Offset: 0x3472B74 VA: 0x3472B74 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3472BD8 Offset: 0x3472BD8 VA: 0x3472BD8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3472CA8 Offset: 0x3472CA8 VA: 0x3472CA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3472D0C Offset: 0x3472D0C VA: 0x3472D0C
	public void RefreshNormalNode() { }

	// RVA: 0x34735C4 Offset: 0x34735C4 VA: 0x34735C4
	private BriefClanInfo GetMyTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x34737B4 Offset: 0x34737B4 VA: 0x34737B4
	private BriefClanInfo GetOpTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x34739A4 Offset: 0x34739A4 VA: 0x34739A4
	private void RefreshBeAceClanNode() { }

	// RVA: 0x3473E04 Offset: 0x3473E04 VA: 0x3473E04
	public void SetViewData(MatchStats matchStats, MatchIncome matchIncome) { }

	// RVA: 0x3474D1C Offset: 0x3474D1C VA: 0x3474D1C
	private void GetClanLeaderBoardInfo() { }

	// RVA: 0x3474D78 Offset: 0x3474D78 VA: 0x3474D78
	private void RefreshRankPoint(uint matchMode) { }

	// RVA: 0x3474F40 Offset: 0x3474F40 VA: 0x3474F40
	private void RefreshRankNodeForRegion(int regionType) { }

	// RVA: 0x3474388 Offset: 0x3474388 VA: 0x3474388
	private void RefreshRankNode(int regionType, uint matchMode) { }

	// RVA: 0x3474FB0 Offset: 0x3474FB0 VA: 0x3474FB0
	private void OnShareBtnClick() { }

	// RVA: 0x347510C Offset: 0x347510C VA: 0x347510C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3475254 Offset: 0x3475254 VA: 0x3475254 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3475410 Offset: 0x3475410 VA: 0x3475410
	private void OnQuestionBtnClick() { }

	// RVA: 0x3475580 Offset: 0x3475580 VA: 0x3475580
	private void OnSendGiftBtnClick() { }

	// RVA: 0x3475828 Offset: 0x3475828 VA: 0x3475828
	private void OnNextBtnClick() { }

	// RVA: 0x34758F4 Offset: 0x34758F4 VA: 0x34758F4
	private void OnDataPageBtnClick() { }

	// RVA: 0x3475950 Offset: 0x3475950 VA: 0x3475950 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3475A30 Offset: 0x3475A30 VA: 0x3475A30 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3475AA0 Offset: 0x3475AA0 VA: 0x3475AA0 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3475BA4 Offset: 0x3475BA4 VA: 0x3475BA4 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3475C60 Offset: 0x3475C60 VA: 0x3475C60
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3475C68 Offset: 0x3475C68 VA: 0x3475C68
	private bool <SetViewData>b__19_0(GuildWarPointParamDesc x) { }

	// RVA: 0x3475C98 Offset: 0x3475C98 VA: 0x3475C98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3475CA0 Offset: 0x3475CA0 VA: 0x3475CA0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3475CA8 Offset: 0x3475CA8 VA: 0x3475CA8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3475CB0 Offset: 0x3475CB0 VA: 0x3475CB0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3475CB8 Offset: 0x3475CB8 VA: 0x3475CB8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3475CC0 Offset: 0x3475CC0 VA: 0x3475CC0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21231
{

	// Fields
	public static readonly UIHudClanGuideMatchResultController.<>c <>9; // 0x0
	public static Converter<TeammateStats, FriendInfo> <>9__28_0; // 0x8

	// Methods

	// RVA: 0x3475CC8 Offset: 0x3475CC8 VA: 0x3475CC8
	private static void .cctor() { }

	// RVA: 0x3475D2C Offset: 0x3475D2C VA: 0x3475D2C
	public void .ctor() { }

	// RVA: 0x3475D34 Offset: 0x3475D34 VA: 0x3475D34
	internal FriendInfo <OnSendGiftBtnClick>b__28_0(TeammateStats teamMate) { }
}
