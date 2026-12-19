// Dll : mscorlib.dll
// Namespace: System.Security.AccessControl
public abstract class NativeObjectSecurity : CommonObjectSecurity // TypeDefIndex: 40575
{

	// Fields
	private NativeObjectSecurity.ExceptionFromErrorCode exception_from_error_code; // 0x28
}

// Dll : mscorlib.dll
// Namespace: 
protected internal sealed class ExceptionFromErrorCode : MulticastDelegate // TypeDefIndex: 40574
{

	// Methods

	// RVA: 0x89F6CEC Offset: 0x89F6CEC VA: 0x89F6CEC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x89F6D90 Offset: 0x89F6D90 VA: 0x89F6D90 Slot: 13
	public virtual Exception Invoke(int errorCode, string name, SafeHandle handle, object context);
}
