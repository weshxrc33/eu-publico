// Dll : mscorlib.dll
// Namespace: System.Collections
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
public class Stack : ICollection, IEnumerable, ICloneable // TypeDefIndex: 41329
{

	// Fields
	private object[] _array; // 0x10
	private int _size; // 0x18
	private int _version; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public virtual int Count { get; }
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x8B2F7E0 Offset: 0x8B2F7E0 VA: 0x8B2F7E0
	public void .ctor() { }

	// RVA: 0x8B2F858 Offset: 0x8B2F858 VA: 0x8B2F858
	public void .ctor(int initialCapacity) { }

	// RVA: 0x8B2F93C Offset: 0x8B2F93C VA: 0x8B2F93C Slot: 10
	public virtual int get_Count() { }

	// RVA: 0x8B2F944 Offset: 0x8B2F944 VA: 0x8B2F944 Slot: 11
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B2F94C Offset: 0x8B2F94C VA: 0x8B2F94C Slot: 12
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B2F9D4 Offset: 0x8B2F9D4 VA: 0x8B2F9D4 Slot: 13
	public virtual void Clear() { }

	// RVA: 0x8B2FA10 Offset: 0x8B2FA10 VA: 0x8B2FA10 Slot: 14
	public virtual object Clone() { }

	// RVA: 0x8B2FAA8 Offset: 0x8B2FAA8 VA: 0x8B2FAA8 Slot: 15
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x8B2FDA4 Offset: 0x8B2FDA4 VA: 0x8B2FDA4 Slot: 16
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x8B2FEAC Offset: 0x8B2FEAC VA: 0x8B2FEAC Slot: 17
	public virtual object Peek() { }

	// RVA: 0x8B2FF3C Offset: 0x8B2FF3C VA: 0x8B2FF3C Slot: 18
	public virtual object Pop() { }

	// RVA: 0x8B2FFE8 Offset: 0x8B2FFE8 VA: 0x8B2FFE8 Slot: 19
	public virtual void Push(object obj) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class StackEnumerator : IEnumerator, ICloneable // TypeDefIndex: 41327
{

	// Fields
	private Stack _stack; // 0x10
	private int _index; // 0x18
	private int _version; // 0x1C
	private object _currentElement; // 0x20

	// Properties
	public virtual object Current { get; }

	// Methods

	// RVA: 0x8B2FE44 Offset: 0x8B2FE44 VA: 0x8B2FE44
	internal void .ctor(Stack stack) { }

	// RVA: 0x8B30110 Offset: 0x8B30110 VA: 0x8B30110 Slot: 7
	public object Clone() { }

	// RVA: 0x8B30118 Offset: 0x8B30118 VA: 0x8B30118 Slot: 8
	public virtual bool MoveNext() { }

	// RVA: 0x8B30228 Offset: 0x8B30228 VA: 0x8B30228 Slot: 9
	public virtual object get_Current() { }

	// RVA: 0x8B302C0 Offset: 0x8B302C0 VA: 0x8B302C0 Slot: 10
	public virtual void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class StackDebugView // TypeDefIndex: 41328
{
}
