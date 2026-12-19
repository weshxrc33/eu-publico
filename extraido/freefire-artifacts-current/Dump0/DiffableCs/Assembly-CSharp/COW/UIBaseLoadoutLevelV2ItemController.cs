// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIBaseLoadoutLevelV2ItemController : UIEasyListItemController // TypeDefIndex: 19842
{

	// Fields
	protected UISprite m_Icon; // 0xC8
	protected UILabel m_Desc; // 0xD0
	protected Transform m_Level; // 0xD8
	protected GameObject m_LockContainer; // 0xE0
	private UIModelLoadout m_Model; // 0xE8
	private uint m_Ability; // 0xF0
	private UILoadoutV2ItemLevelProgressController m_LevelProgressCtrl; // 0xF8

	// Methods

	// RVA: 0x2DCBC78 Offset: 0x2DCBC78 VA: 0x2DCBC78 Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 64
	protected abstract void InitView();

	// RVA: 0x2DCBDD8 Offset: 0x2DCBDD8 VA: 0x2DCBDD8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2DCC0E0 Offset: 0x2DCC0E0 VA: 0x2DCC0E0
	public void PlayArrowEffect(int index) { }

	[IteratorStateMachine]
	// RVA: 0x2DCC15C Offset: 0x2DCC15C VA: 0x2DCC15C
	private IEnumerator StartPlayArrowEffect(int index) { }

	// RVA: 0x2DCC250 Offset: 0x2DCC250 VA: 0x2DCC250
	protected void .ctor() { }

	// RVA: 0x2DCC258 Offset: 0x2DCC258 VA: 0x2DCC258
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartPlayArrowEffect>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19841
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int index; // 0x20
	public UIBaseLoadoutLevelV2ItemController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DCC224 Offset: 0x2DCC224 VA: 0x2DCC224
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DCC260 Offset: 0x2DCC260 VA: 0x2DCC260 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DCC264 Offset: 0x2DCC264 VA: 0x2DCC264 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DCC344 Offset: 0x2DCC344 VA: 0x2DCC344 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DCC34C Offset: 0x2DCC34C VA: 0x2DCC34C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DCC38C Offset: 0x2DCC38C VA: 0x2DCC38C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
