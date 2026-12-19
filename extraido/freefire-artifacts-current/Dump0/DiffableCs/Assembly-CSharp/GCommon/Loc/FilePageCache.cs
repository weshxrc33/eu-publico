// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Loc
internal class FilePageCache : FilePageCacheBase // TypeDefIndex: 39473
{

	// Fields
	private byte[] m_Mapping; // 0x40
	private int m_PairsCnt; // 0x48
	private FilePageCacheBase.PagePair[] m_Pairs; // 0x50
	private uint m_Access; // 0x58
	public int MinReadSize; // 0x5C
	public int MinAllocSize; // 0x60

	// Methods

	// RVA: 0x7316C0C Offset: 0x7316C0C VA: 0x7316C0C
	public void .ctor(FileStream fs, int begin, int pageSize, int cachePageCnt, bool preAlloc) { }

	// RVA: 0x7316ED8 Offset: 0x7316ED8 VA: 0x7316ED8
	public FilePageCacheBase.PagePair Require(uint offset, int len) { }
}
