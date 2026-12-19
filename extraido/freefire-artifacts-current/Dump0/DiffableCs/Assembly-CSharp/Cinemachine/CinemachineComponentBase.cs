// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
public abstract class CinemachineComponentBase : MonoBehaviour // TypeDefIndex: 1471
{

	// Fields
	protected const float Epsilon = 0.0001;
	private CinemachineVirtualCameraBase m_vcamOwner; // 0x20
	private Transform mCachedFollowTarget; // 0x28
	private CinemachineVirtualCameraBase mCachedFollowTargetVcam; // 0x30
	private CinemachineTargetGroup mCachedFollowTargetGroup; // 0x38
	private Transform mCachedLookAtTarget; // 0x40
	private CinemachineVirtualCameraBase mCachedLookAtTargetVcam; // 0x48
	private CinemachineTargetGroup mCachedLookAtTargetGroup; // 0x50

	// Properties
	public CinemachineVirtualCameraBase VirtualCamera { get; }
	public Transform FollowTarget { get; }
	public Transform LookAtTarget { get; }
	public CinemachineTargetGroup FollowTargetGroup { get; }
	public Vector3 FollowTargetPosition { get; }
	public Quaternion FollowTargetRotation { get; }
	public CinemachineTargetGroup LookAtTargetGroup { get; }
	public Vector3 LookAtTargetPosition { get; }
	public Quaternion LookAtTargetRotation { get; }
	public CameraState VcamState { get; }
	public abstract bool IsValid { get; }
	public abstract CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x20F50A4 Offset: 0x20F50A4 VA: 0x20F50A4
	public CinemachineVirtualCameraBase get_VirtualCamera() { }

	// RVA: 0x20ED33C Offset: 0x20ED33C VA: 0x20ED33C
	public Transform get_FollowTarget() { }

	// RVA: 0x20F524C Offset: 0x20F524C VA: 0x20F524C
	public Transform get_LookAtTarget() { }

	// RVA: 0x20F5328 Offset: 0x20F5328 VA: 0x20F5328
	private void UpdateFollowTargetCache() { }

	// RVA: 0x20F5474 Offset: 0x20F5474 VA: 0x20F5474
	public CinemachineTargetGroup get_FollowTargetGroup() { }

	// RVA: 0x20EE174 Offset: 0x20EE174 VA: 0x20EE174
	public Vector3 get_FollowTargetPosition() { }

	// RVA: 0x20EDEB4 Offset: 0x20EDEB4 VA: 0x20EDEB4
	public Quaternion get_FollowTargetRotation() { }

	// RVA: 0x20F5540 Offset: 0x20F5540 VA: 0x20F5540
	private void UpdateLookAtTargetCache() { }

	// RVA: 0x20F568C Offset: 0x20F568C VA: 0x20F568C
	public CinemachineTargetGroup get_LookAtTargetGroup() { }

	// RVA: 0x20F5758 Offset: 0x20F5758 VA: 0x20F5758
	public Vector3 get_LookAtTargetPosition() { }

	// RVA: 0x20F59A8 Offset: 0x20F59A8 VA: 0x20F59A8
	public Quaternion get_LookAtTargetRotation() { }

	// RVA: 0x20EEA44 Offset: 0x20EEA44 VA: 0x20EEA44
	public CameraState get_VcamState() { }

	//  Slot: 4
	public abstract bool get_IsValid();

	// RVA: 0x20F5BD8 Offset: 0x20F5BD8 VA: 0x20F5BD8 Slot: 5
	public virtual void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime) { }

	//  Slot: 6
	public abstract CinemachineCore.Stage get_Stage();

	//  Slot: 7
	public abstract void MutateCameraState(ref CameraState curState, float deltaTime);

	// RVA: 0x20F5BDC Offset: 0x20F5BDC VA: 0x20F5BDC Slot: 8
	public virtual bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams) { }

	// RVA: 0x20EDEB0 Offset: 0x20EDEB0 VA: 0x20EDEB0 Slot: 9
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x20EEF0C Offset: 0x20EEF0C VA: 0x20EEF0C
	protected void .ctor() { }
}
