// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDPVEBossSubtitleController : UIBaseController // TypeDefIndex: 18379
{

	// Fields
	private HUDPVEBossSubtitleView m_View; // 0xB0
	private bool isPlaying; // 0xB8

	// Methods

	// RVA: 0x274A40C Offset: 0x274A40C VA: 0x274A40C
	public static ResourceID GetResourceID() { }

	// RVA: 0x274A4B8 Offset: 0x274A4B8 VA: 0x274A4B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x274A670 Offset: 0x274A670 VA: 0x274A670
	public void OnSubtitleInfoCome(string content, ResourceID voiceResID, float duration) { }

	[IteratorStateMachine]
	// RVA: 0x274A770 Offset: 0x274A770 VA: 0x274A770
	private IEnumerator OnShow(string content, ResourceID voiceResID, float duration) { }

	// RVA: 0x274A894 Offset: 0x274A894 VA: 0x274A894
	public void .ctor() { }

	// RVA: 0x274A91C Offset: 0x274A91C VA: 0x274A91C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnShow>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18378
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDPVEBossSubtitleController <>4__this; // 0x20
	public string content; // 0x28
	public ResourceID voiceResID; // 0x30
	public float duration; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x274A868 Offset: 0x274A868 VA: 0x274A868
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x274A924 Offset: 0x274A924 VA: 0x274A924 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x274A928 Offset: 0x274A928 VA: 0x274A928 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x274AAC4 Offset: 0x274AAC4 VA: 0x274AAC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x274AACC Offset: 0x274AACC VA: 0x274AACC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x274AB0C Offset: 0x274AB0C VA: 0x274AB0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
