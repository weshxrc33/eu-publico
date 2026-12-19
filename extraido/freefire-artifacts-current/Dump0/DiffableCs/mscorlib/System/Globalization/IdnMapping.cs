// Dll : mscorlib.dll
// Namespace: System.Globalization
public sealed class IdnMapping // TypeDefIndex: 41276
{

	// Fields
	private bool allow_unassigned; // 0x10
	private bool use_std3; // 0x11
	private Punycode puny; // 0x18

	// Methods

	// RVA: 0x8B25F0C Offset: 0x8B25F0C VA: 0x8B25F0C
	public void .ctor() { }

	// RVA: 0x8B25FF8 Offset: 0x8B25FF8 VA: 0x8B25FF8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B26090 Offset: 0x8B26090 VA: 0x8B26090 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B260AC Offset: 0x8B260AC VA: 0x8B260AC
	public string GetAscii(string unicode) { }

	// RVA: 0x8B26110 Offset: 0x8B26110 VA: 0x8B26110
	public string GetAscii(string unicode, int index, int count) { }

	// RVA: 0x8B261F8 Offset: 0x8B261F8 VA: 0x8B261F8
	private string Convert(string input, int index, int count, bool toAscii) { }

	// RVA: 0x8B264D4 Offset: 0x8B264D4 VA: 0x8B264D4
	private string ToAscii(string s, int offset) { }

	// RVA: 0x8B27098 Offset: 0x8B27098 VA: 0x8B27098
	private void VerifyLength(string s, int offset) { }

	// RVA: 0x8B26940 Offset: 0x8B26940 VA: 0x8B26940
	private string NamePrep(string s, int offset) { }

	// RVA: 0x8B27168 Offset: 0x8B27168 VA: 0x8B27168
	private void VerifyProhibitedCharacters(string s, int offset) { }

	// RVA: 0x8B26A90 Offset: 0x8B26A90 VA: 0x8B26A90
	private void VerifyStd3AsciiRules(string s, int offset) { }

	// RVA: 0x8B27380 Offset: 0x8B27380 VA: 0x8B27380
	public string GetUnicode(string ascii) { }

	// RVA: 0x8B273E4 Offset: 0x8B273E4 VA: 0x8B273E4
	public string GetUnicode(string ascii, int index, int count) { }

	// RVA: 0x8B26710 Offset: 0x8B26710 VA: 0x8B26710
	private string ToUnicode(string s, int offset) { }
}
