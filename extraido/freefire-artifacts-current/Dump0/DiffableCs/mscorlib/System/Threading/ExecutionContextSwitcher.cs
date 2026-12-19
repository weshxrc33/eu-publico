// Dll : mscorlib.dll
// Namespace: System.Threading
internal struct ExecutionContextSwitcher // TypeDefIndex: 40292
{

	// Fields
	internal ExecutionContext.Reader outerEC; // 0x0
	internal bool outerECBelongsToScope; // 0x8
	internal object hecsw; // 0x10
	internal Thread thread; // 0x18

	// Methods

	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract]
	// RVA: 0x8BF00E8 Offset: 0x8BF00E8 VA: 0x8BF00E8
	internal bool UndoNoThrow() { }

	[ReliabilityContract]
	// RVA: 0x8BF0188 Offset: 0x8BF0188 VA: 0x8BF0188
	internal void Undo() { }
}
