// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PackedStringsFile // TypeDefIndex: 39227
{

	// Fields
	public const int PageSize = 4096;
	public const int FindMagicRange = 16384;
	private const int MaxCachePageCnt = 254;
	private FileStream m_Fs; // 0x10
	private long m_FileLen; // 0x18
	private long m_ReadPos; // 0x20
	private long m_BlobBegin; // 0x28
	private int m_BlobLen; // 0x30
	private byte[] m_PageToSlot; // 0x38
	private PackedStringsFile.Page[] m_Slots; // 0x40
	private uint m_Access; // 0x48
	public int PageMisses; // 0x4C
	public int Decodes; // 0x50
	public int Fails; // 0x54
	public long LoadPageTicks; // 0x58
	private int m_SegMisses; // 0x60
	private int m_SegDecodes; // 0x64
	private long m_SegLoadPageTicks; // 0x68
	private long m_SegMaxLoadPageTicks; // 0x70

	// Properties
	public long BlobBegin { get; }

	// Methods

	// RVA: 0x728F3BC Offset: 0x728F3BC VA: 0x728F3BC
	public long get_BlobBegin() { }

	// RVA: 0x728F3C4 Offset: 0x728F3C4 VA: 0x728F3C4
	public static PackedStringsFile Open(string path, uint magic, int cachePageCnt) { }

	// RVA: 0x728F5D0 Offset: 0x728F5D0 VA: 0x728F5D0
	private bool Init(FileStream fs, uint magic, int cachePageCnt) { }

	// RVA: 0x728F7CC Offset: 0x728F7CC VA: 0x728F7CC
	private bool LocateBlob(uint magic) { }

	// RVA: 0x728F970 Offset: 0x728F970 VA: 0x728F970
	private int ReadAt(long pos, byte[] buf, int offset, int count) { }

	// RVA: 0x728FA58 Offset: 0x728FA58 VA: 0x728FA58
	private PackedStringsFile.Page RequirePage(long pos) { }

	// RVA: 0x728FBD4 Offset: 0x728FBD4 VA: 0x728FBD4
	private byte PickSlot() { }

	// RVA: 0x728FC60 Offset: 0x728FC60 VA: 0x728FC60
	private void LoadPage(PackedStringsFile.Page page, int pi) { }

	// RVA: 0x728D6A8 Offset: 0x728D6A8 VA: 0x728D6A8
	public bool AppendString(StringBuilder sb, long pos) { }

	// RVA: 0x728FE18 Offset: 0x728FE18 VA: 0x728FE18
	private bool TryAppendString(StringBuilder sb, long pos) { }

	// RVA: 0x7290258 Offset: 0x7290258 VA: 0x7290258
	private bool OnFail(long pos) { }

	// RVA: 0x72901D4 Offset: 0x72901D4 VA: 0x72901D4
	private void DropPages() { }

	// RVA: 0x7290260 Offset: 0x7290260 VA: 0x7290260
	public void Close() { }

	// RVA: 0x72902B8 Offset: 0x72902B8 VA: 0x72902B8
	public void BeginSegment() { }

	// RVA: 0x72902CC Offset: 0x72902CC VA: 0x72902CC
	public void AppendSegmentStats(StringBuilder sb) { }

	// RVA: 0x728F5C0 Offset: 0x728F5C0 VA: 0x728F5C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Page // TypeDefIndex: 39225
{

	// Fields
	public byte[] Bytes; // 0x10
	public int Index; // 0x18
	public int Length; // 0x1C
	public uint Access; // 0x20

	// Methods

	// RVA: 0x728F960 Offset: 0x728F960 VA: 0x728F960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BlobReader // TypeDefIndex: 39226
{

	// Fields
	private PackedStringsFile m_File; // 0x10
	private byte[] m_Buf; // 0x18
	private int m_BufPos; // 0x20
	private int m_BufLen; // 0x24
	private int m_P; // 0x28

	// Properties
	public int Position { get; }
	public int Length { get; }

	// Methods

	// RVA: 0x72904C4 Offset: 0x72904C4 VA: 0x72904C4
	public void .ctor(PackedStringsFile file) { }

	// RVA: 0x7290548 Offset: 0x7290548 VA: 0x7290548
	public int get_Position() { }

	// RVA: 0x728E900 Offset: 0x728E900 VA: 0x728E900
	public int get_Length() { }

	// RVA: 0x7290550 Offset: 0x7290550 VA: 0x7290550
	private void EnsureAvailable(int cnt) { }

	// RVA: 0x728E948 Offset: 0x728E948 VA: 0x728E948
	public byte ReadByte() { }

	// RVA: 0x728E9B8 Offset: 0x728E9B8 VA: 0x728E9B8
	public int ReadInt32() { }

	// RVA: 0x728EB18 Offset: 0x728EB18 VA: 0x728EB18
	public void ReadUInt32s(uint[] dst) { }

	// RVA: 0x728EC20 Offset: 0x728EC20 VA: 0x728EC20
	public bool ReadBytesAt(int blobPos, byte[] dst, int offset, int count) { }

	// RVA: 0x728EA04 Offset: 0x728EA04 VA: 0x728EA04
	public void Skip(int cnt) { }

	// RVA: 0x728E91C Offset: 0x728E91C VA: 0x728E91C
	public void Align(int align) { }
}
