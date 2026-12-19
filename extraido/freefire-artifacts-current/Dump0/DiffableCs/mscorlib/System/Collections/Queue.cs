// Dll : mscorlib.dll
// Namespace: System.Collections
[DebuggerTypeProxy]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
public class Queue : ICollection, IEnumerable, ICloneable // TypeDefIndex: 41326
{

	// Fields
	private object[] _array; // 0x10
	private int _head; // 0x18
	private int _tail; // 0x1C
	private int _size; // 0x20
	private int _growFactor; // 0x24
	private int _version; // 0x28
	private object _syncRoot; // 0x30
	private const int _MinimumGrow = 4;
	private const int _ShrinkThreshold = 32;

	// Properties
	public virtual int Count { get; }
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x8B2E6F4 Offset: 0x8B2E6F4 VA: 0x8B2E6F4
	public void .ctor() { }

	// RVA: 0x8B2E94C Offset: 0x8B2E94C VA: 0x8B2E94C
	public void .ctor(int capacity) { }

	// RVA: 0x8B2E774 Offset: 0x8B2E774 VA: 0x8B2E774
	public void .ctor(int capacity, float growFactor) { }

	// RVA: 0x8B2E954 Offset: 0x8B2E954 VA: 0x8B2E954
	public void .ctor(ICollection col) { }

	// RVA: 0x8B2EC34 Offset: 0x8B2EC34 VA: 0x8B2EC34 Slot: 10
	public virtual int get_Count() { }

	// RVA: 0x8B2EC3C Offset: 0x8B2EC3C VA: 0x8B2EC3C Slot: 11
	public virtual object Clone() { }

	// RVA: 0x8B2ED20 Offset: 0x8B2ED20 VA: 0x8B2ED20 Slot: 12
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B2ED28 Offset: 0x8B2ED28 VA: 0x8B2ED28 Slot: 13
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B2EDB4 Offset: 0x8B2EDB4 VA: 0x8B2EDB4 Slot: 14
	public virtual void Clear() { }

	// RVA: 0x8B2EE28 Offset: 0x8B2EE28 VA: 0x8B2EE28 Slot: 15
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x8B2F058 Offset: 0x8B2F058 VA: 0x8B2F058 Slot: 16
	public virtual void Enqueue(object obj) { }

	// RVA: 0x8B2F254 Offset: 0x8B2F254 VA: 0x8B2F254 Slot: 17
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x8B2F3B4 Offset: 0x8B2F3B4 VA: 0x8B2F3B4 Slot: 18
	public virtual object Dequeue() { }

	// RVA: 0x8B2F4A4 Offset: 0x8B2F4A4 VA: 0x8B2F4A4 Slot: 19
	public virtual object Peek() { }

	// RVA: 0x8B2F54C Offset: 0x8B2F54C VA: 0x8B2F54C
	internal object GetElement(int i) { }

	// RVA: 0x8B2F15C Offset: 0x8B2F15C VA: 0x8B2F15C
	private void SetCapacity(int capacity) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class QueueEnumerator : IEnumerator, ICloneable // TypeDefIndex: 41324
{

	// Fields
	private Queue _q; // 0x10
	private int _index; // 0x18
	private int _version; // 0x1C
	private object _currentElement; // 0x20

	// Properties
	public virtual object Current { get; }

	// Methods

	// RVA: 0x8B2F320 Offset: 0x8B2F320 VA: 0x8B2F320
	internal void .ctor(Queue q) { }

	// RVA: 0x8B2F590 Offset: 0x8B2F590 VA: 0x8B2F590 Slot: 7
	public object Clone() { }

	// RVA: 0x8B2F598 Offset: 0x8B2F598 VA: 0x8B2F598 Slot: 8
	public virtual bool MoveNext() { }

	// RVA: 0x8B2F6B8 Offset: 0x8B2F6B8 VA: 0x8B2F6B8 Slot: 9
	public virtual object get_Current() { }

	// RVA: 0x8B2F74C Offset: 0x8B2F74C VA: 0x8B2F74C Slot: 10
	public virtual void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class QueueDebugView // TypeDefIndex: 41325
{
}
