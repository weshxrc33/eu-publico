// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("BotAgentUIHighLightRect")]
public class BotAgentUIHighLightRect : MonoBehaviour // TypeDefIndex: 229
{

	// Fields
	public UIWidget effectWidget; // 0x20
	public UIWidget effectSprite; // 0x28
	private UIButton button; // 0x30
	private UIWidget itemWidget; // 0x38
	private bool m_Started; // 0x40
	private bool m_ShowHandGuide; // 0x41
	private float m_PanelBottomPosY; // 0x44
	private Coroutine m_CoroutineDelay; // 0x48

	// Methods

	// RVA: 0x155D1D4 Offset: 0x155D1D4 VA: 0x155D1D4
	private void Awake() { }

	// RVA: 0x155D200 Offset: 0x155D200 VA: 0x155D200
	public void BindButton(UIButton btn, UIWidget widget, float panelBottomPosY) { }

	// RVA: 0x155D72C Offset: 0x155D72C VA: 0x155D72C
	public void Update() { }

	[IteratorStateMachine]
	// RVA: 0x155D6B4 Offset: 0x155D6B4 VA: 0x155D6B4
	private IEnumerator DelayHide() { }

	// RVA: 0x155DA28 Offset: 0x155DA28 VA: 0x155DA28
	public void UnBindButton() { }

	// RVA: 0x155DB60 Offset: 0x155DB60 VA: 0x155DB60
	private void OnButtonClick() { }

	// RVA: 0x155DB8C Offset: 0x155DB8C VA: 0x155DB8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHide>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 228
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BotAgentUIHighLightRect <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x155D9FC Offset: 0x155D9FC VA: 0x155D9FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x155DB94 Offset: 0x155DB94 VA: 0x155DB94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x155DB98 Offset: 0x155DB98 VA: 0x155DB98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x155DC90 Offset: 0x155DC90 VA: 0x155DC90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x155DC98 Offset: 0x155DC98 VA: 0x155DC98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x155DCD8 Offset: 0x155DCD8 VA: 0x155DCD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
