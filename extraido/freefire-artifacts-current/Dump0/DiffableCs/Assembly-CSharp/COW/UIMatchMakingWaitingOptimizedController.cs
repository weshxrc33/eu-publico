// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchMakingWaitingOptimizedController : UIBaseController // TypeDefIndex: 22721
{

	// Fields
	private UIMatchMakingWaitingOptimizedView m_View; // 0xB0
	private float m_Time; // 0xB8
	private UIModelMapOpeningInfo m_ModelMap; // 0xC0
	private UIModelGroup m_ModelGroup; // 0xC8
	private UIGroupWaitingDropItem m_DragDropItem; // 0xD0
	public Action OnCancel; // 0xD8
	private float m_EstimateTime; // 0xE0
	private bool m_EstimateLabelDirty; // 0xE4
	private bool m_ShowFriendSpectator; // 0xE5
	private const string ACCELERATE_MATCHING_KEY = "T_43_TSY_SPEED_UP_MATCHMAKING";
	private const string CSPEAK_MATCHMAKING_TIPS_KEY = "T_52_TSY_PEAK_MMWATING_TIPS_2";
	private const string FRIEND_SPECTATE_MATCHMAKING_KEY = "T_43_TT_SPECTATE_WAITTING";
	private const string LOBBY_SOCIAL_AREA_MATCHMAKING_KEY = "T_54_JC_SOCIALHUB_FINDINGPLAYER";
	private readonly Dictionary<uint, string> m_MatchReasonTextKeyDict; // 0xE8
	private readonly List<object> m_MatchMakingTipsObjectList; // 0xF0
	private readonly List<MatchmakingTipsNewDesc> m_MatchmakingTipsDescList; // 0xF8
	private readonly List<UIPostMatchTeammateItemController> m_UITeammateItemCtrls; // 0x100
	private MutableString m_CountStr; // 0x108
	private UIModelMatch m_ModelMatch; // 0x110
	private uint m_DelayForceShowCancleBtn; // 0x118
	private uint m_InstantSurveyDelayCall; // 0x11C
	private UIHudMatchResultInstantSurveyBoxController m_InstantSurveyCtrl; // 0x120
	private uint m_InstantSurveyGameMode; // 0x128
	private uint m_InstantSurveyMatchMode; // 0x12C
	private bool m_WaitingInstantSurveyData; // 0x130
	private bool m_IsCSPeakMode; // 0x131
	private bool m_IsLobbySocialAreaMode; // 0x132
	private uint m_LobbySocialAreaAlphaDelayCall; // 0x134
	private float m_WaitingOptimizedDefaultAlpha; // 0x138
	private bool m_HasSetLobbySocialAreaAlpha; // 0x13C
	private bool m_HasPlayMatchMakingSound; // 0x13D
	private int m_UpdateSecond; // 0x140

	// Properties
	private UIMatchMakingWaitingOptimizedController.MatchMakingTipsType MatchMakingTipsState { get; }

	// Methods

	// RVA: 0x3C29E80 Offset: 0x3C29E80 VA: 0x3C29E80
	private UIMatchMakingWaitingOptimizedController.MatchMakingTipsType get_MatchMakingTipsState() { }

	// RVA: 0x3C29F4C Offset: 0x3C29F4C VA: 0x3C29F4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C29FF8 Offset: 0x3C29FF8 VA: 0x3C29FF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C2A8C8 Offset: 0x3C2A8C8 VA: 0x3C2A8C8
	private void PrepareFixTimeCarouselData() { }

	// RVA: 0x3C2AA98 Offset: 0x3C2AA98 VA: 0x3C2AA98 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C2AB64 Offset: 0x3C2AB64 VA: 0x3C2AB64
	private void ChangeUseSpecialCameraRenderHangOutUI(bool isUse) { }

	// RVA: 0x3C2ACD0 Offset: 0x3C2ACD0 VA: 0x3C2ACD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C2B1C8 Offset: 0x3C2B1C8 VA: 0x3C2B1C8
	public void ScheduleInstantSurvey(uint gameMode, uint matchMode) { }

	// RVA: 0x3C2B5A8 Offset: 0x3C2B5A8 VA: 0x3C2B5A8
	private void TryOpenInstantSurvey(uint gameMode, uint matchMode) { }

	// RVA: 0x3C2B404 Offset: 0x3C2B404 VA: 0x3C2B404
	private bool ShouldBlockInstantSurveyByInvitationTips() { }

	// RVA: 0x3C2B924 Offset: 0x3C2B924 VA: 0x3C2B924
	private void OnInstantSurveyDataUpdate() { }

	// RVA: 0x3C2B0C4 Offset: 0x3C2B0C4 VA: 0x3C2B0C4
	private void CloseInstantSurvey() { }

	// RVA: 0x3C2B4B8 Offset: 0x3C2B4B8 VA: 0x3C2B4B8
	private void CancelInstantSurveyDelayCall() { }

	// RVA: 0x3C2B9A8 Offset: 0x3C2B9A8 VA: 0x3C2B9A8
	public void InitDrag() { }

	// RVA: 0x3C2BAD8 Offset: 0x3C2BAD8 VA: 0x3C2BAD8
	private Vector2 GetBound() { }

	// RVA: 0x3C2BB64 Offset: 0x3C2BB64 VA: 0x3C2BB64
	private void Update() { }

	// RVA: 0x3C2A5C4 Offset: 0x3C2A5C4 VA: 0x3C2A5C4
	public void CheckAndRefreshTeammateItems() { }

	// RVA: 0x3C2C0A4 Offset: 0x3C2C0A4 VA: 0x3C2C0A4
	public void RefreshTeammateItems() { }

	// RVA: 0x3C2C4E8 Offset: 0x3C2C4E8 VA: 0x3C2C4E8
	public void OnBtnCancel() { }

	// RVA: 0x3C2C640 Offset: 0x3C2C640 VA: 0x3C2C640
	private void SetVeteranlogs() { }

	// RVA: 0x3C2C8A8 Offset: 0x3C2C8A8 VA: 0x3C2C8A8
	public void SetTime(uint time) { }

	// RVA: 0x3C2C90C Offset: 0x3C2C90C VA: 0x3C2C90C
	public void SetEstimateTime(uint time, bool getTime = true) { }

	// RVA: 0x3C2BE8C Offset: 0x3C2BE8C VA: 0x3C2BE8C
	public void ChangeEstimateTimeLabel() { }

	// RVA: 0x3C2CDC8 Offset: 0x3C2CDC8 VA: 0x3C2CDC8
	public void ShowCancelBtn(bool flag) { }

	// RVA: 0x3C2BF54 Offset: 0x3C2BF54 VA: 0x3C2BF54
	public bool IsShowTeammatesList() { }

	// RVA: 0x3C2CE48 Offset: 0x3C2CE48 VA: 0x3C2CE48
	public void SetFriendSpectate(bool isFriendSpectate) { }

	// RVA: 0x3C2C7B4 Offset: 0x3C2C7B4 VA: 0x3C2C7B4
	private void SetMatchMakingCancelLogs() { }

	// RVA: 0x3C2CEA8 Offset: 0x3C2CEA8 VA: 0x3C2CEA8
	public void SetPanelDepth(int depth) { }

	// RVA: 0x3C2CF38 Offset: 0x3C2CF38 VA: 0x3C2CF38
	public bool IsDragging() { }

	// RVA: 0x3C2D008 Offset: 0x3C2D008 VA: 0x3C2D008
	public void SetMatchWatingBg(uint gameMode, uint matchMode) { }

	// RVA: 0x3C2D310 Offset: 0x3C2D310 VA: 0x3C2D310
	private void TryPlayMatchMakingSound(uint gameMode) { }

	// RVA: 0x3C2D124 Offset: 0x3C2D124 VA: 0x3C2D124
	private void UpdateLobbySocialAreaMatchMakingAlpha(uint gameMode) { }

	// RVA: 0x3C2D43C Offset: 0x3C2D43C VA: 0x3C2D43C
	private void RestoreLobbySocialAreaMatchMakingAlpha() { }

	// RVA: 0x3C2AFE0 Offset: 0x3C2AFE0 VA: 0x3C2AFE0
	private void CancelLobbySocialAreaAlphaDelayCall() { }

	// RVA: 0x3C2D544 Offset: 0x3C2D544 VA: 0x3C2D544
	private IFixTimeCarouselItem CarouselItemControllerGenerator(Transform carouselContainer) { }

	// RVA: 0x3C2A9C4 Offset: 0x3C2A9C4 VA: 0x3C2A9C4
	private void PrepareFixTimeCarousel() { }

	// RVA: 0x3C2CD38 Offset: 0x3C2CD38 VA: 0x3C2CD38
	private void PlayFixTimeCarousel() { }

	// RVA: 0x3C2D61C Offset: 0x3C2D61C VA: 0x3C2D61C
	public void SetMatchMakingTips(uint gameMode, uint matchMode) { }

	// RVA: 0x3C2D990 Offset: 0x3C2D990 VA: 0x3C2D990
	public void RefreshRematchMatchMakingState() { }

	// RVA: 0x3C2DB38 Offset: 0x3C2DB38 VA: 0x3C2DB38
	public void RefreshRematchInfo(uint reasonKey = 0) { }

	// RVA: 0x3C2DDF8 Offset: 0x3C2DDF8 VA: 0x3C2DDF8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C2E04C Offset: 0x3C2E04C VA: 0x3C2E04C
	private void <ScheduleInstantSurvey>b__40_0() { }

	[CompilerGenerated]
	// RVA: 0x3C2E05C Offset: 0x3C2E05C VA: 0x3C2E05C
	private void <SetEstimateTime>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x3C2E094 Offset: 0x3C2E094 VA: 0x3C2E094
	private void <UpdateLobbySocialAreaMatchMakingAlpha>b__65_0() { }

	// RVA: 0x3C2E09C Offset: 0x3C2E09C VA: 0x3C2E09C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C2E0A4 Offset: 0x3C2E0A4 VA: 0x3C2E0A4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C2E0AC Offset: 0x3C2E0AC VA: 0x3C2E0AC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MatchMakingTipsType // TypeDefIndex: 22720
{

	// Fields
	public int value__; // 0x0
	public const UIMatchMakingWaitingOptimizedController.MatchMakingTipsType Estimate = 0;
	public const UIMatchMakingWaitingOptimizedController.MatchMakingTipsType OverTime = 1;
	public const UIMatchMakingWaitingOptimizedController.MatchMakingTipsType LongTimeTips = 2;
}
