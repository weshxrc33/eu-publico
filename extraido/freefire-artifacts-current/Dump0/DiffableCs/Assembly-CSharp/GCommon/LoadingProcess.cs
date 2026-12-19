// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LoadingProcess // TypeDefIndex: 38767
{

	// Fields
	private LoadingProcess.EProcessStatus m_Status; // 0x10

	// Methods

	// RVA: 0x7147F9C Offset: 0x7147F9C VA: 0x7147F9C
	public void StartProcess() { }

	// RVA: 0x7147FE4 Offset: 0x7147FE4 VA: 0x7147FE4
	public void UpdateProcess() { }

	// RVA: 0x714802C Offset: 0x714802C VA: 0x714802C
	public void CleanProcess() { }

	// RVA: 0x714806C Offset: 0x714806C VA: 0x714806C Slot: 4
	public virtual bool IsMainProcess() { }

	// RVA: 0x7148074 Offset: 0x7148074 VA: 0x7148074
	public bool IsFinished() { }

	// RVA: 0x7148084 Offset: 0x7148084 VA: 0x7148084
	public bool HasException() { }

	// RVA: 0x7148094 Offset: 0x7148094 VA: 0x7148094 Slot: 5
	protected virtual void OnStartProcess() { }

	// RVA: 0x7148098 Offset: 0x7148098 VA: 0x7148098 Slot: 6
	protected virtual LoadingProcess.EProcessStatus OnUpdateProcess() { }

	// RVA: 0x71480A0 Offset: 0x71480A0 VA: 0x71480A0 Slot: 7
	protected virtual void OnCleanProcess() { }

	// RVA: 0x71480A4 Offset: 0x71480A4 VA: 0x71480A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EProcessStatus // TypeDefIndex: 38766
{

	// Fields
	public int value__; // 0x0
	public const LoadingProcess.EProcessStatus NotStarted = 0;
	public const LoadingProcess.EProcessStatus Running = 1;
	public const LoadingProcess.EProcessStatus Finished = 2;
	public const LoadingProcess.EProcessStatus Exception = 3;
}
