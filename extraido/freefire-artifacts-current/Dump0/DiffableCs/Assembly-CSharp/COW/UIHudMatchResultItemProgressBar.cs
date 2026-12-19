// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultItemProgressBar : MonoBehaviour // TypeDefIndex: 17883
{

	// Fields
	public UISprite m_Bar; // 0x20
	public UILabel m_LabelValue; // 0x28
	public UILabel m_LabelPercent; // 0x30
	private float m_TargetRatio; // 0x38

	// Methods

	// RVA: 0x24B39D0 Offset: 0x24B39D0 VA: 0x24B39D0
	private void SetBarColor(Color color) { }

	[IteratorStateMachine]
	// RVA: 0x24B3A80 Offset: 0x24B3A80 VA: 0x24B3A80
	private IEnumerator CoProcessBar() { }

	// RVA: 0x24B3B5C Offset: 0x24B3B5C VA: 0x24B3B5C
	public void UpdateInfo(int myValue, int totalValue, Color color) { }

	// RVA: 0x24B3EF4 Offset: 0x24B3EF4 VA: 0x24B3EF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoProcessBar>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17882
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultItemProgressBar <>4__this; // 0x20
	private float <from>5__2; // 0x28
	private float <to>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24B3B30 Offset: 0x24B3B30 VA: 0x24B3B30
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24B3EFC Offset: 0x24B3EFC VA: 0x24B3EFC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24B3F00 Offset: 0x24B3F00 VA: 0x24B3F00 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24B3FD0 Offset: 0x24B3FD0 VA: 0x24B3FD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24B3FD8 Offset: 0x24B3FD8 VA: 0x24B3FD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24B4018 Offset: 0x24B4018 VA: 0x24B4018 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
