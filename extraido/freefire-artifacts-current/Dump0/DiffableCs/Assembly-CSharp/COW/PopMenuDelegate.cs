// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class PopMenuDelegate : MulticastDelegate // TypeDefIndex: 22981
{

	// Methods

	// RVA: 0x3D5E0FC Offset: 0x3D5E0FC VA: 0x3D5E0FC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3D5E19C Offset: 0x3D5E19C VA: 0x3D5E19C Slot: 13
	public virtual void Invoke();

	// RVA: 0x3D5E1B0 Offset: 0x3D5E1B0 VA: 0x3D5E1B0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x3D5E208 Offset: 0x3D5E208 VA: 0x3D5E208 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
