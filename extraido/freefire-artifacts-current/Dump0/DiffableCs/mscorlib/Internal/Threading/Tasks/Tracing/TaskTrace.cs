// Dll : mscorlib.dll
// Namespace: Internal.Threading.Tasks.Tracing
internal static class TaskTrace // TypeDefIndex: 39907
{

	// Fields
	private static TaskTraceCallbacks s_callbacks; // 0x0

	// Properties
	public static bool Enabled { get; }

	// Methods

	// RVA: 0x89A282C Offset: 0x89A282C VA: 0x89A282C
	public static bool get_Enabled() { }

	// RVA: 0x89A28A0 Offset: 0x89A28A0 VA: 0x89A28A0
	public static void TaskWaitBegin_Asynchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	// RVA: 0x89A2940 Offset: 0x89A2940 VA: 0x89A2940
	public static void TaskWaitBegin_Synchronous(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	// RVA: 0x89A29E0 Offset: 0x89A29E0 VA: 0x89A29E0
	public static void TaskWaitEnd(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID) { }

	// RVA: 0x89A2A80 Offset: 0x89A2A80 VA: 0x89A2A80
	public static void TaskScheduled(int OriginatingTaskSchedulerID, int OriginatingTaskID, int TaskID, int CreatingTaskID, int TaskCreationOptions) { }
}
