// Dll : Assembly-CSharp.dll
// Namespace: UMA
public abstract class WorkerCoroutine // TypeDefIndex: 1170
{

	// Fields
	private IEnumerator workerInstance; // 0x10
	private WorkerCoroutine subWorker; // 0x18
	public int TimeHint; // 0x20
	public WorkerCoroutine lastWorker; // 0x28
	public int lastWorkerCount; // 0x30

	// Methods

	//  Slot: 4
	protected abstract void Start();

	//  Slot: 5
	protected abstract IEnumerator workerMethod();

	//  Slot: 6
	protected abstract void Stop();

	// RVA: 0x1BC3FAC Offset: 0x1BC3FAC VA: 0x1BC3FAC Slot: 7
	public virtual void Reset() { }

	// RVA: 0x1BC3FFC Offset: 0x1BC3FFC VA: 0x1BC3FFC
	public void Cancel() { }

	// RVA: 0x1BC404C Offset: 0x1BC404C VA: 0x1BC404C
	public bool Work() { }

	// RVA: 0x1BC45FC Offset: 0x1BC45FC VA: 0x1BC45FC
	protected void .ctor() { }
}
