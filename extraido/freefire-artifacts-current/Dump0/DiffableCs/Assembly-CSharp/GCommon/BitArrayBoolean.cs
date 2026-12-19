// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class BitArrayBoolean : BitArray // TypeDefIndex: 38850
{

	// Fields
	private bool m_InitialValue; // 0x14
	protected BitArrayBoolean.EBitArrayBooleanMode m_Mode; // 0x18

	// Methods

	// RVA: 0x7173060 Offset: 0x7173060 VA: 0x7173060
	public void .ctor(bool v, BitArrayBoolean.EBitArrayBooleanMode mode = 1) { }

	// RVA: 0x71730BC Offset: 0x71730BC VA: 0x71730BC
	public void SetBooleanValue(bool v) { }

	// RVA: 0x71730DC Offset: 0x71730DC VA: 0x71730DC
	public void SetBooleanValue(uint flag, bool v) { }

	// RVA: 0x71730F8 Offset: 0x71730F8 VA: 0x71730F8
	public bool GetBooleanValue() { }

	// RVA: 0x717311C Offset: 0x717311C VA: 0x717311C
	public bool Equals(BitArrayBoolean ba) { }

	// RVA: 0x7173174 Offset: 0x7173174 VA: 0x7173174 Slot: 0
	public override bool Equals(object ba) { }

	// RVA: 0x71732D0 Offset: 0x71732D0 VA: 0x71732D0
	public static bool op_Implicit(BitArrayBoolean ba) { }

	// RVA: 0x7173304 Offset: 0x7173304 VA: 0x7173304
	public void ResetValue() { }

	// RVA: 0x7173328 Offset: 0x7173328 VA: 0x7173328
	public BitArrayBoolean Clone() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBitArrayBooleanMode // TypeDefIndex: 38849
{

	// Fields
	public int value__; // 0x0
	public const BitArrayBoolean.EBitArrayBooleanMode AND_TURE = 0;
	public const BitArrayBoolean.EBitArrayBooleanMode OR_TRUE = 1;
}
