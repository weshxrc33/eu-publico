// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public class JsonReader // TypeDefIndex: 1329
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
	public int ReadedTokenNum { get; }
	public bool AllowComments { get; set; }
	public bool AllowSingleQuotedStrings { get; set; }
	public bool SkipNonMembers { get; set; }
	public bool EndOfInput { get; }
	public bool EndOfJson { get; }
	public JsonToken Token { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x1EC1F9C Offset: 0x1EC1F9C VA: 0x1EC1F9C
	public int get_ReadedTokenNum() { }

	// RVA: 0x1EC1FB4 Offset: 0x1EC1FB4 VA: 0x1EC1FB4
	public bool get_AllowComments() { }

	// RVA: 0x1EC1FD0 Offset: 0x1EC1FD0 VA: 0x1EC1FD0
	public void set_AllowComments(bool value) { }

	// RVA: 0x1EC1FEC Offset: 0x1EC1FEC VA: 0x1EC1FEC
	public bool get_AllowSingleQuotedStrings() { }

	// RVA: 0x1EC2008 Offset: 0x1EC2008 VA: 0x1EC2008
	public void set_AllowSingleQuotedStrings(bool value) { }

	// RVA: 0x1EC2024 Offset: 0x1EC2024 VA: 0x1EC2024
	public bool get_SkipNonMembers() { }

	// RVA: 0x1EC202C Offset: 0x1EC202C VA: 0x1EC202C
	public void set_SkipNonMembers(bool value) { }

	// RVA: 0x1EC2034 Offset: 0x1EC2034 VA: 0x1EC2034
	public bool get_EndOfInput() { }

	// RVA: 0x1EC203C Offset: 0x1EC203C VA: 0x1EC203C
	public bool get_EndOfJson() { }

	// RVA: 0x1EC2044 Offset: 0x1EC2044 VA: 0x1EC2044
	public JsonToken get_Token() { }

	// RVA: 0x1EC204C Offset: 0x1EC204C VA: 0x1EC204C
	public object get_Value() { }

	// RVA: 0x1EC2054 Offset: 0x1EC2054 VA: 0x1EC2054
	private static void .cctor() { }

	// RVA: 0x1EC0198 Offset: 0x1EC0198 VA: 0x1EC0198
	public void .ctor(string json_text) { }

	// RVA: 0x1EBFEA8 Offset: 0x1EBFEA8 VA: 0x1EBFEA8
	public void .ctor(TextReader reader) { }

	// RVA: 0x1EC2730 Offset: 0x1EC2730 VA: 0x1EC2730
	private void .ctor(TextReader reader, bool owned) { }

	// RVA: 0x1EC2058 Offset: 0x1EC2058 VA: 0x1EC2058
	private static void PopulateParseTable() { }

	// RVA: 0x1EC2B04 Offset: 0x1EC2B04 VA: 0x1EC2B04
	private static void TableAddCol(ParserToken row, int col, int[] symbols) { }

	// RVA: 0x1EC29D0 Offset: 0x1EC29D0 VA: 0x1EC29D0
	private static void TableAddRow(ParserToken rule) { }

	// RVA: 0x1EC2CB4 Offset: 0x1EC2CB4 VA: 0x1EC2CB4
	private void ProcessNumber(string number) { }

	// RVA: 0x1EC2E60 Offset: 0x1EC2E60 VA: 0x1EC2E60
	private void ProcessSymbol() { }

	// RVA: 0x1EC30D8 Offset: 0x1EC30D8 VA: 0x1EC30D8
	private bool ReadToken() { }

	// RVA: 0x1EC3390 Offset: 0x1EC3390 VA: 0x1EC3390
	public void Close() { }

	// RVA: 0x1EBCB5C Offset: 0x1EBCB5C VA: 0x1EBCB5C
	public bool Read() { }
}
