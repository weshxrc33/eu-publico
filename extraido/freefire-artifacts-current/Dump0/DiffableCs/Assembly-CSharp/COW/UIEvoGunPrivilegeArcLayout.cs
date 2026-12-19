// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunPrivilegeArcLayout : MonoBehaviour // TypeDefIndex: 16660
{

	// Fields
	public float ArcAmplitude; // 0x20
	public AnimationCurve ArcCurve; // 0x28
	public float FadeBand; // 0x30
	public float MinAlpha; // 0x34
	public float FadeSuppressRange; // 0x38
	public int RailSegmentCount; // 0x3C
	[Min(1)]
	public int PrivilegeItemStep; // 0x40
	[Min(0)]
	public int LevelSpacing; // 0x44

	// Methods

	// RVA: 0x1E9B87C Offset: 0x1E9B87C VA: 0x1E9B87C
	public AnimationCurve GetArcCurve() { }

	// RVA: 0x1E9B90C Offset: 0x1E9B90C VA: 0x1E9B90C
	private static AnimationCurve CreateDefaultArcCurve() { }

	// RVA: 0x1E9BB74 Offset: 0x1E9BB74 VA: 0x1E9BB74
	public void .ctor() { }
}
