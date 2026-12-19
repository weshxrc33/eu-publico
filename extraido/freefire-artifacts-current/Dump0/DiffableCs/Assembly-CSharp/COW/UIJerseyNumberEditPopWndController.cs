// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIJerseyNumberEditPopWndController : UIPopupWindowController // TypeDefIndex: 22412
{

	// Fields
	private UIJerseyNumberEditPopWndView m_View; // 0xF0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0xF8
	private uint m_CollectionId; // 0x100
	private EJerseyNumberEditPopWndSource m_Source; // 0x104
	private int m_JerseyNumberInTenDigit; // 0x108
	private int m_JerseyNumber; // 0x10C
	private Action m_CloseCallback; // 0x110
	private Coroutine m_TenDigitPlusCoroutine; // 0x118
	private Coroutine m_TenDigitMinusCoroutine; // 0x120
	private Coroutine m_SingleDigitPlusCoroutine; // 0x128
	private Coroutine m_SingleDigitMinusCoroutine; // 0x130
	private const float m_RepeatInterval = 0.2;
	private GameObject m_EnableBg; // 0x138
	private ResourceID m_InfoVfx; // 0x140
	private UICenterOnChild m_TenDigitCenterOnChild; // 0x148
	private UICenterOnChild m_SingleDigitCenterOnChild; // 0x150
	private List<int> m_TenDigitSpriteNames; // 0x158
	private List<GameObject> m_TenDigitSpriteObjects; // 0x160
	private List<int> m_SingleDigitSpriteNames; // 0x168
	private List<GameObject> m_SingleDigitSpriteObjects; // 0x170
	private float m_ShowNumberChangeEffectIntervalTime; // 0x178
	private float m_NumberStartScrollTime; // 0x17C
	private float m_TenDigitAndSingleDigitIntervalTime; // 0x180

	// Methods

	// RVA: 0x3AAC328 Offset: 0x3AAC328 VA: 0x3AAC328
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AAC3DC Offset: 0x3AAC3DC VA: 0x3AAC3DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AACA30 Offset: 0x3AACA30 VA: 0x3AACA30 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3AACA94 Offset: 0x3AACA94 VA: 0x3AACA94
	private void InitSpriteNames(int jerseyNumberInTenDigit, int jerseyNumber) { }

	// RVA: 0x3AAD4EC Offset: 0x3AAD4EC VA: 0x3AAD4EC
	public void SetCollectionID(uint collectionId, EJerseyNumberEditPopWndSource source, Action closeCallback) { }

	// RVA: 0x3AADA60 Offset: 0x3AADA60 VA: 0x3AADA60
	public void RefreshView() { }

	// RVA: 0x3AADAD0 Offset: 0x3AADAD0 VA: 0x3AADAD0
	private void ScrollToTenDigit(int targetDigit) { }

	// RVA: 0x3AADC50 Offset: 0x3AADC50 VA: 0x3AADC50
	private void ScrollToSingleDigit(int targetDigit) { }

	// RVA: 0x3AADDD0 Offset: 0x3AADDD0 VA: 0x3AADDD0
	public void OnClickTenDigitPlusButton() { }

	// RVA: 0x3AADE7C Offset: 0x3AADE7C VA: 0x3AADE7C
	public void OnClickTenDigitMinusButton() { }

	// RVA: 0x3AADF2C Offset: 0x3AADF2C VA: 0x3AADF2C
	public void OnClickSingleDigitPlusButton() { }

	// RVA: 0x3AADFD8 Offset: 0x3AADFD8 VA: 0x3AADFD8
	public void OnClickSingleDigitMinusButton() { }

	// RVA: 0x3AAE088 Offset: 0x3AAE088 VA: 0x3AAE088
	private void OnClickConfirmButton() { }

	// RVA: 0x3AAE584 Offset: 0x3AAE584 VA: 0x3AAE584
	private void ShowInfoVfx() { }

	[IteratorStateMachine]
	// RVA: 0x3AAE6B8 Offset: 0x3AAE6B8 VA: 0x3AAE6B8
	private IEnumerator ShowNumberChangeEffectCoroutine() { }

	// RVA: 0x3AAE794 Offset: 0x3AAE794 VA: 0x3AAE794
	private void OnCloseButtonClick() { }

	// RVA: 0x3AAE820 Offset: 0x3AAE820 VA: 0x3AAE820 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AAE890 Offset: 0x3AAE890 VA: 0x3AAE890
	private void OnPressTenDigitPlusButton(GameObject go, bool isPressed) { }

	// RVA: 0x3AAEA30 Offset: 0x3AAEA30 VA: 0x3AAEA30
	private void OnPressTenDigitMinusButton(GameObject go, bool isPressed) { }

	// RVA: 0x3AAEBD0 Offset: 0x3AAEBD0 VA: 0x3AAEBD0
	private void OnPressSingleDigitPlusButton(GameObject go, bool isPressed) { }

	// RVA: 0x3AAED70 Offset: 0x3AAED70 VA: 0x3AAED70
	private void OnPressSingleDigitMinusButton(GameObject go, bool isPressed) { }

	[IteratorStateMachine]
	// RVA: 0x3AAE980 Offset: 0x3AAE980 VA: 0x3AAE980
	private IEnumerator RepeatTenDigitPlus() { }

	[IteratorStateMachine]
	// RVA: 0x3AAEB20 Offset: 0x3AAEB20 VA: 0x3AAEB20
	private IEnumerator RepeatTenDigitMinus() { }

	[IteratorStateMachine]
	// RVA: 0x3AAECC0 Offset: 0x3AAECC0 VA: 0x3AAECC0
	private IEnumerator RepeatSingleDigitPlus() { }

	[IteratorStateMachine]
	// RVA: 0x3AAEE60 Offset: 0x3AAEE60 VA: 0x3AAEE60
	private IEnumerator RepeatSingleDigitMinus() { }

	// RVA: 0x3AAEFC0 Offset: 0x3AAEFC0 VA: 0x3AAEFC0
	public void .ctor() { }

	// RVA: 0x3AAFA18 Offset: 0x3AAFA18 VA: 0x3AAFA18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AAFA20 Offset: 0x3AAFA20 VA: 0x3AAFA20
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3AAFA28 Offset: 0x3AAFA28 VA: 0x3AAFA28
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepeatSingleDigitMinus>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22407
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIJerseyNumberEditPopWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AAEF94 Offset: 0x3AAEF94 VA: 0x3AAEF94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AAFA30 Offset: 0x3AAFA30 VA: 0x3AAFA30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AAFA34 Offset: 0x3AAFA34 VA: 0x3AAFA34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AAFB24 Offset: 0x3AAFB24 VA: 0x3AAFB24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AAFB2C Offset: 0x3AAFB2C VA: 0x3AAFB2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AAFB6C Offset: 0x3AAFB6C VA: 0x3AAFB6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepeatSingleDigitPlus>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22408
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIJerseyNumberEditPopWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AAEF68 Offset: 0x3AAEF68 VA: 0x3AAEF68
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AAFB74 Offset: 0x3AAFB74 VA: 0x3AAFB74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AAFB78 Offset: 0x3AAFB78 VA: 0x3AAFB78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AAFC68 Offset: 0x3AAFC68 VA: 0x3AAFC68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AAFC70 Offset: 0x3AAFC70 VA: 0x3AAFC70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AAFCB0 Offset: 0x3AAFCB0 VA: 0x3AAFCB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepeatTenDigitMinus>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22409
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIJerseyNumberEditPopWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AAEF3C Offset: 0x3AAEF3C VA: 0x3AAEF3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AAFCB8 Offset: 0x3AAFCB8 VA: 0x3AAFCB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AAFCBC Offset: 0x3AAFCBC VA: 0x3AAFCBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AAFDAC Offset: 0x3AAFDAC VA: 0x3AAFDAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AAFDB4 Offset: 0x3AAFDB4 VA: 0x3AAFDB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AAFDF4 Offset: 0x3AAFDF4 VA: 0x3AAFDF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RepeatTenDigitPlus>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22410
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIJerseyNumberEditPopWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AAEF10 Offset: 0x3AAEF10 VA: 0x3AAEF10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AAFDFC Offset: 0x3AAFDFC VA: 0x3AAFDFC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AAFE00 Offset: 0x3AAFE00 VA: 0x3AAFE00 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AAFEF0 Offset: 0x3AAFEF0 VA: 0x3AAFEF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AAFEF8 Offset: 0x3AAFEF8 VA: 0x3AAFEF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AAFF38 Offset: 0x3AAFF38 VA: 0x3AAFF38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNumberChangeEffectCoroutine>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22411
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIJerseyNumberEditPopWndController <>4__this; // 0x20
	private int <currentSingleDigit>5__2; // 0x28
	private int <currentTenDigit>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AAE768 Offset: 0x3AAE768 VA: 0x3AAE768
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AAFF40 Offset: 0x3AAFF40 VA: 0x3AAFF40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AAFF44 Offset: 0x3AAFF44 VA: 0x3AAFF44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AB0560 Offset: 0x3AB0560 VA: 0x3AB0560 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AB0568 Offset: 0x3AB0568 VA: 0x3AB0568 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AB05A8 Offset: 0x3AB05A8 VA: 0x3AB05A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
