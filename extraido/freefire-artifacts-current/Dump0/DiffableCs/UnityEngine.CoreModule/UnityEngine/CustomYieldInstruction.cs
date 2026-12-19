// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public abstract class CustomYieldInstruction : IEnumerator // TypeDefIndex: 42431
{

	// Properties
	public abstract bool keepWaiting { get; }
	public object Current { get; }

	// Methods

	//  Slot: 7
	public abstract bool get_keepWaiting();

	// RVA: 0x8D9C4F0 Offset: 0x8D9C4F0 VA: 0x8D9C4F0 Slot: 5
	public object get_Current() { }

	// RVA: 0x8D9C4F8 Offset: 0x8D9C4F8 VA: 0x8D9C4F8 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8D9C528 Offset: 0x8D9C528 VA: 0x8D9C528 Slot: 8
	public virtual void Reset() { }

	// RVA: 0x8D9C52C Offset: 0x8D9C52C VA: 0x8D9C52C
	protected void .ctor() { }
}
