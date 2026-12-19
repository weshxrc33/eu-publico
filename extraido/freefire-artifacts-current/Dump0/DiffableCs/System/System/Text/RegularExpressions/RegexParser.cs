// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexParser // TypeDefIndex: 43217
{

	// Fields
	private RegexNode _stack; // 0x10
	private RegexNode _group; // 0x18
	private RegexNode _alternation; // 0x20
	private RegexNode _concatenation; // 0x28
	private RegexNode _unit; // 0x30
	private string _pattern; // 0x38
	private int _currentPos; // 0x40
	private CultureInfo _culture; // 0x48
	private int _autocap; // 0x50
	private int _capcount; // 0x54
	private int _captop; // 0x58
	private int _capsize; // 0x5C
	private Hashtable _caps; // 0x60
	private Hashtable _capnames; // 0x68
	private int[] _capnumlist; // 0x70
	private List<string> _capnamelist; // 0x78
	private RegexOptions _options; // 0x80
	private List<RegexOptions> _optionsStack; // 0x88
	private bool _ignoreNextParen; // 0x90
	private static readonly byte[] s_category; // 0x0

	// Methods

	// RVA: 0x8CA657C Offset: 0x8CA657C VA: 0x8CA657C
	public static RegexTree Parse(string re, RegexOptions op) { }

	// RVA: 0x8CA7A9C Offset: 0x8CA7A9C VA: 0x8CA7A9C
	public static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op) { }

	// RVA: 0x8CA8484 Offset: 0x8CA8484 VA: 0x8CA8484
	public static string Unescape(string input) { }

	// RVA: 0x8CA67DC Offset: 0x8CA67DC VA: 0x8CA67DC
	private void .ctor(CultureInfo culture) { }

	// RVA: 0x8CA68BC Offset: 0x8CA68BC VA: 0x8CA68BC
	private void SetPattern(string Re) { }

	// RVA: 0x8CA6CF8 Offset: 0x8CA6CF8 VA: 0x8CA6CF8
	private void Reset(RegexOptions topopts) { }

	// RVA: 0x8CA6D98 Offset: 0x8CA6D98 VA: 0x8CA6D98
	private RegexNode ScanRegex() { }

	// RVA: 0x8CA7C64 Offset: 0x8CA7C64 VA: 0x8CA7C64
	private RegexNode ScanReplacement() { }

	// RVA: 0x8CA9604 Offset: 0x8CA9604 VA: 0x8CA9604
	private RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly) { }

	// RVA: 0x8CA9D88 Offset: 0x8CA9D88 VA: 0x8CA9D88
	private RegexNode ScanGroupOpen() { }

	// RVA: 0x8CA8AF8 Offset: 0x8CA8AF8 VA: 0x8CA8AF8
	private void ScanBlank() { }

	// RVA: 0x8CAAE20 Offset: 0x8CAAE20 VA: 0x8CAAE20
	private RegexNode ScanBackslash(bool scanOnly) { }

	// RVA: 0x8CAC450 Offset: 0x8CAC450 VA: 0x8CAC450
	private RegexNode ScanBasicBackslash(bool scanOnly) { }

	// RVA: 0x8CAB788 Offset: 0x8CAB788 VA: 0x8CAB788
	private RegexNode ScanDollar() { }

	// RVA: 0x8CABEBC Offset: 0x8CABEBC VA: 0x8CABEBC
	private string ScanCapname() { }

	// RVA: 0x8CACBAC Offset: 0x8CACBAC VA: 0x8CACBAC
	private char ScanOctal() { }

	// RVA: 0x8CAB668 Offset: 0x8CAB668 VA: 0x8CAB668
	private int ScanDecimal() { }

	// RVA: 0x8CACCD8 Offset: 0x8CACCD8 VA: 0x8CACCD8
	private char ScanHex(int c) { }

	// RVA: 0x8CACE30 Offset: 0x8CACE30 VA: 0x8CACE30
	private static int HexDigit(char ch) { }

	// RVA: 0x8CACE60 Offset: 0x8CACE60 VA: 0x8CACE60
	private char ScanControl() { }

	// RVA: 0x8CACF14 Offset: 0x8CACF14 VA: 0x8CACF14
	private bool IsOnlyTopOption(RegexOptions option) { }

	// RVA: 0x8CAC194 Offset: 0x8CAC194 VA: 0x8CAC194
	private void ScanOptions() { }

	// RVA: 0x8CA8678 Offset: 0x8CA8678 VA: 0x8CA8678
	private char ScanCharEscape() { }

	// RVA: 0x8CABD2C Offset: 0x8CABD2C VA: 0x8CABD2C
	private string ParseProperty() { }

	// RVA: 0x8CAC3C0 Offset: 0x8CAC3C0 VA: 0x8CAC3C0
	private int TypeFromCode(char ch) { }

	// RVA: 0x8CACF34 Offset: 0x8CACF34 VA: 0x8CACF34
	private static RegexOptions OptionFromCode(char ch) { }

	// RVA: 0x8CA6930 Offset: 0x8CA6930 VA: 0x8CA6930
	private void CountCaptures() { }

	// RVA: 0x8CACF94 Offset: 0x8CACF94 VA: 0x8CACF94
	private void NoteCaptureSlot(int i, int pos) { }

	// RVA: 0x8CAD108 Offset: 0x8CAD108 VA: 0x8CAD108
	private void NoteCaptureName(string name, int pos) { }

	// RVA: 0x8CA7C20 Offset: 0x8CA7C20 VA: 0x8CA7C20
	private void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames) { }

	// RVA: 0x8CAD308 Offset: 0x8CAD308 VA: 0x8CAD308
	private void AssignNameSlots() { }

	// RVA: 0x8CAC0F0 Offset: 0x8CAC0F0 VA: 0x8CAC0F0
	private int CaptureSlotFromName(string capname) { }

	// RVA: 0x8CABFD0 Offset: 0x8CABFD0 VA: 0x8CABFD0
	private bool IsCaptureSlot(int i) { }

	// RVA: 0x8CAC0A0 Offset: 0x8CAC0A0 VA: 0x8CAC0A0
	private bool IsCaptureName(string capname) { }

	// RVA: 0x8CABFC4 Offset: 0x8CABFC4 VA: 0x8CABFC4
	private bool UseOptionN() { }

	// RVA: 0x8CA95F8 Offset: 0x8CA95F8 VA: 0x8CA95F8
	private bool UseOptionI() { }

	// RVA: 0x8CAB47C Offset: 0x8CAB47C VA: 0x8CAB47C
	private bool UseOptionM() { }

	// RVA: 0x8CAB504 Offset: 0x8CAB504 VA: 0x8CAB504
	private bool UseOptionS() { }

	// RVA: 0x8CA8E64 Offset: 0x8CA8E64 VA: 0x8CA8E64
	private bool UseOptionX() { }

	// RVA: 0x8CABD20 Offset: 0x8CABD20 VA: 0x8CABD20
	private bool UseOptionE() { }

	// RVA: 0x8CA912C Offset: 0x8CA912C VA: 0x8CA912C
	private static bool IsSpecial(char ch) { }

	// RVA: 0x8CA8EC8 Offset: 0x8CA8EC8 VA: 0x8CA8EC8
	private static bool IsStopperX(char ch) { }

	// RVA: 0x8CA91CC Offset: 0x8CA91CC VA: 0x8CA91CC
	private static bool IsQuantifier(char ch) { }

	// RVA: 0x8CA8F68 Offset: 0x8CA8F68 VA: 0x8CA8F68
	private bool IsTrueQuantifier() { }

	// RVA: 0x8CAC320 Offset: 0x8CAC320 VA: 0x8CAC320
	private static bool IsSpace(char ch) { }

	// RVA: 0x8CA926C Offset: 0x8CA926C VA: 0x8CA926C
	private void AddConcatenate(int pos, int cch, bool isReplacement) { }

	// RVA: 0x8CAA7AC Offset: 0x8CAA7AC VA: 0x8CAA7AC
	private void PushGroup() { }

	// RVA: 0x8CAAC4C Offset: 0x8CAAC4C VA: 0x8CAAC4C
	private void PopGroup() { }

	// RVA: 0x8CAA99C Offset: 0x8CAA99C VA: 0x8CAA99C
	private bool EmptyStack() { }

	// RVA: 0x8CA8A34 Offset: 0x8CA8A34 VA: 0x8CA8A34
	private void StartGroup(RegexNode openGroup) { }

	// RVA: 0x8CAA814 Offset: 0x8CAA814 VA: 0x8CAA814
	private void AddAlternate() { }

	// RVA: 0x8CAB5FC Offset: 0x8CAB5FC VA: 0x8CAB5FC
	private void AddConcatenate() { }

	// RVA: 0x8CAB73C Offset: 0x8CAB73C VA: 0x8CAB73C
	private void AddConcatenate(bool lazy, int min, int max) { }

	// RVA: 0x8CADB2C Offset: 0x8CADB2C VA: 0x8CADB2C
	private RegexNode Unit() { }

	// RVA: 0x8CA951C Offset: 0x8CA951C VA: 0x8CA951C
	private void AddUnitOne(char ch) { }

	// RVA: 0x8CAB510 Offset: 0x8CAB510 VA: 0x8CAB510
	private void AddUnitNotone(char ch) { }

	// RVA: 0x8CA9C3C Offset: 0x8CA9C3C VA: 0x8CA9C3C
	private void AddUnitSet(string cc) { }

	// RVA: 0x8CADB34 Offset: 0x8CADB34 VA: 0x8CADB34
	private void AddUnitNode(RegexNode node) { }

	// RVA: 0x8CAB488 Offset: 0x8CAB488 VA: 0x8CAB488
	private void AddUnitType(int type) { }

	// RVA: 0x8CAAA4C Offset: 0x8CAAA4C VA: 0x8CAAA4C
	private void AddGroup() { }

	// RVA: 0x8CA9CCC Offset: 0x8CA9CCC VA: 0x8CA9CCC
	private void PushOptions() { }

	// RVA: 0x8CAAD88 Offset: 0x8CAAD88 VA: 0x8CAAD88
	private void PopOptions() { }

	// RVA: 0x8CAD0B4 Offset: 0x8CAD0B4 VA: 0x8CAD0B4
	private bool EmptyOptionsStack() { }

	// RVA: 0x8CAA744 Offset: 0x8CAA744 VA: 0x8CAA744
	private void PopKeepOptions() { }

	// RVA: 0x8CAA9AC Offset: 0x8CAA9AC VA: 0x8CAA9AC
	private ArgumentException MakeException(string message) { }

	// RVA: 0x8CADB3C Offset: 0x8CADB3C VA: 0x8CADB3C
	private int Textpos() { }

	// RVA: 0x8CADB44 Offset: 0x8CADB44 VA: 0x8CADB44
	private void Textto(int pos) { }

	// RVA: 0x8CAB63C Offset: 0x8CAB63C VA: 0x8CAB63C
	private char RightCharMoveRight() { }

	// RVA: 0x8CA8E70 Offset: 0x8CA8E70 VA: 0x8CA8E70
	private void MoveRight() { }

	// RVA: 0x8CABFB4 Offset: 0x8CABFB4 VA: 0x8CABFB4
	private void MoveRight(int i) { }

	// RVA: 0x8CAB5EC Offset: 0x8CAB5EC VA: 0x8CAB5EC
	private void MoveLeft() { }

	// RVA: 0x8CA9500 Offset: 0x8CA9500 VA: 0x8CA9500
	private char CharAt(int i) { }

	// RVA: 0x8CA8EA4 Offset: 0x8CA8EA4 VA: 0x8CA8EA4
	internal char RightChar() { }

	// RVA: 0x8CABF8C Offset: 0x8CABF8C VA: 0x8CABF8C
	private char RightChar(int i) { }

	// RVA: 0x8CA8E80 Offset: 0x8CA8E80 VA: 0x8CA8E80
	private int CharsRight() { }

	// RVA: 0x8CADB4C Offset: 0x8CADB4C VA: 0x8CADB4C
	private static void .cctor() { }
}
