// Dll : zxing.unity.dll
// Namespace: ZXing.Common
[Serializable]
public class DecodingOptions // TypeDefIndex: 43067
{

	// Fields
	[CompilerGenerated]
	private IDictionary<DecodeHintType, object> <Hints>k__BackingField; // 0x10
	[CompilerGenerated]
	private Action<object, EventArgs> ValueChanged; // 0x18

	// Properties
	public IDictionary<DecodeHintType, object> Hints { get; set; }
	public bool TryHarder { set; }
	public bool TryInverted { set; }
	public bool PureBarcode { set; }
	public IList<BarcodeFormat> PossibleFormats { set; }
	public bool UseCode39ExtendedMode { set; }
	public bool UseCode39RelaxedExtendedMode { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8EE18B8 Offset: 0x8EE18B8 VA: 0x8EE18B8
	public IDictionary<DecodeHintType, object> get_Hints() { }

	[CompilerGenerated]
	// RVA: 0x8EE18C0 Offset: 0x8EE18C0 VA: 0x8EE18C0
	private void set_Hints(IDictionary<DecodeHintType, object> value) { }

	[CompilerGenerated]
	// RVA: 0x8EE18C8 Offset: 0x8EE18C8 VA: 0x8EE18C8
	public void add_ValueChanged(Action<object, EventArgs> value) { }

	[CompilerGenerated]
	// RVA: 0x8EE197C Offset: 0x8EE197C VA: 0x8EE197C
	public void remove_ValueChanged(Action<object, EventArgs> value) { }

	// RVA: 0x8EE1A30 Offset: 0x8EE1A30 VA: 0x8EE1A30
	public void set_TryHarder(bool value) { }

	// RVA: 0x8EE1C68 Offset: 0x8EE1C68 VA: 0x8EE1C68
	public void set_TryInverted(bool value) { }

	// RVA: 0x8EE1EA0 Offset: 0x8EE1EA0 VA: 0x8EE1EA0
	public void set_PureBarcode(bool value) { }

	// RVA: 0x8EE20D8 Offset: 0x8EE20D8 VA: 0x8EE20D8
	public void set_PossibleFormats(IList<BarcodeFormat> value) { }

	// RVA: 0x8EE22C8 Offset: 0x8EE22C8 VA: 0x8EE22C8
	public void set_UseCode39ExtendedMode(bool value) { }

	// RVA: 0x8EE23C4 Offset: 0x8EE23C4 VA: 0x8EE23C4
	public void set_UseCode39RelaxedExtendedMode(bool value) { }

	// RVA: 0x8EE25FC Offset: 0x8EE25FC VA: 0x8EE25FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x8EE2718 Offset: 0x8EE2718 VA: 0x8EE2718
	private void <.ctor>b__46_0(object o, EventArgs args) { }
}

// Dll : zxing.unity.dll
// Namespace: 
[DefaultMember("Item")]
[Serializable]
private class ChangeNotifyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable // TypeDefIndex: 43066
{

	// Fields
	private readonly IDictionary<TKey, TValue> values; // 0x0
	[CompilerGenerated]
	private Action<object, EventArgs> ValueChanged; // 0x0

	// Properties
	public ICollection<TKey> Keys { get; }
	public ICollection<TValue> Values { get; }
	public TValue Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void add_ValueChanged(Action<object, EventArgs> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836851C Offset: 0x836851C VA: 0x836851C
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.add_ValueChanged
	|
	|-RVA: 0x8369C70 Offset: 0x8369C70 VA: 0x8369C70
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_ValueChanged
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public void remove_ValueChanged(Action<object, EventArgs> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83685D0 Offset: 0x83685D0 VA: 0x83685D0
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.remove_ValueChanged
	|
	|-RVA: 0x8369D24 Offset: 0x8369D24 VA: 0x8369D24
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.remove_ValueChanged
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368684 Offset: 0x8368684 VA: 0x8368684
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>..ctor
	|
	|-RVA: 0x8369DD8 Offset: 0x8369DD8 VA: 0x8369DD8
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private void OnValueChanged() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368744 Offset: 0x8368744 VA: 0x8368744
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.OnValueChanged
	|
	|-RVA: 0x8369EC0 Offset: 0x8369EC0 VA: 0x8369EC0
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.OnValueChanged
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83687D4 Offset: 0x83687D4 VA: 0x83687D4
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Add
	|
	|-RVA: 0x8369F50 Offset: 0x8369F50 VA: 0x8369F50
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368988 Offset: 0x8368988 VA: 0x8368988
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.ContainsKey
	|
	|-RVA: 0x836A24C Offset: 0x836A24C VA: 0x836A24C
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public ICollection<TKey> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368A78 Offset: 0x8368A78 VA: 0x8368A78
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.get_Keys
	|
	|-RVA: 0x836A460 Offset: 0x836A460 VA: 0x836A460
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368B74 Offset: 0x8368B74 VA: 0x8368B74
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Remove
	|
	|-RVA: 0x836A55C Offset: 0x836A55C VA: 0x836A55C
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368D24 Offset: 0x8368D24 VA: 0x8368D24
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.TryGetValue
	|
	|-RVA: 0x836A7CC Offset: 0x836A7CC VA: 0x836A7CC
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public ICollection<TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368E24 Offset: 0x8368E24 VA: 0x8368E24
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.get_Values
	|
	|-RVA: 0x836A9EC Offset: 0x836A9EC VA: 0x836A9EC
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8368F20 Offset: 0x8368F20 VA: 0x8368F20
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.get_Item
	|
	|-RVA: 0x836AAE8 Offset: 0x836AAE8 VA: 0x836AAE8
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836900C Offset: 0x836900C VA: 0x836900C
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.set_Item
	|
	|-RVA: 0x836AD2C Offset: 0x836AD2C VA: 0x836AD2C
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void Add(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83691C0 Offset: 0x83691C0 VA: 0x83691C0
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Add
	|
	|-RVA: 0x836B028 Offset: 0x836B028 VA: 0x836B028
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8369374 Offset: 0x8369374 VA: 0x8369374
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Clear
	|
	|-RVA: 0x836B200 Offset: 0x836B200 VA: 0x836B200
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public bool Contains(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836950C Offset: 0x836950C VA: 0x836950C
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Contains
	|
	|-RVA: 0x836B358 Offset: 0x836B358 VA: 0x836B358
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836960C Offset: 0x836960C VA: 0x836960C
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.CopyTo
	|
	|-RVA: 0x836B4DC Offset: 0x836B4DC VA: 0x836B4DC
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836970C Offset: 0x836970C VA: 0x836970C
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.get_Count
	|
	|-RVA: 0x836B5DC Offset: 0x836B5DC VA: 0x836B5DC
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8369804 Offset: 0x8369804 VA: 0x8369804
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.get_IsReadOnly
	|
	|-RVA: 0x836B6D4 Offset: 0x836B6D4 VA: 0x836B6D4
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public bool Remove(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8369900 Offset: 0x8369900 VA: 0x8369900
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.Remove
	|
	|-RVA: 0x836B7D0 Offset: 0x836B7D0 VA: 0x836B7D0
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8369AAC Offset: 0x8369AAC VA: 0x8369AAC
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.GetEnumerator
	|
	|-RVA: 0x836B9B0 Offset: 0x836B9B0 VA: 0x836B9B0
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8369BA4 Offset: 0x8369BA4 VA: 0x8369BA4
	|-DecodingOptions.ChangeNotifyDictionary<Int32Enum, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x836BAA8 Offset: 0x836BAA8 VA: 0x836BAA8
	|-DecodingOptions.ChangeNotifyDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}
