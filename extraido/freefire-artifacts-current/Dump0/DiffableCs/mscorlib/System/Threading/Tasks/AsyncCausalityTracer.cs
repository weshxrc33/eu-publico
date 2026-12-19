// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[FriendAccessAllowed]
internal static class AsyncCausalityTracer // TypeDefIndex: 40392
{

	// Properties
	[FriendAccessAllowed]
	internal static bool LoggingOn { get; }

	// Methods

	[FriendAccessAllowed]
	// RVA: 0x8C07E6C Offset: 0x8C07E6C VA: 0x8C07E6C
	internal static bool get_LoggingOn() { }

	[FriendAccessAllowed]
	// RVA: 0x8C0C27C Offset: 0x8C0C27C VA: 0x8C0C27C
	internal static void TraceOperationCreation(CausalityTraceLevel traceLevel, int taskId, string operationName, ulong relatedContext) { }

	[FriendAccessAllowed]
	// RVA: 0x8C0C280 Offset: 0x8C0C280 VA: 0x8C0C280
	internal static void TraceOperationCompletion(CausalityTraceLevel traceLevel, int taskId, AsyncCausalityStatus status) { }

	// RVA: 0x8C0C284 Offset: 0x8C0C284 VA: 0x8C0C284
	internal static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, int taskId, CausalitySynchronousWork work) { }

	// RVA: 0x8C07E74 Offset: 0x8C07E74 VA: 0x8C07E74
	internal static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work) { }
}
