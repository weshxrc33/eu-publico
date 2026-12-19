// Dll : Assembly-CSharp.dll
// Namespace: LitJson
internal class Lexer // TypeDefIndex: 1335
{

	// Fields
	private static int[] fsm_return_table; // 0x0
	private static Lexer.StateHandler[] fsm_handler_table; // 0x8
	private bool allow_comments; // 0x10
	private bool allow_single_quoted_strings; // 0x11
	private bool end_of_input; // 0x12
	private FsmContext fsm_context; // 0x18
	private int input_buffer; // 0x20
	private int input_char; // 0x24
	private TextReader reader; // 0x28
	private int state; // 0x30
	private StringBuilder string_buffer; // 0x38
	private string string_value; // 0x40
	private int token; // 0x48
	private int unichar; // 0x4C
	public int ReadedTokenNum; // 0x50

	// Properties
	public bool AllowComments { get; set; }
	public bool AllowSingleQuotedStrings { get; set; }
	public bool EndOfInput { get; }
	public int Token { get; }
	public string StringValue { get; }

	// Methods

	// RVA: 0x1EC4068 Offset: 0x1EC4068 VA: 0x1EC4068
	public bool get_AllowComments() { }

	// RVA: 0x1EC4070 Offset: 0x1EC4070 VA: 0x1EC4070
	public void set_AllowComments(bool value) { }

	// RVA: 0x1EC4078 Offset: 0x1EC4078 VA: 0x1EC4078
	public bool get_AllowSingleQuotedStrings() { }

	// RVA: 0x1EC4080 Offset: 0x1EC4080 VA: 0x1EC4080
	public void set_AllowSingleQuotedStrings(bool value) { }

	// RVA: 0x1EC4088 Offset: 0x1EC4088 VA: 0x1EC4088
	public bool get_EndOfInput() { }

	// RVA: 0x1EC4090 Offset: 0x1EC4090 VA: 0x1EC4090
	public int get_Token() { }

	// RVA: 0x1EC4098 Offset: 0x1EC4098 VA: 0x1EC4098
	public string get_StringValue() { }

	// RVA: 0x1EC40A0 Offset: 0x1EC40A0 VA: 0x1EC40A0
	private static void .cctor() { }

	// RVA: 0x1EC28CC Offset: 0x1EC28CC VA: 0x1EC28CC
	public void .ctor(TextReader reader) { }

	// RVA: 0x1EC49F8 Offset: 0x1EC49F8 VA: 0x1EC49F8
	private static int HexValue(int digit) { }

	// RVA: 0x1EC40A4 Offset: 0x1EC40A4 VA: 0x1EC40A4
	private static void PopulateFsmTables() { }

	// RVA: 0x1EC4BD8 Offset: 0x1EC4BD8 VA: 0x1EC4BD8
	private static char ProcessEscChar(int esc_char) { }

	// RVA: 0x1EC4CDC Offset: 0x1EC4CDC VA: 0x1EC4CDC
	private static bool State1(FsmContext ctx) { }

	// RVA: 0x1EC5048 Offset: 0x1EC5048 VA: 0x1EC5048
	private static bool State2(FsmContext ctx) { }

	// RVA: 0x1EC515C Offset: 0x1EC515C VA: 0x1EC515C
	private static bool State3(FsmContext ctx) { }

	// RVA: 0x1EC5334 Offset: 0x1EC5334 VA: 0x1EC5334
	private static bool State4(FsmContext ctx) { }

	// RVA: 0x1EC54A8 Offset: 0x1EC54A8 VA: 0x1EC54A8
	private static bool State5(FsmContext ctx) { }

	// RVA: 0x1EC5570 Offset: 0x1EC5570 VA: 0x1EC5570
	private static bool State6(FsmContext ctx) { }

	// RVA: 0x1EC56F4 Offset: 0x1EC56F4 VA: 0x1EC56F4
	private static bool State7(FsmContext ctx) { }

	// RVA: 0x1EC57F4 Offset: 0x1EC57F4 VA: 0x1EC57F4
	private static bool State8(FsmContext ctx) { }

	// RVA: 0x1EC5918 Offset: 0x1EC5918 VA: 0x1EC5918
	private static bool State9(FsmContext ctx) { }

