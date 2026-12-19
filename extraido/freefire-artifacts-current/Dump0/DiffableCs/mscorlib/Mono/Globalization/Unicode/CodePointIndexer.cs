// Dll : mscorlib.dll
// Namespace: Mono.Globalization.Unicode
internal class CodePointIndexer // TypeDefIndex: 39863
{

	// Fields
	private readonly CodePointIndexer.TableRange[] ranges; // 0x10
	public readonly int TotalCount; // 0x18
	private int defaultIndex; // 0x1C
	private int defaultCP; // 0x20

	// Methods

	// RVA: 0x8980218 Offset: 0x8980218 VA: 0x8980218
	public void .ctor(int[] starts, int[] ends, int defaultIndex, int defaultCP) { }

	// RVA: 0x8980450 Offset: 0x8980450 VA: 0x8980450
	public int ToIndex(int cp) { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
internal struct TableRange // TypeDefIndex: 39862
{

	// Fields
	public readonly int Start; // 0x0
	public readonly int End; // 0x4
	public readonly int Count; // 0x8
	public readonly int IndexStart; // 0xC
	public readonly int IndexEnd; // 0x10

	// Methods

	// RVA: 0x8980438 Offset: 0x8980438 VA: 0x8980438
	public void .ctor(int start, int end, int indexStart) { }
}
