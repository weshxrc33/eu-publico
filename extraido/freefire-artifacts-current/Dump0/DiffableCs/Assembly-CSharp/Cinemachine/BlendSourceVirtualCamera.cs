// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public class BlendSourceVirtualCamera : ICinemachineCamera // TypeDefIndex: 1468
{

	// Fields
	[CompilerGenerated]
	private CinemachineBlend <Blend>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Priority>k__BackingField; // 0x18
	[CompilerGenerated]
	private Transform <LookAt>k__BackingField; // 0x20
	[CompilerGenerated]
	private Transform <Follow>k__BackingField; // 0x28
	[CompilerGenerated]
	private CameraState <State>k__BackingField; // 0x30

	// Properties
	public CinemachineBlend Blend { get; set; }
	public string Name { get; }
	public string Description { get; }
	public int Priority { get; set; }
	public Transform LookAt { get; set; }
	public Transform Follow { get; set; }
	public CameraState State { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public ICinemachineCamera ParentCamera { get; }

	// Methods

	// RVA: 0x20F4C60 Offset: 0x20F4C60 VA: 0x20F4C60
	public void .ctor(CinemachineBlend blend) { }

	[CompilerGenerated]
	// RVA: 0x20F4C94 Offset: 0x20F4C94 VA: 0x20F4C94
	public CinemachineBlend get_Blend() { }

	[CompilerGenerated]
	// RVA: 0x20F4C9C Offset: 0x20F4C9C VA: 0x20F4C9C
	public void set_Blend(CinemachineBlend value) { }

	// RVA: 0x20F4CA4 Offset: 0x20F4CA4 VA: 0x20F4CA4 Slot: 4
	public string get_Name() { }

	// RVA: 0x20F4CE8 Offset: 0x20F4CE8 VA: 0x20F4CE8 Slot: 5
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x20F4D44 Offset: 0x20F4D44 VA: 0x20F4D44 Slot: 6
	public int get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x20F4D4C Offset: 0x20F4D4C VA: 0x20F4D4C Slot: 7
	public void set_Priority(int value) { }

	[CompilerGenerated]
	// RVA: 0x20F4D54 Offset: 0x20F4D54 VA: 0x20F4D54 Slot: 8
	public Transform get_LookAt() { }

	[CompilerGenerated]
	// RVA: 0x20F4D5C Offset: 0x20F4D5C VA: 0x20F4D5C Slot: 9
	public void set_LookAt(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x20F4D64 Offset: 0x20F4D64 VA: 0x20F4D64 Slot: 10
	public Transform get_Follow() { }

	[CompilerGenerated]
	// RVA: 0x20F4D6C Offset: 0x20F4D6C VA: 0x20F4D6C Slot: 11
	public void set_Follow(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x20F4D74 Offset: 0x20F4D74 VA: 0x20F4D74 Slot: 12
	public CameraState get_State() { }

	[CompilerGenerated]
	// RVA: 0x20F4DA8 Offset: 0x20F4DA8 VA: 0x20F4DA8
	private void set_State(CameraState value) { }

	// RVA: 0x20F4DD8 Offset: 0x20F4DD8 VA: 0x20F4DD8 Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x20F4DE0 Offset: 0x20F4DE0 VA: 0x20F4DE0 Slot: 14
	public bool get_IsValid() { }

	// RVA: 0x20F4DF0 Offset: 0x20F4DF0 VA: 0x20F4DF0 Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x20F4DF8 Offset: 0x20F4DF8 VA: 0x20F4DF8 Slot: 16
	public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	// RVA: 0x20F4E2C Offset: 0x20F4E2C VA: 0x20F4E2C Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4EAC Offset: 0x20F4EAC VA: 0x20F4EAC Slot: 18
	public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4EB0 Offset: 0x20F4EB0 VA: 0x20F4EB0 Slot: 19
	public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4EB4 Offset: 0x20F4EB4 VA: 0x20F4EB4 Slot: 20
	public void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }
}
