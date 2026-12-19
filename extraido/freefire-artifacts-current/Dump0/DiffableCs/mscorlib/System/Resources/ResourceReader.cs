// Dll : mscorlib.dll
// Namespace: System.Resources
[ComVisible(true)]
public sealed class ResourceReader : IResourceReader, IEnumerable, IDisposable // TypeDefIndex: 40963
{

	// Fields
	private BinaryReader _store; // 0x10
	internal Dictionary<string, ResourceLocator> _resCache; // 0x18
	private long _nameSectionOffset; // 0x20
	private long _dataSectionOffset; // 0x28
	private int[] _nameHashes; // 0x30
	private int* _nameHashesPtr; // 0x38
	private int[] _namePositions; // 0x40
	private int* _namePositionsPtr; // 0x48
	private RuntimeType[] _typeTable; // 0x50
	private int[] _typeNamePositions; // 0x58
	private BinaryFormatter _objFormatter; // 0x60
	private int _numResources; // 0x68
	private UnmanagedMemoryStream _ums; // 0x70
	private int _version; // 0x78

	// Methods

	// RVA: 0x8A5EAD8 Offset: 0x8A5EAD8 VA: 0x8A5EAD8
	internal void .ctor(Stream stream, Dictionary<string, ResourceLocator> resCache) { }

	// RVA: 0x8A5EEE8 Offset: 0x8A5EEE8 VA: 0x8A5EEE8 Slot: 4
	public void Close() { }

	// RVA: 0x8A621C8 Offset: 0x8A621C8 VA: 0x8A621C8 Slot: 7
	public void Dispose() { }

	// RVA: 0x8A6210C Offset: 0x8A6210C VA: 0x8A6210C
	private void Dispose(bool disposing) { }

	// RVA: 0x8A621D0 Offset: 0x8A621D0 VA: 0x8A621D0
	internal static int ReadUnalignedI4(int* p) { }

	// RVA: 0x8A621D8 Offset: 0x8A621D8 VA: 0x8A621D8
	private void SkipString() { }

	// RVA: 0x8A622B0 Offset: 0x8A622B0 VA: 0x8A622B0
	private int GetNameHash(int index) { }

	// RVA: 0x8A622FC Offset: 0x8A622FC VA: 0x8A622FC
	private int GetNamePosition(int index) { }

	// RVA: 0x8A62420 Offset: 0x8A62420 VA: 0x8A62420 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8A62424 Offset: 0x8A62424 VA: 0x8A62424 Slot: 5
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x8A604B0 Offset: 0x8A604B0 VA: 0x8A604B0
	internal ResourceReader.ResourceEnumerator GetEnumeratorInternal() { }

	// RVA: 0x8A5FB70 Offset: 0x8A5FB70 VA: 0x8A5FB70
	internal int FindPosForResource(string name) { }

	// RVA: 0x8A624DC Offset: 0x8A624DC VA: 0x8A624DC
	private bool CompareStringEqualsName(string name) { }

	// RVA: 0x8A62770 Offset: 0x8A62770 VA: 0x8A62770
	private string AllocateStringForNameIndex(int index, out int dataOffset) { }

	// RVA: 0x8A62FFC Offset: 0x8A62FFC VA: 0x8A62FFC
	private object GetValueForNameIndex(int index) { }

	// RVA: 0x8A6010C Offset: 0x8A6010C VA: 0x8A6010C
	internal string LoadString(int pos) { }

	// RVA: 0x8A63974 Offset: 0x8A63974 VA: 0x8A63974
	internal object LoadObject(int pos) { }

	// RVA: 0x8A603F4 Offset: 0x8A603F4 VA: 0x8A603F4
	internal object LoadObject(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x8A63304 Offset: 0x8A63304 VA: 0x8A63304
	internal object LoadObjectV1(int pos) { }

	// RVA: 0x8A639A4 Offset: 0x8A639A4 VA: 0x8A639A4
	private object _LoadObjectV1(int pos) { }

	// RVA: 0x8A6340C Offset: 0x8A6340C VA: 0x8A6340C
	internal object LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x8A64528 Offset: 0x8A64528 VA: 0x8A64528
	private object _LoadObjectV2(int pos, out ResourceTypeCode typeCode) { }

	// RVA: 0x8A64354 Offset: 0x8A64354 VA: 0x8A64354
	private object DeserializeObject(int typeIndex) { }

	// RVA: 0x8A61F8C Offset: 0x8A61F8C VA: 0x8A61F8C
	private void ReadResources() { }

	// RVA: 0x8A64E38 Offset: 0x8A64E38 VA: 0x8A64E38
	private void _ReadResources() { }

	// RVA: 0x8A63514 Offset: 0x8A63514 VA: 0x8A63514
	private RuntimeType FindType(int typeIndex) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class ResourceEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 40962
{

	// Fields
	private ResourceReader _reader; // 0x10
	private bool _currentIsValid; // 0x18
	private int _currentName; // 0x1C
	private int _dataPosition; // 0x20

	// Properties
	public object Key { get; }
	public object Current { get; }
	internal int DataPosition { get; }
	public DictionaryEntry Entry { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x8A657D0 Offset: 0x8A657D0 VA: 0x8A657D0
	internal void .ctor(ResourceReader reader) { }

	// RVA: 0x8A65818 Offset: 0x8A65818 VA: 0x8A65818 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x8A65864 Offset: 0x8A65864 VA: 0x8A65864 Slot: 4
	public object get_Key() { }

	// RVA: 0x8A6591C Offset: 0x8A6591C VA: 0x8A6591C Slot: 8
	public object get_Current() { }

	// RVA: 0x8A65D1C Offset: 0x8A65D1C VA: 0x8A65D1C
	internal int get_DataPosition() { }

	// RVA: 0x8A6598C Offset: 0x8A6598C VA: 0x8A6598C Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x8A65D24 Offset: 0x8A65D24 VA: 0x8A65D24 Slot: 5
	public object get_Value() { }

	// RVA: 0x8A65DD4 Offset: 0x8A65DD4 VA: 0x8A65DD4 Slot: 9
	public void Reset() { }
}
