// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class WaitForConditionFunc : MulticastDelegate // TypeDefIndex: 38300
{

	// Methods

	// RVA: 0x6F4F388 Offset: 0x6F4F388 VA: 0x6F4F388
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F4F428 Offset: 0x6F4F428 VA: 0x6F4F428 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x6F4F43C Offset: 0x6F4F43C VA: 0x6F4F43C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x6F4F494 Offset: 0x6F4F494 VA: 0x6F4F494 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
