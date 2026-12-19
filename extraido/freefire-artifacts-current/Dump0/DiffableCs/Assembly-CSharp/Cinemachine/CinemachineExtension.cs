// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
public abstract class CinemachineExtension : MonoBehaviour // TypeDefIndex: 1478
{

	// Fields
	protected const float Epsilon = 0.0001;
	private CinemachineVirtualCameraBase m_vcamOwner; // 0x20
	private Dictionary<ICinemachineCamera, object> mExtraState; // 0x28

	// Properties
	public CinemachineVirtualCameraBase VirtualCamera { get; }

	// Methods

	// RVA: 0x20F88FC Offset: 0x20F88FC VA: 0x20F88FC
	public CinemachineVirtualCameraBase get_VirtualCamera() { }

	// RVA: 0x20F89E4 Offset: 0x20F89E4 VA: 0x20F89E4 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x20F8A18 Offset: 0x20F8A18 VA: 0x20F8A18 Slot: 5
	protected virtual void OnDestroy() { }

	// RVA: 0x20F8A4C Offset: 0x20F8A4C VA: 0x20F8A4C Slot: 6
	protected virtual void ConnectToVcam(bool connect) { }

	// RVA: 0x20F8BE4 Offset: 0x20F8BE4 VA: 0x20F8BE4
	public void InvokePostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	//  Slot: 7
	protected abstract void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime);

	// RVA: 0x20F8C44 Offset: 0x20F8C44 VA: 0x20F8C44 Slot: 8
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: -1 Offset: -1
	protected T GetExtraState<T>(ICinemachineCamera vcam) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EA33C Offset: 0x78EA33C VA: 0x78EA33C
	|-CinemachineExtension.GetExtraState<object>
	*/

	// RVA: -1 Offset: -1
	protected List<T> GetAllExtraStates<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78E9FBC Offset: 0x78E9FBC VA: 0x78E9FBC
	|-CinemachineExtension.GetAllExtraStates<object>
	*/

	// RVA: 0x20F8C48 Offset: 0x20F8C48 VA: 0x20F8C48
	protected void .ctor() { }
}
