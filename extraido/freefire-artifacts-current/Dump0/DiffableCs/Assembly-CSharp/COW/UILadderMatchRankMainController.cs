// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchRankMainController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17313
{

	// Fields
	private UILadderMatchRankMainView m_View; // 0xB0
	private UILadderMatchSeasonMiniInfo_2027Controller m_SeasonMiniInfoCtrl; // 0xB8
	private UILadderMatchRankYearBox_2027Controller m_LadderMatchBoxCtrl; // 0xC0
	private UILadderMatchSeasonCertificationController m_SeasonCertificationCtrl; // 0xC8
	private UIModelLadderMatch m_ModelLadderBR; // 0xD0
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xD8
	private JAOINJHFCPM m_MatchMode; // 0xE0
	private bool m_IsSeasonSwitchPage; // 0xE4
	private bool m_IsTakePhotoMode; // 0xE5
	private Action<NDBAPALGBFN, JAOINJHFCPM> m_OnSeasonEndCountDownFinished; // 0xE8

	// Properties
	public EShareLadderIconType ShareLadderIconType { get; }

	// Methods

	// RVA: 0x21CA0D4 Offset: 0x21CA0D4 VA: 0x21CA0D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x21CA188 Offset: 0x21CA188 VA: 0x21CA188 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21CA548 Offset: 0x21CA548 VA: 0x21CA548 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21CA3F0 Offset: 0x21CA3F0 VA: 0x21CA3F0
	private void InitChildControllers() { }

	// RVA: 0x21CA5AC Offset: 0x21CA5AC VA: 0x21CA5AC
	private void OnEnable() { }

	// RVA: 0x21CA698 Offset: 0x21CA698 VA: 0x21CA698
	private void OnDisable() { }

	[IteratorStateMachine]
	// RVA: 0x21CA728 Offset: 0x21CA728 VA: 0x21CA728
	private IEnumerator InitRankYearBoxDelay() { }

	// RVA: 0x21CA804 Offset: 0x21CA804 VA: 0x21CA804
	private void InitRankYearBox() { }

	// RVA: 0x21CA95C Offset: 0x21CA95C VA: 0x21CA95C
	public EShareLadderIconType get_ShareLadderIconType() { }

	// RVA: 0x21CA9C4 Offset: 0x21CA9C4 VA: 0x21CA9C4
	public void SetSeasonEndCountDownCallback(Action<NDBAPALGBFN, JAOINJHFCPM> onFinished) { }

	// RVA: 0x21CAA48 Offset: 0x21CAA48 VA: 0x21CAA48
	public void SetViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21CAE64 Offset: 0x21CAE64 VA: 0x21CAE64
	public void SetTakePhotoViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21CAF50 Offset: 0x21CAF50 VA: 0x21CAF50
	public void SetSeasonSwitchViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21CB070 Offset: 0x21CB070 VA: 0x21CB070
	public void RefreshSeasonHeader() { }

	// RVA: 0x21CB0D8 Offset: 0x21CB0D8 VA: 0x21CB0D8
	public void RefreshToggleRank() { }

	// RVA: 0x21CB140 Offset: 0x21CB140 VA: 0x21CB140
	public void RefreshToggleAndStartBtnView(bool hideToggleButton) { }

	// RVA: 0x21CB1B4 Offset: 0x21CB1B4 VA: 0x21CB1B4
	public void RefreshCurPage() { }

	// RVA: 0x21CB224 Offset: 0x21CB224 VA: 0x21CB224
	public void ShowLadderRankGuide() { }

	// RVA: 0x21CB28C Offset: 0x21CB28C VA: 0x21CB28C
	public bool TryShowRankYearChestGuide() { }

	// RVA: 0x21CB4DC Offset: 0x21CB4DC VA: 0x21CB4DC
	public void ShowSeasonHeaderScreenshotState(bool value) { }

	// RVA: 0x21CB550 Offset: 0x21CB550 VA: 0x21CB550
	public void CancelSeasonEndCountDown() { }

	// RVA: 0x21CB5B8 Offset: 0x21CB5B8 VA: 0x21CB5B8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21CB66C Offset: 0x21CB66C VA: 0x21CB66C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21CB718 Offset: 0x21CB718 VA: 0x21CB718 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21CB81C Offset: 0x21CB81C VA: 0x21CB81C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21CABE8 Offset: 0x21CABE8 VA: 0x21CABE8
	private void RefreshSeasonCertification() { }

	// RVA: 0x21CB8D8 Offset: 0x21CB8D8 VA: 0x21CB8D8
	private bool IsSeasonCertificationCertified() { }

	// RVA: 0x21CAB78 Offset: 0x21CAB78 VA: 0x21CAB78
	private bool ShouldShowLadderMatchBox(JAOINJHFCPM matchMode) { }

	// RVA: 0x21CB968 Offset: 0x21CB968 VA: 0x21CB968
	public void .ctor() { }

	// RVA: 0x21CB9F0 Offset: 0x21CB9F0 VA: 0x21CB9F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21CB9F8 Offset: 0x21CB9F8 VA: 0x21CB9F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21CBA00 Offset: 0x21CBA00 VA: 0x21CBA00
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21CBA08 Offset: 0x21CBA08 VA: 0x21CBA08
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitRankYearBoxDelay>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17312
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderMatchRankMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21CA7D8 Offset: 0x21CA7D8 VA: 0x21CA7D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21CBA10 Offset: 0x21CBA10 VA: 0x21CBA10 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21CBA14 Offset: 0x21CBA14 VA: 0x21CBA14 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21CBA9C Offset: 0x21CBA9C VA: 0x21CBA9C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21CBAA4 Offset: 0x21CBAA4 VA: 0x21CBAA4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21CBAE4 Offset: 0x21CBAE4 VA: 0x21CBAE4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
