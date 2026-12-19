// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class ExceptionHandler // TypeDefIndex: 44258
{

	// Fields
	private bool isRegistered; // 0x10

	// Methods

	// RVA: 0x782F5C4 Offset: 0x782F5C4 VA: 0x782F5C4
	internal void Register() { }

	// RVA: 0x782F888 Offset: 0x782F888 VA: 0x782F888
	internal void HandleException(object sender, UnhandledExceptionEventArgs eArgs) { }

	// RVA: 0x782FA50 Offset: 0x782FA50 VA: 0x782FA50
	internal void HandleLog(string message, string stackTraceString, LogType type) { }

	// RVA: 0x782FB28 Offset: 0x782FB28 VA: 0x782FB28
	private string[] getMessageParts(string message) { }

	// RVA: 0x782FE24 Offset: 0x782FE24 VA: 0x782FE24 Slot: 4
	internal virtual void LogException(LoggedException e) { }

	// RVA: 0x782F4A0 Offset: 0x782F4A0 VA: 0x782F4A0
	public void .ctor() { }
}
