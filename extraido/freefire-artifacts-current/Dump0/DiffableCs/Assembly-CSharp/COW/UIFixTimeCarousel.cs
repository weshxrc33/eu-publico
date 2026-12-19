// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
public class UIFixTimeCarousel : MonoBehaviour // TypeDefIndex: 14649
{

	// Fields
	public float IntervalSecs; // 0x20
	public float TransitionSecs; // 0x24
	public UIFixTimeCarousel.TransitionDirection Direction; // 0x28
	public UIProgressBar ProgressBar; // 0x30
	private bool m_Ready; // 0x38
	private bool m_IsProgressBarBind; // 0x39
	private int m_Index; // 0x3C
	private WaitForSeconds m_WaitForIntervalSecs; // 0x40
	private WaitForSeconds m_WaitForTransitionSecs; // 0x48
	private UIPanel m_Panel; // 0x50
	private Transform m_CarouselContainer; // 0x58
	private TweenPosition m_ContainerTweenPosition; // 0x60
	private IFixTimeCarouselItem m_PrevInstance; // 0x68
	private IFixTimeCarouselItem m_CurInstance; // 0x70
	private Coroutine m_LoopTransitionCoroutine; // 0x78
	private CarouselItemGenerator m_ItemGenerator; // 0x80
	private UIFixTimeCarousel.CarouselItemEnterHandler m_ItemEnterHandler; // 0x88
	private List<object> m_ViewDataList; // 0x90

	// Properties
	public bool IsReady { get; }
	public bool IsPlayed { get; }
	private float IntervalOffset { get; }
	private bool IsPlaying { get; }

	// Methods

	// RVA: 0x1678510 Offset: 0x1678510 VA: 0x1678510
	public bool get_IsReady() { }

	// RVA: 0x1678568 Offset: 0x1678568 VA: 0x1678568
	public bool get_IsPlayed() { }

	// RVA: 0x16785C8 Offset: 0x16785C8 VA: 0x16785C8
	private float get_IntervalOffset() { }

	// RVA: 0x1678640 Offset: 0x1678640 VA: 0x1678640
	private bool get_IsPlaying() { }

	// RVA: 0x16786A0 Offset: 0x16786A0 VA: 0x16786A0
	private void Awake() { }

	// RVA: 0x1678828 Offset: 0x1678828 VA: 0x1678828
	private void OnDisable() { }

	// RVA: 0x1678950 Offset: 0x1678950 VA: 0x1678950
	private bool ConfigurationCheck() { }

	// RVA: 0x16786F8 Offset: 0x16786F8 VA: 0x16786F8
	private void BindComponents() { }

	// RVA: 0x1678A28 Offset: 0x1678A28 VA: 0x1678A28
	private void BindGenerator(CarouselItemGenerator generator) { }

	// RVA: 0x1678B10 Offset: 0x1678B10 VA: 0x1678B10
	private void SetViewData(List<object> viewDataList) { }

	// RVA: 0x1678B78 Offset: 0x1678B78 VA: 0x1678B78
	private void CreateContainer() { }

	// RVA: 0x1678D14 Offset: 0x1678D14 VA: 0x1678D14
	private void CreateCarouselItems() { }

	// RVA: 0x1678F1C Offset: 0x1678F1C VA: 0x1678F1C
	private void TryStopTweenPosition() { }

	// RVA: 0x1678FF0 Offset: 0x1678FF0 VA: 0x1678FF0
	private void ResetPositionOnStart() { }

	// RVA: 0x1679290 Offset: 0x1679290 VA: 0x1679290
	private void ResetPositionOnTransition() { }

	// RVA: 0x1679520 Offset: 0x1679520 VA: 0x1679520
	private void PopulateOnStart() { }

	// RVA: 0x16796AC Offset: 0x16796AC VA: 0x16796AC
	private void PopulateOnTransition(object prevViewData) { }

	// RVA: 0x16798E4 Offset: 0x16798E4 VA: 0x16798E4
	private void StartTweenPosition() { }

	// RVA: 0x1679A8C Offset: 0x1679A8C VA: 0x1679A8C
	private void RefreshLoopingComponents(bool visible) { }

	// RVA: 0x1679B1C Offset: 0x1679B1C VA: 0x1679B1C
	private void NotifyCarouselItemEntered() { }

	[IteratorStateMachine]
	// RVA: 0x1679BD8 Offset: 0x1679BD8 VA: 0x1679BD8
	private IEnumerator TickDuringInterval() { }

	[IteratorStateMachine]
	// RVA: 0x1679CAC Offset: 0x1679CAC VA: 0x1679CAC
	private IEnumerator LoopTransition() { }

	// RVA: 0x16788CC Offset: 0x16788CC VA: 0x16788CC
	private void TryStopLoopTransition() { }

	// RVA: 0x1679D80 Offset: 0x1679D80 VA: 0x1679D80
	private void StartLoopTransition() { }

	// RVA: 0x1679E78 Offset: 0x1679E78 VA: 0x1679E78
	public void Prepare(CarouselItemGenerator generator) { }

	// RVA: 0x1679FFC Offset: 0x1679FFC VA: 0x1679FFC
	public void Play(List<object> viewDataList) { }

	// RVA: 0x167A1F8 Offset: 0x167A1F8 VA: 0x167A1F8
	public void Resume() { }

	// RVA: 0x167A378 Offset: 0x167A378 VA: 0x167A378
	public void Reset() { }

	// RVA: 0x167A4B8 Offset: 0x167A4B8 VA: 0x167A4B8
	public void BindItemEnterHandler(UIFixTimeCarousel.CarouselItemEnterHandler handler) { }

	// RVA: 0x167A60C Offset: 0x167A60C VA: 0x167A60C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TransitionDirection // TypeDefIndex: 14645
{

	// Fields
	public int value__; // 0x0
	public const UIFixTimeCarousel.TransitionDirection Horizontal = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CarouselItemEnterHandler : MulticastDelegate // TypeDefIndex: 14646
{

	// Methods

	// RVA: 0x167A684 Offset: 0x167A684 VA: 0x167A684
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x167A728 Offset: 0x167A728 VA: 0x167A728 Slot: 13
	public virtual void Invoke(int viewDataIndex, object viewData);

	// RVA: 0x167A73C Offset: 0x167A73C VA: 0x167A73C Slot: 14
	public virtual IAsyncResult BeginInvoke(int viewDataIndex, object viewData, AsyncCallback callback, object object);

	// RVA: 0x167A7FC Offset: 0x167A7FC VA: 0x167A7FC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoopTransition>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14647
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFixTimeCarousel <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1679D54 Offset: 0x1679D54 VA: 0x1679D54
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x167A808 Offset: 0x167A808 VA: 0x167A808 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x167A80C Offset: 0x167A80C VA: 0x167A80C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x167A9E4 Offset: 0x167A9E4 VA: 0x167A9E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x167A9EC Offset: 0x167A9EC VA: 0x167A9EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x167AA2C Offset: 0x167AA2C VA: 0x167AA2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TickDuringInterval>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14648
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFixTimeCarousel <>4__this; // 0x20
	private float <accumulated>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1679C80 Offset: 0x1679C80 VA: 0x1679C80
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x167AA34 Offset: 0x167AA34 VA: 0x167AA34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x167AA38 Offset: 0x167AA38 VA: 0x167AA38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x167AAFC Offset: 0x167AAFC VA: 0x167AAFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x167AB04 Offset: 0x167AB04 VA: 0x167AB04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x167AB44 Offset: 0x167AB44 VA: 0x167AB44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
