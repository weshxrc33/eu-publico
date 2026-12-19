// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCCoroutine : IIterator, IUGCObjectPoolItem // TypeDefIndex: 38261
{

	// Fields
	public StackContext stackContext; // 0x10
	private UGCBytecodeExecutor.ExecutionState bytecodeState; // 0x18
	private bool useBytecode; // 0x20

	// Methods

	// RVA: 0x6EF769C Offset: 0x6EF769C VA: 0x6EF769C
	public UGCCoroutine Create(StackContext stackContext, HJOMBGEIKCP target) { }

	// RVA: 0x6EF7744 Offset: 0x6EF7744 VA: 0x6EF7744
	public UGCCoroutine CreateBytecode(StackContext stackContext, HJOMBGEIKCP target) { }

	// RVA: 0x6EF7834 Offset: 0x6EF7834 VA: 0x6EF7834 Slot: 6
	public void Reset() { }

	// RVA: 0x6EF7910 Offset: 0x6EF7910 VA: 0x6EF7910 Slot: 4
	public bool Next() { }

	// RVA: 0x6EF79F8 Offset: 0x6EF79F8 VA: 0x6EF79F8 Slot: 5
	public bool IsDone() { }

	// RVA: 0x6EF7AD0 Offset: 0x6EF7AD0 VA: 0x6EF7AD0
	public void .ctor() { }
}
