// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LoadingProcessManager // TypeDefIndex: 38768
{

	// Fields
	private LoadingProcess[] m_Processes; // 0x10
	private int m_LastMainProcessIndex; // 0x18
	private Action<bool, int> m_FinshedHandler; // 0x20

	// Methods

	// RVA: 0x71480AC Offset: 0x71480AC VA: 0x71480AC
	public void Start(LoadingProcess[] processes, Action<bool, int> finishedHandler) { }

	// RVA: 0x714843C Offset: 0x714843C VA: 0x714843C
	public void Update() { }

	// RVA: 0x7148310 Offset: 0x7148310 VA: 0x7148310
	private void StartNextProcess() { }

	// RVA: 0x71481D0 Offset: 0x71481D0 VA: 0x71481D0
	private void DispachFinishedEvent(bool result, int exceptionProcessIndex = -1) { }

	// RVA: 0x71481C0 Offset: 0x71481C0 VA: 0x71481C0
	private bool HasProcesses() { }

	// RVA: 0x71485BC Offset: 0x71485BC VA: 0x71485BC
	public void .ctor() { }
}
