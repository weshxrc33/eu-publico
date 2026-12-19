// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
internal sealed class DebugLogHandler : ILogHandler // TypeDefIndex: 42241
{

	// Methods

	[ThreadAndSerializationSafe]
	// RVA: 0x8D47858 Offset: 0x8D47858 VA: 0x8D47858
	internal static void Internal_Log(LogType level, LogOption options, string msg, Object obj) { }

	[ThreadAndSerializationSafe]
	// RVA: 0x8D478D8 Offset: 0x8D478D8 VA: 0x8D478D8
	internal static void Internal_LogException(Exception ex, Object obj) { }

	// RVA: 0x8D4793C Offset: 0x8D4793C VA: 0x8D4793C Slot: 4
	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	// RVA: 0x8D479A8 Offset: 0x8D479A8 VA: 0x8D479A8 Slot: 5
	public void LogException(Exception exception, Object context) { }

	// RVA: 0x8D47A64 Offset: 0x8D47A64 VA: 0x8D47A64
	public void .ctor() { }
}
