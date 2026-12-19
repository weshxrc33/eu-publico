// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFFWS03MainController : UIBigEventMainBaseController // TypeDefIndex: 14915
{

	// Fields
	private UIFFWS03MainView m_View; // 0x260
	private UIModelFFWS03 m_ModelFFWS03; // 0x268
	private UIBigEventTopBtnBaseController m_TopBtnCtrl; // 0x270
	private const string m_GuessGuideKey = "FFWS03GuideKey_";
	private const string m_TeamShowKey = "FFWS03TeamShowKey_";
	private const string m_AutoShowChampionKey = "FFWS03AutoShowChampionKey_";
	private const string m_AutoShowWarmUpKey = "FFWS03AutoShowWarmUpKey_";
	private bool m_AutoShowChampion; // 0x278
	private UICommonGuideController m_GuessGuideCtrl; // 0x280
	private UIFFWS03WarmUpController m_WarmUpCtrl; // 0x288

	// Methods

	// RVA: 0x17A2264 Offset: 0x17A2264 VA: 0x17A2264
	public static ResourceID GetResourceID() { }

	// RVA: 0x17A2310 Offset: 0x17A2310 VA: 0x17A2310 Slot: 79
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x17A2368 Offset: 0x17A2368 VA: 0x17A2368 Slot: 78
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x17A23C0 Offset: 0x17A23C0 VA: 0x17A23C0 Slot: 83
	public override string GetEntranceOverStateTipKey() { }

	// RVA: 0x17A2440 Offset: 0x17A2440 VA: 0x17A2440 Slot: 85
	public override UIBigEventPeakDayWndBaseController GetPeakDayWndCtrl() { }

	// RVA: 0x17A25AC Offset: 0x17A25AC VA: 0x17A25AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17A3418 Offset: 0x17A3418 VA: 0x17A3418 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x17A3818 Offset: 0x17A3818 VA: 0x17A3818 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17A3888 Offset: 0x17A3888 VA: 0x17A3888 Slot: 97
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17A3924 Offset: 0x17A3924 VA: 0x17A3924 Slot: 96
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17A3A84 Offset: 0x17A3A84 VA: 0x17A3A84
	private void FixedUpdate() { }

	// RVA: 0x17A3ED0 Offset: 0x17A3ED0 VA: 0x17A3ED0
	private void OnWarmUpClose() { }

	[IteratorStateMachine]
	// RVA: 0x17A3F60 Offset: 0x17A3F60 VA: 0x17A3F60
	private IEnumerator EnterAnimCoroutine() { }

	// RVA: 0x17A4034 Offset: 0x17A4034 VA: 0x17A4034
	private void OnBtnRuleClick() { }

	// RVA: 0x17A4198 Offset: 0x17A4198 VA: 0x17A4198
	private void OnPlayNormalClickSound() { }

	// RVA: 0x17A41EC Offset: 0x17A41EC VA: 0x17A41EC
	private void OnBtnManagerClick() { }

	// RVA: 0x17A4240 Offset: 0x17A4240 VA: 0x17A4240
	private void OnBtnGuessClick() { }

	// RVA: 0x17A43F0 Offset: 0x17A43F0 VA: 0x17A43F0
	public void RefreshBtnTipState() { }

	// RVA: 0x17A3C2C Offset: 0x17A3C2C VA: 0x17A3C2C
	private void OnBtnCupClick() { }

	// RVA: 0x17A4BD4 Offset: 0x17A4BD4 VA: 0x17A4BD4 Slot: 87
	public override void RefreshView() { }

	// RVA: 0x17A4F00 Offset: 0x17A4F00 VA: 0x17A4F00
	public void .ctor() { }

	// RVA: 0x17A4F08 Offset: 0x17A4F08 VA: 0x17A4F08
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x17A4F10 Offset: 0x17A4F10 VA: 0x17A4F10
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x17A4F18 Offset: 0x17A4F18 VA: 0x17A4F18
	public string <>iFixBaseProxy_GetEntranceOverStateTipKey() { }

	// RVA: 0x17A4F20 Offset: 0x17A4F20 VA: 0x17A4F20
	public UIBigEventPeakDayWndBaseController <>iFixBaseProxy_GetPeakDayWndCtrl() { }

	// RVA: 0x17A4F28 Offset: 0x17A4F28 VA: 0x17A4F28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17A4F30 Offset: 0x17A4F30 VA: 0x17A4F30
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x17A4F38 Offset: 0x17A4F38 VA: 0x17A4F38
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x17A4F40 Offset: 0x17A4F40 VA: 0x17A4F40
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x17A4F48 Offset: 0x17A4F48 VA: 0x17A4F48
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x17A4F50 Offset: 0x17A4F50 VA: 0x17A4F50
	public void <>iFixBaseProxy_RefreshView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <EnterAnimCoroutine>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14914
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFFWS03MainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17A4008 Offset: 0x17A4008 VA: 0x17A4008
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17A4F58 Offset: 0x17A4F58 VA: 0x17A4F58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17A4F5C Offset: 0x17A4F5C VA: 0x17A4F5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17A5218 Offset: 0x17A5218 VA: 0x17A5218 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17A5220 Offset: 0x17A5220 VA: 0x17A5220 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17A5260 Offset: 0x17A5260 VA: 0x17A5260 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
