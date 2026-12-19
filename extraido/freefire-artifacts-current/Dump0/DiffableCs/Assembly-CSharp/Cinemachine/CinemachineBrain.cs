// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("Cinemachine/CinemachineBrain")]
[DocumentationSorting]
[SaveDuringPlay()]
public class CinemachineBrain : MonoBehaviour // TypeDefIndex: 1434
{

	// Fields
	[Tooltip("When enabled, the current camera and blend will be indicated in the game window, for debugging")]
	public bool m_ShowDebugText; // 0x20
	[Tooltip("When enabled, the camera's frustum will be shown at all times in the scene view")]
	public bool m_ShowCameraFrustum; // 0x21
	[Tooltip("When enabled, the cameras will always respond in real-time to user input and damping, even if the game is running in slow motion")]
	public bool m_IgnoreTimeScale; // 0x22
	[Tooltip("When enabled, the cameras fov will auto fixed to screen which aspect less then 16/9")]
	public bool m_FixFovToScreen; // 0x23
	[Tooltip("If set, this object's Y axis will define the worldspace Up vector for all the virtual cameras.  This is useful for instance in top-down game environments.  If not set, Up is worldspace Y.  Setting this appropriately is important, because Virtual Cameras don't like looking straight up or straight down.")]
	public Transform m_WorldUpOverride; // 0x28
	[Tooltip("Use FixedUpdate if all your targets are animated during FixedUpdate (e.g. RigidBodies), LateUpdate if all your targets are animated during the normal Update loop, and SmartUpdate if you want Cinemachine to do the appropriate thing on a per-target basis.  SmartUpdate is the recommended setting")]
	public CinemachineBrain.UpdateMethod m_UpdateMethod; // 0x30
	[Tooltip("The blend that is used in cases where you haven't explicitly defined a blend between two Virtual Cameras")]
	[CinemachineBlendDefinitionProperty]
	public CinemachineBlendDefinition m_DefaultBlend; // 0x38
	[Tooltip("This is the asset that contains custom settings for blends between specific virtual cameras in your scene")]
	public CinemachineBlenderSettings m_CustomBlends; // 0x48
	private Camera m_OutputCamera; // 0x50
	private float m_OutputCameraVirtualFov; // 0x58
	public CinemachineBrain.BrainEvent m_CameraCutEvent; // 0x60
	[Tooltip("This event will fire whenever a virtual camera goes live.  If a blend is involved, then the event will fire on the first frame of the blend.")]
	public CinemachineBrain.VcamActivatedEvent m_CameraActivatedEvent; // 0x68
	private static ICinemachineCamera mSoloCamera; // 0x0
	private Coroutine mPhysicsCoroutine; // 0x70
	private WaitForFixedUpdate mWaitForFixedUpdate; // 0x78
	private List<CinemachineBrain.BrainFrame> mFrameStack; // 0x80
	private int mNextFrameId; // 0x88
	private CinemachineBlend mCurrentLiveCameras; // 0x90
	private ICinemachineCamera mActiveCameraPreviousFrame; // 0x98
	[CompilerGenerated]
	private CameraState <CurrentCameraState>k__BackingField; // 0xA0

	// Properties
	public Camera OutputCamera { get; }
	public static ICinemachineCamera SoloCamera { get; set; }
	public Vector3 DefaultWorldUp { get; }
	public ICinemachineCamera ActiveVirtualCamera { get; }
	public bool IsBlending { get; }
	public CinemachineBlend ActiveBlend { get; }
	public CameraState CurrentCameraState { get; set; }

	// Methods

	// RVA: 0x1FFA348 Offset: 0x1FFA348 VA: 0x1FFA348
	public Camera get_OutputCamera() { }

	// RVA: 0x1FFA470 Offset: 0x1FFA470 VA: 0x1FFA470
	public static ICinemachineCamera get_SoloCamera() { }

	// RVA: 0x1FFA4BC Offset: 0x1FFA4BC VA: 0x1FFA4BC
	public static void set_SoloCamera(ICinemachineCamera value) { }

	// RVA: 0x1FFA644 Offset: 0x1FFA644 VA: 0x1FFA644
	public static Color GetSoloGUIColor() { }

	// RVA: 0x1FFA668 Offset: 0x1FFA668 VA: 0x1FFA668
	public Vector3 get_DefaultWorldUp() { }

	// RVA: 0x1FFA764 Offset: 0x1FFA764 VA: 0x1FFA764
	private void OnEnable() { }

	// RVA: 0x1FFABF8 Offset: 0x1FFABF8 VA: 0x1FFABF8
	private void OnDisable() { }

	// RVA: 0x1FFAD7C Offset: 0x1FFAD7C VA: 0x1FFAD7C
	private void Start() { }

	// RVA: 0x1FFB070 Offset: 0x1FFB070 VA: 0x1FFB070
	private void OnGuiHandler() { }

	[IteratorStateMachine]
	// RVA: 0x1FFAB80 Offset: 0x1FFAB80 VA: 0x1FFAB80
	private IEnumerator AfterPhysics() { }

	// RVA: 0x1FFB6E0 Offset: 0x1FFB6E0 VA: 0x1FFB6E0
	private void LateUpdate() { }

	// RVA: 0x1FFB8FC Offset: 0x1FFB8FC VA: 0x1FFB8FC
	private float GetEffectiveDeltaTime(bool fixedDelta) { }

