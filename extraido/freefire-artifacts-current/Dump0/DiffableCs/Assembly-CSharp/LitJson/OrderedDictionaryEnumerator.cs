// Dll : Assembly-CSharp.dll
// Namespace: LitJson
internal class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 1312
{

	// Fields
	private IEnumerator<KeyValuePair<string, JsonData>> list_enumerator; // 0x10

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x1EB5E5C Offset: 0x1EB5E5C VA: 0x1EB5E5C Slot: 8
	public object get_Current() { }

	// RVA: 0x1EB5ECC Offset: 0x1EB5ECC VA: 0x1EB5ECC Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x1EB5FCC Offset: 0x1EB5FCC VA: 0x1EB5FCC Slot: 4
	public object get_Key() { }

	// RVA: 0x1EB60A4 Offset: 0x1EB60A4 VA: 0x1EB60A4 Slot: 5
	public object get_Value() { }

	// RVA: 0x1EB6170 Offset: 0x1EB6170 VA: 0x1EB6170
	public void .ctor(IEnumerator<KeyValuePair<string, JsonData>> enumerator) { }

	// RVA: 0x1EB61A4 Offset: 0x1EB61A4 VA: 0x1EB61A4 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x1EB6270 Offset: 0x1EB6270 VA: 0x1EB6270 Slot: 9
	public void Reset() { }
}
