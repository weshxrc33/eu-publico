// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
public static class Damper // TypeDefIndex: 1515
{

	// Fields
	private const float Epsilon = 0.0001;
	public const float kNegligibleResidual = 0.01;
	private const float kLogNegligibleResidual = -4.6051702;

	// Methods

	// RVA: 0x20EE728 Offset: 0x20EE728 VA: 0x20EE728
	public static float Damp(float initial, float dampTime, float deltaTime) { }

	// RVA: 0x20EE878 Offset: 0x20EE878 VA: 0x20EE878
	public static Vector3 Damp(Vector3 initial, Vector3 dampTime, float deltaTime) { }

	// RVA: 0x20FFB20 Offset: 0x20FFB20 VA: 0x20FFB20
	public static Vector3 Damp(Vector3 initial, float dampTime, float deltaTime) { }
}
