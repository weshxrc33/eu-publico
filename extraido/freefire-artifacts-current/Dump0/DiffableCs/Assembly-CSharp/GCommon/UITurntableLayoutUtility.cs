// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class UITurntableLayoutUtility // TypeDefIndex: 39421
{

	// Methods

	// RVA: 0x7303200 Offset: 0x7303200 VA: 0x7303200
	public static float EvaluateAngleDegrees(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x73033A4 Offset: 0x73033A4 VA: 0x73033A4
	public static float EvaluateDistributionArc(UITurntableLayoutSettings settings, float phase, float period = 0) { }

	// RVA: 0x7303760 Offset: 0x7303760 VA: 0x7303760
	private static float EvaluateDistributionSlot(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7303854 Offset: 0x7303854 VA: 0x7303854
	private static bool TryEvaluateDistributionValue(UITurntableLayoutSettings settings, List<float> values, float phase, float period, out float value) { }

	// RVA: 0x72FF028 Offset: 0x72FF028 VA: 0x72FF028
	public static float GetCenteredRingPosition(UITurntableLayoutSettings settings, float period) { }

	// RVA: 0x72FF168 Offset: 0x72FF168 VA: 0x72FF168
	public static float GetDetailRingPosition(UITurntableLayoutSettings settings, float period) { }

	// RVA: 0x7303DD8 Offset: 0x7303DD8 VA: 0x7303DD8
	public static float GetFrontAngleDegrees(UITurntableLayoutSettings settings) { }

	// RVA: 0x72FFB88 Offset: 0x72FFB88 VA: 0x72FFB88
	public static float EvaluateAngleFromFront(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7303D14 Offset: 0x7303D14 VA: 0x7303D14
	public static float SlotToRingPosition(UITurntableLayoutSettings settings, float slot, float period) { }

	// RVA: 0x7303B04 Offset: 0x7303B04 VA: 0x7303B04
	public static float ArcToRingPosition(UITurntableLayoutSettings settings, float arc, float period) { }

	// RVA: 0x7303E88 Offset: 0x7303E88 VA: 0x7303E88
	private static void EnsureArcLengths(UITurntableLayoutSettings settings) { }

	// RVA: 0x7304088 Offset: 0x7304088 VA: 0x7304088
	public static float GetArcLength(UITurntableLayoutSettings settings) { }

	// RVA: 0x73035DC Offset: 0x73035DC VA: 0x73035DC
	public static float ArcFractionToAngle(UITurntableLayoutSettings settings, float fraction) { }

	// RVA: 0x73040D4 Offset: 0x73040D4 VA: 0x73040D4
	public static float AngleToArcFraction(UITurntableLayoutSettings settings, float angle) { }

	// RVA: 0x7304280 Offset: 0x7304280 VA: 0x7304280
	public static float PositionToArcFraction(UITurntableLayoutSettings settings, Vector3 position) { }

	// RVA: 0x7301E28 Offset: 0x7301E28 VA: 0x7301E28
	public static Vector3 EvaluatePosition(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7304398 Offset: 0x7304398 VA: 0x7304398
	public static Vector3 EvaluatePositionAtAngle(UITurntableLayoutSettings settings, float angleDegrees) { }

	// RVA: 0x7301FC8 Offset: 0x7301FC8 VA: 0x7301FC8
	public static Quaternion EvaluateRotation(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7301E4C Offset: 0x7301E4C VA: 0x7301E4C
	public static float EvaluateScale(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x72FFC20 Offset: 0x72FFC20 VA: 0x72FFC20
	public static float EvaluateAlpha(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x73046CC Offset: 0x73046CC VA: 0x73046CC
	public static float EvaluateHiddenArcMask(UITurntableLayoutSettings settings, float angle) { }

	// RVA: 0x7304514 Offset: 0x7304514 VA: 0x7304514
	public static float EvaluateBaseAlpha(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7302164 Offset: 0x7302164 VA: 0x7302164
	public static float EvaluateBrightness(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x7304468 Offset: 0x7304468 VA: 0x7304468
	private static float DepthT(UITurntableLayoutSettings settings, float phase, float period) { }

	// RVA: 0x72FBC5C Offset: 0x72FBC5C VA: 0x72FBC5C
	public static void ValidateSettings(UITurntableLayoutSettings settings) { }
}
