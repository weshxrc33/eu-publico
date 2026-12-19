// Dll : mscorlib.dll
// Namespace: System
public static class Math // TypeDefIndex: 40026
{

	// Fields
	private static double doubleRoundLimit; // 0x0
	private static double[] roundPower10Double; // 0x8

	// Methods

	// RVA: 0x8B65C8C Offset: 0x8B65C8C VA: 0x8B65C8C
	public static int Abs(int value) { }

	// RVA: 0x8B65D90 Offset: 0x8B65D90 VA: 0x8B65D90
	public static long Abs(long value) { }

	[StackTraceHidden]
	// RVA: 0x8B65D3C Offset: 0x8B65D3C VA: 0x8B65D3C
	private static void ThrowAbsOverflow() { }

	// RVA: 0x8B65E40 Offset: 0x8B65E40 VA: 0x8B65E40
	public static int DivRem(int a, int b, out int result) { }

	// RVA: 0x8B65E54 Offset: 0x8B65E54 VA: 0x8B65E54
	public static Decimal Ceiling(Decimal d) { }

	// RVA: 0x8B65EC0 Offset: 0x8B65EC0 VA: 0x8B65EC0
	public static int Clamp(int value, int min, int max) { }

	// RVA: 0x8B65F60 Offset: 0x8B65F60 VA: 0x8B65F60
	public static Decimal Floor(Decimal d) { }

	// RVA: 0x8B65FCC Offset: 0x8B65FCC VA: 0x8B65FCC
	public static double Log(double a, double newBase) { }

	// RVA: 0x8B660EC Offset: 0x8B660EC VA: 0x8B660EC
	public static double Max(double val1, double val2) { }

	[NonVersionable]
	// RVA: 0x8B66108 Offset: 0x8B66108 VA: 0x8B66108
	public static int Max(int val1, int val2) { }

	[NonVersionable]
	// RVA: 0x8B66114 Offset: 0x8B66114 VA: 0x8B66114
	public static long Max(long val1, long val2) { }

	// RVA: 0x8B66120 Offset: 0x8B66120 VA: 0x8B66120
	public static float Max(float val1, float val2) { }

	[CLSCompliant(false)]
	[NonVersionable]
	// RVA: 0x8B6613C Offset: 0x8B6613C VA: 0x8B6613C
	public static uint Max(uint val1, uint val2) { }

	[CLSCompliant(false)]
	[NonVersionable]
	// RVA: 0x8B66148 Offset: 0x8B66148 VA: 0x8B66148
	public static ulong Max(ulong val1, ulong val2) { }

	// RVA: 0x8B66154 Offset: 0x8B66154 VA: 0x8B66154
	public static double Min(double val1, double val2) { }

	[NonVersionable]
	// RVA: 0x8B66170 Offset: 0x8B66170 VA: 0x8B66170
	public static int Min(int val1, int val2) { }

	[NonVersionable]
	// RVA: 0x8B6617C Offset: 0x8B6617C VA: 0x8B6617C
	public static long Min(long val1, long val2) { }

	// RVA: 0x8B66188 Offset: 0x8B66188 VA: 0x8B66188
	public static float Min(float val1, float val2) { }

	[CLSCompliant(false)]
	[NonVersionable]
	// RVA: 0x8B661A4 Offset: 0x8B661A4 VA: 0x8B661A4
	public static uint Min(uint val1, uint val2) { }

	[NonVersionable]
	[CLSCompliant(false)]
	// RVA: 0x8B661B0 Offset: 0x8B661B0 VA: 0x8B661B0
	public static ulong Min(ulong val1, ulong val2) { }

	// RVA: 0x8B661BC Offset: 0x8B661BC VA: 0x8B661BC
	public static double Round(double a) { }

	// RVA: 0x8B66260 Offset: 0x8B66260 VA: 0x8B66260
	public static double Round(double value, int digits) { }

	// RVA: 0x8B665BC Offset: 0x8B665BC VA: 0x8B665BC
	public static double Round(double value, MidpointRounding mode) { }

	// RVA: 0x8B662D4 Offset: 0x8B662D4 VA: 0x8B662D4
	public static double Round(double value, int digits, MidpointRounding mode) { }

	// RVA: 0x8B66634 Offset: 0x8B66634 VA: 0x8B66634
	public static int Sign(double value) { }

	// RVA: 0x8B666B4 Offset: 0x8B666B4 VA: 0x8B666B4
	public static int Sign(long value) { }

	// RVA: 0x8B666C8 Offset: 0x8B666C8 VA: 0x8B666C8
	public static int Sign(float value) { }

	// RVA: 0x8B66748 Offset: 0x8B66748 VA: 0x8B66748
	public static double Truncate(double d) { }

	// RVA: -1 Offset: -1
	private static void ThrowMinMaxException<T>(T min, T max) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7965FB0 Offset: 0x7965FB0 VA: 0x7965FB0
	|-Math.ThrowMinMaxException<int>
	|
	|-RVA: 0x796605C Offset: 0x796605C VA: 0x796605C
	|-Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8B667C0 Offset: 0x8B667C0 VA: 0x8B667C0
	public static double Abs(double value) { }

	// RVA: 0x8B667C8 Offset: 0x8B667C8 VA: 0x8B667C8
	public static float Abs(float value) { }

	// RVA: 0x8B667D0 Offset: 0x8B667D0 VA: 0x8B667D0
	public static double Acos(double d) { }

	// RVA: 0x8B667D4 Offset: 0x8B667D4 VA: 0x8B667D4
	public static double Asin(double d) { }

	// RVA: 0x8B667D8 Offset: 0x8B667D8 VA: 0x8B667D8
	public static double Atan(double d) { }

	// RVA: 0x8B667DC Offset: 0x8B667DC VA: 0x8B667DC
	public static double Atan2(double y, double x) { }

	// RVA: 0x8B667E0 Offset: 0x8B667E0 VA: 0x8B667E0
	public static double Ceiling(double a) { }

	// RVA: 0x8B667E8 Offset: 0x8B667E8 VA: 0x8B667E8
	public static double Cos(double d) { }

	// RVA: 0x8B667EC Offset: 0x8B667EC VA: 0x8B667EC
	public static double Exp(double d) { }

	// RVA: 0x8B667F0 Offset: 0x8B667F0 VA: 0x8B667F0
	public static double Floor(double d) { }

	// RVA: 0x8B667F8 Offset: 0x8B667F8 VA: 0x8B667F8
	public static double Log(double d) { }

	// RVA: 0x8B667FC Offset: 0x8B667FC VA: 0x8B667FC
	public static double Log10(double d) { }

	// RVA: 0x8B66800 Offset: 0x8B66800 VA: 0x8B66800
	public static double Pow(double x, double y) { }

	// RVA: 0x8B66804 Offset: 0x8B66804 VA: 0x8B66804
	public static double Sin(double a) { }

	// RVA: 0x8B66808 Offset: 0x8B66808 VA: 0x8B66808
	public static double Sqrt(double d) { }

	// RVA: 0x8B66810 Offset: 0x8B66810 VA: 0x8B66810
	public static double Tan(double a) { }

	// RVA: 0x8B66630 Offset: 0x8B66630 VA: 0x8B66630
	private static double ModF(double x, double* intptr) { }

	// RVA: 0x8B66814 Offset: 0x8B66814 VA: 0x8B66814
	private static void .cctor() { }
}
