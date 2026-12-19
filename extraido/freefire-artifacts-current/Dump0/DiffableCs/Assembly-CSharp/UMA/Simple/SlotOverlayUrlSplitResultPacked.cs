// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayUrlSplitResultPacked // TypeDefIndex: 1190
{

	// Fields
	public const char Sp = '_';
	public int RecordCount; // 0x10
	public int LoadedRecords; // 0x14
	internal bool m_UsePrefixStr; // 0x18
	internal bool m_OffsetTimes4; // 0x19
	internal int m_MinUrlLength; // 0x1C
	internal int m_MaxUrlLength; // 0x20
	public List<string> PrefixStrs; // 0x28
	public List<string> CenterStrs; // 0x30
	public List<string> SuffixStrs; // 0x38
	internal bool m_UsingShortOffset; // 0x40
	internal ushort[] m_OffsetShort; // 0x48
	internal int[] m_OffsetLong; // 0x50
	private MutableString m_Sb; // 0x58
	private MutableString[] m_Sbs; // 0x60
	public int DataLength; // 0x68
	internal byte[] m_Data; // 0x70

	// Methods

	// RVA: 0x1BD29C8 Offset: 0x1BD29C8 VA: 0x1BD29C8
	public void OnTransfered() { }

	// RVA: 0x1BD2220 Offset: 0x1BD2220 VA: 0x1BD2220
	public string GetUrl(int idx) { }

	// RVA: 0x1BD2B5C Offset: 0x1BD2B5C VA: 0x1BD2B5C
	public bool GetUrl(int idx, MutableString sb) { }

	// RVA: 0x1BD2288 Offset: 0x1BD2288 VA: 0x1BD2288
	public string GetUrlWithSharedString(int idx) { }

	// RVA: 0x1BD323C Offset: 0x1BD323C VA: 0x1BD323C
	public void FreeData() { }

	// RVA: 0x1BD307C Offset: 0x1BD307C VA: 0x1BD307C
	private MutableString GetSbWithLength(int strLen) { }

	// RVA: 0x1BD2ECC Offset: 0x1BD2ECC VA: 0x1BD2ECC
	private static void ReadIndexStrAndAppendTo(MutableString sb, List<string> strs, byte[] data, ref int p, int offset) { }

	// RVA: 0x1BD30D4 Offset: 0x1BD30D4 VA: 0x1BD30D4
	private static void ReadIndexStrLen(byte[] data, ref int p, List<string> strs, out string str, ref int sbLen, int offset) { }

	// RVA: 0x1BD2F80 Offset: 0x1BD2F80 VA: 0x1BD2F80
	private static void ReadStrAndAppendTo(MutableString sb, byte[] data, ref int p) { }

	// RVA: 0x1BD31B0 Offset: 0x1BD31B0 VA: 0x1BD31B0
	private static void ReadStrLen(byte[] data, ref int p, out int strLen, out int strOffset, ref int sbLen) { }

	// RVA: 0x1BD2E34 Offset: 0x1BD2E34 VA: 0x1BD2E34
	private static void AppendTo(MutableString sb, byte[] data, int start, int cnt) { }

	// RVA: 0x1BD2760 Offset: 0x1BD2760 VA: 0x1BD2760
	public void .ctor() { }
}
