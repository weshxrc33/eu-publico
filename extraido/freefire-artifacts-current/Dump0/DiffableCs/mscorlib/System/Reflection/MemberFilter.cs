// Dll : mscorlib.dll
// Namespace: System.Reflection
public sealed class MemberFilter : MulticastDelegate // TypeDefIndex: 41008
{

	// Methods

	// RVA: 0x8A6A110 Offset: 0x8A6A110 VA: 0x8A6A110
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A6A224 Offset: 0x8A6A224 VA: 0x8A6A224 Slot: 13
	public virtual bool Invoke(MemberInfo m, object filterCriteria);

	// RVA: 0x8A6A238 Offset: 0x8A6A238 VA: 0x8A6A238 Slot: 14
	public virtual IAsyncResult BeginInvoke(MemberInfo m, object filterCriteria, AsyncCallback callback, object object);

	// RVA: 0x8A6A294 Offset: 0x8A6A294 VA: 0x8A6A294 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
