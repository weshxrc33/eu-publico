// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaVideoPlayerController : UINavigationController // TypeDefIndex: 20839
{

	// Fields
	private UIGachaVideoNavigationView m_View; // 0x128
	private UIModelGacha m_ModelGacha; // 0x130
	private bool m_IsPlayActively; // 0x138
	private uint m_GachaId; // 0x13C
	private Action m_OnFinish; // 0x140
	private const string ForcePlayerWatchCG = "ForcePlayerWatchCG_{0}_{1}";
	private bool m_EnableForceWatch; // 0x148
	private float m_ForceWatchTime; // 0x14C
	private bool m_IsPlayByGachaFeature; // 0x150
	private ResourceID m_ResourceID; // 0x154

	// Methods

	// RVA: 0x329F360 Offset: 0x329F360 VA: 0x329F360
	public static ResourceID GetResourceID() { }

	// RVA: 0x329F40C Offset: 0x329F40C VA: 0x329F40C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x329F6C0 Offset: 0x329F6C0 VA: 0x329F6C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x329F9A0 Offset: 0x329F9A0 VA: 0x329F9A0 Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x329FA00 Offset: 0x329FA00 VA: 0x329FA00 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x329FBF4 Offset: 0x329FBF4 VA: 0x329FBF4
	public void SetEnableForceWatchTime(float time) { }

	// RVA: 0x329FC68 Offset: 0x329FC68 VA: 0x329FC68
	public void SetOnFinished(Action onfinish) { }

	// RVA: 0x329FCD0 Offset: 0x329FCD0 VA: 0x329FCD0
	public void SetIsPlayByGachaFeature(bool isPlayByGachaFeature) { }

	// RVA: 0x329FD38 Offset: 0x329FD38 VA: 0x329FD38
	public bool IsBlockAchievementTips() { }

	// RVA: 0x329FDC4 Offset: 0x329FDC4 VA: 0x329FDC4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x329FFD0 Offset: 0x329FFD0 VA: 0x329FFD0
	private void LoadAndPrepare() { }

	// RVA: 0x32A0720 Offset: 0x32A0720 VA: 0x32A0720
	private void OnVideoPrepared() { }

	// RVA: 0x32A0B3C Offset: 0x32A0B3C VA: 0x32A0B3C
	private void OnVideoEnded() { }

	// RVA: 0x329FA68 Offset: 0x329FA68 VA: 0x329FA68
	private void OnVideoMaskBtnClick() { }

	// RVA: 0x329F840 Offset: 0x329F840 VA: 0x329F840
	private void LogEventTypeFullScreenAnimation() { }

	// RVA: 0x32A0CBC Offset: 0x32A0CBC VA: 0x32A0CBC
	public void OnPauseVideo(bool paused) { }

	// RVA: 0x32A0780 Offset: 0x32A0780 VA: 0x32A0780
	public void StartPlay() { }

	// RVA: 0x32A0D54 Offset: 0x32A0D54 VA: 0x32A0D54
	private bool IsForceWatchFirstPlayCustomType(uint customType) { }

	// RVA: 0x32A0DC4 Offset: 0x32A0DC4 VA: 0x32A0DC4
	private void ForcePlayerWatchVideo() { }

	[IteratorStateMachine]
	// RVA: 0x32A1144 Offset: 0x32A1144 VA: 0x32A1144
	private IEnumerator CoForcePlayerWatchVideo() { }

	// RVA: 0x32A0488 Offset: 0x32A0488 VA: 0x32A0488
	public void SetupRenderer() { }

	// RVA: 0x32A0F78 Offset: 0x32A0F78 VA: 0x32A0F78
	private void TryDelayPlayCGTailSound() { }

	[IteratorStateMachine]
	// RVA: 0x32A1220 Offset: 0x32A1220 VA: 0x32A1220
	private IEnumerator CoDelayPlayCGTailSound(float delay, ResourceID soundID) { }

	// RVA: 0x32A131C Offset: 0x32A131C VA: 0x32A131C
	public void .ctor() { }

	// RVA: 0x32A13A4 Offset: 0x32A13A4 VA: 0x32A13A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32A13AC Offset: 0x32A13AC VA: 0x32A13AC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32A13B4 Offset: 0x32A13B4 VA: 0x32A13B4
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x32A13BC Offset: 0x32A13BC VA: 0x32A13BC
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x32A13C4 Offset: 0x32A13C4 VA: 0x32A13C4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoDelayPlayCGTailSound>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20837
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public ResourceID soundID; // 0x24

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32A12F0 Offset: 0x32A12F0 VA: 0x32A12F0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32A13CC Offset: 0x32A13CC VA: 0x32A13CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32A13D0 Offset: 0x32A13D0 VA: 0x32A13D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32A1520 Offset: 0x32A1520 VA: 0x32A1520 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32A1528 Offset: 0x32A1528 VA: 0x32A1528 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32A1568 Offset: 0x32A1568 VA: 0x32A1568 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoForcePlayerWatchVideo>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20838
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaVideoPlayerController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32A11F4 Offset: 0x32A11F4 VA: 0x32A11F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32A1570 Offset: 0x32A1570 VA: 0x32A1570 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32A1574 Offset: 0x32A1574 VA: 0x32A1574 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32A1664 Offset: 0x32A1664 VA: 0x32A1664 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32A166C Offset: 0x32A166C VA: 0x32A166C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32A16AC Offset: 0x32A16AC VA: 0x32A16AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
