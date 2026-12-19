// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public class Exception : ISerializable // TypeDefIndex: 40149
{

	// Fields
	[OptionalField]
	private static object s_EDILock; // 0x0
	private string _className; // 0x10
	internal string _message; // 0x18
	private IDictionary _data; // 0x20
	private Exception _innerException; // 0x28
	private string _helpURL; // 0x30
	private object _stackTrace; // 0x38
	private string _stackTraceString; // 0x40
	private string _remoteStackTraceString; // 0x48
	private int _remoteStackIndex; // 0x50
	private object _dynamicMethods; // 0x58
	internal int _HResult; // 0x60
	private string _source; // 0x68
	[OptionalField(VersionAdded = 4)]
	private SafeSerializationManager _safeSerializationManager; // 0x70
	internal StackTrace[] captured_traces; // 0x78
	private IntPtr[] native_trace_ips; // 0x80
	private int caught_in_unmanaged; // 0x88
	private const int _COMPlusExceptionCode = -137215165;

	// Properties
	public virtual string Message { get; }
	public virtual IDictionary Data { get; }
	public Exception InnerException { get; }
	public MethodBase TargetSite { get; }
	public virtual string StackTrace { get; }
	public virtual string Source { get; set; }
	public int HResult { get; set; }

	// Methods

	// RVA: 0x8BAFFE0 Offset: 0x8BAFFE0 VA: 0x8BAFFE0
	private void Init() { }

	// RVA: 0x8BB0088 Offset: 0x8BB0088 VA: 0x8BB0088
	public void .ctor() { }

	// RVA: 0x8BB00B0 Offset: 0x8BB00B0 VA: 0x8BB00B0
	public void .ctor(string message) { }

	// RVA: 0x8BB00EC Offset: 0x8BB00EC VA: 0x8BB00EC
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x8BB0144 Offset: 0x8BB0144 VA: 0x8BB0144
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BB06A8 Offset: 0x8BB06A8 VA: 0x8BB06A8 Slot: 5
	public virtual string get_Message() { }

	// RVA: 0x8BB0850 Offset: 0x8BB0850 VA: 0x8BB0850 Slot: 6
	public virtual IDictionary get_Data() { }

	// RVA: 0x8BB07D4 Offset: 0x8BB07D4 VA: 0x8BB07D4
	private string GetClassName() { }

	// RVA: 0x8BB08E0 Offset: 0x8BB08E0 VA: 0x8BB08E0 Slot: 7
	public virtual Exception GetBaseException() { }

	// RVA: 0x8BB08F4 Offset: 0x8BB08F4 VA: 0x8BB08F4 Slot: 8
	public Exception get_InnerException() { }

	// RVA: 0x8BB08FC Offset: 0x8BB08FC VA: 0x8BB08FC Slot: 9
	public MethodBase get_TargetSite() { }

	// RVA: 0x8BB09DC Offset: 0x8BB09DC VA: 0x8BB09DC Slot: 10
	public virtual string get_StackTrace() { }

	// RVA: 0x8BB0A34 Offset: 0x8BB0A34 VA: 0x8BB0A34
	private string GetStackTrace(bool needFileInfo) { }

	// RVA: 0x8BB0A94 Offset: 0x8BB0A94 VA: 0x8BB0A94
	internal void SetErrorCode(int hr) { }

	// RVA: 0x8BB0A9C Offset: 0x8BB0A9C VA: 0x8BB0A9C Slot: 11
	public virtual string get_Source() { }

	// RVA: 0x8BB0C28 Offset: 0x8BB0C28 VA: 0x8BB0C28 Slot: 12
	public virtual void set_Source(string value) { }

	// RVA: 0x8BB0C30 Offset: 0x8BB0C30 VA: 0x8BB0C30 Slot: 3
	public override string ToString() { }

	// RVA: 0x8BB0C3C Offset: 0x8BB0C3C VA: 0x8BB0C3C
	private string ToString(bool needFileLineInfo, bool needMessage) { }

	// RVA: 0x8BB0F64 Offset: 0x8BB0F64 VA: 0x8BB0F64 Slot: 13
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[OnDeserialized]
	// RVA: 0x8BB1480 Offset: 0x8BB1480 VA: 0x8BB1480
	private void OnDeserialized(StreamingContext context) { }

	// RVA: 0x8BB0A8C Offset: 0x8BB0A8C VA: 0x8BB0A8C
	private string StripFileInfo(string stackTrace, bool isRemoteStackTrace) { }

	// RVA: 0x8BB1514 Offset: 0x8BB1514 VA: 0x8BB1514
	internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo) { }

	// RVA: 0x8BB15F4 Offset: 0x8BB15F4 VA: 0x8BB15F4
	public int get_HResult() { }

	// RVA: 0x8BB15FC Offset: 0x8BB15FC VA: 0x8BB15FC
	protected void set_HResult(int value) { }

	// RVA: 0x8BB08D8 Offset: 0x8BB08D8 VA: 0x8BB08D8 Slot: 14
	public Type GetType() { }

	// RVA: 0x8BB1604 Offset: 0x8BB1604 VA: 0x8BB1604
	internal static string GetMessageFromNativeResources(Exception.ExceptionMessageKind kind) { }

	// RVA: 0x8BB1698 Offset: 0x8BB1698 VA: 0x8BB1698
	internal Exception FixRemotingException() { }

	// RVA: 0x8BB17B0 Offset: 0x8BB17B0 VA: 0x8BB17B0
	internal static void ReportUnhandledException(Exception exception) { }

	// RVA: 0x8BB17B4 Offset: 0x8BB17B4 VA: 0x8BB17B4
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum ExceptionMessageKind // TypeDefIndex: 40148
{

	// Fields
	public int value__; // 0x0
	public const Exception.ExceptionMessageKind ThreadAbort = 1;
	public const Exception.ExceptionMessageKind ThreadInterrupted = 2;
	public const Exception.ExceptionMessageKind OutOfMemory = 3;
}
