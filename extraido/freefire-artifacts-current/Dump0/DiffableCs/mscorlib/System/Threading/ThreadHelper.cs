// Dll : mscorlib.dll
// Namespace: System.Threading
internal class ThreadHelper // TypeDefIndex: 40304
{

	// Fields
	private Delegate _start; // 0x10
	private object _startArg; // 0x18
	private ExecutionContext _executionContext; // 0x20
	internal static ContextCallback _ccb; // 0x0

	// Methods

	// RVA: 0x8BF35C4 Offset: 0x8BF35C4 VA: 0x8BF35C4
	internal void .ctor(Delegate start) { }

	// RVA: 0x8BF35F8 Offset: 0x8BF35F8 VA: 0x8BF35F8
	internal void SetExecutionContextHelper(ExecutionContext ec) { }

	// RVA: 0x8BF3600 Offset: 0x8BF3600 VA: 0x8BF3600
	private static void ThreadStart_Context(object state) { }

	// RVA: 0x8BF3700 Offset: 0x8BF3700 VA: 0x8BF3700
	internal void ThreadStart(object obj) { }

	// RVA: 0x8BF3828 Offset: 0x8BF3828 VA: 0x8BF3828
	internal void ThreadStart() { }

	// RVA: 0x8BF3934 Offset: 0x8BF3934 VA: 0x8BF3934
	private static void .cctor() { }
}
