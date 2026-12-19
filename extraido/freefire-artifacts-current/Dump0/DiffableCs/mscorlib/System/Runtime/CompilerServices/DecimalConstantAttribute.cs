// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[Usage(defaultSize = )]
[Serializable]
public sealed class DecimalConstantAttribute : Attribute // TypeDefIndex: 40894
{

	// Fields
	private Decimal _dec; // 0x10

	// Properties
	public Decimal Value { get; }

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8A5B668 Offset: 0x8A5B668 VA: 0x8A5B668
	public void .ctor(byte scale, byte sign, uint hi, uint mid, uint low) { }

	// RVA: 0x8A5B714 Offset: 0x8A5B714 VA: 0x8A5B714
	public Decimal get_Value() { }
}
