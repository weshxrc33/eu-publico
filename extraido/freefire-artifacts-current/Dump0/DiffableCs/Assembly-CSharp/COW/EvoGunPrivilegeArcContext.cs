// Dll : Assembly-CSharp.dll
// Namespace: COW
public struct EvoGunPrivilegeArcContext // TypeDefIndex: 16659
{

	// Fields
	public Transform PanelTrans; // 0x0
	public float ClipBottom; // 0x8
	public float ClipTop; // 0xC
	public AnimationCurve Curve; // 0x10
	public float Amplitude; // 0x18
	public float FadeBand; // 0x1C
	public float MinAlpha; // 0x20
	public float TopWeight; // 0x24
	public float BottomWeight; // 0x28

	// Methods

	// RVA: 0x1E9B4D0 Offset: 0x1E9B4D0 VA: 0x1E9B4D0
	public float EvaluateT(Vector3 worldPosition) { }

	// RVA: 0x1E9B5A8 Offset: 0x1E9B5A8 VA: 0x1E9B5A8
	public float EvaluateArcX(float t) { }

	// RVA: 0x1E9B758 Offset: 0x1E9B758 VA: 0x1E9B758
	public float EvaluateFade(float t) { }
}
