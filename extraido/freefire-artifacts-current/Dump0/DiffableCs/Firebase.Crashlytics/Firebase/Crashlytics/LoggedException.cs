// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class LoggedException : Exception // TypeDefIndex: 44260
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <Name>k__BackingField; // 0x90
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <CustomStackTrace>k__BackingField; // 0x98
	[CompilerGenerated]
	[DebuggerBrowsable]
	private Dictionary<string, string>[] <ParsedStackTrace>k__BackingField; // 0xA0

	// Properties
	public string Name { get; set; }
	public string CustomStackTrace { get; set; }
	public Dictionary<string, string>[] ParsedStackTrace { get; set; }

	// Methods

	// RVA: 0x782FD0C Offset: 0x782FD0C VA: 0x782FD0C
	public void .ctor(string name, string message, string stackTrace) { }

	// RVA: 0x782F938 Offset: 0x782F938 VA: 0x782F938
	public static LoggedException FromException(Exception exception) { }

	[CompilerGenerated]
	// RVA: 0x7830B74 Offset: 0x7830B74 VA: 0x7830B74
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x7830B7C Offset: 0x7830B7C VA: 0x7830B7C
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x7830B84 Offset: 0x7830B84 VA: 0x7830B84
	public string get_CustomStackTrace() { }

	[CompilerGenerated]
	// RVA: 0x7830B8C Offset: 0x7830B8C VA: 0x7830B8C
	private void set_CustomStackTrace(string value) { }

	[CompilerGenerated]
	// RVA: 0x7830B94 Offset: 0x7830B94 VA: 0x7830B94
	public Dictionary<string, string>[] get_ParsedStackTrace() { }

	[CompilerGenerated]
	// RVA: 0x7830B9C Offset: 0x7830B9C VA: 0x7830B9C
	private void set_ParsedStackTrace(Dictionary<string, string>[] value) { }
}
