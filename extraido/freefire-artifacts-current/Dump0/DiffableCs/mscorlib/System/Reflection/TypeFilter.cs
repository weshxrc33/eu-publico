// Dll : mscorlib.dll
// Namespace: System.Reflection
public sealed class TypeFilter : MulticastDelegate // TypeDefIndex: 41046
{

	// Methods

	// RVA: 0x8A6D57C Offset: 0x8A6D57C VA: 0x8A6D57C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A74530 Offset: 0x8A74530 VA: 0x8A74530 Slot: 13
	public virtual bool Invoke(Type m, object filterCriteria);

	// RVA: 0x8A74544 Offset: 0x8A74544 VA: 0x8A74544 Slot: 14
	public virtual IAsyncResult BeginInvoke(Type m, object filterCriteria, AsyncCallback callback, object object);

	// RVA: 0x8A745A0 Offset: 0x8A745A0 VA: 0x8A745A0 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
