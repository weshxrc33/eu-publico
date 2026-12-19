// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[SaveDuringPlay]
public abstract class CinemachineVirtualCameraBase : MonoBehaviour, ICinemachineCamera // TypeDefIndex: 1496
{

	// Fields
	[SerializeField]
	[NoSaveDuringPlay]
	[HideInInspector]
	public string[] m_ExcludedPropertiesInInspector; // 0x20
	[HideInInspector]
	[NoSaveDuringPlay]
	[SerializeField]
	public int[] m_LockStageInInspector; // 0x28
	private int m_ValidatingStreamVersion; // 0x30
	private bool m_OnValidateCalled; // 0x34
	[NoSaveDuringPlay]
	[HideInInspector]
	[SerializeField]
	private int m_StreamingVersion; // 0x38
	[NoSaveDuringPlay]
	[Tooltip("The priority will determine which camera becomes active based on the state of other cameras and this camera.  Higher numbers have greater priority.")]
	public int m_Priority; // 0x3C
	[Tooltip("When the virtual camera is not live, this is how often the virtual camera will be updated.  Set this to tune for performance. Most of the time Never is fine, unless the virtual camera is doing shot evaluation.")]
	public CinemachineVirtualCameraBase.StandbyUpdateMode m_StandbyUpdate; // 0x40
	private List<CinemachineExtension> mExtensions; // 0x48
	private bool m_previousStateIsValid; // 0x50
	private Transform m_previousLookAtTarget; // 0x58
	private Transform m_previousFollowTarget; // 0x60
	private bool mSlaveStatusUpdated; // 0x68
	private CinemachineVirtualCameraBase m_parentVcam; // 0x70
	private int m_QueuePriority; // 0x78

	// Properties
	public int ValidatingStreamVersion { get; set; }
	public string Name { get; }
	public virtual string Description { get; }
	public int Priority { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public abstract CameraState State { get; }
	public ICinemachineCamera ParentCamera { get; }
	public abstract Transform LookAt { get; set; }
	public abstract Transform Follow { get; set; }
	public bool PreviousStateIsValid { get; set; }

	// Methods

	// RVA: 0x20FA344 Offset: 0x20FA344 VA: 0x20FA344
	public int get_ValidatingStreamVersion() { }

	// RVA: 0x20FA3D4 Offset: 0x20FA3D4 VA: 0x20FA3D4
	private void set_ValidatingStreamVersion(int value) { }

	// RVA: 0x20FA3DC Offset: 0x20FA3DC VA: 0x20FA3DC Slot: 21
	public virtual void AddExtension(CinemachineExtension extension) { }

	// RVA: 0x20FA528 Offset: 0x20FA528 VA: 0x20FA528 Slot: 22
	public virtual void RemoveExtension(CinemachineExtension extension) { }

	// RVA: 0x20FA598 Offset: 0x20FA598 VA: 0x20FA598
	protected void InvokePostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState newState, float deltaTime) { }

	// RVA: 0x20FA808 Offset: 0x20FA808 VA: 0x20FA808 Slot: 4
	public string get_Name() { }

	// RVA: 0x20FA810 Offset: 0x20FA810 VA: 0x20FA810 Slot: 23
	public virtual string get_Description() { }

	// RVA: 0x20FA854 Offset: 0x20FA854 VA: 0x20FA854 Slot: 6
	public int get_Priority() { }

	// RVA: 0x20FA85C Offset: 0x20FA85C VA: 0x20FA85C Slot: 7
	public void set_Priority(int value) { }

	// RVA: 0x20FA864 Offset: 0x20FA864 VA: 0x20FA864
	protected void ApplyPositionBlendMethod(ref CameraState state, CinemachineVirtualCameraBase.BlendHint hint) { }

	// RVA: 0x20FA924 Offset: 0x20FA924 VA: 0x20FA924 Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x20FA9D0 Offset: 0x20FA9D0 VA: 0x20FA9D0 Slot: 14
	public bool get_IsValid() { }

	//  Slot: 24
	public abstract CameraState get_State();

	// RVA: 0x20F6544 Offset: 0x20F6544 VA: 0x20F6544 Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x20FAB40 Offset: 0x20FAB40 VA: 0x20FAB40 Slot: 25
	public virtual bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	//  Slot: 26
	public abstract Transform get_LookAt();

	//  Slot: 27
	public abstract void set_LookAt(Transform value);

	//  Slot: 28
	public abstract Transform get_Follow();

	//  Slot: 29
	public abstract void set_Follow(Transform value);

