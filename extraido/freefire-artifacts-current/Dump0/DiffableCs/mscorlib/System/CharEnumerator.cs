// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class CharEnumerator : IEnumerator, IEnumerator<char>, IDisposable, ICloneable // TypeDefIndex: 39962
{

	// Fields
	private string _str; // 0x10
	private int _index; // 0x18
	private char _currentElement; // 0x1C

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public char Current { get; }

	// Methods

	// RVA: 0x8ADE828 Offset: 0x8ADE828 VA: 0x8ADE828
	internal void .ctor(string str) { }

	// RVA: 0x8ADE868 Offset: 0x8ADE868 VA: 0x8ADE868 Slot: 9
	public object Clone() { }

	// RVA: 0x8ADE870 Offset: 0x8ADE870 VA: 0x8ADE870 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8ADE8F0 Offset: 0x8ADE8F0 VA: 0x8ADE8F0 Slot: 8
	public void Dispose() { }

	// RVA: 0x8ADE910 Offset: 0x8ADE910 VA: 0x8ADE910 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x8ADE980 Offset: 0x8ADE980 VA: 0x8ADE980 Slot: 7
	public char get_Current() { }

	// RVA: 0x8ADEA28 Offset: 0x8ADEA28 VA: 0x8ADEA28 Slot: 6
	public void Reset() { }

	// RVA: 0x8ADEA38 Offset: 0x8ADEA38 VA: 0x8ADEA38
	internal void .ctor() { }
}
