// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ObjectPoolCallbackBase : IObjectPoolCallback // TypeDefIndex: 38698
{

	// Fields
	private bool m_IsInPool; // 0x10

	// Methods

	// RVA: 0x711B564 Offset: 0x711B564 VA: 0x711B564 Slot: 7
	public virtual void OnAllocated() { }

	// RVA: 0x7105634 Offset: 0x7105634 VA: 0x7105634 Slot: 8
	public virtual void OnCollected() { }

	// RVA: 0x711B56C Offset: 0x711B56C VA: 0x711B56C Slot: 9
	public virtual bool IsInPool() { }

	// RVA: 0x71061B4 Offset: 0x71061B4 VA: 0x71061B4
	public void .ctor() { }
}
