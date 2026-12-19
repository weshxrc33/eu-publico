// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
internal class Lexer // TypeDefIndex: 1410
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

	// Properties
	public bool AllowComments { get; set; }
	public bool AllowSingleQuotedStrings { get; set; }
	public bool EndOfInput { get; }
	public int Token { get; }
	public string StringValue { get; }

	// Methods

	// RVA: 0x1FF19E4 Offset: 0x1FF19E4 VA: 0x1FF19E4
	public bool get_AllowComments() { }

	// RVA: 0x1FF19EC Offset: 0x1FF19EC VA: 0x1FF19EC
	public void set_AllowComments(bool value) { }

	// RVA: 0x1FF19F4 Offset: 0x1FF19F4 VA: 0x1FF19F4
	public bool get_AllowSingleQuotedStrings() { }

	// RVA: 0x1FF19FC Offset: 0x1FF19FC VA: 0x1FF19FC
	public void set_AllowSingleQuotedStrings(bool value) { }

	// RVA: 0x1FF1A04 Offset: 0x1FF1A04 VA: 0x1FF1A04
	public bool get_EndOfInput() { }

	// RVA: 0x1FF1A0C Offset: 0x1FF1A0C VA: 0x1FF1A0C
	public int get_Token() { }

	// RVA: 0x1FF1A14 Offset: 0x1FF1A14 VA: 0x1FF1A14
	public string get_StringValue() { }

	// RVA: 0x1FF1A1C Offset: 0x1FF1A1C VA: 0x1FF1A1C
	private static void .cctor() { }

	// RVA: 0x1FEF454 Offset: 0x1FEF454 VA: 0x1FEF454
	public void .ctor(TextReader reader) { }

	// RVA: 0x1FF2374 Offset: 0x1FF2374 VA: 0x1FF2374
	private static int HexValue(int digit) { }

	// RVA: 0x1FF1A20 Offset: 0x1FF1A20 VA: 0x1FF1A20
	private static void PopulateFsmTables() { }

	// RVA: 0x1FF2554 Offset: 0x1FF2554 VA: 0x1FF2554
	private static char ProcessEscChar(int esc_char) { }

	// RVA: 0x1FF2658 Offset: 0x1FF2658 VA: 0x1FF2658
	private static bool State1(FsmContext ctx) { }

	// RVA: 0x1FF29AC Offset: 0x1FF29AC VA: 0x1FF29AC
	private static bool State2(FsmContext ctx) { }

	// RVA: 0x1FF2AB4 Offset: 0x1FF2AB4 VA: 0x1FF2AB4
	private static bool State3(FsmContext ctx) { }

	// RVA: 0x1FF2C80 Offset: 0x1FF2C80 VA: 0x1FF2C80
	private static bool State4(FsmContext ctx) { }

	// RVA: 0x1FF2DE8 Offset: 0x1FF2DE8 VA: 0x1FF2DE8
	private static bool State5(FsmContext ctx) { }

	// RVA: 0x1FF2EA4 Offset: 0x1FF2EA4 VA: 0x1FF2EA4
	private static bool State6(FsmContext ctx) { }

	// RVA: 0x1FF301C Offset: 0x1FF301C VA: 0x1FF301C
	private static bool State7(FsmContext ctx) { }

	// RVA: 0x1FF3110 Offset: 0x1FF3110 VA: 0x1FF3110
	private static bool State8(FsmContext ctx) { }

	// RVA: 0x1FF3228 Offset: 0x1FF3228 VA: 0x1FF3228
	private static bool State9(FsmContext ctx) { }

	// RVA: 0x1FF32D4 Offset: 0x1FF32D4 VA: 0x1FF32D4
	private static bool State10(FsmContext ctx) { }

	// RVA: 0x1FF3380 Offset: 0x1FF3380 VA: 0x1FF3380
	private static bool State11(FsmContext ctx) { }

	// RVA: 0x1FF3430 Offset: 0x1FF3430 VA: 0x1FF3430
	private static bool State12(FsmContext ctx) { }

	// RVA: 0x1FF34DC Offset: 0x1FF34DC VA: 0x1FF34DC
	private static bool State13(FsmContext ctx) { }

	// RVA: 0x1FF3588 Offset: 0x1FF3588 VA: 0x1FF3588
	private static bool State14(FsmContext ctx) { }

	// RVA: 0x1FF3634 Offset: 0x1FF3634 VA: 0x1FF3634
	private static bool State15(FsmContext ctx) { }

	// RVA: 0x1FF36E4 Offset: 0x1FF36E4 VA: 0x1FF36E4
	private static bool State16(FsmContext ctx) { }

	// RVA: 0x1FF3790 Offset: 0x1FF3790 VA: 0x1FF3790
	private static bool State17(FsmContext ctx) { }

	// RVA: 0x1FF383C Offset: 0x1FF383C VA: 0x1FF383C
	private static bool State18(FsmContext ctx) { }

	// RVA: 0x1FF38EC Offset: 0x1FF38EC VA: 0x1FF38EC
	private static bool State19(FsmContext ctx) { }

	// RVA: 0x1FF39F4 Offset: 0x1FF39F4 VA: 0x1FF39F4
	private static bool State20(FsmContext ctx) { }

	// RVA: 0x1FF3AA4 Offset: 0x1FF3AA4 VA: 0x1FF3AA4
	private static bool State21(FsmContext ctx) { }

	// RVA: 0x1FF3D44 Offset: 0x1FF3D44 VA: 0x1FF3D44
	private static bool State22(FsmContext ctx) { }

	// RVA: 0x1FF4398 Offset: 0x1FF4398 VA: 0x1FF4398
	private static bool State23(FsmContext ctx) { }

	// RVA: 0x1FF44A0 Offset: 0x1FF44A0 VA: 0x1FF44A0
	private static bool State24(FsmContext ctx) { }

	// RVA: 0x1FF4558 Offset: 0x1FF4558 VA: 0x1FF4558
	private static bool State25(FsmContext ctx) { }

	// RVA: 0x1FF4638 Offset: 0x1FF4638 VA: 0x1FF4638
	private static bool State26(FsmContext ctx) { }

	// RVA: 0x1FF46EC Offset: 0x1FF46EC VA: 0x1FF46EC
	private static bool State27(FsmContext ctx) { }

	// RVA: 0x1FF47A0 Offset: 0x1FF47A0 VA: 0x1FF47A0
	private static bool State28(FsmContext ctx) { }

	// RVA: 0x1FF2920 Offset: 0x1FF2920 VA: 0x1FF2920
	private bool GetChar() { }

	// RVA: 0x1FF4878 Offset: 0x1FF4878 VA: 0x1FF4878
	private int NextChar() { }

	// RVA: 0x1FEFD3C Offset: 0x1FEFD3C VA: 0x1FEFD3C
	public bool NextToken() { }

	// RVA: 0x1FF2C74 Offset: 0x1FF2C74 VA: 0x1FF2C74
	private void UngetChar() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class StateHandler : MulticastDelegate // TypeDefIndex: 1409
{

	// Methods

	// RVA: 0x1FF2430 Offset: 0x1FF2430 VA: 0x1FF2430
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FF4B58 Offset: 0x1FF4B58 VA: 0x1FF4B58 Slot: 13
	public virtual bool Invoke(FsmContext ctx);

	// RVA: 0x1FF4B6C Offset: 0x1FF4B6C VA: 0x1FF4B6C Slot: 14
	public virtual IAsyncResult BeginInvoke(FsmContext ctx, AsyncCallback callback, object object);

	// RVA: 0x1FF4BBC Offset: 0x1FF4BBC VA: 0x1FF4BBC Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