	// RVA: 0x20FAB48 Offset: 0x20FAB48 VA: 0x20FAB48
	public bool get_PreviousStateIsValid() { }

	// RVA: 0x20FACE4 Offset: 0x20FACE4 VA: 0x20FACE4
	public void set_PreviousStateIsValid(bool value) { }

	// RVA: 0x20FACEC Offset: 0x20FACEC VA: 0x20FACEC Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	//  Slot: 30
	public abstract void InternalUpdateCameraState(Vector3 worldUp, float deltaTime);

	// RVA: 0x20FAD9C Offset: 0x20FAD9C VA: 0x20FAD9C Slot: 31
	public virtual void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20FADD8 Offset: 0x20FADD8 VA: 0x20FADD8 Slot: 32
	protected virtual void OnDestroy() { }

	// RVA: 0x20FAE94 Offset: 0x20FAE94 VA: 0x20FAE94 Slot: 33
	protected virtual void Start() { }

	// RVA: 0x20FAE98 Offset: 0x20FAE98 VA: 0x20FAE98 Slot: 34
	protected virtual void OnValidate() { }

	// RVA: 0x20FAF14 Offset: 0x20FAF14 VA: 0x20FAF14 Slot: 35
	protected virtual void OnEnable() { }

	// RVA: 0x20FB2E0 Offset: 0x20FB2E0 VA: 0x20FB2E0 Slot: 36
	protected virtual void OnDisable() { }

	// RVA: 0x20FB370 Offset: 0x20FB370 VA: 0x20FB370 Slot: 37
	protected virtual void Update() { }

	// RVA: 0x20FAA40 Offset: 0x20FAA40 VA: 0x20FAA40
	private void UpdateSlaveStatus() { }

	// RVA: 0x20FB388 Offset: 0x20FB388 VA: 0x20FB388
	protected Transform ResolveLookAt(Transform localLookAt) { }

	// RVA: 0x20FB5A8 Offset: 0x20FB5A8 VA: 0x20FB5A8
	protected Transform ResolveFollow(Transform localFollow) { }

	// RVA: 0x20FB180 Offset: 0x20FB180 VA: 0x20FB180
	private void UpdateVcamPoolStatus() { }

	// RVA: 0x20FB7C8 Offset: 0x20FB7C8 VA: 0x20FB7C8
	public void MoveToTopOfPrioritySubqueue() { }

	// RVA: 0x20FB7CC Offset: 0x20FB7CC VA: 0x20FB7CC Slot: 38
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x20FB8B4 Offset: 0x20FB8B4 VA: 0x20FB8B4
	protected CinemachineBlend CreateBlend(ICinemachineCamera camA, ICinemachineCamera camB, CinemachineBlendDefinition blendDef, CinemachineBlend activeBlend) { }

	// RVA: 0x20FBAF0 Offset: 0x20FBAF0 VA: 0x20FBAF0
	protected CameraState PullStateFromVirtualCamera(Vector3 worldUp, ref LensSettings lens) { }

	// RVA: 0x20FBF54 Offset: 0x20FBF54 VA: 0x20FBF54
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum StandbyUpdateMode // TypeDefIndex: 1493
{

	// Fields
	public int value__; // 0x0
	public const CinemachineVirtualCameraBase.StandbyUpdateMode Never = 0;
	public const CinemachineVirtualCameraBase.StandbyUpdateMode Always = 1;
	public const CinemachineVirtualCameraBase.StandbyUpdateMode RoundRobin = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BlendHint // TypeDefIndex: 1494
{

	// Fields
	public int value__; // 0x0
	public const CinemachineVirtualCameraBase.BlendHint None = 0;
	public const CinemachineVirtualCameraBase.BlendHint SphericalPosition = 1;
	public const CinemachineVirtualCameraBase.BlendHint CylindricalPosition = 2;
	public const CinemachineVirtualCameraBase.BlendHint ScreenSpaceAimWhenTargetsDiffer = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public struct TransitionParams // TypeDefIndex: 1495
{

	// Fields
	[FormerlySerializedAs("m_PositionBlending")]
	[Tooltip("Hint for blending positions to and from this virtual camera")]
	public CinemachineVirtualCameraBase.BlendHint m_BlendHint; // 0x0
	[Tooltip("When this virtual camera goes Live, attempt to force the position to be the same as the current position of the Unity Camera")]
	public bool m_InheritPosition; // 0x4
	[Tooltip("This event fires when the virtual camera goes Live")]
	public CinemachineBrain.VcamActivatedEvent m_OnCameraLive; // 0x8
}
