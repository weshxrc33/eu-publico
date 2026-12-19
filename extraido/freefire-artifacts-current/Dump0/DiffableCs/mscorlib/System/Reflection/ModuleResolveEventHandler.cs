// Dll : mscorlib.dll
// Namespace: System.Reflection
public sealed class ModuleResolveEventHandler : MulticastDelegate // TypeDefIndex: 41017
{

	// Methods

	// RVA: 0x8A6DA40 Offset: 0x8A6DA40 VA: 0x8A6DA40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A6DB54 Offset: 0x8A6DB54 VA: 0x8A6DB54 Slot: 13
	public virtual Module Invoke(object sender, ResolveEventArgs e);

	// RVA: 0x8A6DB68 Offset: 0x8A6DB68 VA: 0x8A6DB68 Slot: 14
	public virtual IAsyncResult BeginInvoke(object sender, ResolveEventArgs e, AsyncCallback callback, object object);

	// RVA: 0x8A6DBC4 Offset: 0x8A6DBC4 VA: 0x8A6DBC4 Slot: 15
	public virtual Module EndInvoke(IAsyncResult result);
}
