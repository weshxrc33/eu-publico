// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
[Extension]
public static class UnityQuaternionExtensions // TypeDefIndex: 1520
{

	// Methods

	// RVA: 0x20F260C Offset: 0x20F260C VA: 0x20F260C
	public static Quaternion SlerpWithReferenceUp(Quaternion qA, Quaternion qB, float t, Vector3 up) { }

	[Extension]
	// RVA: 0x2101698 Offset: 0x2101698 VA: 0x2101698
	public static Quaternion Normalized(Quaternion q) { }

	[Extension]
	// RVA: 0x20F2B10 Offset: 0x20F2B10 VA: 0x20F2B10
	public static Vector2 GetCameraRotationToTarget(Quaternion orient, Vector3 lookAtDir, Vector3 worldUp) { }

	[Extension]
	// RVA: 0x20F2F80 Offset: 0x20F2F80 VA: 0x20F2F80
	public static Quaternion ApplyCameraRotation(Quaternion orient, Vector2 rot, Vector3 worldUp) { }
}
