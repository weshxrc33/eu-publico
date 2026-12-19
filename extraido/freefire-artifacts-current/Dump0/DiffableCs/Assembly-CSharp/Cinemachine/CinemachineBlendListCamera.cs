// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[AddComponentMenu("Cinemachine/CinemachineBlendListCamera")]
[DisallowMultipleComponent]
[DocumentationSorting]
[ExecuteAlways()]
public class CinemachineBlendListCamera : CinemachineVirtualCameraBase // TypeDefIndex: 1428
{

	// Fields
	[Tooltip("Default object for the camera children to look at (the aim target), if not specified in a child camera.  May be empty if all of the children define targets of their own.")]
	[NoSaveDuringPlay]
	public Transform m_LookAt; // 0x80
	[NoSaveDuringPlay]
	[Tooltip("Default object for the camera children wants to move with (the body target), if not specified in a child camera.  May be empty if all of the children define targets of their own.")]
	public Transform m_Follow; // 0x88
	[Tooltip("When enabled, the current child camera and blend will be indicated in the game window, for debugging")]
	public bool m_ShowDebugText; // 0x90
	[Tooltip("When enabled, the child vcams will cycle indefinitely instead of just stopping at the last one")]
	public bool m_Loop; // 0x91
	[NoSaveDuringPlay]
	[SerializeField]
	[HideInInspector]
	public CinemachineVirtualCameraBase[] m_ChildCameras; // 0x98
	[Tooltip("The set of instructions for enabling child cameras.")]
	public CinemachineBlendListCamera.Instruction[] m_Instructions; // 0xA0
	[CompilerGenerated]
	private ICinemachineCamera <LiveChild>k__BackingField; // 0xA8
	[CompilerGenerated]
	private ICinemachineCamera <TransitioningFrom>k__BackingField; // 0xB0
	private CameraState m_State; // 0xB8
	private float mActivationTime; // 0x178
	private int mCurrentInstruction; // 0x17C
	private CinemachineBlend mActiveBlend; // 0x180

	// Properties
	public override string Description { get; }
	public ICinemachineCamera LiveChild { get; set; }
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	private ICinemachineCamera TransitioningFrom { get; set; }
	public CinemachineVirtualCameraBase[] ChildCameras { get; }
	public bool IsBlending { get; }

	// Methods

	// RVA: 0x1FF8F10 Offset: 0x1FF8F10 VA: 0x1FF8F10 Slot: 23
	public override string get_Description() { }

	[CompilerGenerated]
	// RVA: 0x1FF90A0 Offset: 0x1FF90A0 VA: 0x1FF90A0
	public void set_LiveChild(ICinemachineCamera value) { }

	[CompilerGenerated]
	// RVA: 0x1FF90A8 Offset: 0x1FF90A8 VA: 0x1FF90A8
	public ICinemachineCamera get_LiveChild() { }

	// RVA: 0x1FF90B0 Offset: 0x1FF90B0 VA: 0x1FF90B0 Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	// RVA: 0x1FF90D4 Offset: 0x1FF90D4 VA: 0x1FF90D4 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x1FF9118 Offset: 0x1FF9118 VA: 0x1FF9118 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x1FF9124 Offset: 0x1FF9124 VA: 0x1FF9124 Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x1FF912C Offset: 0x1FF912C VA: 0x1FF912C Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x1FF9138 Offset: 0x1FF9138 VA: 0x1FF9138 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x1FF9140 Offset: 0x1FF9140 VA: 0x1FF9140 Slot: 38
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1FF94CC Offset: 0x1FF94CC VA: 0x1FF94CC Slot: 31
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	[CompilerGenerated]
	// RVA: 0x1FF957C Offset: 0x1FF957C VA: 0x1FF957C
	private ICinemachineCamera get_TransitioningFrom() { }

	[CompilerGenerated]
	// RVA: 0x1FF9584 Offset: 0x1FF9584 VA: 0x1FF9584
	private void set_TransitioningFrom(ICinemachineCamera value) { }

	// RVA: 0x1FF958C Offset: 0x1FF958C VA: 0x1FF958C Slot: 30
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1FF9B84 Offset: 0x1FF9B84 VA: 0x1FF9B84 Slot: 35
	protected override void OnEnable() { }

	// RVA: 0x1FF9D9C Offset: 0x1FF9D9C VA: 0x1FF9D9C Slot: 36
	protected override void OnDisable() { }

	// RVA: 0x1FF9EBC Offset: 0x1FF9EBC VA: 0x1FF9EBC
	private void OnGuiHandler() { }

	// RVA: 0x1FFA060 Offset: 0x1FFA060 VA: 0x1FFA060
	public CinemachineVirtualCameraBase[] get_ChildCameras() { }

	// RVA: 0x1FFA084 Offset: 0x1FFA084 VA: 0x1FFA084
	public bool get_IsBlending() { }

	// RVA: 0x1FF9D68 Offset: 0x1FF9D68 VA: 0x1FF9D68
	private void InvalidateListOfChildren() { }

	// RVA: 0x1FF920C Offset: 0x1FF920C VA: 0x1FF920C
	private void UpdateListOfChildren() { }

	// RVA: 0x1FFA094 Offset: 0x1FFA094 VA: 0x1FFA094
	public void ValidateInstructions() { }

	// RVA: 0x1FF9A44 Offset: 0x1FF9A44 VA: 0x1FF9A44
	private void AdvanceCurrentInstruction(float deltaTime) { }

	// RVA: 0x1FFA270 Offset: 0x1FFA270 VA: 0x1FFA270
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Instruction // TypeDefIndex: 1427
{

	// Fields
	[Tooltip("The virtual camera to activate when this instruction becomes active")]
	public CinemachineVirtualCameraBase m_VirtualCamera; // 0x10
	[Tooltip("How long to wait (in seconds) before activating the next virtual camera in the list (if any)")]
	public float m_Hold; // 0x18
	[CinemachineBlendDefinitionProperty]
	[Tooltip("How to blend to the next virtual camera in the list (if any)")]
	public CinemachineBlendDefinition m_Blend; // 0x20

	// Methods

	// RVA: 0x1FFA340 Offset: 0x1FFA340 VA: 0x1FFA340
	public void .ctor() { }
}
