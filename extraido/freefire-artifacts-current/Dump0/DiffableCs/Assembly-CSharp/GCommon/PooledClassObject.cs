// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class PooledClassObject // TypeDefIndex: 39429
{

	// Fields
	public uint usingSeq; // 0x10
	private RefWrapper<PoolWrapper> holderRef; // 0x18

	// Properties
	public PoolWrapper holder { get; }
	public virtual bool bChkReset { get; }

	// Methods

	// RVA: 0x7308858 Offset: 0x7308858 VA: 0x7308858
	public PoolWrapper get_holder() { }

	// RVA: 0x73088B0 Offset: 0x73088B0 VA: 0x73088B0
	public void BindRef(RefWrapper<PoolWrapper> poolRef) { }

	// RVA: 0x73088B8 Offset: 0x73088B8 VA: 0x73088B8 Slot: 4
	public virtual bool get_bChkReset() { }

	// RVA: 0x73088C0 Offset: 0x73088C0 VA: 0x73088C0 Slot: 5
	public virtual void OnUse() { }

	// RVA: 0x73088C4 Offset: 0x73088C4 VA: 0x73088C4 Slot: 6
	public virtual void OnRelease() { }

	// RVA: 0x73088C8 Offset: 0x73088C8 VA: 0x73088C8 Slot: 7
	public virtual void SetClassID(int InClassID) { }

	// RVA: 0x73088CC Offset: 0x73088CC VA: 0x73088CC
	public void Release() { }

	// RVA: 0x7308A28 Offset: 0x7308A28 VA: 0x7308A28
	protected void .ctor() { }
}
