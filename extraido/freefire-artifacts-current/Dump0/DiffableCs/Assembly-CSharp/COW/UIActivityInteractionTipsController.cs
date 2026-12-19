// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityInteractionTipsController : UIPopupWindowController // TypeDefIndex: 20537
{

	// Fields
	private UIActivityInteractionTipsView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private const float m_HeightSpaceTop = 125;
	private const float m_HeightSpaceButtom = 40;
	private int m_TextBgSpace; // 0x100

	// Methods

	// RVA: 0x310138C Offset: 0x310138C VA: 0x310138C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3101438 Offset: 0x3101438 VA: 0x3101438 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31016D4 Offset: 0x31016D4 VA: 0x31016D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3101738 Offset: 0x3101738 VA: 0x3101738 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3101080 Offset: 0x3101080 VA: 0x3101080
	public void SetViewData(string tipsTitle, string tipsDesc, Vector3 itempos) { }

	[IteratorStateMachine]
	// RVA: 0x3101798 Offset: 0x3101798 VA: 0x3101798
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x31018AC Offset: 0x31018AC VA: 0x31018AC
	public void .ctor() { }

	// RVA: 0x31018B4 Offset: 0x31018B4 VA: 0x31018B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31018BC Offset: 0x31018BC VA: 0x31018BC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x31018C4 Offset: 0x31018C4 VA: 0x31018C4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20536
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIActivityInteractionTipsController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38
	private float <maxHight>5__3; // 0x40
	private bool <isMax>5__4; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3101880 Offset: 0x3101880 VA: 0x3101880
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31018CC Offset: 0x31018CC VA: 0x31018CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31018D0 Offset: 0x31018D0 VA: 0x31018D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3101C88 Offset: 0x3101C88 VA: 0x3101C88 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3101C90 Offset: 0x3101C90 VA: 0x3101C90 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3101CD0 Offset: 0x3101CD0 VA: 0x3101CD0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
