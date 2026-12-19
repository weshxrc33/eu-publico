// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RGBCurve : ScriptableObject // TypeDefIndex: 206
{

	// Fields
	public AnimationCurve R; // 0x18
	public AnimationCurve G; // 0x20
	public AnimationCurve B; // 0x28

	// Properties
	public float length { get; }

	// Methods

	// RVA: 0x155BA88 Offset: 0x155BA88 VA: 0x155BA88
	public static float MaxTime(AnimationCurve curve) { }

	// RVA: 0x155B4AC Offset: 0x155B4AC VA: 0x155B4AC
	public float get_length() { }

	// RVA: 0x155B884 Offset: 0x155B884 VA: 0x155B884
	public Vector3 Eval(float t) { }

	// RVA: 0x155BB0C Offset: 0x155BB0C VA: 0x155BB0C
	public void .ctor() { }
}
