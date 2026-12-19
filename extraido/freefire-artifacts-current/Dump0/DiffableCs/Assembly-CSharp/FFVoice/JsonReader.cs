// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public class JsonReader // TypeDefIndex: 1404
{

	// Fields
	private static IDictionary<int, IDictionary<int, int[]>> parse_table; // 0x0
	private Stack<int> automaton_stack; // 0x10
	private int current_input; // 0x18
	private int current_symbol; // 0x1C
	private bool end_of_json; // 0x20
	private bool end_of_input; // 0x21
	private Lexer lexer; // 0x28
	private bool parser_in_string; // 0x30
	private bool parser_return; // 0x31
	private bool read_started; // 0x32
	private TextReader reader; // 0x38
	private bool reader_is_owned; // 0x40
	private bool skip_non_members; // 0x41
	private object token_value; // 0x48
	private JsonToken token; // 0x50

	// Properties
	public bool AllowComments { get; set; }
	public bool AllowSingleQuotedStrings { get; set; }
	public bool SkipNonMembers { get; set; }
	public bool EndOfInput { get; }
	public bool EndOfJson { get; }
	public JsonToken Token { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x1FEEAC0 Offset: 0x1FEEAC0 VA: 0x1FEEAC0
	public bool get_AllowComments() { }

	// RVA: 0x1FEEADC Offset: 0x1FEEADC VA: 0x1FEEADC
	public void set_AllowComments(bool value) { }

	// RVA: 0x1FEEAF8 Offset: 0x1FEEAF8 VA: 0x1FEEAF8
	public bool get_AllowSingleQuotedStrings() { }

	// RVA: 0x1FEEB14 Offset: 0x1FEEB14 VA: 0x1FEEB14
	public void set_AllowSingleQuotedStrings(bool value) { }

	// RVA: 0x1FEEB30 Offset: 0x1FEEB30 VA: 0x1FEEB30
	public bool get_SkipNonMembers() { }

	// RVA: 0x1FEEB38 Offset: 0x1FEEB38 VA: 0x1FEEB38
	public void set_SkipNonMembers(bool value) { }

	// RVA: 0x1FEEB40 Offset: 0x1FEEB40 VA: 0x1FEEB40
	public bool get_EndOfInput() { }

	// RVA: 0x1FEEB48 Offset: 0x1FEEB48 VA: 0x1FEEB48
	public bool get_EndOfJson() { }

	// RVA: 0x1FEEB50 Offset: 0x1FEEB50 VA: 0x1FEEB50
	public JsonToken get_Token() { }

	// RVA: 0x1FEEB58 Offset: 0x1FEEB58 VA: 0x1FEEB58
	public object get_Value() { }

	// RVA: 0x1FEEB60 Offset: 0x1FEEB60 VA: 0x1FEEB60
	private static void .cctor() { }

	// RVA: 0x1FEF23C Offset: 0x1FEF23C VA: 0x1FEF23C
	public void .ctor(string json_text) { }

	// RVA: 0x1FEF44C Offset: 0x1FEF44C VA: 0x1FEF44C
	public void .ctor(TextReader reader) { }

	// RVA: 0x1FEF2B0 Offset: 0x1FEF2B0 VA: 0x1FEF2B0
	private void .ctor(TextReader reader, bool owned) { }

	// RVA: 0x1FEEB64 Offset: 0x1FEEB64 VA: 0x1FEEB64
	private static void PopulateParseTable() { }

	// RVA: 0x1FEF68C Offset: 0x1FEF68C VA: 0x1FEF68C
	private static void TableAddCol(ParserToken row, int col, int[] symbols) { }

	// RVA: 0x1FEF558 Offset: 0x1FEF558 VA: 0x1FEF558
	private static void TableAddRow(ParserToken rule) { }

	// RVA: 0x1FEF83C Offset: 0x1FEF83C VA: 0x1FEF83C
	private void ProcessNumber(string number) { }

	// RVA: 0x1FEF9F4 Offset: 0x1FEF9F4 VA: 0x1FEF9F4
	private void ProcessSymbol() { }

	// RVA: 0x1FEFC6C Offset: 0x1FEFC6C VA: 0x1FEFC6C
	private bool ReadToken() { }

	// RVA: 0x1FEFF28 Offset: 0x1FEFF28 VA: 0x1FEFF28
	public void Close() { }

	// RVA: 0x1FEFF9C Offset: 0x1FEFF9C VA: 0x1FEFF9C
	public bool Read() { }
}
