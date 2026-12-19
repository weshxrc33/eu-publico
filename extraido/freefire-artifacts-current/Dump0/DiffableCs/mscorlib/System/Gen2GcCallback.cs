// Dll : mscorlib.dll
// Namespace: System
internal sealed class Gen2GcCallback : CriticalFinalizerObject // TypeDefIndex: 39982
{

	// Fields
	private Func<object, bool> _callback; // 0x10
	private GCHandle _weakTargetObj; // 0x18

	// Methods

	// RVA: 0x8B45558 Offset: 0x8B45558 VA: 0x8B45558
	private void .ctor() { }

	// RVA: 0x8B45560 Offset: 0x8B45560 VA: 0x8B45560
	public static void Register(Func<object, bool> callback, object targetObj) { }

	// RVA: 0x8B455F0 Offset: 0x8B455F0 VA: 0x8B455F0
	private void Setup(Func<object, bool> callback, object targetObj) { }

	// RVA: 0x8B45630 Offset: 0x8B45630 VA: 0x8B45630 Slot: 1
	protected override void Finalize() { }
}
