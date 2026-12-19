// Dll : System.dll
// Namespace: System.Text.RegularExpressions
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[IsByRefLike]
internal struct RegexFCD // TypeDefIndex: 43211
{

	// Fields
	private readonly List<RegexFC> _fcStack; // 0x0
	private ValueListBuilder<int> _intStack; // 0x8
	private bool _skipAllChildren; // 0x28
	private bool _skipchild; // 0x29
	private bool _failed; // 0x2A

	// Methods

	// RVA: 0x8C9FC8C Offset: 0x8C9FC8C VA: 0x8C9FC8C
	private void .ctor(Span<int> intStack) { }

	// RVA: 0x8C9FD6C Offset: 0x8C9FD6C VA: 0x8C9FD6C
	public static Nullable<RegexPrefix> FirstChars(RegexTree t) { }

	// RVA: 0x8CA0300 Offset: 0x8CA0300 VA: 0x8CA0300
	public static RegexPrefix Prefix(RegexTree tree) { }

	// RVA: 0x8CA078C Offset: 0x8CA078C VA: 0x8CA078C
	public static int Anchors(RegexTree tree) { }

	// RVA: 0x8CA09D4 Offset: 0x8CA09D4 VA: 0x8CA09D4
	private static int AnchorFromType(int type) { }

	// RVA: 0x8CA0A74 Offset: 0x8CA0A74 VA: 0x8CA0A74
	private void PushInt(int i) { }

	// RVA: 0x8CA0AD0 Offset: 0x8CA0AD0 VA: 0x8CA0AD0
	private bool IntIsEmpty() { }

	// RVA: 0x8CA0B18 Offset: 0x8CA0B18 VA: 0x8CA0B18
	private int PopInt() { }

	// RVA: 0x8CA0B78 Offset: 0x8CA0B78 VA: 0x8CA0B78
	private void PushFC(RegexFC fc) { }

	// RVA: 0x8CA0C44 Offset: 0x8CA0C44 VA: 0x8CA0C44
	private bool FCIsEmpty() { }

	// RVA: 0x8CA0C98 Offset: 0x8CA0C98 VA: 0x8CA0C98
	private RegexFC PopFC() { }

	// RVA: 0x8CA0D70 Offset: 0x8CA0D70 VA: 0x8CA0D70
	private RegexFC TopFC() { }

	// RVA: 0x8CA0238 Offset: 0x8CA0238 VA: 0x8CA0238
	public void Dispose() { }

	// RVA: 0x8CA0008 Offset: 0x8CA0008 VA: 0x8CA0008
	private RegexFC RegexFCFromRegexTree(RegexTree tree) { }

	// RVA: 0x8CA1430 Offset: 0x8CA1430 VA: 0x8CA1430
	private void SkipChild() { }

	// RVA: 0x8CA0DD8 Offset: 0x8CA0DD8 VA: 0x8CA0DD8
	private void CalculateFC(int NodeType, RegexNode node, int CurIndex) { }
}
