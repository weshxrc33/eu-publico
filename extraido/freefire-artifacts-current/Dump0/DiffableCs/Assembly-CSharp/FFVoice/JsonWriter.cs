// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public class JsonWriter // TypeDefIndex: 1407
{

	// Fields
	private static NumberFormatInfo number_format; // 0x0
	private WriterContext context; // 0x10
	private Stack<WriterContext> ctx_stack; // 0x18
	private bool has_reached_end; // 0x20
	private char[] hex_seq; // 0x28
	private int indentation; // 0x30
	private int indent_value; // 0x34
	private StringBuilder inst_string_builder; // 0x38
	private bool pretty_print; // 0x40
	private bool validate; // 0x41
	private TextWriter writer; // 0x48

	// Properties
	public int IndentValue { get; set; }
	public bool PrettyPrint { get; set; }
	public TextWriter TextWriter { get; }
	public bool Validate { get; set; }

	// Methods

	// RVA: 0x1FF043C Offset: 0x1FF043C VA: 0x1FF043C
	public int get_IndentValue() { }

	// RVA: 0x1FF0444 Offset: 0x1FF0444 VA: 0x1FF0444
	public void set_IndentValue(int value) { }

	// RVA: 0x1FF0458 Offset: 0x1FF0458 VA: 0x1FF0458
	public bool get_PrettyPrint() { }

	// RVA: 0x1FF0460 Offset: 0x1FF0460 VA: 0x1FF0460
	public void set_PrettyPrint(bool value) { }

	// RVA: 0x1FF0468 Offset: 0x1FF0468 VA: 0x1FF0468
	public TextWriter get_TextWriter() { }

	// RVA: 0x1FF0470 Offset: 0x1FF0470 VA: 0x1FF0470
	public bool get_Validate() { }

	// RVA: 0x1FF0478 Offset: 0x1FF0478 VA: 0x1FF0478
	public void set_Validate(bool value) { }

	// RVA: 0x1FF0480 Offset: 0x1FF0480 VA: 0x1FF0480
	private static void .cctor() { }

	// RVA: 0x1FF04D8 Offset: 0x1FF04D8 VA: 0x1FF04D8
	public void .ctor() { }

	// RVA: 0x1FF06D4 Offset: 0x1FF06D4 VA: 0x1FF06D4
	public void .ctor(StringBuilder sb) { }

	// RVA: 0x1FF0744 Offset: 0x1FF0744 VA: 0x1FF0744
	public void .ctor(TextWriter writer) { }

	// RVA: 0x1FF07CC Offset: 0x1FF07CC VA: 0x1FF07CC
	private void DoValidation(Condition cond) { }

	// RVA: 0x1FF059C Offset: 0x1FF059C VA: 0x1FF059C
	private void Init() { }

	// RVA: 0x1FF0970 Offset: 0x1FF0970 VA: 0x1FF0970
	private static void IntToHex(int n, char[] hex) { }

	// RVA: 0x1FF0A8C Offset: 0x1FF0A8C VA: 0x1FF0A8C
	private void Indent() { }

	// RVA: 0x1FF0AA8 Offset: 0x1FF0AA8 VA: 0x1FF0AA8
	private void Put(string str) { }

	// RVA: 0x1FF0B58 Offset: 0x1FF0B58 VA: 0x1FF0B58
	private void PutNewline() { }

	// RVA: 0x1FF0B60 Offset: 0x1FF0B60 VA: 0x1FF0B60
	private void PutNewline(bool add_comma) { }

	// RVA: 0x1FF0C10 Offset: 0x1FF0C10 VA: 0x1FF0C10
	private void PutString(string str) { }

	// RVA: 0x1FF0F70 Offset: 0x1FF0F70 VA: 0x1FF0F70
	private void Unindent() { }

	// RVA: 0x1FF0F8C Offset: 0x1FF0F8C VA: 0x1FF0F8C Slot: 3
	public override string ToString() { }

	// RVA: 0x1FF1004 Offset: 0x1FF1004 VA: 0x1FF1004
	public void Reset() { }

	// RVA: 0x1FF1100 Offset: 0x1FF1100 VA: 0x1FF1100
	public void Write(bool boolean) { }

	// RVA: 0x1FED70C Offset: 0x1FED70C VA: 0x1FED70C
	public void Write(Decimal number) { }

	// RVA: 0x1FF11A4 Offset: 0x1FF11A4 VA: 0x1FF11A4
	public void Write(double number) { }

	// RVA: 0x1FED314 Offset: 0x1FED314 VA: 0x1FED314
	public void Write(int number) { }

	// RVA: 0x1FF1310 Offset: 0x1FF1310 VA: 0x1FF1310
	public void Write(long number) { }

	// RVA: 0x1FED4CC Offset: 0x1FED4CC VA: 0x1FED4CC
	public void Write(string str) { }

	[CLSCompliant(false)]
	// RVA: 0x1FEDB38 Offset: 0x1FEDB38 VA: 0x1FEDB38
	public void Write(ulong number) { }

	// RVA: 0x1FF13FC Offset: 0x1FF13FC VA: 0x1FF13FC
	public void WriteArrayEnd() { }

	// RVA: 0x1FF154C Offset: 0x1FF154C VA: 0x1FF154C
	public void WriteArrayStart() { }

	// RVA: 0x1FF1648 Offset: 0x1FF1648 VA: 0x1FF1648
	public void WriteObjectEnd() { }

	// RVA: 0x1FF1798 Offset: 0x1FF1798 VA: 0x1FF1798
	public void WriteObjectStart() { }

	// RVA: 0x1FF1894 Offset: 0x1FF1894 VA: 0x1FF1894
	public void WritePropertyName(string property_name) { }
}
