// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[UsedByNativeCode]
public struct Color32 : IFormattable // TypeDefIndex: 42366
{

	// Fields
	[Ignore(DoesNotContributeToSize = true)]
	private int rgba; // 0x0
	public byte r; // 0x0
	public byte g; // 0x1
	public byte b; // 0x2
	public byte a; // 0x3

	// Methods

	// RVA: 0x8D8898C Offset: 0x8D8898C VA: 0x8D8898C
	public void .ctor(byte r, byte g, byte b, byte a) { }

	// RVA: 0x8D889B4 Offset: 0x8D889B4 VA: 0x8D889B4
	public static Color32 op_Implicit(Color c) { }

	// RVA: 0x8D88CC8 Offset: 0x8D88CC8 VA: 0x8D88CC8
	public static Color op_Implicit(Color32 c) { }

	// RVA: 0x8D88D04 Offset: 0x8D88D04 VA: 0x8D88D04 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D88D28 Offset: 0x8D88D28 VA: 0x8D88D28 Slot: 4
	public string ToString(string format, IFormatProvider formatProvider) { }
}
