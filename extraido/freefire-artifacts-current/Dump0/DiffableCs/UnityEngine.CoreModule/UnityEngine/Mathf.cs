// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Math/ColorSpaceConversion.h")]
[NativeHeader("Runtime/Utilities/BitUtility.h")]
[NativeHeader("Runtime/Math/FloatConversion.h")]
[Il2CppEagerStaticClassConstruction]
[NativeHeader("Runtime/Math/PerlinNoise.h")]
public struct Mathf // TypeDefIndex: 42374
{

	// Fields
	public static readonly float Epsilon; // 0x0

	// Methods

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D7A29C Offset: 0x8D7A29C VA: 0x8D7A29C
	public static bool IsPowerOfTwo(int value) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D90964 Offset: 0x8D90964 VA: 0x8D90964
	public static int NextPowerOfTwo(int value) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D8866C Offset: 0x8D8866C VA: 0x8D8866C
	public static float GammaToLinearSpace(float value) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D909B4 Offset: 0x8D909B4 VA: 0x8D909B4
	public static Color CorrelatedColorTemperatureToRGB(float kelvin) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D90A7C Offset: 0x8D90A7C VA: 0x8D90A7C
	public static ushort FloatToHalf(float val) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8D90AD0 Offset: 0x8D90AD0 VA: 0x8D90AD0
	public static float HalfToFloat(ushort val) { }

	[FreeFunction("PerlinNoise::NoiseNormalized", IsThreadSafe = true)]
	// RVA: 0x8D90B20 Offset: 0x8D90B20 VA: 0x8D90B20
	public static float PerlinNoise(float x, float y) { }

	// RVA: 0x8D90B7C Offset: 0x8D90B7C VA: 0x8D90B7C
	public static float Sin(float f) { }

	// RVA: 0x8D90BE4 Offset: 0x8D90BE4 VA: 0x8D90BE4
	public static float Cos(float f) { }

	// RVA: 0x8D90C4C Offset: 0x8D90C4C VA: 0x8D90C4C
	public static float Tan(float f) { }

	// RVA: 0x8D90CB4 Offset: 0x8D90CB4 VA: 0x8D90CB4
	public static float Asin(float f) { }

	// RVA: 0x8D90D1C Offset: 0x8D90D1C VA: 0x8D90D1C
	public static float Acos(float f) { }

	// RVA: 0x8D90D84 Offset: 0x8D90D84 VA: 0x8D90D84
	public static float Atan(float f) { }

	// RVA: 0x8D90DEC Offset: 0x8D90DEC VA: 0x8D90DEC
	public static float Atan2(float y, float x) { }

	// RVA: 0x8D90E5C Offset: 0x8D90E5C VA: 0x8D90E5C
	public static float Sqrt(float f) { }

	// RVA: 0x8D90EDC Offset: 0x8D90EDC VA: 0x8D90EDC
	public static float Abs(float f) { }

	// RVA: 0x8D90F5C Offset: 0x8D90F5C VA: 0x8D90F5C
	public static int Abs(int value) { }

	// RVA: 0x8D90FE4 Offset: 0x8D90FE4 VA: 0x8D90FE4
	public static float Min(float a, float b) { }

	// RVA: 0x8D90FF0 Offset: 0x8D90FF0 VA: 0x8D90FF0
	public static float Min(float[] values) { }

	// RVA: 0x8D91048 Offset: 0x8D91048 VA: 0x8D91048
	public static int Min(int a, int b) { }

	// RVA: 0x8D91054 Offset: 0x8D91054 VA: 0x8D91054
	public static int Min(int[] values) { }

	// RVA: 0x8D91110 Offset: 0x8D91110 VA: 0x8D91110
	public static float Max(float a, float b) { }

	// RVA: 0x8D9111C Offset: 0x8D9111C VA: 0x8D9111C
	public static float Max(float[] values) { }

	// RVA: 0x8D91174 Offset: 0x8D91174 VA: 0x8D91174
	public static int Max(int a, int b) { }

	// RVA: 0x8D91180 Offset: 0x8D91180 VA: 0x8D91180
	public static int Max(int[] values) { }

