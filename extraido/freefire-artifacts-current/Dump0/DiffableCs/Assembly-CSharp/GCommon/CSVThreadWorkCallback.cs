// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class CSVThreadWorkCallback : MulticastDelegate // TypeDefIndex: 39001
{

	// Methods

	// RVA: 0x71AB0E4 Offset: 0x71AB0E4 VA: 0x71AB0E4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71AB208 Offset: 0x71AB208 VA: 0x71AB208 Slot: 13
	public virtual void Invoke(object o);

	// RVA: 0x71AB21C Offset: 0x71AB21C VA: 0x71AB21C Slot: 14
	public virtual IAsyncResult BeginInvoke(object o, AsyncCallback callback, object object);

	// RVA: 0x71AB26C Offset: 0x71AB26C VA: 0x71AB26C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
