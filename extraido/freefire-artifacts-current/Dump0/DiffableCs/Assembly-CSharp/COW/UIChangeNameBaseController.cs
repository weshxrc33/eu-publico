// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeNameBaseController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16194
{

	// Fields
	protected UIModelCheckNameValid m_ModelCheckNameValid; // 0xF0
	protected UIChangeNameView m_View; // 0xF8
	protected bool m_BtnEnable; // 0x100
	private Coroutine m_LostFocusActionCorotine; // 0x108
	private float m_LostFocusActionCorotineTime; // 0x110
	private Rect m_ClearBtnRectRegion; // 0x114
	private bool m_InitClearBtn; // 0x124
	protected bool m_IsSpaceAllowed; // 0x125
	protected string m_CurName; // 0x128
	protected bool m_IgnoreNullName; // 0x130
	protected bool m_CheckDirtyWord; // 0x131

	// Methods

	// RVA: 0x1C7D1D4 Offset: 0x1C7D1D4 VA: 0x1C7D1D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C7D5D8 Offset: 0x1C7D5D8 VA: 0x1C7D5D8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C7D718 Offset: 0x1C7D718 VA: 0x1C7D718 Slot: 80
	protected virtual void RefreshBtnView(bool isShowEnable) { }

	// RVA: 0x1C7D778 Offset: 0x1C7D778 VA: 0x1C7D778 Slot: 81
	protected virtual bool CheckNicknameValid(string newName) { }

	// RVA: 0x1C7D7D8 Offset: 0x1C7D7D8 VA: 0x1C7D7D8
	protected void ShowRenameDiamondShortHint(UINavigationUtil.UINavigationFrom from) { }

	// RVA: 0x1C7DB0C Offset: 0x1C7DB0C VA: 0x1C7DB0C
	protected void InitClearBtnClickRegion() { }

	// RVA: 0x1C7DD54 Offset: 0x1C7DD54 VA: 0x1C7DD54
	protected void ShowInvalidLabel(string localizationKey) { }

	// RVA: 0x1C7DE50 Offset: 0x1C7DE50 VA: 0x1C7DE50
	private void OnUICameraCustomInput() { }

	// RVA: 0x1C7E110 Offset: 0x1C7E110 VA: 0x1C7E110
	private void OnGetFocus() { }

	// RVA: 0x1C7E240 Offset: 0x1C7E240 VA: 0x1C7E240
	private void OnLostFocus() { }

	[IteratorStateMachine]
	// RVA: 0x1C7D670 Offset: 0x1C7D670 VA: 0x1C7D670
	private IEnumerator OnLostFocusCoroutine() { }

	// RVA: 0x1C7E34C Offset: 0x1C7E34C VA: 0x1C7E34C
	private void OnInputChange() { }

	// RVA: 0x1C7E460 Offset: 0x1C7E460 VA: 0x1C7E460 Slot: 82
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C7E6D0 Offset: 0x1C7E6D0 VA: 0x1C7E6D0 Slot: 83
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C7E754 Offset: 0x1C7E754 VA: 0x1C7E754
	public void .ctor() { }

	// RVA: 0x1C7E76C Offset: 0x1C7E76C VA: 0x1C7E76C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7E774 Offset: 0x1C7E774 VA: 0x1C7E774
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 16192
{

	// Fields
	public UINavigationUtil.UINavigationFrom from; // 0x10

	// Methods

	// RVA: 0x1C7DB04 Offset: 0x1C7DB04 VA: 0x1C7DB04
	public void .ctor() { }

	// RVA: 0x1C7E77C Offset: 0x1C7E77C VA: 0x1C7E77C
	internal void <ShowRenameDiamondShortHint>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnLostFocusCoroutine>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16193
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChangeNameBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C7E320 Offset: 0x1C7E320 VA: 0x1C7E320
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C7E880 Offset: 0x1C7E880 VA: 0x1C7E880 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C7E884 Offset: 0x1C7E884 VA: 0x1C7E884 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C7EB30 Offset: 0x1C7EB30 VA: 0x1C7EB30 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C7EB38 Offset: 0x1C7EB38 VA: 0x1C7EB38 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C7EB78 Offset: 0x1C7EB78 VA: 0x1C7EB78 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
