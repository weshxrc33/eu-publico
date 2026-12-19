// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
internal class StaticPointVirtualCamera : ICinemachineCamera // TypeDefIndex: 1467
{

	// Fields
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Priority>k__BackingField; // 0x18
	[CompilerGenerated]
	private Transform <LookAt>k__BackingField; // 0x20
	[CompilerGenerated]
	private Transform <Follow>k__BackingField; // 0x28
	[CompilerGenerated]
	private CameraState <State>k__BackingField; // 0x30

	// Properties
	public string Name { get; set; }
	public string Description { get; }
	public int Priority { get; set; }
	public Transform LookAt { get; set; }
	public Transform Follow { get; set; }
	public CameraState State { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public ICinemachineCamera ParentCamera { get; }

	// Methods

	// RVA: 0x20F4AEC Offset: 0x20F4AEC VA: 0x20F4AEC
	public void .ctor(CameraState state, string name) { }

	[CompilerGenerated]
	// RVA: 0x20F4B48 Offset: 0x20F4B48 VA: 0x20F4B48 Slot: 4
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x20F4B50 Offset: 0x20F4B50 VA: 0x20F4B50
	private void set_Name(string value) { }

	// RVA: 0x20F4B58 Offset: 0x20F4B58 VA: 0x20F4B58 Slot: 5
	public string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x20F4B9C Offset: 0x20F4B9C VA: 0x20F4B9C Slot: 6
	public int get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x20F4BA4 Offset: 0x20F4BA4 VA: 0x20F4BA4 Slot: 7
	public void set_Priority(int value) { }

	[CompilerGenerated]
	// RVA: 0x20F4BAC Offset: 0x20F4BAC VA: 0x20F4BAC Slot: 8
	public Transform get_LookAt() { }

	[CompilerGenerated]
	// RVA: 0x20F4BB4 Offset: 0x20F4BB4 VA: 0x20F4BB4 Slot: 9
	public void set_LookAt(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x20F4BBC Offset: 0x20F4BBC VA: 0x20F4BBC Slot: 10
	public Transform get_Follow() { }

	[CompilerGenerated]
	// RVA: 0x20F4BC4 Offset: 0x20F4BC4 VA: 0x20F4BC4 Slot: 11
	public void set_Follow(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x20F4BCC Offset: 0x20F4BCC VA: 0x20F4BCC Slot: 12
	public CameraState get_State() { }

	[CompilerGenerated]
	// RVA: 0x20F4C00 Offset: 0x20F4C00 VA: 0x20F4C00
	private void set_State(CameraState value) { }

	// RVA: 0x20F4C30 Offset: 0x20F4C30 VA: 0x20F4C30 Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x20F4C38 Offset: 0x20F4C38 VA: 0x20F4C38 Slot: 14
	public bool get_IsValid() { }

	// RVA: 0x20F4C40 Offset: 0x20F4C40 VA: 0x20F4C40 Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x20F4C48 Offset: 0x20F4C48 VA: 0x20F4C48 Slot: 16
	public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	// RVA: 0x20F4C50 Offset: 0x20F4C50 VA: 0x20F4C50 Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4C54 Offset: 0x20F4C54 VA: 0x20F4C54 Slot: 18
	public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4C58 Offset: 0x20F4C58 VA: 0x20F4C58 Slot: 19
	public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F4C5C Offset: 0x20F4C5C VA: 0x20F4C5C Slot: 20
	public void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }
}
