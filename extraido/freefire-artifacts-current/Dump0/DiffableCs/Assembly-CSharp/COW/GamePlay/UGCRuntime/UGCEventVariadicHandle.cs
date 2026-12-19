// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCEventVariadicHandle : MulticastDelegate // TypeDefIndex: 38312
{

	// Methods

	// RVA: 0x6F54DC4 Offset: 0x6F54DC4 VA: 0x6F54DC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F54EE8 Offset: 0x6F54EE8 VA: 0x6F54EE8 Slot: 13
	public virtual void Invoke(List<UGCSimpleValue> args);

	// RVA: 0x6F54EFC Offset: 0x6F54EFC VA: 0x6F54EFC Slot: 14
	public virtual IAsyncResult BeginInvoke(List<UGCSimpleValue> args, AsyncCallback callback, object object);

	// RVA: 0x6F54F4C Offset: 0x6F54F4C VA: 0x6F54F4C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
