// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal.EC
internal sealed class ModulusGF // TypeDefIndex: 42956
{

	// Fields
	public static ModulusGF PDF417_GF; // 0x0
	private readonly int[] expTable; // 0x10
	private readonly int[] logTable; // 0x18
	[CompilerGenerated]
	private ModulusPoly <Zero>k__BackingField; // 0x20
	[CompilerGenerated]
	private ModulusPoly <One>k__BackingField; // 0x28
	private readonly int modulus; // 0x30

	// Properties
	public ModulusPoly Zero { get; set; }
	public ModulusPoly One { get; set; }
	internal int Size { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E89CE4 Offset: 0x8E89CE4 VA: 0x8E89CE4
	public ModulusPoly get_Zero() { }

	[CompilerGenerated]
	// RVA: 0x8E89CEC Offset: 0x8E89CEC VA: 0x8E89CEC
	private void set_Zero(ModulusPoly value) { }

	[CompilerGenerated]
	// RVA: 0x8E89CF4 Offset: 0x8E89CF4 VA: 0x8E89CF4
	public ModulusPoly get_One() { }

	[CompilerGenerated]
	// RVA: 0x8E89CFC Offset: 0x8E89CFC VA: 0x8E89CFC
	private void set_One(ModulusPoly value) { }

	// RVA: 0x8E89D04 Offset: 0x8E89D04 VA: 0x8E89D04
	public void .ctor(int modulus, int generator) { }

	// RVA: 0x8E88880 Offset: 0x8E88880 VA: 0x8E88880
	internal ModulusPoly buildMonomial(int degree, int coefficient) { }

	// RVA: 0x8E89EE0 Offset: 0x8E89EE0 VA: 0x8E89EE0
	internal int add(int a, int b) { }

	// RVA: 0x8E88544 Offset: 0x8E88544 VA: 0x8E88544
	internal int subtract(int a, int b) { }

	// RVA: 0x8E883C0 Offset: 0x8E883C0 VA: 0x8E883C0
	internal int exp(int a) { }

	// RVA: 0x8E8927C Offset: 0x8E8927C VA: 0x8E8927C
	internal int log(int a) { }

	// RVA: 0x8E8937C Offset: 0x8E8937C VA: 0x8E8937C
	internal int inverse(int a) { }

	// RVA: 0x8E89418 Offset: 0x8E89418 VA: 0x8E89418
	internal int multiply(int a, int b) { }

	// RVA: 0x8E89EF4 Offset: 0x8E89EF4 VA: 0x8E89EF4
	internal int get_Size() { }

	// RVA: 0x8E89EFC Offset: 0x8E89EFC VA: 0x8E89EFC
	private static void .cctor() { }
}
