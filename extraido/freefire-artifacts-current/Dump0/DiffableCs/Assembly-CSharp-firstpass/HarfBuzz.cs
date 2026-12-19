// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class HarfBuzz // TypeDefIndex: 41726
{

	// Fields
	public static bool s_checkCharBeforeShape; // 0x0
	public static bool s_ignoreLeadingSpace; // 0x1
	private static Dictionary<string, string> s_fileNameDic; // 0x8
	private static object[] s_unicodeRange; // 0x10
	private static readonly char ReplacementChar; // 0x18
	private IntPtr hbFont; // 0x10
	private IntPtr hbBuffer; // 0x18
	private FreeType2 freeType; // 0x20
	private bool m_isInit; // 0x28
	private string m_fontName; // 0x30
	private List<char> m_glyphIndexs; // 0x38
	private List<char> m_replaceChars; // 0x40
	private static HarfBuzz instance; // 0x20
	private Dictionary<uint, char>[] mapsTable; // 0x48

	// Properties
	public static HarfBuzz Instance { get; }

	// Methods

	// RVA: 0x14FB14C Offset: 0x14FB14C VA: 0x14FB14C
	public static HarfBuzz get_Instance() { }

	// RVA: 0x14FB354 Offset: 0x14FB354 VA: 0x14FB354
	public bool IsEnable() { }

	// RVA: 0x14FB248 Offset: 0x14FB248 VA: 0x14FB248
	public void Init() { }

	// RVA: 0x14FB378 Offset: 0x14FB378 VA: 0x14FB378
	public void SetFont(string fontName) { }

	// RVA: 0x14FB498 Offset: 0x14FB498 VA: 0x14FB498
	public string Shape(string text, HarfBuzz.Lang language, bool needCJKFilter) { }

	// RVA: 0x14FBFD8 Offset: 0x14FBFD8 VA: 0x14FBFD8
	private bool CheckCharByLang(char c, HarfBuzz.Lang lang, bool ignoreSpace) { }

	// RVA: 0x14FC1C0 Offset: 0x14FC1C0 VA: 0x14FC1C0
	private bool IsInvalidCombiningMarks(char c) { }

	// RVA: 0x14FC1EC Offset: 0x14FC1EC VA: 0x14FC1EC
	private bool IsSpace(char c) { }

	// RVA: 0x14FC15C Offset: 0x14FC15C VA: 0x14FC15C
	private void ResetBuffer(HarfBuzz.Lang language) { }

	// RVA: 0x14ED1E8 Offset: 0x14ED1E8 VA: 0x14ED1E8
	public void .ctor() { }

	// RVA: 0x14FC20C Offset: 0x14FC20C VA: 0x14FC20C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Lang // TypeDefIndex: 41725
{

	// Fields
	public int value__; // 0x0
	public const HarfBuzz.Lang Hindi = 0;
	public const HarfBuzz.Lang Bengali = 1;
}
