// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public interface ICinemachineCamera // TypeDefIndex: 1497
{

	// Properties
	public abstract string Name { get; }
	public abstract string Description { get; }
	public abstract int Priority { get; set; }
	public abstract Transform LookAt { get; set; }
	public abstract Transform Follow { get; set; }
	public abstract CameraState State { get; }
	public abstract GameObject VirtualCameraGameObject { get; }
	public abstract bool IsValid { get; }
	public abstract ICinemachineCamera ParentCamera { get; }

	// Methods

	//  Slot: 0
	public abstract string get_Name();

	//  Slot: 1
	public abstract string get_Description();

	//  Slot: 2
	public abstract int get_Priority();

	//  Slot: 3
	public abstract void set_Priority(int value);

	//  Slot: 4
	public abstract Transform get_LookAt();

	//  Slot: 5
	public abstract void set_LookAt(Transform value);

	//  Slot: 6
	public abstract Transform get_Follow();

	//  Slot: 7
	public abstract void set_Follow(Transform value);

	//  Slot: 8
	public abstract CameraState get_State();

	//  Slot: 9
	public abstract GameObject get_VirtualCameraGameObject();

	//  Slot: 10
	public abstract bool get_IsValid();

	//  Slot: 11
	public abstract ICinemachineCamera get_ParentCamera();

	//  Slot: 12
	public abstract bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false);

	//  Slot: 13
	public abstract void UpdateCameraState(Vector3 worldUp, float deltaTime);

	//  Slot: 14
	public abstract void InternalUpdateCameraState(Vector3 worldUp, float deltaTime);

	//  Slot: 15
	public abstract void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime);

	//  Slot: 16
	public abstract void OnTargetObjectWarped(Transform target, Vector3 positionDelta);
}