	// RVA: 0x1FFAD88 Offset: 0x1FFAD88 VA: 0x1FFAD88
	private void UpdateVirtualCameras(CinemachineCore.UpdateFilter updateFilter, float deltaTime) { }

	// RVA: 0x1FFB62C Offset: 0x1FFB62C VA: 0x1FFB62C
	public ICinemachineCamera get_ActiveVirtualCamera() { }

	// RVA: 0x1FFC4B0 Offset: 0x1FFC4B0 VA: 0x1FFC4B0
	private static ICinemachineCamera DeepCamBFromBlend(CinemachineBlend blend) { }

	// RVA: 0x1FFB4FC Offset: 0x1FFB4FC VA: 0x1FFB4FC
	public bool get_IsBlending() { }

	// RVA: 0x1FFB598 Offset: 0x1FFB598 VA: 0x1FFB598
	public CinemachineBlend get_ActiveBlend() { }

	// RVA: 0x1FFC5E0 Offset: 0x1FFC5E0 VA: 0x1FFC5E0
	private int GetBrainFrame(int withId) { }

	// RVA: 0x1FFC76C Offset: 0x1FFC76C VA: 0x1FFC76C
	internal int SetCameraOverride(int overrideId, ICinemachineCamera camA, ICinemachineCamera camB, float weightB, float deltaTime) { }

	// RVA: 0x1FFC8B8 Offset: 0x1FFC8B8 VA: 0x1FFC8B8
	internal void ReleaseCameraOverride(int overrideId) { }

	// RVA: 0x1FFC180 Offset: 0x1FFC180 VA: 0x1FFC180
	private void ProcessActiveCamera(float deltaTime) { }

	// RVA: 0x1FFBAF0 Offset: 0x1FFBAF0 VA: 0x1FFBAF0
	private void UpdateFrame0(float deltaTime) { }

	// RVA: 0x1FFBE58 Offset: 0x1FFBE58 VA: 0x1FFBE58
	private void UpdateCurrentLiveCameras() { }

	// RVA: 0x1FFD290 Offset: 0x1FFD290 VA: 0x1FFD290
	public bool IsLive(ICinemachineCamera vcam, bool dominantChildOnly = false) { }

	[CompilerGenerated]
	// RVA: 0x1FFD574 Offset: 0x1FFD574 VA: 0x1FFD574
	public CameraState get_CurrentCameraState() { }

	[CompilerGenerated]
	// RVA: 0x1FFD5A8 Offset: 0x1FFD5A8 VA: 0x1FFD5A8
	private void set_CurrentCameraState(CameraState value) { }

	// RVA: 0x1FFCDE4 Offset: 0x1FFCDE4 VA: 0x1FFCDE4
	private ICinemachineCamera TopCameraFromPriorityQueue() { }

	// RVA: 0x1FFCFD8 Offset: 0x1FFCFD8 VA: 0x1FFCFD8
	private CinemachineBlendDefinition LookupBlend(ICinemachineCamera fromKey, ICinemachineCamera toKey) { }

	// RVA: 0x1FFC988 Offset: 0x1FFC988 VA: 0x1FFC988
	private void PushStateToUnityCamera(CameraState state) { }

	// RVA: 0x1FFD5D8 Offset: 0x1FFD5D8 VA: 0x1FFD5D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum UpdateMethod // TypeDefIndex: 1429
{

	// Fields
	public int value__; // 0x0
	public const CinemachineBrain.UpdateMethod FixedUpdate = 0;
	public const CinemachineBrain.UpdateMethod LateUpdate = 1;
	public const CinemachineBrain.UpdateMethod SmartUpdate = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class BrainEvent : UnityEvent<CinemachineBrain> // TypeDefIndex: 1430
{

	// Methods

	// RVA: 0x1FFD814 Offset: 0x1FFD814 VA: 0x1FFD814
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class VcamActivatedEvent : UnityEvent<ICinemachineCamera, ICinemachineCamera> // TypeDefIndex: 1431
{

	// Methods

	// RVA: 0x1FFD86C Offset: 0x1FFD86C VA: 0x1FFD86C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BrainFrame // TypeDefIndex: 1432
{

	// Fields
	public int id; // 0x10
	public CinemachineBlend blend; // 0x18
	public CinemachineBlend workingBlend; // 0x20
	public BlendSourceVirtualCamera workingBlendSource; // 0x28
	public float deltaTimeOverride; // 0x30
	public float timeOfOverride; // 0x34

	// Properties
	public bool Active { get; }
	public bool TimeOverrideExpired { get; }

	// Methods

	// RVA: 0x1FFC44C Offset: 0x1FFC44C VA: 0x1FFC44C
	public bool get_Active() { }

	// RVA: 0x1FFC468 Offset: 0x1FFC468 VA: 0x1FFC468
	public bool get_TimeOverrideExpired() { }

	// RVA: 0x1FFAA80 Offset: 0x1FFAA80 VA: 0x1FFAA80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AfterPhysics>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1433
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CinemachineBrain <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1FFB6B4 Offset: 0x1FFB6B4 VA: 0x1FFB6B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1FFD8C4 Offset: 0x1FFD8C4 VA: 0x1FFD8C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1FFD8C8 Offset: 0x1FFD8C8 VA: 0x1FFD8C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1FFD9C8 Offset: 0x1FFD9C8 VA: 0x1FFD9C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1FFD9D0 Offset: 0x1FFD9D0 VA: 0x1FFD9D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1FFDA10 Offset: 0x1FFDA10 VA: 0x1FFDA10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
