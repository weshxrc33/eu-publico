// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/Camera.h")]
internal class CameraRaycastHelper // TypeDefIndex: 44384
{

	// Methods

	[FreeFunction("CameraScripting::RaycastTry")]
	// RVA: 0x8DE9184 Offset: 0x8DE9184 VA: 0x8DE9184
	internal static GameObject RaycastTry(Camera cam, Ray ray, float distance, int layerMask) { }

	[FreeFunction("CameraScripting::RaycastTry2D")]
	// RVA: 0x8DE9284 Offset: 0x8DE9284 VA: 0x8DE9284
	internal static GameObject RaycastTry2D(Camera cam, Ray ray, float distance, int layerMask) { }

	// RVA: 0x8DE9204 Offset: 0x8DE9204 VA: 0x8DE9204
	private static GameObject RaycastTry_Injected(Camera cam, ref Ray ray, float distance, int layerMask) { }

	// RVA: 0x8DE9304 Offset: 0x8DE9304 VA: 0x8DE9304
	private static GameObject RaycastTry2D_Injected(Camera cam, ref Ray ray, float distance, int layerMask) { }
}
