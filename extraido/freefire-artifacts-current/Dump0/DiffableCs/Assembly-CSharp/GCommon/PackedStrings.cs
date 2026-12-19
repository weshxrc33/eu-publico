// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class PackedStrings // TypeDefIndex: 39223
{

	// Fields
	public PackedStringsSettings Settings; // 0x10
	public string[] PrefixStrs; // 0x30
	public byte[] PrefixBytes; // 0x38
	private int m_PrefixCnt; // 0x40
	public uint[] Indexes; // 0x48
	public int SuffixStrsCnt; // 0x50
	public int SuffixBytesLen; // 0x54
	public List<string> Overwrites; // 0x58
	private StringBuilder m_Sb; // 0x60
	public byte[] SuffixBytes; // 0x68
	private PackedStringsFile m_File; // 0x70
	private long m_SuffixFilePos; // 0x78

	// Properties
	public bool IsLazy { get; }
	public int Count { get; }
	public int PrefixCount { get; }

	// Methods

	// RVA: 0x728CF94 Offset: 0x728CF94 VA: 0x728CF94
	public bool get_IsLazy() { }

	// RVA: 0x728CFA4 Offset: 0x728CFA4 VA: 0x728CFA4
	public int get_Count() { }

	// RVA: 0x728CFC0 Offset: 0x728CFC0 VA: 0x728CFC0
	public int get_PrefixCount() { }

	// RVA: 0x728CFEC Offset: 0x728CFEC VA: 0x728CFEC
	private static int ReadInt32LE(byte[] bs, int p) { }

	// RVA: 0x728D058 Offset: 0x728D058 VA: 0x728D058
	private static void WriteInt32LE(byte[] bs, int p, int v) { }

	// RVA: 0x728D0D0 Offset: 0x728D0D0 VA: 0x728D0D0
	private void AppendPrefix(StringBuilder sb, int pi) { }

	// RVA: 0x728D1F8 Offset: 0x728D1F8 VA: 0x728D1F8
	public string GetPrefix(int pi) { }

	// RVA: 0x728D290 Offset: 0x728D290 VA: 0x728D290
	private static void FillPrefixOffsets(byte[] prefixBytes, int prefixCnt) { }

	// RVA: 0x728D418 Offset: 0x728D418 VA: 0x728D418
	public void Release() { }

	// RVA: 0x728D4DC Offset: 0x728D4DC VA: 0x728D4DC
	public string Get(int t) { }

	// RVA: 0x728D7E8 Offset: 0x728D7E8 VA: 0x728D7E8
	public void Overwrite(uint t, string s) { }

	// RVA: 0x728DA6C Offset: 0x728DA6C VA: 0x728DA6C
	public void PrintSize(string label = "") { }

	// RVA: 0x728DA70 Offset: 0x728DA70 VA: 0x728DA70
	public static PackedStrings Deserialize(byte[] bs, ref int p) { }

	// RVA: 0x728E200 Offset: 0x728E200 VA: 0x728E200
	public static PackedStrings DeserializeLazy(PackedStringsFile.BlobReader r, PackedStringsFile file) { }

	// RVA: 0x728E10C Offset: 0x728E10C VA: 0x728E10C
	public static void Align(ref int p, int align) { }

	// RVA: 0x728E134 Offset: 0x728E134 VA: 0x728E134
	public void .ctor() { }
}
