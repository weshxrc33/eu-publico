// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Loc
public class LocDataTransLazyLoader // TypeDefIndex: 39483
{

	// Fields
	private LoadTransMethod m_Method; // 0x10
	private const uint TransOffsetMask = 16777215;
	private const uint MaxTransOffset = 16777215;
	private uint[] m_TransSizeOffsets; // 0x18
	private FileStream m_TransStream; // 0x20
	private static readonly Encoding s_TransEncoding; // 0x0
	private int m_TransOffsetInFile; // 0x28
	private byte[] m_TransBuf; // 0x30
	private char* p_TransChars; // 0x38
	private bool m_UsePageCache; // 0x40
	private FilePageCache m_PageCache; // 0x48
	private bool m_UseStrPool; // 0x50
	private AppendOnlyStrPool m_StrPool; // 0x58
	private int m_Str255RequireLen; // 0x60
	public static int d_FilledTransCnt; // 0x8

	// Methods

	// RVA: 0x73183B0 Offset: 0x73183B0 VA: 0x73183B0
	public void Unload() { }

	// RVA: 0x7317E18 Offset: 0x7317E18 VA: 0x7317E18
	public void Init(LoadTransMethod m, FileStream s, LoadTransResult r, bool usePageCache, bool useStrPool) { }

	// RVA: 0x7318408 Offset: 0x7318408 VA: 0x7318408
	private void InitTransBuf(int maxTransBytes, int transFileLen, int transOffset) { }

	// RVA: 0x7318614 Offset: 0x7318614 VA: 0x7318614
	public string LoadTransOnDemand(int idx) { }

	// RVA: 0x73188D0 Offset: 0x73188D0 VA: 0x73188D0
	public string GetStats() { }

	// RVA: 0x7317E10 Offset: 0x7317E10 VA: 0x7317E10
	public void .ctor() { }

	// RVA: 0x731891C Offset: 0x731891C VA: 0x731891C
	private static void .cctor() { }
}
