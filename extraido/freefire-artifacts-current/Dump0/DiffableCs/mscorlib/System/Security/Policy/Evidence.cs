// Dll : mscorlib.dll
// Namespace: System.Security.Policy
[ComVisible(true)]
[MonoTODO("Serialization format not compatible with .NET")]
[Serializable]
public sealed class Evidence : ICollection, IEnumerable // TypeDefIndex: 40462
{

	// Fields
	private bool _locked; // 0x10
	private ArrayList hostEvidenceList; // 0x18
	private ArrayList assemblyEvidenceList; // 0x20

	// Properties
	[Obsolete]
	public int Count { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x89CDE78 Offset: 0x89CDE78 VA: 0x89CDE78
	public void .ctor() { }

	// RVA: 0x89CDE80 Offset: 0x89CDE80 VA: 0x89CDE80 Slot: 5
	public int get_Count() { }

	// RVA: 0x89CDEF0 Offset: 0x89CDEF0 VA: 0x89CDEF0 Slot: 7
	public bool get_IsSynchronized() { }

	// RVA: 0x89CDEF8 Offset: 0x89CDEF8 VA: 0x89CDEF8 Slot: 6
	public object get_SyncRoot() { }

	[Obsolete]
	// RVA: 0x89CDEFC Offset: 0x89CDEFC VA: 0x89CDEFC Slot: 4
	public void CopyTo(Array array, int index) { }

	[Obsolete]
	// RVA: 0x89CDFF8 Offset: 0x89CDFF8 VA: 0x89CDFF8 Slot: 8
	public IEnumerator GetEnumerator() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class EvidenceEnumerator : IEnumerator // TypeDefIndex: 40461
{

	// Fields
	private IEnumerator currentEnum; // 0x10
	private IEnumerator hostEnum; // 0x18
	private IEnumerator assemblyEnum; // 0x20

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x89CE0E0 Offset: 0x89CE0E0 VA: 0x89CE0E0
	public void .ctor(IEnumerator hostenum, IEnumerator assemblyenum) { }

	// RVA: 0x89CE144 Offset: 0x89CE144 VA: 0x89CE144 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x89CE2D4 Offset: 0x89CE2D4 VA: 0x89CE2D4 Slot: 6
	public void Reset() { }

	// RVA: 0x89CE448 Offset: 0x89CE448 VA: 0x89CE448 Slot: 5
	public object get_Current() { }
}
