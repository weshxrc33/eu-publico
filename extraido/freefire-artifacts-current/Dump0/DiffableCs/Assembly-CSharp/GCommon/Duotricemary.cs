// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct Duotricemary // TypeDefIndex: 38873
{

	// Fields
	private const string CHARS = "0123456789ABCDEFGHJKLMNPQRTUVWXY";
	private string m_StringValue; // 0x0
	private Nullable<ulong> m_IntValue; // 0x8

	// Properties
	public string StringValue { get; set; }
	public Nullable<ulong> IntValue { get; set; }

	// Methods

	// RVA: 0x7185310 Offset: 0x7185310 VA: 0x7185310
	public string get_StringValue() { }

	// RVA: 0x7185320 Offset: 0x7185320 VA: 0x7185320
	public void set_StringValue(string value) { }

	// RVA: 0x7185330 Offset: 0x7185330 VA: 0x7185330
	public Nullable<ulong> get_IntValue() { }

	// RVA: 0x7185348 Offset: 0x7185348 VA: 0x7185348
	public void set_IntValue(Nullable<ulong> value) { }

	// RVA: 0x7185358 Offset: 0x7185358 VA: 0x7185358
	public void .ctor(string stringValue) { }

	// RVA: 0x71853AC Offset: 0x71853AC VA: 0x71853AC
	public void .ctor(ulong intValue) { }

	// RVA: 0x71854B4 Offset: 0x71854B4 VA: 0x71854B4
	public ulong ToInt() { }

	// RVA: 0x7185570 Offset: 0x7185570 VA: 0x7185570
	private ulong ToInt(string stringValue) { }

	// RVA: 0x71856F8 Offset: 0x71856F8 VA: 0x71856F8
	private string ToDuotricemaryString(ulong intValue) { }

	// RVA: 0x718590C Offset: 0x718590C VA: 0x718590C
	public static Duotricemary op_Implicit(ulong value) { }

	// RVA: 0x7185990 Offset: 0x7185990 VA: 0x7185990
	public static Duotricemary op_Implicit(string value) { }

	// RVA: 0x71859C4 Offset: 0x71859C4 VA: 0x71859C4
	public static Duotricemary op_Addition(Duotricemary d, ulong value) { }

	// RVA: 0x7185A58 Offset: 0x7185A58 VA: 0x7185A58
	public static Duotricemary op_Subtraction(Duotricemary d, ulong value) { }

	// RVA: 0x7185AEC Offset: 0x7185AEC VA: 0x7185AEC Slot: 3
	public override string ToString() { }
}