	// RVA: 0x1EC59D0 Offset: 0x1EC59D0 VA: 0x1EC59D0
	private static bool State10(FsmContext ctx) { }

	// RVA: 0x1EC5A88 Offset: 0x1EC5A88 VA: 0x1EC5A88
	private static bool State11(FsmContext ctx) { }

	// RVA: 0x1EC5B44 Offset: 0x1EC5B44 VA: 0x1EC5B44
	private static bool State12(FsmContext ctx) { }

	// RVA: 0x1EC5BFC Offset: 0x1EC5BFC VA: 0x1EC5BFC
	private static bool State13(FsmContext ctx) { }

	// RVA: 0x1EC5CB4 Offset: 0x1EC5CB4 VA: 0x1EC5CB4
	private static bool State14(FsmContext ctx) { }

	// RVA: 0x1EC5D6C Offset: 0x1EC5D6C VA: 0x1EC5D6C
	private static bool State15(FsmContext ctx) { }

	// RVA: 0x1EC5E28 Offset: 0x1EC5E28 VA: 0x1EC5E28
	private static bool State16(FsmContext ctx) { }

	// RVA: 0x1EC5EE0 Offset: 0x1EC5EE0 VA: 0x1EC5EE0
	private static bool State17(FsmContext ctx) { }

	// RVA: 0x1EC5F98 Offset: 0x1EC5F98 VA: 0x1EC5F98
	private static bool State18(FsmContext ctx) { }

	// RVA: 0x1EC6054 Offset: 0x1EC6054 VA: 0x1EC6054
	private static bool State19(FsmContext ctx) { }

	// RVA: 0x1EC6168 Offset: 0x1EC6168 VA: 0x1EC6168
	private static bool State20(FsmContext ctx) { }

	// RVA: 0x1EC6224 Offset: 0x1EC6224 VA: 0x1EC6224
	private static bool State21(FsmContext ctx) { }

	// RVA: 0x1EC64D0 Offset: 0x1EC64D0 VA: 0x1EC64D0
	private static bool State22(FsmContext ctx) { }

	// RVA: 0x1EC6B54 Offset: 0x1EC6B54 VA: 0x1EC6B54
	private static bool State23(FsmContext ctx) { }

	// RVA: 0x1EC6C68 Offset: 0x1EC6C68 VA: 0x1EC6C68
	private static bool State24(FsmContext ctx) { }

	// RVA: 0x1EC6D2C Offset: 0x1EC6D2C VA: 0x1EC6D2C
	private static bool State25(FsmContext ctx) { }

	// RVA: 0x1EC6E18 Offset: 0x1EC6E18 VA: 0x1EC6E18
	private static bool State26(FsmContext ctx) { }

	// RVA: 0x1EC6ED8 Offset: 0x1EC6ED8 VA: 0x1EC6ED8
	private static bool State27(FsmContext ctx) { }

	// RVA: 0x1EC6F98 Offset: 0x1EC6F98 VA: 0x1EC6F98
	private static bool State28(FsmContext ctx) { }

	// RVA: 0x1EC4FB0 Offset: 0x1EC4FB0 VA: 0x1EC4FB0
	private bool GetChar() { }

	// RVA: 0x1EC707C Offset: 0x1EC707C VA: 0x1EC707C
	private int NextChar() { }

	// RVA: 0x1EC31A8 Offset: 0x1EC31A8 VA: 0x1EC31A8
	public bool NextToken() { }

	// RVA: 0x1EC5328 Offset: 0x1EC5328 VA: 0x1EC5328
	private void UngetChar() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class StateHandler : MulticastDelegate // TypeDefIndex: 1334
{

	// Methods

	// RVA: 0x1EC4AB4 Offset: 0x1EC4AB4 VA: 0x1EC4AB4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EC7368 Offset: 0x1EC7368 VA: 0x1EC7368 Slot: 13
	public virtual bool Invoke(FsmContext ctx);

	// RVA: 0x1EC737C Offset: 0x1EC737C VA: 0x1EC737C Slot: 14
	public virtual IAsyncResult BeginInvoke(FsmContext ctx, AsyncCallback callback, object object);

	// RVA: 0x1EC73CC Offset: 0x1EC73CC VA: 0x1EC73CC Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
