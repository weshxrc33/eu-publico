// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexBoyerMoore // TypeDefIndex: 43205
{

	// Fields
	public readonly int[] Positive; // 0x10
	public readonly int[] NegativeASCII; // 0x18
	public readonly int[][] NegativeUnicode; // 0x20
	public readonly string Pattern; // 0x28
	public readonly int LowASCII; // 0x30
	public readonly int HighASCII; // 0x34
	public readonly bool RightToLeft; // 0x38
	public readonly bool CaseInsensitive; // 0x39
	private readonly CultureInfo _culture; // 0x40

	// Methods

	// RVA: 0x8C961A4 Offset: 0x8C961A4 VA: 0x8C961A4
	public void .ctor(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture) { }

	// RVA: 0x8C96798 Offset: 0x8C96798 VA: 0x8C96798
	private bool MatchPattern(string text, int index) { }

	// RVA: 0x8C9692C Offset: 0x8C9692C VA: 0x8C9692C
	public bool IsMatch(string text, int index, int beglimit, int endlimit) { }

	// RVA: 0x8C9699C Offset: 0x8C9699C VA: 0x8C9699C
	public int Scan(string text, int index, int beglimit, int endlimit) { }
}
