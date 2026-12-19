// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public class Logger : ILogger, ILogHandler // TypeDefIndex: 42363
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private ILogHandler <logHandler>k__BackingField; // 0x10
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <logEnabled>k__BackingField; // 0x18
	[CompilerGenerated]
	[DebuggerBrowsable]
	private LogType <filterLogType>k__BackingField; // 0x1C

	// Properties
	public ILogHandler logHandler { get; set; }
	public bool logEnabled { get; set; }
	public LogType filterLogType { get; set; }

	// Methods

	// RVA: 0x8D86F58 Offset: 0x8D86F58 VA: 0x8D86F58
	public void .ctor(ILogHandler logHandler) { }

	[CompilerGenerated]
	// RVA: 0x8D86FA0 Offset: 0x8D86FA0 VA: 0x8D86FA0 Slot: 4
	public ILogHandler get_logHandler() { }

	[CompilerGenerated]
	// RVA: 0x8D86FA8 Offset: 0x8D86FA8 VA: 0x8D86FA8 Slot: 15
	public void set_logHandler(ILogHandler value) { }

	[CompilerGenerated]
	// RVA: 0x8D86FB0 Offset: 0x8D86FB0 VA: 0x8D86FB0 Slot: 5
	public bool get_logEnabled() { }

	[CompilerGenerated]
	// RVA: 0x8D86FB8 Offset: 0x8D86FB8 VA: 0x8D86FB8 Slot: 6
	public void set_logEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8D86FC0 Offset: 0x8D86FC0 VA: 0x8D86FC0 Slot: 7
	public LogType get_filterLogType() { }

	[CompilerGenerated]
	// RVA: 0x8D86FC8 Offset: 0x8D86FC8 VA: 0x8D86FC8 Slot: 8
	public void set_filterLogType(LogType value) { }

	// RVA: 0x8D86FD0 Offset: 0x8D86FD0 VA: 0x8D86FD0 Slot: 16
	public bool IsLogTypeAllowed(LogType logType) { }

	// RVA: 0x8D87008 Offset: 0x8D87008 VA: 0x8D87008
	private static string GetString(object message) { }

	// RVA: 0x8D87150 Offset: 0x8D87150 VA: 0x8D87150 Slot: 9
	public void Log(LogType logType, object message) { }

	// RVA: 0x8D872EC Offset: 0x8D872EC VA: 0x8D872EC Slot: 10
	public void Log(LogType logType, object message, Object context) { }

	// RVA: 0x8D87498 Offset: 0x8D87498 VA: 0x8D87498 Slot: 11
	public void LogError(string tag, object message) { }

	// RVA: 0x8D87660 Offset: 0x8D87660 VA: 0x8D87660 Slot: 14
	public void LogException(Exception exception, Object context) { }

	// RVA: 0x8D87754 Offset: 0x8D87754 VA: 0x8D87754 Slot: 12
	public void LogFormat(LogType logType, string format, object[] args) { }

	// RVA: 0x8D87868 Offset: 0x8D87868 VA: 0x8D87868 Slot: 13
	public void LogFormat(LogType logType, Object context, string format, object[] args) { }
}
