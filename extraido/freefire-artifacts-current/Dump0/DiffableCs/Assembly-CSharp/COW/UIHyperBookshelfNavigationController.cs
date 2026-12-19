// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHyperBookshelfNavigationController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17081
{

	// Fields
	public const float ENTRANCE_BOOK_SHAKE_ANIM_DURATION = 1;
	public const float ENTRANCE_BOOK_OPEN_ANIM_DURATION = 1.1;
	public const string NAVIGATION_HELP_TIPS_KEY = "T_34_XY_HYPERBOOK_HELP";
	public const string NAVIGATION_TITLE_KEY = "T_34_XY_HYPERBOOK_SYS";
	private const string GUIDE_BOOK_ENTRANCE_KEY = "T_34_XY_HYPERBOOK_SYS";
	private const float ENTRANCE_BOOK_OPEN_TWEEN_OFFSET_Y = 130;
	private bool m_IsFirstShowed; // 0x124
	private bool m_IsUnlockAnimPlaying; // 0x125
	private float m_ShowMaskDuration; // 0x128
	private uint m_DelayCallID; // 0x12C
	private UIHyperBookshelfNavigationView m_View; // 0x130
	private Coroutine m_ScrollViewResetPositionCoroutine; // 0x138
	private Coroutine m_ShowAndHideMaskCoroutine; // 0x140
	private Coroutine m_EntranceBookOpenCoroutine; // 0x148
	private GameObject m_EntranceBookOpenVFX; // 0x150
	private GameObject m_EntranceBookOpenBgVFX; // 0x158
	private GameObject m_EntranceBookOpenBurstVFX; // 0x160
	private readonly List<UIHyperBookEntranceController> m_EntranceCtrlList; // 0x168

	// Methods

	// RVA: 0x208C868 Offset: 0x208C868 VA: 0x208C868
	public static ResourceID GetResourceID() { }

	// RVA: 0x208C914 Offset: 0x208C914 VA: 0x208C914 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x208D2FC Offset: 0x208D2FC VA: 0x208D2FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x208D6B4 Offset: 0x208D6B4 VA: 0x208D6B4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x208DB3C Offset: 0x208DB3C VA: 0x208DB3C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x208DD7C Offset: 0x208DD7C VA: 0x208DD7C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x208DF38 Offset: 0x208DF38 VA: 0x208DF38 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x208DE3C Offset: 0x208DE3C VA: 0x208DE3C
	private void OnHyperBookInfoRefresh() { }

	// RVA: 0x208CB8C Offset: 0x208CB8C VA: 0x208CB8C
	private void PrepareBookEntrances() { }

	// RVA: 0x208D96C Offset: 0x208D96C VA: 0x208D96C
	private void RefreshBookEntrances(bool isFirstEntered) { }

	// RVA: 0x208D8C8 Offset: 0x208D8C8 VA: 0x208D8C8
	private void StartDelayAdjustScrollViewPivot() { }

	[IteratorStateMachine]
	// RVA: 0x208E0A8 Offset: 0x208E0A8 VA: 0x208E0A8
	private IEnumerator DelayAdjustScrollViewPivot() { }

	// RVA: 0x208E184 Offset: 0x208E184 VA: 0x208E184
	private void StartEntranceBookOpenCoroutine(uint bookID, GameObject entranceGo) { }

	[IteratorStateMachine]
	// RVA: 0x208E24C Offset: 0x208E24C VA: 0x208E24C
	private IEnumerator EntranceBookOpenCoroutine(uint bookID, GameObject entranceGo) { }

	// RVA: 0x208E358 Offset: 0x208E358 VA: 0x208E358
	private void OnEntranceBookOpenFinished() { }

	// RVA: 0x208E49C Offset: 0x208E49C VA: 0x208E49C
	public void ShowGuide(UIWidget entranceWidget, uint bookID) { }

	// RVA: 0x208E004 Offset: 0x208E004 VA: 0x208E004
	private void StartDelayShowGuideMask() { }

	[IteratorStateMachine]
	// RVA: 0x208E874 Offset: 0x208E874 VA: 0x208E874
	private IEnumerator DelayShowGuideMask() { }

	// RVA: 0x208D3F8 Offset: 0x208D3F8 VA: 0x208D3F8
	private void TryStopDelayCall() { }

	// RVA: 0x208D4B4 Offset: 0x208D4B4 VA: 0x208D4B4
	private void DestroyAllRuntimeResource() { }

	// RVA: 0x208CE4C Offset: 0x208CE4C VA: 0x208CE4C
	private void LoadEntranceBookOpenBgVFX() { }

	// RVA: 0x208D0A4 Offset: 0x208D0A4 VA: 0x208D0A4
	private void LoadEntranceBookOpenBurstVFX() { }

	// RVA: 0x208E950 Offset: 0x208E950 VA: 0x208E950
	public void OnHyperBookEntranceEnter(uint bookID, GameObject entranceGo) { }

	// RVA: 0x208E9D4 Offset: 0x208E9D4 VA: 0x208E9D4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x208EA94 Offset: 0x208EA94 VA: 0x208EA94
	private void <ShowGuide>b__33_0() { }

	// RVA: 0x208EB34 Offset: 0x208EB34 VA: 0x208EB34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x208EB3C Offset: 0x208EB3C VA: 0x208EB3C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x208EB44 Offset: 0x208EB44 VA: 0x208EB44
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x208EB4C Offset: 0x208EB4C VA: 0x208EB4C
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayAdjustScrollViewPivot>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17078
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookshelfNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x208E158 Offset: 0x208E158 VA: 0x208E158
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x208EB54 Offset: 0x208EB54 VA: 0x208EB54 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x208EB58 Offset: 0x208EB58 VA: 0x208EB58 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x208ECE8 Offset: 0x208ECE8 VA: 0x208ECE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x208ECF0 Offset: 0x208ECF0 VA: 0x208ECF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x208ED30 Offset: 0x208ED30 VA: 0x208ED30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowGuideMask>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17079
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookshelfNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x208E924 Offset: 0x208E924 VA: 0x208E924
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x208ED38 Offset: 0x208ED38 VA: 0x208ED38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x208ED3C Offset: 0x208ED3C VA: 0x208ED3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x208EF7C Offset: 0x208EF7C VA: 0x208EF7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x208EF84 Offset: 0x208EF84 VA: 0x208EF84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x208EFC4 Offset: 0x208EFC4 VA: 0x208EFC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <EntranceBookOpenCoroutine>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17080
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHyperBookshelfNavigationController <>4__this; // 0x20
	public uint bookID; // 0x28
	public GameObject entranceGo; // 0x30
	private Vector3 <targetLocalPos>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x208E32C Offset: 0x208E32C VA: 0x208E32C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x208EFCC Offset: 0x208EFCC VA: 0x208EFCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x208EFD0 Offset: 0x208EFD0 VA: 0x208EFD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x208F7CC Offset: 0x208F7CC VA: 0x208F7CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x208F7D4 Offset: 0x208F7D4 VA: 0x208F7D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x208F814 Offset: 0x208F814 VA: 0x208F814 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
