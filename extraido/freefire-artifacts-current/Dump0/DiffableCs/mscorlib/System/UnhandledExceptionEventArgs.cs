// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class UnhandledExceptionEventArgs : EventArgs // TypeDefIndex: 40092
{

	// Fields
	private object _exception; // 0x10
	private bool _isTerminating; // 0x18

	// Properties
	public object ExceptionObject { get; }
	public bool IsTerminating { get; }

	// Methods

	// RVA: 0x8B91524 Offset: 0x8B91524 VA: 0x8B91524
	public void .ctor(object exception, bool isTerminating) { }

	// RVA: 0x8B915B0 Offset: 0x8B915B0 VA: 0x8B915B0
	public object get_ExceptionObject() { }

	// RVA: 0x8B915B8 Offset: 0x8B915B8 VA: 0x8B915B8
	public bool get_IsTerminating() { }
}
