// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHeroicMarkSplitIntroController : UIBaseController // TypeDefIndex: 17261
{

	// Fields
	private const NewbieGuideId SplitGuideId = 199;
	private const string TransitionAnimationName = "UIFX_HeroicMark_UIHeroicMarkSplitIntro_In";
	private const string MoveAnimationName = "UIFX_HeroicMark_Master_Move";
	private const float TransitionDuration = 0.3;
	private const float MoveDuration = 0.36666667;
	private const float MarkIncrementDelay = 2;
	private UIHeroicMarkSplitIntroView m_SplitIntroView; // 0xB0
	private ulong m_AccountId; // 0xB8
	private NewPlayerGuideData m_GuideConfig; // 0xC0
	private bool m_Ready; // 0xC8
	private bool m_GuideCompleted; // 0xC9
	private bool m_Initialized; // 0xCA
	private bool m_ViewBindingsValid; // 0xCB
	private HeroicMarkAwardSnapshot m_Award; // 0xD0
	private bool m_CountIncremented; // 0xD8
	private Action m_OnClosed; // 0xE0
	private bool m_Transitioning; // 0xE8
	private bool m_WaitingForIncrement; // 0xE9
	private BaseGame m_DelayGame; // 0xF0
	private uint m_AnimationDelayId; // 0xF8
	private TweenScale m_ActiveMarkTween; // 0x100
	private readonly GameObject[] m_LoopEffects; // 0x108
	private static UIHeroicMarkSplitIntroController s_Active; // 0x0

	// Properties
	private bool IsPresentationFeatureOpen { get; }
	public static bool IsShowing { get; }

	// Methods

	// RVA: 0x218D108 Offset: 0x218D108 VA: 0x218D108
	private bool get_IsPresentationFeatureOpen() { }

	// RVA: 0x218D194 Offset: 0x218D194 VA: 0x218D194
	public static ResourceID GetResourceID() { }

	// RVA: 0x218D240 Offset: 0x218D240 VA: 0x218D240
	public static bool get_IsShowing() { }

	// RVA: 0x218D33C Offset: 0x218D33C VA: 0x218D33C
	public static bool CanShowGuide() { }

	// RVA: 0x218D420 Offset: 0x218D420 VA: 0x218D420 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x218D9E0 Offset: 0x218D9E0 VA: 0x218D9E0
	public void ShowGuide(HeroicMarkAwardSnapshot award, Action onClosed) { }

	// RVA: 0x218DA60 Offset: 0x218DA60 VA: 0x218DA60
	private void ShowGuideInternal(HeroicMarkAwardSnapshot award, Action onClosed, bool requireEligibility) { }

	// RVA: 0x218E214 Offset: 0x218E214 VA: 0x218E214
	private void PlaySplitSound() { }

	// RVA: 0x218E890 Offset: 0x218E890 VA: 0x218E890
	private void PlayMarkCountSound() { }

	// RVA: 0x218E60C Offset: 0x218E60C VA: 0x218E60C
	private void PlaySound2D(ResourceID soundId) { }

	// RVA: 0x218E2B4 Offset: 0x218E2B4 VA: 0x218E2B4
	private void PlayTransitionAnimation() { }

	// RVA: 0x218E9A0 Offset: 0x218E9A0 VA: 0x218E9A0
	private void OnTransitionDelayFinished() { }

	// RVA: 0x218EA30 Offset: 0x218EA30 VA: 0x218EA30
	private void FinishTransition() { }

	// RVA: 0x218DD24 Offset: 0x218DD24 VA: 0x218DD24
	private void ApplyGuideConfig() { }

	// RVA: 0x218DF18 Offset: 0x218DF18 VA: 0x218DF18
	private void BindAward(HeroicMarkAwardSnapshot award) { }

	// RVA: 0x218EF84 Offset: 0x218EF84 VA: 0x218EF84
	private static void BindSlot(UISprite icon, UISprite modeIcon, UILabel label, EHeroicMarkType mode, int tier, Nullable<uint> count) { }

	// RVA: 0x218EE60 Offset: 0x218EE60 VA: 0x218EE60
	private static void BindCount(UILabel label, Nullable<uint> count) { }

	// RVA: 0x218F08C Offset: 0x218F08C VA: 0x218F08C
	private void LoadLoopEffects(EHeroicMarkType mode) { }

	// RVA: 0x218F2B0 Offset: 0x218F2B0 VA: 0x218F2B0
	private Transform GetLoopParent(EHeroicMarkRankType rank) { }

	// RVA: 0x218F1E8 Offset: 0x218F1E8 VA: 0x218F1E8
	private void ClearLoopEffects() { }

	// RVA: 0x218F448 Offset: 0x218F448 VA: 0x218F448
	public void OnTutorialMarkIncrement() { }

	// RVA: 0x218F818 Offset: 0x218F818 VA: 0x218F818
	private void PlayMarkOnce(EHeroicMarkRankType rank) { }

	// RVA: 0x218EC1C Offset: 0x218EC1C VA: 0x218EC1C
	private void PlayTutorialAnimation() { }

	// RVA: 0x218F660 Offset: 0x218F660 VA: 0x218F660
	private void PlayMarkTween(EHeroicMarkRankType rank) { }

	// RVA: 0x218FB40 Offset: 0x218FB40 VA: 0x218FB40
	private TweenScale GetMarkTween(EHeroicMarkRankType rank) { }

	// RVA: 0x218FA50 Offset: 0x218FA50 VA: 0x218FA50
	private void StopMarkTween() { }

	// RVA: 0x218F5A8 Offset: 0x218F5A8 VA: 0x218F5A8
	private bool IsSameAccount() { }

	// RVA: 0x218EB8C Offset: 0x218EB8C VA: 0x218EB8C
	private bool ValidateGuideContext() { }

	// RVA: 0x218FCD0 Offset: 0x218FCD0 VA: 0x218FCD0
	private void OnMoveDelayFinished() { }

	// RVA: 0x218FF28 Offset: 0x218FF28 VA: 0x218FF28
	private void OnModelLogout() { }

	// RVA: 0x218E930 Offset: 0x218E930 VA: 0x218E930
	private void CancelAnimationDelay() { }

	// RVA: 0x218FD60 Offset: 0x218FD60 VA: 0x218FD60
	private void OnTutorialAnimationFinished() { }

	// RVA: 0x218FF88 Offset: 0x218FF88 VA: 0x218FF88
	private void OnMarkIncrementDelayFinished() { }

	// RVA: 0x219009C Offset: 0x219009C VA: 0x219009C
	private void CompleteGuide() { }

	// RVA: 0x21901C4 Offset: 0x21901C4 VA: 0x21901C4
	private void OnHistoryMaskClick() { }

	// RVA: 0x2190250 Offset: 0x2190250 VA: 0x2190250 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x21903AC Offset: 0x21903AC VA: 0x21903AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2190518 Offset: 0x2190518 VA: 0x2190518
	public void OnMaskClick() { }

	// RVA: 0x218DC94 Offset: 0x218DC94 VA: 0x218DC94
	private void CloseGuide() { }

	// RVA: 0x2190578 Offset: 0x2190578 VA: 0x2190578
	public void .ctor() { }

	// RVA: 0x2190624 Offset: 0x2190624 VA: 0x2190624
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x219062C Offset: 0x219062C VA: 0x219062C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2190634 Offset: 0x2190634 VA: 0x2190634
	public void <>iFixBaseProxy_OnUIDestory() { }
}
