// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public class JsonWriter // TypeDefIndex: 1332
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
	private bool unicode; // 0x50
	private bool omit_default_value; // 0x51
	private List<Type> ignore_types; // 0x58

	// Properties
	public int IndentValue { get; set; }
	public bool PrettyPrint { get; set; }
	public TextWriter TextWriter { get; }
	public bool Validate { get; set; }
	public bool Unicode { get; set; }
	public bool OmitDefaultValue { get; set; }

	// Methods

	// RVA: 0x1EC340C Offset: 0x1EC340C VA: 0x1EC340C
	public int get_IndentValue() { }

	// RVA: 0x1EC3414 Offset: 0x1EC3414 VA: 0x1EC3414
	public void set_IndentValue(int value) { }

	// RVA: 0x1EC3428 Offset: 0x1EC3428 VA: 0x1EC3428
	public bool get_PrettyPrint() { }

	// RVA: 0x1EC3430 Offset: 0x1EC3430 VA: 0x1EC3430
	public void set_PrettyPrint(bool value) { }

	// RVA: 0x1EC3438 Offset: 0x1EC3438 VA: 0x1EC3438
	public TextWriter get_TextWriter() { }

	// RVA: 0x1EC3440 Offset: 0x1EC3440 VA: 0x1EC3440
	public bool get_Validate() { }

	// RVA: 0x1EC3448 Offset: 0x1EC3448 VA: 0x1EC3448
	public void set_Validate(bool value) { }

	// RVA: 0x1EC3450 Offset: 0x1EC3450 VA: 0x1EC3450
	public bool get_Unicode() { }

	// RVA: 0x1EC3458 Offset: 0x1EC3458 VA: 0x1EC3458
	public void set_Unicode(bool value) { }

	// RVA: 0x1EC3460 Offset: 0x1EC3460 VA: 0x1EC3460
	public bool get_OmitDefaultValue() { }

	// RVA: 0x1EC3468 Offset: 0x1EC3468 VA: 0x1EC3468
	public void set_OmitDefaultValue(bool value) { }

	// RVA: 0x1EC3470 Offset: 0x1EC3470 VA: 0x1EC3470
	private static void .cctor() { }

	// RVA: 0x1EB7710 Offset: 0x1EB7710 VA: 0x1EB7710
	public void .ctor() { }

	// RVA: 0x1EC3604 Offset: 0x1EC3604 VA: 0x1EC3604
	public void .ctor(StringBuilder sb) { }

	// RVA: 0x1EC3674 Offset: 0x1EC3674 VA: 0x1EC3674
	public void .ctor(TextWriter writer) { }

	// RVA: 0x1EC36FC Offset: 0x1EC36FC VA: 0x1EC36FC
	private void DoValidation(Condition cond) { }

	// RVA: 0x1EC34C8 Offset: 0x1EC34C8 VA: 0x1EC34C8
	private void Init() { }

	// RVA: 0x1EC389C Offset: 0x1EC389C VA: 0x1EC389C
	private static void IntToHex(int n, char[] hex) { }

	// RVA: 0x1EC39B8 Offset: 0x1EC39B8 VA: 0x1EC39B8
	private void Indent() { }

	// RVA: 0x1EC39D4 Offset: 0x1EC39D4 VA: 0x1EC39D4
	private void Put(string str) { }

	// RVA: 0x1EC3A84 Offset: 0x1EC3A84 VA: 0x1EC3A84
	private void PutNewline() { }

	// RVA: 0x1EC3A8C Offset: 0x1EC3A8C VA: 0x1EC3A8C
	private void PutNewline(bool add_comma) { }

	// RVA: 0x1EC3B3C Offset: 0x1EC3B3C VA: 0x1EC3B3C
	public void EscapeString(string str) { }

	// RVA: 0x1EC3B40 Offset: 0x1EC3B40 VA: 0x1EC3B40
	private void PutString(string str) { }

	// RVA: 0x1EC3EAC Offset: 0x1EC3EAC VA: 0x1EC3EAC
	private void Unindent() { }

	// RVA: 0x1EC3EC8 Offset: 0x1EC3EC8 VA: 0x1EC3EC8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1EBF87C Offset: 0x1EBF87C VA: 0x1EBF87C
	public void Reset() { }

	// RVA: 0x1EBEA38 Offset: 0x1EBEA38 VA: 0x1EBEA38
	public void Write(bool boolean) { }

	// RVA: 0x1EC083C Offset: 0x1EC083C VA: 0x1EC083C
	public void Write(Decimal number) { }

	// RVA: 0x1EBE7E0 Offset: 0x1EBE7E0 VA: 0x1EBE7E0
	public void Write(double number) { }

	// RVA: 0x1EBE94C Offset: 0x1EBE94C VA: 0x1EBE94C
	public void Write(int number) { }

	// RVA: 0x1EBEADC Offset: 0x1EBEADC VA: 0x1EBEADC
	public void Write(long number) { }

	// RVA: 0x1EBE744 Offset: 0x1EBE744 VA: 0x1EBE744
	public void Write(string str) { }

	// RVA: 0x1EBF274 Offset: 0x1EBF274 VA: 0x1EBF274
	public void Write(ulong number) { }

	// RVA: 0x1EBECC4 Offset: 0x1EBECC4 VA: 0x1EBECC4
	public void WriteArrayEnd() { }

	// RVA: 0x1EBEBC8 Offset: 0x1EBEBC8 VA: 0x1EBEBC8
	public void WriteArrayStart() { }

	// RVA: 0x1EBF058 Offset: 0x1EBF058 VA: 0x1EBF058
	public void WriteObjectEnd() { }

	// RVA: 0x1EBEE14 Offset: 0x1EBEE14 VA: 0x1EBEE14
	public void WriteObjectStart() { }

	// RVA: 0x1EBEF10 Offset: 0x1EBEF10 VA: 0x1EBEF10
	public void WritePropertyName(string property_name) { }

	// RVA: 0x1EC3F40 Offset: 0x1EC3F40 VA: 0x1EC3F40
	public void AddIgnoreTypes(Type ignore_type) { }

	// RVA: 0x1EBF1A8 Offset: 0x1EBF1A8 VA: 0x1EBF1A8
	public bool IsIgnoreType(Type type) { }
}
