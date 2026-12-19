// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LocManager : TSingleton<LocManager> // TypeDefIndex: 38832
{

	// Fields
	private bool m_Inited; // 0x10
	private const int CapacityLocTextName = 1000;
	private LocGlobalComponent m_LocGlobal; // 0x18
	private LocLang m_CurrentLang; // 0x20
	private string m_CurrentLangAbbr; // 0x28
	private LocLang m_FontLang; // 0x30
	private Dictionary<int, LocGlobalComponent.Language> m_Fonts; // 0x38
	public const uint LocTextIdxMask = 16777215;
	public const uint INVALID_TRANS_INDEX = 16777215;
	public const uint LocTextFlagCleared = 268435456;
	public const int LocTextFlagsShift = 24;
	public const uint LocTextFlagsMask = 268435456;
	private Dictionary<int, uint> m_LocTextHash; // 0x40
	private Dictionary<string, uint> m_LocTextName; // 0x48
	private List<string> m_LocTextTranslations; // 0x50
	private bool m_HasMainTranslation; // 0x58
	private string m_LauncherLanguageTag; // 0x60
	public bool FlagFixArabicNameInOtherLanguage; // 0x68
	public bool HasInitUILabelRLTFixer; // 0x69
	public const uint InvalidKeyIndex = 1;
	public const uint EmptyKeyIndex = 2;
	public const int PredefinedKeyCnt = 3;
	private string[] m_xmlStrings; // 0x70
	public readonly LocManager.LocOptions NoArabicSupport; // 0x78
	private LocDataTransLazyLoader m_LazyLoader; // 0x80
	private int m_MultiThreadGet; // 0x88
	private static int s_Nothing; // 0x0

	// Properties
	public static int CapacityLocTextHash { get; }
	public LocLang CurrentLanguage { get; }
	public LocLang FontLanguage { get; }

	// Methods

	// RVA: 0x7169294 Offset: 0x7169294 VA: 0x7169294
	public static int get_CapacityLocTextHash() { }

	// RVA: 0x71692A0 Offset: 0x71692A0 VA: 0x71692A0
	public static bool ParseNameHashCollided(string idLine, int textTypeCommaPos) { }

	// RVA: 0x71692F0 Offset: 0x71692F0 VA: 0x71692F0
	public void .ctor() { }

	// RVA: 0x71697D8 Offset: 0x71697D8 VA: 0x71697D8
	public string Fix(string text, bool all = false) { }

	// RVA: 0x7169820 Offset: 0x7169820 VA: 0x7169820
	public void Clear() { }

	// RVA: 0x7169B64 Offset: 0x7169B64 VA: 0x7169B64
	internal void ResetTranslationsWithLauncherIfNeeded() { }

	// RVA: 0x7169C90 Offset: 0x7169C90 VA: 0x7169C90
	internal bool HasLazyTranslationLoader() { }

	// RVA: 0x7169B20 Offset: 0x7169B20 VA: 0x7169B20
	internal void UnloadLazyLoader() { }

	// RVA: 0x7169658 Offset: 0x7169658 VA: 0x7169658
	private void EnsureCollectionsInitialized() { }

	// RVA: 0x7169920 Offset: 0x7169920 VA: 0x7169920
	private void AddDefaultKeys() { }

	// RVA: 0x7169D08 Offset: 0x7169D08 VA: 0x7169D08
	public string FixInUILabel(string text) { }

	// RVA: 0x7169D64 Offset: 0x7169D64 VA: 0x7169D64
	public string FixArabicInOthersLang(string text, bool needReverse = true) { }

	// RVA: 0x7169E1C Offset: 0x7169E1C VA: 0x7169E1C
	public string FixArabicCustomInput(string text, bool noRegion) { }

	// RVA: 0x7169DD0 Offset: 0x7169DD0 VA: 0x7169DD0
	public static string FixArabicWhenIsArabic(string text, bool needReverse) { }

	// RVA: 0x7169810 Offset: 0x7169810 VA: 0x7169810
	private static string FixArabic(string text, bool needReverse = false) { }

	// RVA: 0x7169EC8 Offset: 0x7169EC8 VA: 0x7169EC8
	private static string GetUnfixedLocText(UIInput input) { }

	// RVA: 0x716A094 Offset: 0x716A094 VA: 0x716A094
	public void Init(LocLang currentLang) { }

	// RVA: 0x716A3D8 Offset: 0x716A3D8 VA: 0x716A3D8
	public void RefreshCurrLang(LocLang currentLang) { }

	// RVA: 0x716A6FC Offset: 0x716A6FC VA: 0x716A6FC
	public void SetFontLanguage(LocLang fontLang) { }

	// RVA: 0x716A460 Offset: 0x716A460 VA: 0x716A460
	public void RefreshFont(LocLang currentLang) { }

	// RVA: 0x7169CA0 Offset: 0x7169CA0 VA: 0x7169CA0
	internal bool HasCurrentLauncherTranslation() { }

	// RVA: 0x7169CCC Offset: 0x7169CCC VA: 0x7169CCC
	internal void AddLauncherTranslation(string translation) { }

	// RVA: 0x716A744 Offset: 0x716A744 VA: 0x716A744
	private string GetXmlLanguageTag() { }

	// RVA: 0x716A848 Offset: 0x716A848 VA: 0x716A848
	public void AddTranslation(string translation, bool use_new = true, bool is_hotfix = false) { }

	// RVA: 0x716AD8C Offset: 0x716AD8C VA: 0x716AD8C
	public void AddCurrentTranslation(string idStr, string transStr, bool needOverWrite = true) { }

	// RVA: 0x716B150 Offset: 0x716B150 VA: 0x716B150
	private void AfterAddCurrentTranslation() { }

	// RVA: 0x716B154 Offset: 0x716B154 VA: 0x716B154
	public void AfterTranslationsAdded() { }

	// RVA: 0x716B158 Offset: 0x716B158 VA: 0x716B158
	public LocLang get_CurrentLanguage() { }

	// RVA: 0x716B160 Offset: 0x716B160 VA: 0x716B160
	private bool TryGetTranslationFlagIndex(string stringID, out uint flagIdx) { }

	// RVA: 0x716B220 Offset: 0x716B220 VA: 0x716B220
	public bool GetRawTranslation(string stringID, out string trans) { }

	// RVA: 0x716B2D4 Offset: 0x716B2D4 VA: 0x716B2D4
	private bool GetRawTranslation(int stringHash, out string trans) { }

	// RVA: 0x716B2CC Offset: 0x716B2CC VA: 0x716B2CC
	private string GetTranslationByFlagIndex(uint flagIdx) { }

	// RVA: 0x716B3A0 Offset: 0x716B3A0 VA: 0x716B3A0
	private string GetTranslationByIndex(uint idx) { }

	// RVA: 0x716B6C8 Offset: 0x716B6C8 VA: 0x716B6C8
	public void DoLoc(UILabel label, string stringID, object[] param) { }

	// RVA: 0x716B83C Offset: 0x716B83C VA: 0x716B83C
	public void DoLocWithOptions(UILabel label, string stringID, LocManager.LocOptions locOptions, object[] param) { }

	// RVA: 0x7166360 Offset: 0x7166360 VA: 0x7166360
	public void DoLocWithOptions(UILabel label, string stringID, bool noArabic, object[] param) { }

	// RVA: 0x716B90C Offset: 0x716B90C VA: 0x716B90C
	private string _DoLoc(string stringID, out bool needFix, object[] param) { }

	// RVA: 0x716BB34 Offset: 0x716BB34 VA: 0x716BB34
	public uint GetLocId(string stringID, bool mutableStr = false) { }

	// RVA: 0x716B704 Offset: 0x716B704 VA: 0x716B704
	public string DoLoc(string stringID, object[] param) { }

	// RVA: 0x7168564 Offset: 0x7168564 VA: 0x7168564
	public string DoLoc(string stringID) { }

	// RVA: 0x716BE54 Offset: 0x716BE54 VA: 0x716BE54
	public string DoLoc(uint locId, object[] param) { }

	// RVA: 0x716BF3C Offset: 0x716BF3C VA: 0x716BF3C
	public string DoLoc(uint locId) { }

	// RVA: 0x716BFF4 Offset: 0x716BFF4 VA: 0x716BFF4
	public string LocOrFix(string stringID, object[] param) { }

	// RVA: 0x716B8D4 Offset: 0x716B8D4 VA: 0x716B8D4
	private string DoLocWithOptions(string stringID, LocManager.LocOptions options, object[] param) { }

	// RVA: 0x716A070 Offset: 0x716A070 VA: 0x716A070
	public string DoLocOriginal(string stringID, object[] param) { }

	// RVA: 0x716A84C Offset: 0x716A84C VA: 0x716A84C
	private void ParseTranslation(string translation, bool use_new, bool is_hotfix = false) { }

	// RVA: 0x716ADEC Offset: 0x716ADEC VA: 0x716ADEC
	private void ParseTranslation(string idStr, string transStr, bool needOverWrite = true) { }

	// RVA: 0x716C1D8 Offset: 0x716C1D8 VA: 0x716C1D8
	private void AddTranslation(string id, string trans, bool needOverWrite, bool nameHashCollided) { }

	// RVA: 0x716C228 Offset: 0x716C228 VA: 0x716C228
	private void AddTranslation(int hashKey, string trans, bool needOverWrite) { }

	// RVA: 0x716C058 Offset: 0x716C058 VA: 0x716C058
	private void AddTranslation(string id, string trans, bool needOverWrite) { }

	// RVA: 0x716BD4C Offset: 0x716BD4C VA: 0x716BD4C
	private void AddTranslationImpl(string id, string trans) { }

	// RVA: 0x716634C Offset: 0x716634C VA: 0x716634C
	public bool IsRTLLanguage() { }

	// RVA: 0x716C3FC Offset: 0x716C3FC VA: 0x716C3FC
	public bool IsLigatureLanguage() { }

	// RVA: 0x716581C Offset: 0x716581C VA: 0x716581C
	public Font GetFont(FontWeight fontWeight = 0) { }

	// RVA: 0x716C41C Offset: 0x716C41C VA: 0x716C41C
	private Font GetFontByLanguage(int langID, FontWeight fontWeight) { }

	// RVA: 0x716C5D8 Offset: 0x716C5D8 VA: 0x716C5D8
	public int GetFontLabelTopMargin() { }

	// RVA: 0x7165800 Offset: 0x7165800 VA: 0x7165800
	public LocLang get_FontLanguage() { }

	// RVA: 0x716C664 Offset: 0x716C664 VA: 0x716C664
	public void AddCurrentTranslation(TextAsset idText, TextAsset transText, bool needOverWrite = true) { }

	// RVA: 0x716C864 Offset: 0x716C864 VA: 0x716C864
	private void ParseTranslation(TextAsset idText, TextAsset transText, bool transAsBytes, bool needOverWrite = true) { }

	// RVA: 0x716CCF0 Offset: 0x716CCF0 VA: 0x716CCF0
	public void SetMultiThreadGet(int bit, bool v, bool fromMainThread) { }

	// RVA: 0x716CDFC Offset: 0x716CDFC VA: 0x716CDFC
	public void TouchMultiThreadGet() { }

	// RVA: 0x716CF08 Offset: 0x716CF08 VA: 0x716CF08
	public bool AddCurrentTranslationLazy(TextAsset idText, FileStream transStream, bool needOverWrite = true) { }

	// RVA: 0x716D2B4 Offset: 0x716D2B4 VA: 0x716D2B4
	public static void LogStats(string label = "", bool saveIdx = false) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ImageLocalizeType // TypeDefIndex: 38830
{

	// Fields
	public int value__; // 0x0
	public const LocManager.ImageLocalizeType Sprite = 0;
	public const LocManager.ImageLocalizeType Atlas = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LocOptions // TypeDefIndex: 38831
{

	// Fields
	public bool NoArabic; // 0x10

	// Methods

	// RVA: 0x7169650 Offset: 0x7169650 VA: 0x7169650
	public void .ctor() { }
}
