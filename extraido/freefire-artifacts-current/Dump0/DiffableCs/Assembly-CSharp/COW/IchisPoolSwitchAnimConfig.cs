// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "IchisPoolSwitchAnimConfig", menuName = "ScriptableObjects/IchisPoolSwitchAnimConfig", order = 1)]
public class IchisPoolSwitchAnimConfig : ScriptableObject // TypeDefIndex: 17092
{

	// Fields
	[Tooltip("Anim Speed when curve y = 0")]
	public float SlowSpeed; // 0x18
	[Tooltip("Anim Speed when curve y = 1")]
	public float FastSpeed; // 0x1C
	[Tooltip("Anim Speed Curve: x = card trigger time (seconds), y = anim speed interpolation factor (0→Slow, 1→Fast, allow out of range)")]
	public AnimationCurve Curve; // 0x20

	// Methods

	// RVA: 0x209B7C8 Offset: 0x209B7C8 VA: 0x209B7C8
	public float EvaluateSpeed(float curveValue) { }

	// RVA: 0x209B848 Offset: 0x209B848 VA: 0x209B848
	public void .ctor() { }
}