	// RVA: 0x8D9123C Offset: 0x8D9123C VA: 0x8D9123C
	public static float Pow(float f, float p) { }

	// RVA: 0x8D912B0 Offset: 0x8D912B0 VA: 0x8D912B0
	public static float Exp(float power) { }

	// RVA: 0x8D91318 Offset: 0x8D91318 VA: 0x8D91318
	public static float Log(float f, float p) { }

	// RVA: 0x8D9138C Offset: 0x8D9138C VA: 0x8D9138C
	public static float Log(float f) { }

	// RVA: 0x8D913F4 Offset: 0x8D913F4 VA: 0x8D913F4
	public static float Log10(float f) { }

	// RVA: 0x8D9145C Offset: 0x8D9145C VA: 0x8D9145C
	public static float Ceil(float f) { }

	// RVA: 0x8D914DC Offset: 0x8D914DC VA: 0x8D914DC
	public static float Floor(float f) { }

	// RVA: 0x8D9155C Offset: 0x8D9155C VA: 0x8D9155C
	public static float Round(float f) { }

	// RVA: 0x8D91680 Offset: 0x8D91680 VA: 0x8D91680
	public static int CeilToInt(float f) { }

	// RVA: 0x8D916F8 Offset: 0x8D916F8 VA: 0x8D916F8
	public static int FloorToInt(float f) { }

	// RVA: 0x8D91770 Offset: 0x8D91770 VA: 0x8D91770
	public static int RoundToInt(float f) { }

	// RVA: 0x8D91880 Offset: 0x8D91880 VA: 0x8D91880
	public static float Sign(float f) { }

	// RVA: 0x8D91894 Offset: 0x8D91894 VA: 0x8D91894
	public static float Clamp(float value, float min, float max) { }

	// RVA: 0x8D918A8 Offset: 0x8D918A8 VA: 0x8D918A8
	public static int Clamp(int value, int min, int max) { }

	// RVA: 0x8D918BC Offset: 0x8D918BC VA: 0x8D918BC
	public static float Clamp01(float value) { }

	// RVA: 0x8D918D8 Offset: 0x8D918D8 VA: 0x8D918D8
	public static float Lerp(float a, float b, float t) { }

	// RVA: 0x8D91900 Offset: 0x8D91900 VA: 0x8D91900
	public static float LerpUnclamped(float a, float b, float t) { }

	// RVA: 0x8D91910 Offset: 0x8D91910 VA: 0x8D91910
	public static float LerpAngle(float a, float b, float t) { }

	// RVA: 0x8D9197C Offset: 0x8D9197C VA: 0x8D9197C
	public static float MoveTowards(float current, float target, float maxDelta) { }

	// RVA: 0x8D919A0 Offset: 0x8D919A0 VA: 0x8D919A0
	public static float MoveTowardsAngle(float current, float target, float maxDelta) { }

	// RVA: 0x8D91A24 Offset: 0x8D91A24 VA: 0x8D91A24
	public static float SmoothStep(float from, float to, float t) { }

	// RVA: 0x8D91A6C Offset: 0x8D91A6C VA: 0x8D91A6C
	public static bool Approximately(float a, float b) { }

	[ExcludeFromDocs]
	// RVA: 0x8D91B04 Offset: 0x8D91B04 VA: 0x8D91B04
	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime) { }

	// RVA: 0x8D91C24 Offset: 0x8D91C24 VA: 0x8D91C24
	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	// RVA: 0x8D91D04 Offset: 0x8D91D04 VA: 0x8D91D04
	public static float Repeat(float t, float length) { }

	// RVA: 0x8D91D2C Offset: 0x8D91D2C VA: 0x8D91D2C
	public static float InverseLerp(float a, float b, float value) { }

	// RVA: 0x8D91D64 Offset: 0x8D91D64 VA: 0x8D91D64
	public static float DeltaAngle(float current, float target) { }

	// RVA: 0x8D91DB4 Offset: 0x8D91DB4 VA: 0x8D91DB4
	private static void .cctor() { }

	// RVA: 0x8D90A18 Offset: 0x8D90A18 VA: 0x8D90A18
	private static void CorrelatedColorTemperatureToRGB_Injected(float kelvin, out Color ret) { }
}
