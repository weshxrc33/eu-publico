// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public static class NGUIText // TypeDefIndex: 41624
{

	// Fields
	public static UIFont bitmapFont; // 0x0
	public static Font dynamicFont; // 0x8
	public static NGUIText.GlyphInfo glyph; // 0x10
	public static int originalFontSize; // 0x18
	public static int fontSize; // 0x1C
	public static float fontScale; // 0x20
	public static float pixelDensity; // 0x24
	public static FontStyle fontStyle; // 0x28
	public static NGUIText.Alignment alignment; // 0x2C
	public static NGUIText.AlignmentVertical alignmentVertical; // 0x30
	public static Color tint; // 0x34
	public static int rectWidth; // 0x44
	public static int rectHeight; // 0x48
	public static int regionWidth; // 0x4C
	public static int regionHeight; // 0x50
	public static int maxLines; // 0x54
	public static NGUIText.GradientType gradientType; // 0x58
	public static bool gradient; // 0x5C
	public static Color gradientFrom; // 0x60
	public static Color gradientTo; // 0x70
	public static Color gradientMiddle; // 0x80
	public static float gradientMidPos; // 0x90
	public static bool encoding; // 0x94
	public static float spacingX; // 0x98
	public static float spacingY; // 0x9C
	public static bool premultiply; // 0xA0
	public static NGUIText.SymbolStyle symbolStyle; // 0xA4
	public static int finalSize; // 0xA8
	public static float finalSpacingX; // 0xAC
	public static float finalLineHeight; // 0xB0
	public static float textLineHeight; // 0xB4
	public static float baseline; // 0xB8
	public static bool useSymbols; // 0xBC
	private static string leftBracket; // 0xC0
	private static string rightBracket; // 0xC8
	public static bool hasSpriteInText; // 0xD0
	public static bool spriteResize; // 0xD1
	public static bool symbolFollowGradient; // 0xD2
	public static UIAtlas atlas; // 0xD8
	public static List<BMSymbol> symbols; // 0xE0
	public static NGUIText.SpriteTexAlignment spriteInTextAlignment; // 0xE8
	public static NGUIText.SpriteTexAlignment customFontSizeInTextAlignment; // 0xEC
	private static Dictionary<int, BMSymbol> m_SymbolMatchCache; // 0xF0
	public static Color textureTint; // 0xF8
	private static string m_LastMatchText; // 0x108
	public static bool isEastern; // 0x110
	public static bool EnableEasternText; // 0x111
	public static CultureInfo cultureInfo; // 0x118
	public static bool needShape; // 0x120
	public static bool needCJKFilter; // 0x121
	public static bool optMemForUIGeometrySameCols; // 0x122
	public static bool s_SyllabificationInThai; // 0x123
	private static char s_SyllabificationMark; // 0x124
	private static StringBuilder s_SharedSbForWrapText; // 0x128
	private static List<Vector3> s_tmpVerts; // 0x130
	private static List<Vector2> s_tmpUVs; // 0x138
	private static List<Color> s_tmpCols; // 0x140
	private static List<float> s_tmpFloats; // 0x148
	public static bool useCustomFontSizeInText; // 0x150
	public static Dictionary<int, float> baseLineCache; // 0x158
	private static Dictionary<int, List<int>> currentLineTextIndexAndFontSize; // 0x160
	private static Color mInvisible; // 0x168
	private static BetterList<Color> mColors; // 0x178
	private static float mAlpha; // 0x180
	private static CharacterInfo mTempChar; // 0x184
	private static BetterList<float> mSizes; // 0x1B8
	private static Color s_c0; // 0x1C0
	private static Color s_c1; // 0x1D0
	private static float[] mBoldOffset; // 0x1E0

	// Methods

	// RVA: 0x148F9F4 Offset: 0x148F9F4 VA: 0x148F9F4
	public static void Update() { }

	// RVA: 0x148FA64 Offset: 0x148FA64 VA: 0x148FA64
	public static void Update(bool request) { }

	// RVA: 0x148FF80 Offset: 0x148FF80 VA: 0x148FF80
	public static void Prepare(string text) { }

	// RVA: 0x1490820 Offset: 0x1490820 VA: 0x1490820
	public static BMSymbol GetSymbol(string text, int index, int textLength) { }

	// RVA: 0x1490C34 Offset: 0x1490C34 VA: 0x1490C34
	public static float GetGlyphWidth(int ch, int prev, int customFontSize = 0) { }

	// RVA: 0x1491024 Offset: 0x1491024 VA: 0x1491024
	public static NGUIText.GlyphInfo GetGlyph(int ch, int prev, int customFontSize = 0) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14918EC Offset: 0x14918EC VA: 0x14918EC
	public static float ParseAlpha(string text, int index) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491978 Offset: 0x1491978 VA: 0x1491978
	public static Color ParseColor(string text, int offset = 0) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491A04 Offset: 0x1491A04 VA: 0x1491A04
	public static Color ParseColor24(string text, int offset = 0) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x1491B04 Offset: 0x1491B04 VA: 0x1491B04
	public static Color ParseColor32(string text, int offset) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491C40 Offset: 0x1491C40 VA: 0x1491C40
	public static string EncodeColor(Color c) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491CF0 Offset: 0x1491CF0 VA: 0x1491CF0
	public static string EncodeColor(string text, Color c) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491E98 Offset: 0x1491E98 VA: 0x1491E98
	public static string EncodeAlpha(float a) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x1491CD0 Offset: 0x1491CD0 VA: 0x1491CD0
	public static string EncodeColor24(Color c) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1491FC8 Offset: 0x1491FC8 VA: 0x1491FC8
	public static string EncodeColor32(Color c) { }

	// RVA: 0x1491FE4 Offset: 0x1491FE4 VA: 0x1491FE4
	public static bool ParseSymbol(string text, ref int index, ref float symScale, ref bool disableSprite, ref int customFontSize) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1492CE0 Offset: 0x1492CE0 VA: 0x1492CE0
	public static bool IsHex(char ch) { }

	// RVA: 0x14920A0 Offset: 0x14920A0 VA: 0x14920A0
	public static bool ParseSymbol(string text, ref int index, BetterList<Color> colors, bool premultiply, ref int sub, ref bool bold, ref bool italic, ref bool underline, ref bool strike, ref bool ignoreColor, ref float scale, ref bool disableSprite, ref int customFontSize) { }

	// RVA: 0x1492D5C Offset: 0x1492D5C VA: 0x1492D5C
	public static string StripSymbols(string text) { }

	// RVA: 0x1492E9C Offset: 0x1492E9C VA: 0x1492E9C
	public static void AlignVertical(BetterList<Vector3> verts, float printedHeight) { }

	// RVA: 0x14934BC Offset: 0x14934BC VA: 0x14934BC
	public static void Align(BetterList<Vector3> verts, int indexOffset, float printedWidth, int elements = 4) { }

	// RVA: 0x1494194 Offset: 0x1494194 VA: 0x1494194
	public static void AlignRTL(BetterList<Vector3> verts, int indexOffset, float printedWidth, int elements = 4) { }

	// RVA: 0x1494B00 Offset: 0x1494B00 VA: 0x1494B00
	public static int GetExactCharacterIndex(BetterList<Vector3> verts, BetterList<int> indices, Vector2 pos) { }

	// RVA: 0x1494C40 Offset: 0x1494C40 VA: 0x1494C40
	public static int GetApproximateCharacterIndex(BetterList<Vector3> verts, BetterList<int> indices, Vector2 pos) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1494D78 Offset: 0x1494D78 VA: 0x1494D78
	private static bool IsSpace(int ch) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1494D98 Offset: 0x1494D98 VA: 0x1494D98
	public static void EndLine(ref StringBuilder s) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x1494FD0 Offset: 0x1494FD0 VA: 0x1494FD0
	private static void ReplaceSpaceWithNewline(ref StringBuilder s) { }

	// RVA: 0x14950A0 Offset: 0x14950A0 VA: 0x14950A0
	public static Vector2 CalculatePrintedSize(string text, bool forDisplay = false) { }

	// RVA: 0x1495A14 Offset: 0x1495A14 VA: 0x1495A14
	public static int CalculateOffsetToFit(string text) { }

	// RVA: 0x1495F84 Offset: 0x1495F84 VA: 0x1495F84
	public static string GetEndOfLineThatFits(string text) { }

	// RVA: 0x1495FFC Offset: 0x1495FFC VA: 0x1495FFC
	public static bool WrapText(string text, out string finalText, bool wrapLineColors = false, bool isEastern = false, bool isForceLineWrap = false) { }

	// RVA: 0x14960A8 Offset: 0x14960A8 VA: 0x14960A8
	public static bool WrapText(string text, out string finalText, bool keepCharCount, bool wrapLineColors, out int linecout, bool useEllipsis = false, bool useSpecialEllipsis = false, bool isEastern = false, bool isForceLineWrap = false) { }

	// RVA: 0x1497BC4 Offset: 0x1497BC4 VA: 0x1497BC4
	public static void AddColorData(ref BetterList<Color> cols, bool bold) { }

	// RVA: 0x1497E40 Offset: 0x1497E40 VA: 0x1497E40
	public static void Print(string text, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, bool isRTL = false, bool isUnderline = false) { }

	// RVA: 0x149C350 Offset: 0x149C350 VA: 0x149C350
	private static void PrintRTL(string text, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14A0234 Offset: 0x14A0234 VA: 0x14A0234
	private static void FixLTRVertexUV(int count, float w, bool needReverse, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, bool bold = false) { }

	// RVA: 0x14A0DBC Offset: 0x14A0DBC VA: 0x14A0DBC
	private static void FixLTRVertexUV(int count, float w, bool needReverse, BetterList<Vector3> verts) { }

	// RVA: 0x14A1540 Offset: 0x14A1540 VA: 0x14A1540
	public static void PrintApproximateCharacterPositions(string text, BetterList<Vector3> verts, BetterList<int> indices) { }

	// RVA: 0x14A2228 Offset: 0x14A2228 VA: 0x14A2228
	public static void PrintExactCharacterPositions(string text, BetterList<Vector3> verts, BetterList<int> indices, bool isRTL = false) { }

	// RVA: 0x14A2F18 Offset: 0x14A2F18 VA: 0x14A2F18
	public static void PrintExactCharacterPositionsRTL(string text, BetterList<Vector3> verts, BetterList<int> indices) { }

	// RVA: 0x14A4BB4 Offset: 0x14A4BB4 VA: 0x14A4BB4
	public static void PrintCaretAndSelection(string text, int start, int end, BetterList<Vector3> caret, BetterList<Vector3> highlight) { }

	// RVA: 0x14A59EC Offset: 0x14A59EC VA: 0x14A59EC
	public static bool ReplaceLink(ref string text, ref int index, string prefix) { }

	// RVA: 0x14A5D1C Offset: 0x14A5D1C VA: 0x14A5D1C
	public static bool InsertHyperlink(ref string text, ref int index, string keyword, string link) { }

	// RVA: 0x14A5EAC Offset: 0x14A5EAC VA: 0x14A5EAC
	public static void ReplaceLinks(ref string text) { }

	// RVA: 0x14A5FBC Offset: 0x14A5FBC VA: 0x14A5FBC
	public static void PrintSpriteInText(string text, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols, BetterList<string> usedSymblos, bool isRTL = false) { }

	// RVA: 0x14A7FB4 Offset: 0x14A7FB4 VA: 0x14A7FB4
	public static void PrintSpriteInTextRTL(string text, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14A0040 Offset: 0x14A0040 VA: 0x14A0040
	private static void SpriteTexAlign(BetterList<Vector3> verts, int start, int end, float maxLineHeight) { }

	// RVA: 0x14A456C Offset: 0x14A456C VA: 0x14A456C
	private static void CustomFontTextAlignForSprite(BetterList<Vector3> verts, Dictionary<int, List<int>> textIndexAndFontSize, float maxLineHeight, NGUIText.LineHeightChangeReason reason) { }

	// RVA: 0x149FAEC Offset: 0x149FAEC VA: 0x149FAEC
	private static void CustomFontTextAlign(BetterList<Vector3> verts, Dictionary<int, List<int>> textIndexAndFontSize, float maxLineHeight, NGUIText.LineHeightChangeReason reason) { }

	// RVA: 0x1490A04 Offset: 0x1490A04 VA: 0x1490A04
	private static BMSymbol MatchSymbol(string text, int offset = 0) { }

	// RVA: 0x149FA9C Offset: 0x149FA9C VA: 0x149FA9C
	public static bool IsCJKSymbol(int c) { }

	// RVA: 0x1494E78 Offset: 0x1494E78 VA: 0x1494E78
	private static bool IsSeparators(int c) { }

	// RVA: 0x149F9DC Offset: 0x149F9DC VA: 0x149F9DC
	private static bool IsSyllabificationMark(int c) { }

	// RVA: 0x14AA43C Offset: 0x14AA43C VA: 0x14AA43C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Alignment // TypeDefIndex: 41617
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.Alignment Automatic = 0;
	public const NGUIText.Alignment Left = 1;
	public const NGUIText.Alignment Center = 2;
	public const NGUIText.Alignment Right = 3;
	public const NGUIText.Alignment Justified = 4;
	public const NGUIText.Alignment Uniform = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum AlignmentVertical // TypeDefIndex: 41618
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.AlignmentVertical Automatic = 0;
	public const NGUIText.AlignmentVertical Top = 1;
	public const NGUIText.AlignmentVertical Middle = 2;
	public const NGUIText.AlignmentVertical Bottom = 3;
	public const NGUIText.AlignmentVertical Uniform = 4;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum SymbolStyle // TypeDefIndex: 41619
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.SymbolStyle None = 0;
	public const NGUIText.SymbolStyle Normal = 1;
	public const NGUIText.SymbolStyle Colored = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum SpriteTexAlignment // TypeDefIndex: 41620
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.SpriteTexAlignment Top = 0;
	public const NGUIText.SpriteTexAlignment Center = 1;
	public const NGUIText.SpriteTexAlignment Bottom = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private enum LineHeightChangeReason // TypeDefIndex: 41621
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.LineHeightChangeReason None = 0;
	public const NGUIText.LineHeightChangeReason Sprite = 1;
	public const NGUIText.LineHeightChangeReason CustomFontSize = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class GlyphInfo // TypeDefIndex: 41622
{

	// Fields
	public Vector2 v0; // 0x10
	public Vector2 v1; // 0x18
	public Vector2 u0; // 0x20
	public Vector2 u1; // 0x28
	public Vector2 u2; // 0x30
	public Vector2 u3; // 0x38
	public float advance; // 0x40
	public int channel; // 0x44

	// Methods

	// RVA: 0x14BA8AC Offset: 0x14BA8AC VA: 0x14BA8AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum GradientType // TypeDefIndex: 41623
{

	// Fields
	public int value__; // 0x0
	public const NGUIText.GradientType Vertical = 0;
	public const NGUIText.GradientType HorizonalByLetter = 1;
	public const NGUIText.GradientType HorizonalByLine = 2;
	public const NGUIText.GradientType Horizonal3Color = 3;
}
