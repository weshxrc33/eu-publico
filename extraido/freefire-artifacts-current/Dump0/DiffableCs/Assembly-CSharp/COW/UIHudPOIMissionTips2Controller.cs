// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPOIMissionTips2Controller : UIBaseController // TypeDefIndex: 18137
{

	// Fields
	private UIHudPOIMissionTips2View m_View; // 0xB0
	private Coroutine m_AnimCor; // 0xB8
	private uint m_MissionType; // 0xC0
	private bool m_Success; // 0xC4
	private NHCFLLHEIDP m_Reason; // 0xC8

	// Properties
	public uint MissionType { get; }
	public bool Success { get; }
	public NHCFLLHEIDP Reason { get; }

	// Methods

	// RVA: 0x2651710 Offset: 0x2651710 VA: 0x2651710
	public uint get_MissionType() { }

	// RVA: 0x2651770 Offset: 0x2651770 VA: 0x2651770
	public bool get_Success() { }

	// RVA: 0x26517D0 Offset: 0x26517D0 VA: 0x26517D0
	public NHCFLLHEIDP get_Reason() { }

	// RVA: 0x2651830 Offset: 0x2651830 VA: 0x2651830
	public static ResourceID GetResourceID() { }

	// RVA: 0x26518DC Offset: 0x26518DC VA: 0x26518DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2651A78 Offset: 0x2651A78 VA: 0x2651A78
	public void ShowTip(string content, uint missionType, bool success, NHCFLLHEIDP reason) { }

	// RVA: 0x2651CCC Offset: 0x2651CCC VA: 0x2651CCC
	private string GetMissionIcon() { }

	[IteratorStateMachine]
	// RVA: 0x2651C24 Offset: 0x2651C24 VA: 0x2651C24
	private IEnumerator PlayAnim() { }

	// RVA: 0x2651DD8 Offset: 0x2651DD8 VA: 0x2651DD8
	public void .ctor() { }

	// RVA: 0x2651E60 Offset: 0x2651E60 VA: 0x2651E60
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18136
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudPOIMissionTips2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2651DAC Offset: 0x2651DAC VA: 0x2651DAC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2651E68 Offset: 0x2651E68 VA: 0x2651E68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2651E6C Offset: 0x2651E6C VA: 0x2651E6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x26522E8 Offset: 0x26522E8 VA: 0x26522E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x26522F0 Offset: 0x26522F0 VA: 0x26522F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2652330 Offset: 0x2652330 VA: 0x2652330 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
