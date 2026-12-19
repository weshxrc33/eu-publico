// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIKeyActionSettingController : UIBaseController // TypeDefIndex: 19089
{

	// Fields
	private UIKeyActionSettingView m_View; // 0xB0
	private Dictionary<string, UIKeyActionItemController> m_ItemDic; // 0xB8
	private Dictionary<string, KeyActionSettingData> m_KeyCodeMap; // 0xC0
	private UIKeyActionItemController m_CurItem; // 0xC8
	private Event keyEvent; // 0xD0
	private KeyCode newKeyCode; // 0xD8
	private bool waittingForKey; // 0xDC

	// Methods

	// RVA: 0x2A22298 Offset: 0x2A22298 VA: 0x2A22298
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A22344 Offset: 0x2A22344 VA: 0x2A22344 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A225D4 Offset: 0x2A225D4 VA: 0x2A225D4
	private void Init() { }

	// RVA: 0x2A229D0 Offset: 0x2A229D0 VA: 0x2A229D0
	private void OnItemClick(UIKeyActionItemController ctrl) { }

	// RVA: 0x2A22C44 Offset: 0x2A22C44 VA: 0x2A22C44
	private void OnGUI() { }

	// RVA: 0x2A22BB4 Offset: 0x2A22BB4 VA: 0x2A22BB4
	private void AssignKey(string keyName) { }

	[IteratorStateMachine]
	// RVA: 0x2A22CF4 Offset: 0x2A22CF4 VA: 0x2A22CF4
	private IEnumerator SetKey(string keyName) { }

	[IteratorStateMachine]
	// RVA: 0x2A22DF4 Offset: 0x2A22DF4 VA: 0x2A22DF4
	private IEnumerator WaitForKey() { }

	// RVA: 0x2A22ED0 Offset: 0x2A22ED0 VA: 0x2A22ED0
	public void .ctor() { }

	// RVA: 0x2A22FDC Offset: 0x2A22FDC VA: 0x2A22FDC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 19086
{

	// Fields
	public UIKeyActionItemController itemCtrl; // 0x10
	public UIKeyActionSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x2A229C8 Offset: 0x2A229C8 VA: 0x2A229C8
	public void .ctor() { }

	// RVA: 0x2A22FE4 Offset: 0x2A22FE4 VA: 0x2A22FE4
	internal void <Init>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetKey>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19087
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIKeyActionSettingController <>4__this; // 0x20
	public string keyName; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A22DC8 Offset: 0x2A22DC8 VA: 0x2A22DC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A23004 Offset: 0x2A23004 VA: 0x2A23004 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A23008 Offset: 0x2A23008 VA: 0x2A23008 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A23218 Offset: 0x2A23218 VA: 0x2A23218 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A23220 Offset: 0x2A23220 VA: 0x2A23220 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A23260 Offset: 0x2A23260 VA: 0x2A23260 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForKey>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIKeyActionSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2A22EA4 Offset: 0x2A22EA4 VA: 0x2A22EA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2A23268 Offset: 0x2A23268 VA: 0x2A23268 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2A2326C Offset: 0x2A2326C VA: 0x2A2326C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2A232E4 Offset: 0x2A232E4 VA: 0x2A232E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2A232EC Offset: 0x2A232EC VA: 0x2A232EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2A2332C Offset: 0x2A2332C VA: 0x2A2332C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
