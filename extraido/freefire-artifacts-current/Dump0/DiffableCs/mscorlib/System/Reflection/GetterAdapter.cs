// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class GetterAdapter : MulticastDelegate // TypeDefIndex: 41093
{

	// Methods

	// RVA: 0x8A8B870 Offset: 0x8A8B870 VA: 0x8A8B870
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8A8B994 Offset: 0x8A8B994 VA: 0x8A8B994 Slot: 13
	public virtual object Invoke(object _this);

	// RVA: 0x8A8B9A8 Offset: 0x8A8B9A8 VA: 0x8A8B9A8 Slot: 14
	public virtual IAsyncResult BeginInvoke(object _this, AsyncCallback callback, object object);

	// RVA: 0x8A8B9F8 Offset: 0x8A8B9F8 VA: 0x8A8B9F8 Slot: 15
	public virtual object EndInvoke(IAsyncResult result);
}
