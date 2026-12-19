// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion
public static class Warning // TypeDefIndex: 42053
{

	// Fields
	public static bool logged; // 0x0

	// Methods

	// RVA: 0x1463594 Offset: 0x1463594 VA: 0x1463594
	public static void Log(string message, Transform context, bool logInEditMode = false) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class Logger : MulticastDelegate // TypeDefIndex: 42052
{

	// Methods

	// RVA: 0x1463740 Offset: 0x1463740 VA: 0x1463740
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14637F4 Offset: 0x14637F4 VA: 0x14637F4 Slot: 13
	public virtual void Invoke(string message);

	// RVA: 0x1463808 Offset: 0x1463808 VA: 0x1463808 Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object);

	// RVA: 0x1463858 Offset: 0x1463858 VA: 0x1463858 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
