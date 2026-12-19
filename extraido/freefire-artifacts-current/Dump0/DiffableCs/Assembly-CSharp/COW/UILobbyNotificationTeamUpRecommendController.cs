// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyNotificationTeamUpRecommendController : UILobbyNotificationPopUpContentBaseController // TypeDefIndex: 22566
{

	// Fields
	private UILobbyNotificationTeamUpRecommendView m_View; // 0xB8
	private UIModelGroup m_ModelGroup; // 0xC0
	private TeamUpRecommendAccountInfo m_TeamUpRecommendAccountInfo; // 0xC8
	private bool m_IsInteracktionButtonClicked; // 0xD0
	private const string PRIMENICKNAMEKEY = "[x1.5][S0][-]{0}";
	private uint m_DelayCall; // 0xD4
	private const uint MAX_REASON_WIDTH = 290;
	private bool m_ShowReasonReachLimit; // 0xD8
	private List<UIBaseController> m_RecommendReasonCtrls; // 0xE0

	// Properties
	protected override ENotificationPopUpType NotificationType { get; }

	// Methods

	// RVA: 0x3B63618 Offset: 0x3B63618 VA: 0x3B63618 Slot: 56
	protected override ENotificationPopUpType get_NotificationType() { }

	// RVA: 0x3B63678 Offset: 0x3B63678 VA: 0x3B63678
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B63724 Offset: 0x3B63724 VA: 0x3B63724 Slot: 61
	protected override void InitView() { }

	// RVA: 0x3B639F0 Offset: 0x3B639F0 VA: 0x3B639F0 Slot: 62
	protected override UIButton InitInteractionButton() { }

	// RVA: 0x3B63A58 Offset: 0x3B63A58 VA: 0x3B63A58 Slot: 63
	protected override void OnInteractionBtnClick() { }

	// RVA: 0x3B6414C Offset: 0x3B6414C VA: 0x3B6414C Slot: 64
	public override void OnCloseClick() { }

	// RVA: 0x3B641D0 Offset: 0x3B641D0 VA: 0x3B641D0 Slot: 65
	public override void OnIgnoreNotification() { }

	// RVA: 0x3B64268 Offset: 0x3B64268 VA: 0x3B64268 Slot: 60
	public override void OnOutAnimFinished() { }

	// RVA: 0x3B64420 Offset: 0x3B64420 VA: 0x3B64420 Slot: 57
	protected override void OnReset() { }

	[IDTag(1)]
	// RVA: 0x3B644E0 Offset: 0x3B644E0 VA: 0x3B644E0 Slot: 58
	protected override void OnSetViewData(object data) { }

	[IDTag(0)]
	// RVA: 0x3B645C4 Offset: 0x3B645C4 VA: 0x3B645C4
	private void OnSetViewData(TeamUpRecommendAccountInfo data) { }

	[IteratorStateMachine]
	// RVA: 0x3B64CB0 Offset: 0x3B64CB0 VA: 0x3B64CB0
	private IEnumerator ShowCommonFriendAndSocialLight() { }

	// RVA: 0x3B64D8C Offset: 0x3B64D8C VA: 0x3B64D8C
	private void CheckShowMaxLimit(UIBaseController ctrl) { }

	// RVA: 0x3B64F6C Offset: 0x3B64F6C VA: 0x3B64F6C
	private void ShowSmallRecommend() { }

	// RVA: 0x3B63B14 Offset: 0x3B63B14 VA: 0x3B63B14
	private void InviteTeamUpRecommendPlayer() { }

	// RVA: 0x3B65038 Offset: 0x3B65038 VA: 0x3B65038
	private void OnHeadBtnClick() { }

	// RVA: 0x3B65314 Offset: 0x3B65314 VA: 0x3B65314
	public void .ctor() { }

	// RVA: 0x3B6539C Offset: 0x3B6539C VA: 0x3B6539C
	public void <>iFixBaseProxy_OnInteractionBtnClick() { }

	// RVA: 0x3B653A0 Offset: 0x3B653A0 VA: 0x3B653A0
	public void <>iFixBaseProxy_OnCloseClick() { }

	// RVA: 0x3B653FC Offset: 0x3B653FC VA: 0x3B653FC
	public void <>iFixBaseProxy_OnIgnoreNotification() { }

	// RVA: 0x3B65450 Offset: 0x3B65450 VA: 0x3B65450
	public void <>iFixBaseProxy_OnOutAnimFinished() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCommonFriendAndSocialLight>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22565
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyNotificationTeamUpRecommendController <>4__this; // 0x20
	private bool <isBr>5__2; // 0x28
	private RankingStatsSummary <stats>5__3; // 0x30
	private TeamUpRecommendConfigDesc <config>5__4; // 0x38
	private UITeamUpRecommendReasonItemController <ctrl>5__5; // 0x40
	private bool <hasAddLeaderBoardTitle>5__6; // 0x48
	private List.Enumerator<SocialHighLight> <>7__wrap6; // 0x50
	private UILeaderBoardTitleIconController <weaponTitleCtrl>5__8; // 0x68
	private UISocialHighlightIconController <highLightCtrl>5__9; // 0x70

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B64D60 Offset: 0x3B64D60 VA: 0x3B64D60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B654A4 Offset: 0x3B654A4 VA: 0x3B654A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B65528 Offset: 0x3B65528 VA: 0x3B65528 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x3B66744 Offset: 0x3B66744 VA: 0x3B66744
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x3B667D4 Offset: 0x3B667D4 VA: 0x3B667D4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B667DC Offset: 0x3B667DC VA: 0x3B667DC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B6681C Offset: 0x3B6681C VA: 0x3B6681C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
