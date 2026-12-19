// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
internal sealed class EncoderContext // TypeDefIndex: 43040
{

	// Fields
	private readonly string msg; // 0x10
	private SymbolShapeHint shape; // 0x18
	private Dimension minSize; // 0x20
	private Dimension maxSize; // 0x28
	private readonly StringBuilder codewords; // 0x30
	private int pos; // 0x38
	private int newEncoding; // 0x3C
	private SymbolInfo symbolInfo; // 0x40
	private int skipAtEnd; // 0x48
	private static readonly Encoding encoding; // 0x0
	[CompilerGenerated]
	private bool <Fnc1CodewordIsWritten>k__BackingField; // 0x4C

	// Properties
	public char CurrentChar { get; }
	public int CodewordCount { get; }
	public bool HasMoreCharacters { get; }
	private int TotalMessageCharCount { get; }
	public int RemainingCharacters { get; }
	public int Pos { get; set; }
	public StringBuilder Codewords { get; }
	public SymbolInfo SymbolInfo { get; }
	public int NewEncoding { get; }
	public string Message { get; }
	public bool Fnc1CodewordIsWritten { get; set; }

	// Methods

	// RVA: 0x8ECBE30 Offset: 0x8ECBE30 VA: 0x8ECBE30
	private static void .cctor() { }

	// RVA: 0x8ECBEA8 Offset: 0x8ECBEA8 VA: 0x8ECBEA8
	public void .ctor(string msg, Encoding customEncoding, bool disableEci) { }

	// RVA: 0x8ECC24C Offset: 0x8ECC24C VA: 0x8ECC24C
	public void setSymbolShape(SymbolShapeHint shape) { }

	// RVA: 0x8ECC254 Offset: 0x8ECC254 VA: 0x8ECC254
	public void setSizeConstraints(Dimension minSize, Dimension maxSize) { }

	// RVA: 0x8ECC288 Offset: 0x8ECC288 VA: 0x8ECC288
	public void setSkipAtEnd(int count) { }

	// RVA: 0x8EC84D0 Offset: 0x8EC84D0 VA: 0x8EC84D0
	public char get_CurrentChar() { }

	// RVA: 0x8EC95F4 Offset: 0x8EC95F4 VA: 0x8EC95F4
	public void writeCodewords(string codewords) { }

	// RVA: 0x8EC84B4 Offset: 0x8EC84B4 VA: 0x8EC84B4
	public void writeCodeword(char codeword) { }

	// RVA: 0x8EC8B34 Offset: 0x8EC8B34 VA: 0x8EC8B34
	public int get_CodewordCount() { }

	// RVA: 0x8ECC290 Offset: 0x8ECC290 VA: 0x8ECC290
	public void signalEncoderChange(int encoding) { }

	// RVA: 0x8ECC298 Offset: 0x8ECC298 VA: 0x8ECC298
	public void resetEncoderSignal() { }

	// RVA: 0x8EC8B04 Offset: 0x8EC8B04 VA: 0x8EC8B04
	public bool get_HasMoreCharacters() { }

	// RVA: 0x8ECC2A4 Offset: 0x8ECC2A4 VA: 0x8ECC2A4
	private int get_TotalMessageCharCount() { }

	// RVA: 0x8ECBD24 Offset: 0x8ECBD24 VA: 0x8ECBD24
	public int get_RemainingCharacters() { }

	// RVA: 0x8ECBC4C Offset: 0x8ECBC4C VA: 0x8ECBC4C
	public void updateSymbolInfo() { }

	// RVA: 0x8EC8B50 Offset: 0x8EC8B50 VA: 0x8EC8B50
	public void updateSymbolInfo(int len) { }

	// RVA: 0x8EC94A8 Offset: 0x8EC94A8 VA: 0x8EC94A8
	public void resetSymbolInfo() { }

	// RVA: 0x8ECC2C8 Offset: 0x8ECC2C8 VA: 0x8ECC2C8
	public int get_Pos() { }

	// RVA: 0x8ECC2D0 Offset: 0x8ECC2D0 VA: 0x8ECC2D0
	public void set_Pos(int value) { }

	// RVA: 0x8ECC2D8 Offset: 0x8ECC2D8 VA: 0x8ECC2D8
	public StringBuilder get_Codewords() { }

	// RVA: 0x8ECC2E0 Offset: 0x8ECC2E0 VA: 0x8ECC2E0
	public SymbolInfo get_SymbolInfo() { }

	// RVA: 0x8ECC2E8 Offset: 0x8ECC2E8 VA: 0x8ECC2E8
	public int get_NewEncoding() { }

	// RVA: 0x8ECC2F0 Offset: 0x8ECC2F0 VA: 0x8ECC2F0
	public string get_Message() { }

	[CompilerGenerated]
	// RVA: 0x8ECC2F8 Offset: 0x8ECC2F8 VA: 0x8ECC2F8
	public bool get_Fnc1CodewordIsWritten() { }

	[CompilerGenerated]
	// RVA: 0x8ECC300 Offset: 0x8ECC300 VA: 0x8ECC300
	public void set_Fnc1CodewordIsWritten(bool value) { }
}
