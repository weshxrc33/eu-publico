// Dll : Assembly-CSharp.dll
// Namespace: COW.Extensions
[Extension]
public static class PrimitiveExtensions // TypeDefIndex: 32498
{

	// Methods

	[Extension]
	// RVA: 0x5627930 Offset: 0x5627930 VA: 0x5627930
	public static int ClampIndex(int value, int min, int max) { }

	[Extension]
	// RVA: 0x56279B8 Offset: 0x56279B8 VA: 0x56279B8
	public static bool IsValidAsType(string input, Type type) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static T ConvertToType<T>(string input) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7989570 Offset: 0x7989570 VA: 0x7989570
	|-PrimitiveExtensions.ConvertToType<bool>
	|
	|-RVA: 0x7989890 Offset: 0x7989890 VA: 0x7989890
	|-PrimitiveExtensions.ConvertToType<int>
	|
	|-RVA: 0x7989BA4 Offset: 0x7989BA4 VA: 0x7989BA4
	|-PrimitiveExtensions.ConvertToType<float>
	|
	|-RVA: 0x7989EC8 Offset: 0x7989EC8 VA: 0x7989EC8
	|-PrimitiveExtensions.ConvertToType<__Il2CppFullySharedGenericType>
	*/

	[IDTag(0)]
	[Extension]
	// RVA: 0x5627C18 Offset: 0x5627C18 VA: 0x5627C18
	public static double RoundUpToNearest(double passednumber, double roundto) { }

	[Extension]
	[IDTag(0)]
	// RVA: 0x5627CEC Offset: 0x5627CEC VA: 0x5627CEC
	public static double RoundDownToNearest(double passednumber, double roundto) { }

	[IDTag(1)]
	[Extension]
	// RVA: 0x5627DC0 Offset: 0x5627DC0 VA: 0x5627DC0
	public static float RoundUpToNearest(float passednumber, float roundto) { }

	[Extension]
	[IDTag(1)]
	// RVA: 0x5627E4C Offset: 0x5627E4C VA: 0x5627E4C
	public static float RoundDownToNearest(float passednumber, float roundto) { }

	[Extension]
	[IDTag(2)]
	// RVA: 0x5627ED8 Offset: 0x5627ED8 VA: 0x5627ED8
	public static int RoundUpToNearest(int passednumber, int roundto) { }

	[Extension]
	[IDTag(2)]
	// RVA: 0x5627F70 Offset: 0x5627F70 VA: 0x5627F70
	public static int RoundDownToNearest(int passednumber, int roundto) { }

	[Extension]
	// RVA: 0x5628008 Offset: 0x5628008 VA: 0x5628008
	public static int Flip(int value) { }
}
