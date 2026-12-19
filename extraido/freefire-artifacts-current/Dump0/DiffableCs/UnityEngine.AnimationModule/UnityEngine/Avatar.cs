// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Modules/Animation/Avatar.h")]
public class Avatar : Object // TypeDefIndex: 43816
{

	// Properties
	public bool isValid { get; }
	public bool isHuman { get; }
	public HumanDescription humanDescription { get; }

	// Methods

	// RVA: 0x8D25B38 Offset: 0x8D25B38 VA: 0x8D25B38
	private void .ctor() { }

	[NativeMethod("IsValid")]
	// RVA: 0x8D22C24 Offset: 0x8D22C24 VA: 0x8D22C24
	public bool get_isValid() { }

	[NativeMethod("IsHuman")]
	// RVA: 0x8D22C74 Offset: 0x8D22C74 VA: 0x8D22C74
	public bool get_isHuman() { }

	// RVA: 0x8D25BC0 Offset: 0x8D25BC0 VA: 0x8D25BC0
	public HumanDescription get_humanDescription() { }

	// RVA: 0x8D25CA0 Offset: 0x8D25CA0 VA: 0x8D25CA0
	internal void SetMuscleMinMax(int muscleId, float min, float max) { }

	// RVA: 0x8D25D20 Offset: 0x8D25D20 VA: 0x8D25D20
	internal void SetParameter(int parameterId, float value) { }

	// RVA: 0x8D25D98 Offset: 0x8D25D98 VA: 0x8D25D98
	internal float GetAxisLength(int humanId) { }

	// RVA: 0x8D25EA8 Offset: 0x8D25EA8 VA: 0x8D25EA8
	internal Quaternion GetPreRotation(int humanId) { }

	// RVA: 0x8D25FB0 Offset: 0x8D25FB0 VA: 0x8D25FB0
	internal Quaternion GetPostRotation(int humanId) { }

	// RVA: 0x8D260B8 Offset: 0x8D260B8 VA: 0x8D260B8
	internal Quaternion GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q) { }

	// RVA: 0x8D26230 Offset: 0x8D26230 VA: 0x8D26230
	internal Quaternion GetZYRoll(int humanId, Vector3 uvw) { }

	// RVA: 0x8D2636C Offset: 0x8D2636C VA: 0x8D2636C
	internal Vector3 GetLimitSign(int humanId) { }

	[NativeMethod("GetAxisLength")]
	// RVA: 0x8D25E44 Offset: 0x8D25E44 VA: 0x8D25E44
	internal float Internal_GetAxisLength(int humanId) { }

	[NativeMethod("GetPreRotation")]
	// RVA: 0x8D25F40 Offset: 0x8D25F40 VA: 0x8D25F40
	internal Quaternion Internal_GetPreRotation(int humanId) { }

	[NativeMethod("GetPostRotation")]
	// RVA: 0x8D26048 Offset: 0x8D26048 VA: 0x8D26048
	internal Quaternion Internal_GetPostRotation(int humanId) { }

	[NativeMethod("GetZYPostQ")]
	// RVA: 0x8D261A8 Offset: 0x8D261A8 VA: 0x8D261A8
	internal Quaternion Internal_GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q) { }

	[NativeMethod("GetZYRoll")]
	// RVA: 0x8D262F0 Offset: 0x8D262F0 VA: 0x8D262F0
	internal Quaternion Internal_GetZYRoll(int humanId, Vector3 uvw) { }

	[NativeMethod("GetLimitSign")]
	// RVA: 0x8D26408 Offset: 0x8D26408 VA: 0x8D26408
	internal Vector3 Internal_GetLimitSign(int humanId) { }

	// RVA: 0x8D25C3C Offset: 0x8D25C3C VA: 0x8D25C3C
	private void get_humanDescription_Injected(out HumanDescription ret) { }

	// RVA: 0x8D2647C Offset: 0x8D2647C VA: 0x8D2647C
	private void Internal_GetPreRotation_Injected(int humanId, out Quaternion ret) { }

	// RVA: 0x8D264E8 Offset: 0x8D264E8 VA: 0x8D264E8
	private void Internal_GetPostRotation_Injected(int humanId, out Quaternion ret) { }

	// RVA: 0x8D26554 Offset: 0x8D26554 VA: 0x8D26554
	private void Internal_GetZYPostQ_Injected(int humanId, ref Quaternion parentQ, ref Quaternion q, out Quaternion ret) { }

	// RVA: 0x8D265DC Offset: 0x8D265DC VA: 0x8D265DC
	private void Internal_GetZYRoll_Injected(int humanId, ref Vector3 uvw, out Quaternion ret) { }

	// RVA: 0x8D2665C Offset: 0x8D2665C VA: 0x8D2665C
	private void Internal_GetLimitSign_Injected(int humanId, out Vector3 ret) { }
}
