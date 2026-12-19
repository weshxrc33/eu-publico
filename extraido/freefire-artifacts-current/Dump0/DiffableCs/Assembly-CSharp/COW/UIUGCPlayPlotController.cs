// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCPlayPlotController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18922
{

	// Fields
	private UIUGCPlayPlotView m_View; // 0xB0
	private UIModelUGCPlotEdit m_Model; // 0xB8
	private bool m_IsTyping; // 0xC0
	private string m_TypingContent; // 0xC8
	private bool m_HasOption; // 0xD0
	private Coroutine m_TypingCoroutine; // 0xD8
	private UIAtlas m_ActorOriginAtlas; // 0xE0
	private UISpriteData m_ActorOriginSpriteData; // 0xE8
	private List<UIUGCPlayPlotOptionItemController> m_OptionControllers; // 0xF0

	// Methods

	// RVA: 0x2955444 Offset: 0x2955444 VA: 0x2955444
	public static ResourceID GetResourceID() { }

	// RVA: 0x29554F0 Offset: 0x29554F0 VA: 0x29554F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2955888 Offset: 0x2955888 VA: 0x2955888 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2955914 Offset: 0x2955914 VA: 0x2955914 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29565F4 Offset: 0x29565F4 VA: 0x29565F4
	private void OnBtnContinueClick() { }

	// RVA: 0x29566B8 Offset: 0x29566B8 VA: 0x29566B8
	private void OnBtnSkipClick() { }

	[IteratorStateMachine]
	// RVA: 0x295638C Offset: 0x295638C VA: 0x295638C
	private IEnumerator StartTyping(string content) { }

	// RVA: 0x295676C Offset: 0x295676C VA: 0x295676C
	private void OnLocalPlayerDead() { }

	// RVA: 0x29567D4 Offset: 0x29567D4 VA: 0x29567D4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x295688C Offset: 0x295688C VA: 0x295688C
	private void <OnDataChanged>b__12_0(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x29568E0 Offset: 0x29568E0 VA: 0x29568E0
	private void <OnDataChanged>b__12_1(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x2956934 Offset: 0x2956934 VA: 0x2956934
	private void <OnDataChanged>b__12_2(UIAtlas atlas, string spriteName) { }

	[CompilerGenerated]
	// RVA: 0x2956988 Offset: 0x2956988 VA: 0x2956988
	private void <OnDataChanged>b__12_3(UIAtlas atlas, string spriteName) { }

	// RVA: 0x29569DC Offset: 0x29569DC VA: 0x29569DC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartTyping>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18921
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCPlayPlotController <>4__this; // 0x20
	public string content; // 0x28
	private int <i>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2956740 Offset: 0x2956740 VA: 0x2956740
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x29569E4 Offset: 0x29569E4 VA: 0x29569E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x29569E8 Offset: 0x29569E8 VA: 0x29569E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2956B90 Offset: 0x2956B90 VA: 0x2956B90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2956B98 Offset: 0x2956B98 VA: 0x2956B98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2956BD8 Offset: 0x2956BD8 VA: 0x2956BD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
