// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[Extension]
internal static class DebuggerSupport // TypeDefIndex: 40347
{

	// Fields
	private static readonly LowLevelDictionary<int, Task> s_activeTasks; // 0x0
	private static readonly object s_activeTasksLock; // 0x8

	// Properties
	public static bool LoggingOn { get; }

	// Methods

	// RVA: 0x8BFD9E8 Offset: 0x8BFD9E8 VA: 0x8BFD9E8
	public static bool get_LoggingOn() { }

	// RVA: 0x8BFD9F0 Offset: 0x8BFD9F0 VA: 0x8BFD9F0
	public static void TraceOperationCreation(CausalityTraceLevel traceLevel, Task task, string operationName, ulong relatedContext) { }

	// RVA: 0x8BFD9F4 Offset: 0x8BFD9F4 VA: 0x8BFD9F4
	public static void TraceOperationCompletion(CausalityTraceLevel traceLevel, Task task, AsyncStatus status) { }

	// RVA: 0x8BFD9F8 Offset: 0x8BFD9F8 VA: 0x8BFD9F8
	public static void TraceOperationRelation(CausalityTraceLevel traceLevel, Task task, CausalityRelation relation) { }

	// RVA: 0x8BFD9FC Offset: 0x8BFD9FC VA: 0x8BFD9FC
	public static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, Task task, CausalitySynchronousWork work) { }

	// RVA: 0x8BFDA00 Offset: 0x8BFDA00 VA: 0x8BFDA00
	public static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work) { }

	// RVA: 0x8BFDA04 Offset: 0x8BFDA04 VA: 0x8BFDA04
	public static void AddToActiveTasks(Task task) { }

	// RVA: 0x8BFDADC Offset: 0x8BFDADC VA: 0x8BFDADC
	private static void AddToActiveTasksNonInlined(Task task) { }

	// RVA: 0x8BFDD10 Offset: 0x8BFDD10 VA: 0x8BFDD10
	public static void RemoveFromActiveTasks(Task task) { }

	// RVA: 0x8BFDDE8 Offset: 0x8BFDDE8 VA: 0x8BFDDE8
	private static void RemoveFromActiveTasksNonInlined(Task task) { }

	// RVA: 0x8BFDF58 Offset: 0x8BFDF58 VA: 0x8BFDF58
	private static void .cctor() { }
}
