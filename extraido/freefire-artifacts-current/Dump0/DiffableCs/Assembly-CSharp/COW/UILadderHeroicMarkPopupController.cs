// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderHeroicMarkPopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17263
{

	// Fields
	private UILadderHeroicMarkPopupView m_View; // 0xF0
	private const string ANIM_END = "AnimEnd";
	private const string ANIM_FIRST = "FX_UI_LaddeHeroicMarkPopupFirst";
	private const string ANIM_LEVELUP = "FX_UI_LaddeHeroicMarkPopupLevelUp";
	private const string ANIM_MASTER_LEVELUP = "FX_UI_LaddeHeroicMarkPopup03";
	private const string ANIM_GRANDMASTER_LEVELUP = "FX_UI_LaddeHeroicMarkPopupGrandMaster";
	private const string ANIM_NEW_MARK_IN = "UIFX_HeroicMark_Grandmaster_In_01";
	private const string ANIM_MARK_COUNT_IN = "UIFX_HeroicMark_Grandmaster_In_02";
	private const string ANIM_FIRST_NEW_MARK_IN = "UIFX_HeroicMark_Grandmaster_First_In";
	private const string ANIM_POPUP_IN = "UIFX_HeroicMark_UILadderHeroicMarkPopup_In";
	private const string ANIM_POPUP_OUT = "UIFX_HeroicMark_UILadderHeroicMarkPopup_Out";
	private const string TutorialSplitEvent = "HeroicMarkSplitIntro";
	private const float AwardDuration = 2;
	private const float PopupOutDuration = 0.2;
	private static readonly string[] NewMarkNameKeys; // 0x0
	private bool EnableSkip; // 0xF8
	private UIModelProfile m_Model; // 0x100
	private bool m_NewMarkAward; // 0x108
	private bool m_PresentationStarted; // 0x109
	private bool m_AwardAnimationStarted; // 0x10A
	private bool m_TutorialUsesAnimationEvent; // 0x10B
	private bool m_UsesTutorial; // 0x10C
	private bool m_Closing; // 0x10D
	private HeroicMarkAwardSnapshot m_PendingGuideAward; // 0x110
	private ulong m_AwardAccount; // 0x118
	private UIHeroicMarkSplitIntroController m_SplitGuide; // 0x120
	private string m_NewAnimationName; // 0x128
	private Animation m_NewContentAnimation; // 0x130
	private GameObject m_NewMarkInEffect; // 0x138
	private BaseGame m_DelayGame; // 0x140
	private uint m_AwardDelayId; // 0x148
	private uint m_PopupOutDelayId; // 0x14C

	// Properties
	private bool IsPresentationFeatureOpen { get; }

	// Methods

	// RVA: 0x219063C Offset: 0x219063C VA: 0x219063C
	private bool get_IsPresentationFeatureOpen() { }

	// RVA: 0x21906C8 Offset: 0x21906C8 VA: 0x21906C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2190774 Offset: 0x2190774 VA: 0x2190774 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2190D60 Offset: 0x2190D60 VA: 0x2190D60 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2191020 Offset: 0x2191020 VA: 0x2191020 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2191158 Offset: 0x2191158 VA: 0x2191158 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x21911B8 Offset: 0x21911B8 VA: 0x21911B8 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2191258 Offset: 0x2191258 VA: 0x2191258
	private void OnMaskClick() { }

	// RVA: 0x21914B4 Offset: 0x21914B4 VA: 0x21914B4
	public void PlayAwardOrGuide(HeroicMarkAwardSnapshot award) { }

	// RVA: 0x2191804 Offset: 0x2191804 VA: 0x2191804
	private void ShowPreparedAward(HeroicMarkAwardSnapshot award, bool guideFlagsReady) { }

	// RVA: 0x2191A90 Offset: 0x2191A90 VA: 0x2191A90 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2191CBC Offset: 0x2191CBC VA: 0x2191CBC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2191924 Offset: 0x2191924 VA: 0x2191924
	private void BeginAwardPresentation(HeroicMarkAwardSnapshot award, bool showGuide) { }

	// RVA: 0x21922F8 Offset: 0x21922F8 VA: 0x21922F8
	private void ShowPendingGuide() { }

	// RVA: 0x2192554 Offset: 0x2192554 VA: 0x2192554
	private bool TryPlayPopupAnimation(string clipName) { }

	// RVA: 0x21926B8 Offset: 0x21926B8 VA: 0x21926B8
	private void OnTutorialClosed() { }

	// RVA: 0x2192740 Offset: 0x2192740 VA: 0x2192740
	public void PlayFirstMasterAnim(EHeroicMarkType t, uint valAfter) { }

	// RVA: 0x2192B88 Offset: 0x2192B88 VA: 0x2192B88
	public void PlayFirstGrandMasterAnim(EHeroicMarkType t, uint valAfter) { }

	// RVA: 0x2192FA0 Offset: 0x2192FA0 VA: 0x2192FA0
	public void PlayAnim(EHeroicMarkType t, uint valBefore, uint valAfter, EHeroicMarkRankType markRank = 1) { }

	// RVA: 0x2191D30 Offset: 0x2191D30 VA: 0x2191D30
	private void PlayNewMarkAnim(EHeroicMarkType mode, EHeroicMarkRankType markRank, uint before, uint after) { }

	// RVA: 0x2193BB0 Offset: 0x2193BB0 VA: 0x2193BB0
	private void ShowNewMarkFinalState() { }

	// RVA: 0x2190EDC Offset: 0x2190EDC VA: 0x2190EDC
	private void StopNewMarkEffects() { }

	// RVA: 0x2193580 Offset: 0x2193580 VA: 0x2193580
	private bool BindNewMarkData(EHeroicMarkType mode, EHeroicMarkRankType markRank, uint before, uint after) { }

	// RVA: 0x2193FE0 Offset: 0x2193FE0 VA: 0x2193FE0
	private bool BindTutorialLegacyMarkData(HeroicMarkAwardSnapshot award) { }

	// RVA: 0x21943C8 Offset: 0x21943C8 VA: 0x21943C8
	private static EHeroicMarkRankType GetTutorialLegacyRank(HeroicMarkAwardSnapshot award) { }

	// RVA: 0x2194434 Offset: 0x2194434 VA: 0x2194434
	private bool BindTutorialLegacySlot(UISprite icon, UISprite modeIcon, HeroicMarkData data, EHeroicMarkType mode, EHeroicMarkRankType rank) { }

	// RVA: 0x2190BC0 Offset: 0x2190BC0 VA: 0x2190BC0
	private void SetAwardContentVisible(bool legacy, bool newAward) { }

	// RVA: 0x2192AE0 Offset: 0x2192AE0 VA: 0x2192AE0
	private void PrepareLegacyPresentation() { }

	[SkipRename]
	// RVA: 0x21947DC Offset: 0x21947DC VA: 0x21947DC
	public void OnNewMarkAwardAnimationEnd() { }

	// RVA: 0x21948A0 Offset: 0x21948A0 VA: 0x21948A0
	private void FinishNewMarkAnimations() { }

	// RVA: 0x2194A5C Offset: 0x2194A5C VA: 0x2194A5C
	private void OnTutorialAwardAnimationFinished() { }

	// RVA: 0x2193F0C Offset: 0x2193F0C VA: 0x2193F0C
	private void FinishAwardPresentation() { }

	// RVA: 0x2194C38 Offset: 0x2194C38 VA: 0x2194C38
	private void OnAwardDelayFinished() { }

	// RVA: 0x2194CC8 Offset: 0x2194CC8 VA: 0x2194CC8
	private void OnPopupOutFinished() { }

	// RVA: 0x21913C0 Offset: 0x21913C0 VA: 0x21913C0
	private bool ValidateAwardContext() { }

	// RVA: 0x2194E1C Offset: 0x2194E1C VA: 0x2194E1C
	private void OnModelLogout() { }

	// RVA: 0x2190E58 Offset: 0x2190E58 VA: 0x2190E58
	private void CancelAnimationDelays() { }

	// RVA: 0x2193C60 Offset: 0x2193C60 VA: 0x2193C60
	internal static void PlayNewMarkSound() { }

	// RVA: 0x2194EA0 Offset: 0x2194EA0 VA: 0x2194EA0
	private void OnAnimEvtOccur(string data) { }

	// RVA: 0x2195004 Offset: 0x2195004 VA: 0x2195004
	public void .ctor() { }

	// RVA: 0x219500C Offset: 0x219500C VA: 0x219500C
	private static void .cctor() { }

	// RVA: 0x2195120 Offset: 0x2195120 VA: 0x2195120
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2195128 Offset: 0x2195128 VA: 0x2195128
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2195130 Offset: 0x2195130 VA: 0x2195130
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2195138 Offset: 0x2195138 VA: 0x2195138
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x2195140 Offset: 0x2195140 VA: 0x2195140
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 17262
{

	// Fields
	public UILadderHeroicMarkPopupController <>4__this; // 0x10
	public HeroicMarkAwardSnapshot award; // 0x18
	public ulong account; // 0x20

	// Methods

	// RVA: 0x21917FC Offset: 0x21917FC VA: 0x21917FC
	public void .ctor() { }

	// RVA: 0x2195148 Offset: 0x2195148 VA: 0x2195148
	internal void <PlayAwardOrGuide>b__0(bool success) { }
}
