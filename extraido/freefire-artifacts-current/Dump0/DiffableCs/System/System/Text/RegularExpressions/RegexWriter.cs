// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
internal struct RegexWriter // TypeDefIndex: 43223
{

	// Fields
	private ValueListBuilder<int> _emitted; // 0x0
	private ValueListBuilder<int> _intStack; // 0x20
	private readonly Dictionary<string, int> _stringHash; // 0x40
	private readonly List<string> _stringTable; // 0x48
	private Hashtable _caps; // 0x50
	private int _trackCount; // 0x58

	// Methods

	// RVA: 0x8CAF280 Offset: 0x8CAF280 VA: 0x8CAF280
	private void .ctor(Span<int> emittedSpan, Span<int> intStackSpan) { }

	// RVA: 0x8CAF3E8 Offset: 0x8CAF3E8 VA: 0x8CAF3E8
	public static RegexCode Write(RegexTree tree) { }

	// RVA: 0x8CAF9E4 Offset: 0x8CAF9E4 VA: 0x8CAF9E4
	public void Dispose() { }

	// RVA: 0x8CAF51C Offset: 0x8CAF51C VA: 0x8CAF51C
	public RegexCode RegexCodeFromRegexTree(RegexTree tree) { }

	// RVA: 0x8CB05D8 Offset: 0x8CB05D8 VA: 0x8CB05D8
	private void PatchJump(int offset, int jumpDest) { }

	// RVA: 0x8CB064C Offset: 0x8CB064C VA: 0x8CB064C
	private void Emit(int op) { }

	// RVA: 0x8CAFA44 Offset: 0x8CAFA44 VA: 0x8CAFA44
	private void Emit(int op, int opd1) { }

	// RVA: 0x8CB06E0 Offset: 0x8CB06E0 VA: 0x8CB06E0
	private void Emit(int op, int opd1, int opd2) { }

	// RVA: 0x8CB07A0 Offset: 0x8CB07A0 VA: 0x8CB07A0
	private int StringCode(string str) { }

	// RVA: 0x8CB0938 Offset: 0x8CB0938 VA: 0x8CB0938
	private int MapCapnum(int capnum) { }

	// RVA: 0x8CAFAE8 Offset: 0x8CAFAE8 VA: 0x8CAFAE8
	private void EmitFragment(int nodetype, RegexNode node, int curIndex) { }
}
