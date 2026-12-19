// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class WeakReference<T> : ISerializable // TypeDefIndex: 40230
{

	// Fields
	private GCHandle handle; // 0x0
	private bool trackResurrection; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767C8C Offset: 0x8767C8C VA: 0x8767C8C
	|-WeakReference<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T target, bool trackResurrection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767CE8 Offset: 0x8767CE8 VA: 0x8767CE8
	|-WeakReference<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767D34 Offset: 0x8767D34 VA: 0x8767D34
	|-WeakReference<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767E74 Offset: 0x8767E74 VA: 0x8767E74
	|-WeakReference<object>.GetObjectData
	*/

	// RVA: -1 Offset: -1
	public void SetTarget(T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767F60 Offset: 0x8767F60 VA: 0x8767F60
	|-WeakReference<object>.SetTarget
	*/

	// RVA: -1 Offset: -1
	public bool TryGetTarget(out T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8767F6C Offset: 0x8767F6C VA: 0x8767F6C
	|-WeakReference<object>.TryGetTarget
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87680E4 Offset: 0x87680E4 VA: 0x87680E4
	|-WeakReference<object>.Finalize
	*/
}
