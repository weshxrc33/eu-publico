// Dll : Assembly-CSharp.dll
// Namespace: 
public static class HangWindManager // TypeDefIndex: 592
{

	// Fields
	private static bool _enable; // 0x0
	private static bool _init; // 0x1
	private static int _loopTime; // 0x4
	private static float timeOffset; // 0x8
	private static Vector3 _windMainDirection; // 0xC
	private static float _windMainPower; // 0x18
	private static Vector3 _windSecondaryDirection; // 0x1C
	private static float _windSecondaryPower; // 0x28
	private static Quaternion _windQua; // 0x2C
	private static CreateCurveConfig _windMainCurve; // 0x40
	private static CreateCurveConfig _windSecondaryCurve; // 0x48

	// Properties
	public static bool Enable { get; set; }
	public static Vector3 WindMainDirection { get; }
	public static float WindMainPower { get; }
	public static Vector3 WindSecondaryDirection { get; }
	public static float WindSecondaryPower { get; }
	public static CreateCurveConfig WindMainCurve { get; }
	public static CreateCurveConfig WindSecondaryCurve { get; }
	public static Quaternion WindQua { get; set; }

	// Methods

	// RVA: 0x54E50E4 Offset: 0x54E50E4 VA: 0x54E50E4
	public static bool get_Enable() { }

	// RVA: 0x54E5160 Offset: 0x54E5160 VA: 0x54E5160
	public static void set_Enable(bool value) { }

	// RVA: 0x54E5618 Offset: 0x54E5618 VA: 0x54E5618
	public static Vector3 get_WindMainDirection() { }

	// RVA: 0x54E569C Offset: 0x54E569C VA: 0x54E569C
	public static float get_WindMainPower() { }

	// RVA: 0x54E5718 Offset: 0x54E5718 VA: 0x54E5718
	public static Vector3 get_WindSecondaryDirection() { }

	// RVA: 0x54E579C Offset: 0x54E579C VA: 0x54E579C
	public static float get_WindSecondaryPower() { }

	// RVA: 0x54E5818 Offset: 0x54E5818 VA: 0x54E5818
	public static CreateCurveConfig get_WindMainCurve() { }

	// RVA: 0x54E5894 Offset: 0x54E5894 VA: 0x54E5894
	public static CreateCurveConfig get_WindSecondaryCurve() { }

	// RVA: 0x54E5910 Offset: 0x54E5910 VA: 0x54E5910
	public static Quaternion get_WindQua() { }

	// RVA: 0x54E5994 Offset: 0x54E5994 VA: 0x54E5994
	public static void set_WindQua(Quaternion value) { }

	// RVA: 0x54E523C Offset: 0x54E523C VA: 0x54E523C
	private static void Init() { }

	// RVA: 0x54E5A14 Offset: 0x54E5A14 VA: 0x54E5A14
	public static float GetDuration() { }

	// RVA: 0x54E5A98 Offset: 0x54E5A98 VA: 0x54E5A98
	private static void .cctor() { }
}
