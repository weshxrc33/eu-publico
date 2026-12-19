// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class MutableValueBase : IMutableValue // TypeDefIndex: 14214
{

	// Methods

	//  Slot: 13
	public abstract EUGCMutableValueType GetValueType();

	// RVA: 0x77C58FC Offset: 0x77C58FC VA: 0x77C58FC Slot: 3
	public override string ToString() { }

	[IDTag(0)]
	// RVA: 0x77C5958 Offset: 0x77C5958 VA: 0x77C5958 Slot: 14
	public virtual void SetValue(bool value) { }

	[IDTag(1)]
	// RVA: 0x77C5B5C Offset: 0x77C5B5C VA: 0x77C5B5C Slot: 15
	public virtual void SetValue(int value) { }

	[IDTag(2)]
	// RVA: 0x77C5BF4 Offset: 0x77C5BF4 VA: 0x77C5BF4 Slot: 16
	public virtual void SetValue(long value) { }

	[IDTag(3)]
	// RVA: 0x77C5C8C Offset: 0x77C5C8C VA: 0x77C5C8C Slot: 17
	public virtual void SetValue(float value) { }

	[IDTag(4)]
	// RVA: 0x77C5D24 Offset: 0x77C5D24 VA: 0x77C5D24 Slot: 18
	public virtual void SetValue(string value) { }

	[IDTag(5)]
	// RVA: 0x77C5DBC Offset: 0x77C5DBC VA: 0x77C5DBC Slot: 19
	public virtual void SetValue(Vector2 value) { }

	[IDTag(6)]
	// RVA: 0x77C5E5C Offset: 0x77C5E5C VA: 0x77C5E5C Slot: 20
	public virtual void SetValue(Vector3 value) { }

	[IDTag(7)]
	// RVA: 0x77C5F10 Offset: 0x77C5F10 VA: 0x77C5F10 Slot: 21
	public virtual void SetValue(Quaternion value) { }

	// RVA: 0x77C59F0 Offset: 0x77C59F0 VA: 0x77C59F0
	protected void ThrowTypeMismatchException(string requestedType) { }

	// RVA: 0x77C5FCC Offset: 0x77C5FCC VA: 0x77C5FCC
	protected void .ctor() { }

	// RVA: 0x77C5FD4 Offset: 0x77C5FD4 VA: 0x77C5FD4
	public string <>iFixBaseProxy_ToString() { }
}
