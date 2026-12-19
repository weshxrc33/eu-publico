// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
internal class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 1388
{

	// Fields
	private IEnumerator<KeyValuePair<string, JsonData>> list_enumerator; // 0x10

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x1ED6974 Offset: 0x1ED6974 VA: 0x1ED6974 Slot: 8
	public object get_Current() { }

	// RVA: 0x1ED69E4 Offset: 0x1ED69E4 VA: 0x1ED69E4 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x1ED6AE4 Offset: 0x1ED6AE4 VA: 0x1ED6AE4 Slot: 4
	public object get_Key() { }

	// RVA: 0x1ED6BBC Offset: 0x1ED6BBC VA: 0x1ED6BBC Slot: 5
	public object get_Value() { }

	// RVA: 0x1ED54D8 Offset: 0x1ED54D8 VA: 0x1ED54D8
	public void .ctor(IEnumerator<KeyValuePair<string, JsonData>> enumerator) { }

	// RVA: 0x1ED6C88 Offset: 0x1ED6C88 VA: 0x1ED6C88 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x1ED6D54 Offset: 0x1ED6D54 VA: 0x1ED6D54 Slot: 9
	public void Reset() { }
}
