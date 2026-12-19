// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCFliterSelectTypeController : UIBaseController // TypeDefIndex: 23695
{

	// Fields
	private UIUGCFliterSelectTypeView m_View; // 0xB0
	private UGCFliterSelectTypeData m_Data; // 0xB8
	private int m_RowNumber; // 0xC0

	// Methods

	// RVA: 0x4095494 Offset: 0x4095494 VA: 0x4095494
	public static ResourceID GetResourceID() { }

	// RVA: 0x4095540 Offset: 0x4095540 VA: 0x4095540 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4093E00 Offset: 0x4093E00 VA: 0x4093E00
	public void SetViewData(UGCFliterSelectTypeData data) { }

	// RVA: 0x4094ADC Offset: 0x4094ADC VA: 0x4094ADC
	public uint GetSelectItemID() { }

	// RVA: 0x4094E7C Offset: 0x4094E7C VA: 0x4094E7C
	public void RefreshSelectItemByID(uint id) { }

	// RVA: 0x409571C Offset: 0x409571C VA: 0x409571C
	public void RefreshView() { }

	[IteratorStateMachine]
	// RVA: 0x4095984 Offset: 0x4095984 VA: 0x4095984
	private IEnumerator ResetPosition() { }

	// RVA: 0x4095A60 Offset: 0x4095A60 VA: 0x4095A60
	public int GetWidgetHeight() { }

	// RVA: 0x40944C8 Offset: 0x40944C8 VA: 0x40944C8
	public void SetPanelDepth(int depth) { }

	// RVA: 0x4095AEC Offset: 0x4095AEC VA: 0x4095AEC
	public void .ctor() { }

	// RVA: 0x4095B74 Offset: 0x4095B74 VA: 0x4095B74
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetPosition>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23694
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCFliterSelectTypeController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4095A34 Offset: 0x4095A34 VA: 0x4095A34
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4095B7C Offset: 0x4095B7C VA: 0x4095B7C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4095B80 Offset: 0x4095B80 VA: 0x4095B80 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4095C28 Offset: 0x4095C28 VA: 0x4095C28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4095C30 Offset: 0x4095C30 VA: 0x4095C30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4095C70 Offset: 0x4095C70 VA: 0x4095C70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
