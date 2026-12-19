// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultMVPShowController : UIBaseController // TypeDefIndex: 17886
{

	// Fields
	private UIHudMatchResultMVPShowView m_View; // 0xB0
	private NDBAPALGBFN m_GameMode; // 0xB8
	private bool m_HasWaitContinue; // 0xBC
	private uint m_UIEnterDelayCallID; // 0xC0
	private float MVPUIEnterDelayTime; // 0xC4
	private bool m_NeedLogContinueBtn; // 0xC8
	private uint m_LikedCount; // 0xCC
	private bool m_IsMVPSelf; // 0xD0
	private ulong m_MVPAccountID; // 0xD8
	private bool m_HasLike; // 0xE0
	private int m_PanelDepth; // 0xE4
	private List<AvatarSkillData> m_ListSkill; // 0xE8
	private List<Transform> m_ListSkillTransform; // 0xF0
	private uint[] m_ListSkillIds; // 0xF8
	private Color m_ColorAfterLike; // 0x100
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonCtrl; // 0x110
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x118
	[CompilerGenerated]
	private MatchStats <LiveMaskMatchStats>k__BackingField; // 0x120

	// Properties
	private NDBAPALGBFN GameMode { get; }
	public MatchStats LiveMaskMatchStats { get; set; }

	// Methods

	// RVA: 0x24B4AF8 Offset: 0x24B4AF8 VA: 0x24B4AF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24B4BA4 Offset: 0x24B4BA4 VA: 0x24B4BA4
	private NDBAPALGBFN get_GameMode() { }

	// RVA: 0x24B4C04 Offset: 0x24B4C04 VA: 0x24B4C04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24B54C8 Offset: 0x24B54C8 VA: 0x24B54C8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x24B552C Offset: 0x24B552C VA: 0x24B552C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x24B563C Offset: 0x24B563C VA: 0x24B563C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x24B570C Offset: 0x24B570C VA: 0x24B570C Slot: 47
	public override void AfterScreenshot() { }

	[CompilerGenerated]
	// RVA: 0x24B5850 Offset: 0x24B5850 VA: 0x24B5850
	public MatchStats get_LiveMaskMatchStats() { }

	[CompilerGenerated]
	// RVA: 0x24B5858 Offset: 0x24B5858 VA: 0x24B5858
	public void set_LiveMaskMatchStats(MatchStats value) { }

	// RVA: 0x24B5864 Offset: 0x24B5864 VA: 0x24B5864 Slot: 56
	public virtual void SetData(NDBAPALGBFN gameMode, TeammateStats mvpData, bool isWin) { }

	// RVA: 0x24B8288 Offset: 0x24B8288 VA: 0x24B8288
	public void SetDelayData(float delay) { }

	// RVA: 0x24B83C4 Offset: 0x24B83C4 VA: 0x24B83C4
	public void SetDownloadState(bool flag) { }

	// RVA: 0x24B79C0 Offset: 0x24B79C0 VA: 0x24B79C0
	private void ShowLeaderBoardTitleInfo(LeaderBoardTitleShowingParams showParams) { }

	// RVA: 0x24B8184 Offset: 0x24B8184 VA: 0x24B8184
	private void RefreshTableLater() { }

	// RVA: 0x24B8440 Offset: 0x24B8440 VA: 0x24B8440
	private void OnClickShareBtn() { }

	// RVA: 0x24B8784 Offset: 0x24B8784 VA: 0x24B8784
	private void OnClickContinueBtn() { }

	// RVA: 0x24B8830 Offset: 0x24B8830 VA: 0x24B8830
	private void MVPUIEnter() { }

	// RVA: 0x24B89F0 Offset: 0x24B89F0 VA: 0x24B89F0
	private void SetPlayerLikedCountByEvent(uint id) { }

	// RVA: 0x24B74CC Offset: 0x24B74CC VA: 0x24B74CC
	private void SetPlayerLikedCount(uint count, bool clickBySelf = false) { }

	// RVA: 0x24B8B24 Offset: 0x24B8B24 VA: 0x24B8B24
	private void SetLikeBubbleState(bool afterLike, uint count) { }

	// RVA: 0x24B8DB0 Offset: 0x24B8DB0 VA: 0x24B8DB0
	private void OnClickLikeBtn() { }

	// RVA: 0x24B761C Offset: 0x24B761C VA: 0x24B761C
	private void SetSkillList() { }

	// RVA: 0x24B780C Offset: 0x24B780C VA: 0x24B780C
	private void GenerateMVPSkillItem() { }

	// RVA: 0x24B7B74 Offset: 0x24B7B74 VA: 0x24B7B74
	private void ShowGroupMedals(uint[] groupMedals) { }

	// RVA: 0x24B9028 Offset: 0x24B9028 VA: 0x24B9028
	private UIHUDFeedbackGroupEndItemController GetFeedBackItem() { }

	// RVA: 0x24B69BC Offset: 0x24B69BC VA: 0x24B69BC
	private void SetMVPGradeAndRating(bool isWin, float ratingPoint, float player_percentile, TeammateStats mvpData) { }

	// RVA: 0x24B7154 Offset: 0x24B7154 VA: 0x24B7154
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x24B911C Offset: 0x24B911C VA: 0x24B911C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24B91C0 Offset: 0x24B91C0 VA: 0x24B91C0
	private void <RefreshTableLater>b__33_0() { }

	// RVA: 0x24B9278 Offset: 0x24B9278 VA: 0x24B9278
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x24B9280 Offset: 0x24B9280 VA: 0x24B9280
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24B9288 Offset: 0x24B9288 VA: 0x24B9288
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x24B9290 Offset: 0x24B9290 VA: 0x24B9290
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x24B9298 Offset: 0x24B9298 VA: 0x24B9298
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17885
{

	// Fields
	public static readonly UIHudMatchResultMVPShowController.<>c <>9; // 0x0
	public static Comparison<IngameFeedbackData> <>9__43_0; // 0x8

	// Methods

	// RVA: 0x24B92A0 Offset: 0x24B92A0 VA: 0x24B92A0
	private static void .cctor() { }

	// RVA: 0x24B9304 Offset: 0x24B9304 VA: 0x24B9304
	public void .ctor() { }

	// RVA: 0x24B930C Offset: 0x24B930C VA: 0x24B930C
	internal int <ShowGroupMedals>b__43_0(IngameFeedbackData a, IngameFeedbackData b) { }
}
