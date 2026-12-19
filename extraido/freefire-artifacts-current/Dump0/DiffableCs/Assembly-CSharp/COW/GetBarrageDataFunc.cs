// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class GetBarrageDataFunc : MulticastDelegate // TypeDefIndex: 19822
{

	// Methods

	// RVA: 0x2D81BF0 Offset: 0x2D81BF0 VA: 0x2D81BF0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2D81C94 Offset: 0x2D81C94 VA: 0x2D81C94 Slot: 13
	public virtual BarrageData Invoke(uint rowId);

	// RVA: 0x2D81CA8 Offset: 0x2D81CA8 VA: 0x2D81CA8 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint rowId, AsyncCallback callback, object object);

	// RVA: 0x2D81D64 Offset: 0x2D81D64 VA: 0x2D81D64 Slot: 15
	public virtual BarrageData EndInvoke(IAsyncResult result);
}
