// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSkillShowPanelController : UIBaseController, EEKHNALAGEO // TypeDefIndex: 22042
{

	// Fields
	private UIHudSkillShowPanelView m_View; // 0xB0
	private UIImmortalityCountdownTimerController m_immortalityTimerCtrl; // 0xB8
	private UIImmortalityCountdownTimerSF50Controller m_sfReaperTimerCtrl; // 0xC0
	private UIImmortalityCountdownTimerCarni25DanceController m_carni25DanceTimerCtrl; // 0xC8
	private uint m_nDelayCallHideImmortalitySuccessKilledEffect; // 0xD0
	private uint m_immortalitySuccessKilledEffectId; // 0xD4
	private uint m_nDelayCallHideCluBeScanTips; // 0xD8
	private UIHudBeMarkredTipsController m_UIHudBeMarkredTipsController; // 0xE0
	private uint m_nDelayCallHideDetectiveScanBeMarkedTips; // 0xE8
	private UIHudDetectiveScanBeMarkedTipsController m_UIHudDetectiveScanBeMarkedTipsController; // 0xF0
	private UIHudJammerCounterInfoController m_UIHudJammerCounterInfoController; // 0xF8
	private UIHudDetectiveScanTipsController m_UIHudDetectiveScanTipsController; // 0x100
	private uint m_nDelayCallHideDetectiveScanReadBar; // 0x108
	private UIHudSkillShowPanelController.DetectiveScanReadBarState m_DetectiveScanReadBarState; // 0x10C
	private Queue<UIHudSkillShowPanelController.DetectiveScanReadBarState> m_DetectiveScanReadBarQueue; // 0x130
	private const byte DetectiveScanStageFirst = 1;
	private const byte DetectiveScanStageThird = 3;
	private const float DetectiveScanWarningPriority = 340282350000000000000000000000000000000;
	private const float DetectiveScanCounterDefaultDuration = 3;
	private static bool s_DetectiveScanWarningShowing; // 0x0
	private Dictionary<HMGPJFPFGNN, float> m_dicLastMarkTime; // 0x138
	private Transform CachedTransform; // 0x140
	private VisualInstanceHolder m_HintIconHolder; // 0x148
	private Dictionary<uint, float> m_dicLastHintTime; // 0x150
	private uint m_DelayCallHideSimpleHintGo; // 0x158
	private float m_AuroraBoyTipsTime; // 0x15C
	private float m_MorseScanExposureTipsTime; // 0x160

	// Methods

	// RVA: 0x38DF418 Offset: 0x38DF418 VA: 0x38DF418
	public static bool IsDetectiveScanWarningShowing() { }

	// RVA: 0x38DF4A0 Offset: 0x38DF4A0 VA: 0x38DF4A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38DF54C Offset: 0x38DF54C VA: 0x38DF54C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x38E00F8 Offset: 0x38E00F8 VA: 0x38E00F8
	private void OnClear() { }

	[IDTag(1)]
	// RVA: 0x38E03BC Offset: 0x38E03BC VA: 0x38E03BC
	private void OnClear(ObserverSwitchContext ctx) { }

	// RVA: 0x38E047C Offset: 0x38E047C VA: 0x38E047C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38E0164 Offset: 0x38E0164 VA: 0x38E0164
	private void HideAllOtherHintIcon(bool forceDetectiveScanWarning = false) { }

	// RVA: 0x38E0C8C Offset: 0x38E0C8C VA: 0x38E0C8C
	private void OnJammerCounterNotify() { }

	// RVA: 0x38E0C18 Offset: 0x38E0C18 VA: 0x38E0C18
	private void HideJammerCounterInfo() { }

	// RVA: 0x38E02D0 Offset: 0x38E02D0 VA: 0x38E02D0
	private void HideImmortalitySuccessKilledEffect() { }

	// RVA: 0x38E0ED4 Offset: 0x38E0ED4 VA: 0x38E0ED4
	private void OnPlayerSkillImmortalitySuccessKilled() { }

	// RVA: 0x38E104C Offset: 0x38E104C VA: 0x38E104C
	private ResourceID GetSkillUIEffect(int effectIndex) { }

	// RVA: 0x38E061C Offset: 0x38E061C VA: 0x38E061C
	private void OnHideImmortalityTimer() { }

	// RVA: 0x38E1230 Offset: 0x38E1230 VA: 0x38E1230
	private void OnShowImmortalityTimer(float startTimer, float timer) { }

	// RVA: 0x38E131C Offset: 0x38E131C VA: 0x38E131C
	private void OnShowBeCluScanTips(UiDetectiveBemarkedNotifyContext data) { }

	// RVA: 0x38E1800 Offset: 0x38E1800 VA: 0x38E1800
	private void ShowCluBeScanTips(byte scanType) { }

	// RVA: 0x38E0708 Offset: 0x38E0708 VA: 0x38E0708
	private void HideCluBeScanTips() { }

	// RVA: 0x38E1BA4 Offset: 0x38E1BA4 VA: 0x38E1BA4
	private void OnDetectiveScanTipsNotify(UiDetectiveScanTipsNotifyContext ctx) { }

	// RVA: 0x38E1CE4 Offset: 0x38E1CE4 VA: 0x38E1CE4
	private void ShowDetectiveScanTips(byte enemyCount) { }

	// RVA: 0x38E0B2C Offset: 0x38E0B2C VA: 0x38E0B2C
	private void HideDetectiveScanTips() { }

	// RVA: 0x38E2064 Offset: 0x38E2064 VA: 0x38E2064
	private void OnDetectiveScanReadBarNotify(UiDetectiveScanReadBarNotifyContext ctx) { }

	// RVA: 0x38E24EC Offset: 0x38E24EC VA: 0x38E24EC
	private void OnDetectiveScanCounterNotify(UiDetectiveScanCounterNotifyContext ctx) { }

	// RVA: 0x38E260C Offset: 0x38E260C VA: 0x38E260C
	private bool TryConsumeDetectiveScanWarningForCounter(uint castPlayerID) { }

	// RVA: 0x38E2308 Offset: 0x38E2308 VA: 0x38E2308
	private void ShowDetectiveScanReadBar() { }

	// RVA: 0x38E0850 Offset: 0x38E0850 VA: 0x38E0850
	private void HideDetectiveScanReadBar() { }

	// RVA: 0x38E2918 Offset: 0x38E2918 VA: 0x38E2918
	private void OnDetectiveScanReadBarFinished() { }

	// RVA: 0x38E2F78 Offset: 0x38E2F78 VA: 0x38E2F78
	private bool ShowNextDetectiveScanReadBar() { }

	// RVA: 0x38E22A8 Offset: 0x38E22A8 VA: 0x38E22A8
	private bool IsDetectiveScanWarningActive() { }

	// RVA: 0x38E0A3C Offset: 0x38E0A3C VA: 0x38E0A3C
	private bool HasDetectiveScanWarning() { }

	// RVA: 0x38E2A08 Offset: 0x38E2A08 VA: 0x38E2A08
	private void SetDetectiveScanWarningShowing(bool showing) { }

	// RVA: 0x38E168C Offset: 0x38E168C VA: 0x38E168C
	private void ShowDetectiveScanNormalTip(DetectiveScanBeMarkedTipsState state, float duration) { }

	// RVA: 0x38E30E4 Offset: 0x38E30E4 VA: 0x38E30E4
	private void PlayDetectiveScanNormalTipSound(DetectiveScanBeMarkedTipsState state) { }

	// RVA: 0x38E2CA4 Offset: 0x38E2CA4 VA: 0x38E2CA4
	private void ShowDetectiveScanBeMarkedTips(DetectiveScanBeMarkedTipsState state, float duration, float elapsed = 0) { }

	// RVA: 0x38E0944 Offset: 0x38E0944 VA: 0x38E0944
	private void HideDetectiveScanBeMarkedTips() { }

	// RVA: 0x38E2B1C Offset: 0x38E2B1C VA: 0x38E2B1C
	private void CancelDelayHideDetectiveScanBeMarkedTips() { }

	// RVA: 0x38E15A0 Offset: 0x38E15A0 VA: 0x38E15A0
	private bool IsDetectiveScanSkill(uint skillID) { }

	// RVA: 0x38E3268 Offset: 0x38E3268 VA: 0x38E3268
	private void ShowSimpleHintWithCdEventWrapper(UiShowSimpleHintContext ctx) { }

	// RVA: 0x38E3314 Offset: 0x38E3314 VA: 0x38E3314
	private void ShowSimpleHintWithCd(ResourceID hintResId, ResourceID sfxId, float duration, float hintCd, bool setTopPivotPos = true) { }

	// RVA: 0x38E3580 Offset: 0x38E3580 VA: 0x38E3580
	private void ShowSimpleHintGo(ResourceID resId, float duration, bool setTopPivotPos = true, VisualInstanceHolder.OnInstanceAttached attachedCallback) { }

	// RVA: 0x38E0540 Offset: 0x38E0540 VA: 0x38E0540
	private void HideSimpleHintGo() { }

	// RVA: 0x38E3830 Offset: 0x38E3830 VA: 0x38E3830
	private void OnHinderFail() { }

	// RVA: 0x38E3934 Offset: 0x38E3934 VA: 0x38E3934
	private void ShowFlyingRevivePetHint(int teamIndex, string name) { }

	// RVA: 0x38E3AC0 Offset: 0x38E3AC0 VA: 0x38E3AC0
	private void OnFlyingRevivePetHintAttached(GameObject instance, int teamIndex, string name) { }

	// RVA: 0x38E3BFC Offset: 0x38E3BFC VA: 0x38E3BFC
	private void ShowGeekSpiderBombFindEnemyTips(float lastTime, byte hitCnt) { }

	// RVA: 0x38E3DA8 Offset: 0x38E3DA8 VA: 0x38E3DA8
	private void OnGeekSpiderBombFindEnemyTipsAttached(GameObject instance, byte hitCnt) { }

	// RVA: 0x38E4038 Offset: 0x38E4038 VA: 0x38E4038
	private void Show2NBGPShadowFindEnemyTips(float lastTime) { }

	// RVA: 0x38E41E4 Offset: 0x38E41E4 VA: 0x38E41E4
	private void ShowIIVTempleBeMarkedTip(float lastTime) { }

	// RVA: 0x38E42A8 Offset: 0x38E42A8 VA: 0x38E42A8
	private void ShowAuroraBoyTips(uint durationMilliSec, uint cdMilliSec) { }

	// RVA: 0x38E445C Offset: 0x38E445C VA: 0x38E445C
	private void ShowMorseScanExposureTips(uint durationMilliSec, uint cdMilliSec) { }

	// RVA: 0x38E461C Offset: 0x38E461C VA: 0x38E461C
	private void OnEnergyDeviceAward(uint awardID) { }

	// RVA: 0x38E4794 Offset: 0x38E4794 VA: 0x38E4794 Slot: 59
	public void OnHintShow() { }

	// RVA: 0x38E47F0 Offset: 0x38E47F0 VA: 0x38E47F0 Slot: 60
	public void OnHintHide() { }

	// RVA: 0x38E4854 Offset: 0x38E4854 VA: 0x38E4854 Slot: 56
	public uint GetHintType() { }

	// RVA: 0x38E48B4 Offset: 0x38E48B4 VA: 0x38E48B4 Slot: 57
	public float GetHintPriority() { }

	// RVA: 0x38E4930 Offset: 0x38E4930 VA: 0x38E4930 Slot: 58
	public bool IsHintShowing() { }

	// RVA: 0x38E4B90 Offset: 0x38E4B90 VA: 0x38E4B90
	private void SFRolePlayerLocalPlayerBeReaper(SFRolePlayLocalPlayerBeReaperContext ctx) { }

	// RVA: 0x38E4F44 Offset: 0x38E4F44 VA: 0x38E4F44
	private void OnCarni25GPDanceDebuff(Carni25gpDanceDebuffContext ctx) { }

	// RVA: 0x38E4FAC Offset: 0x38E4FAC VA: 0x38E4FAC
	public void .ctor() { }

	// RVA: 0x38E5114 Offset: 0x38E5114 VA: 0x38E5114
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38E511C Offset: 0x38E511C VA: 0x38E511C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DetectiveScanReadBarState // TypeDefIndex: 22038
{

	// Fields
	public Vector3 SkillCenterPos; // 0x0
	public uint CastPlayerID; // 0xC
	public uint SkillID; // 0x10
	public float StartTime; // 0x14
	public float Duration; // 0x18
	public bool IsActive; // 0x1C

	// Properties
	public float Elapsed { get; }
	public float RemainingDuration { get; }

	// Methods

	// RVA: 0x38E2BD8 Offset: 0x38E2BD8 VA: 0x38E2BD8
	public float get_Elapsed() { }

	// RVA: 0x38E2894 Offset: 0x38E2894 VA: 0x38E2894
	public float get_RemainingDuration() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22039
{

	// Fields
	public static readonly UIHudSkillShowPanelController.<>c <>9; // 0x0
	public static Func<uint, string> <>9__70_0; // 0x8
	public static VisualInstanceHolder.OnInstanceAttached <>9__71_0; // 0x10

	// Methods

	// RVA: 0x38E5214 Offset: 0x38E5214 VA: 0x38E5214
	private static void .cctor() { }

	// RVA: 0x38E5278 Offset: 0x38E5278 VA: 0x38E5278
	public void .ctor() { }

	// RVA: 0x38E5280 Offset: 0x38E5280 VA: 0x38E5280
	internal string <OnGeekSpiderBombFindEnemyTipsAttached>b__70_0(uint cnt) { }

	// RVA: 0x38E5308 Offset: 0x38E5308 VA: 0x38E5308
	internal void <Show2NBGPShadowFindEnemyTips>b__71_0(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 22040
{

	// Fields
	public UIHudSkillShowPanelController <>4__this; // 0x10
	public int teamIndex; // 0x18
	public string name; // 0x20

	// Methods

	// RVA: 0x38E3AB8 Offset: 0x38E3AB8 VA: 0x38E3AB8
	public void .ctor() { }

	// RVA: 0x38E543C Offset: 0x38E543C VA: 0x38E543C
	internal void <ShowFlyingRevivePetHint>b__0(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 22041
{

	// Fields
	public UIHudSkillShowPanelController <>4__this; // 0x10
	public byte hitCnt; // 0x18

	// Methods

	// RVA: 0x38E3DA0 Offset: 0x38E3DA0 VA: 0x38E3DA0
	public void .ctor() { }

	// RVA: 0x38E5460 Offset: 0x38E5460 VA: 0x38E5460
	internal void <ShowGeekSpiderBombFindEnemyTips>b__0(GameObject instance) { }
}
