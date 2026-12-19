// Dll : System.dll
// Namespace: System.Text.RegularExpressions
internal sealed class RegexNode // TypeDefIndex: 43215
{

	// Fields
	public int NType; // 0x10
	public List<RegexNode> Children; // 0x18
	public string Str; // 0x20
	public char Ch; // 0x28
	public int M; // 0x2C
	public int N; // 0x30
	public readonly RegexOptions Options; // 0x34
	public RegexNode Next; // 0x38

	// Methods

	// RVA: 0x8CA52D4 Offset: 0x8CA52D4 VA: 0x8CA52D4
	public void .ctor(int type, RegexOptions options) { }

	// RVA: 0x8CA5310 Offset: 0x8CA5310 VA: 0x8CA5310
	public void .ctor(int type, RegexOptions options, char ch) { }

	// RVA: 0x8CA5354 Offset: 0x8CA5354 VA: 0x8CA5354
	public void .ctor(int type, RegexOptions options, string str) { }

	// RVA: 0x8CA53A0 Offset: 0x8CA53A0 VA: 0x8CA53A0
	public void .ctor(int type, RegexOptions options, int m) { }

	// RVA: 0x8CA53E4 Offset: 0x8CA53E4 VA: 0x8CA53E4
	public void .ctor(int type, RegexOptions options, int m, int n) { }

	// RVA: 0x8CA5434 Offset: 0x8CA5434 VA: 0x8CA5434
	public bool UseOptionR() { }

	// RVA: 0x8CA5440 Offset: 0x8CA5440 VA: 0x8CA5440
	public RegexNode ReverseLeft() { }

	// RVA: 0x8CA54D0 Offset: 0x8CA54D0 VA: 0x8CA54D0
	private void MakeRep(int type, int min, int max) { }

	// RVA: 0x8CA54E8 Offset: 0x8CA54E8 VA: 0x8CA54E8
	private RegexNode Reduce() { }

	// RVA: 0x8CA61AC Offset: 0x8CA61AC VA: 0x8CA61AC
	private RegexNode StripEnation(int emptyType) { }

	// RVA: 0x8CA5F80 Offset: 0x8CA5F80 VA: 0x8CA5F80
	private RegexNode ReduceGroup() { }

	// RVA: 0x8CA5DBC Offset: 0x8CA5DBC VA: 0x8CA5DBC
	private RegexNode ReduceRep() { }

	// RVA: 0x8CA5FFC Offset: 0x8CA5FFC VA: 0x8CA5FFC
	private RegexNode ReduceSet() { }

	// RVA: 0x8CA55CC Offset: 0x8CA55CC VA: 0x8CA55CC
	private RegexNode ReduceAlternation() { }

	// RVA: 0x8CA59E8 Offset: 0x8CA59E8 VA: 0x8CA59E8
	private RegexNode ReduceConcatenation() { }

	// RVA: 0x8CA62BC Offset: 0x8CA62BC VA: 0x8CA62BC
	public RegexNode MakeQuantifier(bool lazy, int min, int max) { }

	// RVA: 0x8CA641C Offset: 0x8CA641C VA: 0x8CA641C
	public void AddChild(RegexNode newChild) { }

	// RVA: 0x8CA0728 Offset: 0x8CA0728 VA: 0x8CA0728
	public RegexNode Child(int i) { }

	// RVA: 0x8CA06D0 Offset: 0x8CA06D0 VA: 0x8CA06D0
	public int ChildCount() { }

	// RVA: 0x8CA6574 Offset: 0x8CA6574 VA: 0x8CA6574
	public int Type() { }
}
