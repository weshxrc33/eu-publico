// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCFunctionDelegate : MulticastDelegate // TypeDefIndex: 38323
{

	// Methods

	// RVA: 0x6F6DF90 Offset: 0x6F6DF90 VA: 0x6F6DF90
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F6E0A4 Offset: 0x6F6E0A4 VA: 0x6F6E0A4 Slot: 13
	public virtual void Invoke(HJOMBGEIKCP funcCallerData, StackContext stackContext);

	// RVA: 0x6F6E0B8 Offset: 0x6F6E0B8 VA: 0x6F6E0B8 Slot: 14
	public virtual IAsyncResult BeginInvoke(HJOMBGEIKCP funcCallerData, StackContext stackContext, AsyncCallback callback, object object);

	// RVA: 0x6F6E114 Offset: 0x6F6E114 VA: 0x6F6E114 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
