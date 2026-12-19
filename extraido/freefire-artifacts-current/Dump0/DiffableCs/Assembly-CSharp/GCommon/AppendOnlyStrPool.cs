// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class AppendOnlyStrPool // TypeDefIndex: 38834
{

	// Fields
	private const int PageSize = 4096;
	private const int BytesHeadPad = 32;
	private const int AllocSize = 4064;
	private const int RecycleSize = 100;
	public Encoding Encoding; // 0x10
	private List<AppendOnlyStrPool.RecyclePair> m_RecyleList; // 0x18
	private List<byte[]> m_FilledList; // 0x20
	private byte[] m_CurrentBuf; // 0x28
	private int m_Pos; // 0x30
	private int m_LeftSize; // 0x34
	private byte* p_Pos; // 0x38
	private static readonly void* s_klass; // 0x0
	private static readonly int s_StrSizeOffset; // 0x8
	private static readonly int s_HeadSize; // 0xC
	private static readonly int s_HeadTailSize; // 0x10
	private static readonly int s_Align; // 0x14
	private string[] m_Ptr2StrArray; // 0x40
	private ArrayPtr<string> m_Ptr2Str; // 0x48

	// Methods

	// RVA: 0x716D2B8 Offset: 0x716D2B8 VA: 0x716D2B8
	public void .ctor() { }

	// RVA: 0x716D564 Offset: 0x716D564 VA: 0x716D564
	public string Alloc(char* value, int charCount) { }

	// RVA: 0x716D780 Offset: 0x716D780 VA: 0x716D780
	public string Alloc(byte* utf8Bytes, int byteCount) { }

	// RVA: 0x716D93C Offset: 0x716D93C VA: 0x716D93C
	public string ReadChars(Stream s, int charCount) { }

	// RVA: 0x716D69C Offset: 0x716D69C VA: 0x716D69C
	private byte* AllocAndSetLength(int len) { }

	// RVA: 0x716DA68 Offset: 0x716DA68 VA: 0x716DA68
	private byte* AllocAndSetLength(int len, out int pos) { }

	// RVA: 0x716DB60 Offset: 0x716DB60 VA: 0x716DB60
	private bool RecyleAndFindBuf(int allocLen) { }

	// RVA: 0x716DE9C Offset: 0x716DE9C VA: 0x716DE9C
	private void SetCurrentBuf(AppendOnlyStrPool.RecyclePair pair) { }

	// RVA: 0x716D454 Offset: 0x716D454 VA: 0x716D454
	private void AllocAndSetCurrentBuf(int allocLen) { }

	// RVA: 0x716DEE4 Offset: 0x716DEE4 VA: 0x716DEE4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecyclePair // TypeDefIndex: 38833
{

	// Fields
	public byte[] Buf; // 0x10
	public int Pos; // 0x18
	public int LeftSize; // 0x1C
	public byte* Ptr; // 0x20

	// Methods

	// RVA: 0x716DE94 Offset: 0x716DE94 VA: 0x716DE94
	public void .ctor() { }
}
