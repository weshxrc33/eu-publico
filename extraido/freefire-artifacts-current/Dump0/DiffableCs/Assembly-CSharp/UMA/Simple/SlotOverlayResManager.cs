// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayResManager // TypeDefIndex: 1188
{

	// Fields
	public static SlotOverlayResManager Instance; // 0x0
	[CompilerGenerated]
	private bool <Inited>k__BackingField; // 0x10
	private const int VAL_APK_HASH_FILE_NAME = 134217728;
	public const ushort INVALID_IDX = 65535;
	private const int AB_SHIFT = 16;
	private const int MAX_AB_COUNT = 16383;
	private const int PATH_MASK = 65535;
	private int m_AbsCount; // 0x14
	private List<string> m_Abs; // 0x18
	private List<string> m_Pathes; // 0x20
	private bool m_UsePackedUrls; // 0x28
	private SlotOverlayUrlSplitResultPacked m_PackedUrls; // 0x30
	private Dictionary<int, int> SlotMap; // 0x38
	private Dictionary<int, int> OverlayMap; // 0x40
	private MutableString m_Sb; // 0x48

	// Properties
	public bool Inited { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BCEFEC Offset: 0x1BCEFEC VA: 0x1BCEFEC
	public bool get_Inited() { }

	[CompilerGenerated]
	// RVA: 0x1BCEFF4 Offset: 0x1BCEFF4 VA: 0x1BCEFF4
	protected void set_Inited(bool value) { }

	// RVA: 0x1BCEFFC Offset: 0x1BCEFFC VA: 0x1BCEFFC
	public static void ClearForRestart() { }

	// RVA: 0x1BCF04C Offset: 0x1BCF04C VA: 0x1BCF04C
	public static void InitInstanceInNeed() { }

	// RVA: 0x1BCF380 Offset: 0x1BCF380 VA: 0x1BCF380
	public void InitStringBuilderInNeed() { }

	// RVA: 0x1BCF4AC Offset: 0x1BCF4AC VA: 0x1BCF4AC
	public void Load(TextAsset asset, Dictionary<string, int> hotAbs) { }

	// RVA: 0x1BD018C Offset: 0x1BD018C VA: 0x1BD018C
	private void Load(StringReader fs, Dictionary<string, int> hotAbs, Dictionary<string, string> abDeps) { }

	// RVA: 0x1BD0434 Offset: 0x1BD0434 VA: 0x1BD0434
	private static List<string> LoadAbs(StringReader fs, Dictionary<string, string> abDeps) { }

	// RVA: 0x1BD0910 Offset: 0x1BD0910 VA: 0x1BD0910
	private static Dictionary<int, int> LoadSlotOverlays(StringReader fs, int count, List<string> abs, List<string> pathes, Dictionary<string, int> nonIndexedAbs, Dictionary<string, int> hotAbs) { }

	// RVA: 0x1BD03E4 Offset: 0x1BD03E4 VA: 0x1BD03E4
	private static bool ReadIntLine(StringReader r, out int val) { }

	// RVA: 0x1BCFE44 Offset: 0x1BCFE44 VA: 0x1BCFE44
	private void Load(BinaryReader bs, Dictionary<string, int> hotAbs, Dictionary<string, string> abDeps) { }

	// RVA: 0x1BD0D2C Offset: 0x1BD0D2C VA: 0x1BD0D2C
	private static List<string> LoadAbs(BinaryReader bs, Dictionary<string, string> abDeps) { }

	// RVA: 0x1BD1544 Offset: 0x1BD1544 VA: 0x1BD1544
	private static Dictionary<int, int> LoadSlotOverlays(BinaryReader bs, int count, List<string> abs, List<string> pathes, Dictionary<string, int> nonIndexedAbs, SlotOverlayUrlSplitResultPacked packedUrls, Dictionary<string, int> hotAbs) { }

	// RVA: -1 Offset: -1
	public static bool GetSlotOrOverlay<T>(int hash, out string ab, out string path, bool useSharedStr = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AD118 Offset: 0x79AD118 VA: 0x79AD118
	|-SlotOverlayResManager.GetSlotOrOverlay<object>
	|
	|-RVA: 0x79AD280 Offset: 0x79AD280 VA: 0x79AD280
	|-SlotOverlayResManager.GetSlotOrOverlay<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1BC7424 Offset: 0x1BC7424 VA: 0x1BC7424
	public bool GetSlotOrOverlay(int hash, bool isSlot, out string ab, out string path, bool useSharedStr = false) { }

	// RVA: 0x1BD1BD4 Offset: 0x1BD1BD4 VA: 0x1BD1BD4
	public bool GetSlotOrOverlayAb(int hash, bool isSlot, out string ab) { }

	// RVA: 0x1BD1C20 Offset: 0x1BD1C20 VA: 0x1BD1C20
	public string GetSlotOrOverlayAb(int hash, bool isSlot) { }

	// RVA: 0x1BD1D30 Offset: 0x1BD1D30 VA: 0x1BD1D30
	public int GetSlotOrOverlayAbIdx(int hash, bool isSlot) { }

	// RVA: 0x1BD1E00 Offset: 0x1BD1E00 VA: 0x1BD1E00
	private int GetSlotOrOverlayAbIdx(Dictionary<int, int> dic, int hash) { }

	// RVA: 0x1BD1924 Offset: 0x1BD1924 VA: 0x1BD1924
	private bool GetSlotOrOverlay(Dictionary<int, int> dic, int hash, out string ab, out string path, bool getPath = true, bool useSharedStr = false, bool skipError = false) { }

	// RVA: 0x1BD1EC0 Offset: 0x1BD1EC0 VA: 0x1BD1EC0
	private string GetPathFromHash(int hash, bool useSharedStr = false) { }

	// RVA: 0x1BCF2D0 Offset: 0x1BCF2D0 VA: 0x1BCF2D0
	public void .ctor() { }
}
