// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public class WeakReference : ISerializable // TypeDefIndex: 40229
{

	// Fields
	private bool isLongReference; // 0x10
	private GCHandle gcHandle; // 0x18

	// Properties
	public virtual bool IsAlive { get; }
	public virtual object Target { get; }
	public virtual bool TrackResurrection { get; }

	// Methods

	// RVA: 0x8BDB580 Offset: 0x8BDB580 VA: 0x8BDB580
	private void AllocateHandle(object target) { }

	// RVA: 0x8BDB5B4 Offset: 0x8BDB5B4 VA: 0x8BDB5B4
	protected void .ctor() { }

	// RVA: 0x8BDB5BC Offset: 0x8BDB5BC VA: 0x8BDB5BC
	public void .ctor(object target) { }

	// RVA: 0x8BDB5FC Offset: 0x8BDB5FC VA: 0x8BDB5FC
	public void .ctor(object target, bool trackResurrection) { }

	// RVA: 0x8BDB648 Offset: 0x8BDB648 VA: 0x8BDB648
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8BDB78C Offset: 0x8BDB78C VA: 0x8BDB78C Slot: 5
	public virtual bool get_IsAlive() { }

	// RVA: 0x8BDB7C8 Offset: 0x8BDB7C8 VA: 0x8BDB7C8 Slot: 6
	public virtual object get_Target() { }

	// RVA: 0x8BDB80C Offset: 0x8BDB80C VA: 0x8BDB80C Slot: 7
	public virtual bool get_TrackResurrection() { }

	// RVA: 0x8BDB814 Offset: 0x8BDB814 VA: 0x8BDB814 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8BDB8AC Offset: 0x8BDB8AC VA: 0x8BDB8AC Slot: 8
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
}
