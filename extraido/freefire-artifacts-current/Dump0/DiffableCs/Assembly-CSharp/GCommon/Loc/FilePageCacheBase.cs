// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Loc
internal class FilePageCacheBase // TypeDefIndex: 39472
{

	// Fields
	protected int m_PageSize; // 0x10
	protected const int BytesHeadPad = 32;
	public bool AllocByNative; // 0x14
	public int AllocPagesPerTime; // 0x18
	protected FileStream m_Fs; // 0x20
	protected uint m_OffsetBegin; // 0x28
	protected long m_ReadPos; // 0x30
	protected List<byte[]> m_AllocedBytes; // 0x38

	// Methods

	// RVA: 0x73169C4 Offset: 0x73169C4 VA: 0x73169C4
	public void .ctor(FileStream fs, int begin = 0, int pageSize = 4096) { }

	// RVA: 0x7316AC0 Offset: 0x7316AC0 VA: 0x7316AC0
	protected void AllocBuffer(FilePageCacheBase.PagePair pair, int size) { }

	// RVA: 0x7316C00 Offset: 0x7316C00 VA: 0x7316C00
	protected void FreeBuffer(FilePageCacheBase.PagePair pair) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PagePair // TypeDefIndex: 39471
{

	// Fields
	public int Length; // 0x10
	public byte[] Bytes; // 0x18
	public byte* Ptr; // 0x20
	public uint Begin; // 0x28
	public uint End; // 0x2C
	public uint Access; // 0x30

	// Methods

	// RVA: 0x7316C04 Offset: 0x7316C04 VA: 0x7316C04
	public void .ctor() { }
}
