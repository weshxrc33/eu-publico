// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[DisallowMultipleComponent(, , , )]
[ExecuteAlways(, , , m_attachedRess = , , , , , , , , , m_Materials = , )]
public class CinemachineVirtualCamera : CinemachineVirtualCameraBase // TypeDefIndex: 1450
{

	// Fields
	[Tooltip("The object that the camera wants to look at (the Aim target).  If this is null, then the vcam's Transform orientation will define the camera's orientation.")]
	[NoSaveDuringPlay]
	public Transform m_LookAt; // 0x80
	[Tooltip("The object that the camera wants to move with (the Body target).  If this is null, then the vcam's Transform position will define the camera's position.")]
	[NoSaveDuringPlay]
	public Transform m_Follow; // 0x88
	[FormerlySerializedAs("m_LensAttributes")]
	[Tooltip("Specifies the lens properties of this Virtual Camera.  This generally mirrors the Unity Camera's lens settings, and will be used to drive the Unity camera when the vcam is active.")]
	[LensSettingsProperty]
	public LensSettings m_Lens; // 0x90
	public CinemachineVirtualCameraBase.TransitionParams m_Transitions; // 0xB8
	[SerializeField]
	[HideInInspector]
	[FormerlySerializedAs("m_PositionBlending")]
	[FormerlySerializedAs("m_BlendHint")]
	private CinemachineVirtualCameraBase.BlendHint m_LegacyBlendHint; // 0xC8
	public const string PipelineName = "cm";
	public static CinemachineVirtualCamera.CreatePipelineDelegate CreatePipelineOverride; // 0x0
	public static CinemachineVirtualCamera.DestroyPipelineDelegate DestroyPipelineOverride; // 0x8
	[CompilerGenerated]
	private bool <UserIsDragging>k__BackingField; // 0xCC
	private CameraState m_State; // 0xD0
	private CinemachineComponentBase[] m_ComponentPipeline; // 0x190
	[HideInInspector]
	[SerializeField]
	private Transform m_ComponentOwner; // 0x198
	private Transform mCachedLookAtTarget; // 0x1A0
	private CinemachineVirtualCameraBase mCachedLookAtTargetVcam; // 0x1A8

	// Properties
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	public bool UserIsDragging { get; set; }

	// Methods

	// RVA: 0x2000AAC Offset: 0x2000AAC VA: 0x2000AAC Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x2000AE0 Offset: 0x2000AE0 VA: 0x2000AE0 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x2000AEC Offset: 0x2000AEC VA: 0x2000AEC Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x2000AF4 Offset: 0x2000AF4 VA: 0x2000AF4 Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x2000B00 Offset: 0x2000B00 VA: 0x2000B00 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x2000B08 Offset: 0x2000B08 VA: 0x2000B08 Slot: 30
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20013AC Offset: 0x20013AC VA: 0x20013AC Slot: 35
	protected override void OnEnable() { }

	// RVA: 0x2001494 Offset: 0x2001494 VA: 0x2001494 Slot: 32
	protected override void OnDestroy() { }

	// RVA: 0x2001830 Offset: 0x2001830 VA: 0x2001830 Slot: 34
	protected override void OnValidate() { }

	// RVA: 0x20018E4 Offset: 0x20018E4 VA: 0x20018E4
	private void OnTransformChildrenChanged() { }

	// RVA: 0x20018F4 Offset: 0x20018F4 VA: 0x20018F4
	private void Reset() { }

	// RVA: 0x20018F8 Offset: 0x20018F8 VA: 0x20018F8
	private void DestroyPipeline() { }

	// RVA: 0x2001EA4 Offset: 0x2001EA4 VA: 0x2001EA4
	private Transform CreatePipeline(CinemachineVirtualCamera copyFrom) { }

	// RVA: 0x2001484 Offset: 0x2001484 VA: 0x2001484
	public void InvalidateComponentPipeline() { }

	// RVA: 0x2002080 Offset: 0x2002080 VA: 0x2002080
	public Transform GetComponentOwner() { }

	// RVA: 0x200205C Offset: 0x200205C VA: 0x200205C
	public CinemachineComponentBase[] GetComponentPipeline() { }

	// RVA: 0x200289C Offset: 0x200289C VA: 0x200289C
	public CinemachineComponentBase GetCinemachineComponent(CinemachineCore.Stage stage) { }

	// RVA: -1 Offset: -1
	public T GetCinemachineComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EA77C Offset: 0x78EA77C VA: 0x78EA77C
	|-CinemachineVirtualCamera.GetCinemachineComponent<object>
	*/

	// RVA: -1 Offset: -1
	public T AddCinemachineComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78EA560 Offset: 0x78EA560 VA: 0x78EA560
	|-CinemachineVirtualCamera.AddCinemachineComponent<object>
	*/

	[CompilerGenerated]
	// RVA: 0x2002930 Offset: 0x2002930 VA: 0x2002930
	public bool get_UserIsDragging() { }

	[CompilerGenerated]
	// RVA: 0x2002938 Offset: 0x2002938 VA: 0x2002938
	public void set_UserIsDragging(bool value) { }

	// RVA: 0x20020A4 Offset: 0x20020A4 VA: 0x20020A4
	private void UpdateComponentPipeline() { }

	// RVA: 0x2002940 Offset: 0x2002940 VA: 0x2002940
	public static void SetFlagsForHiddenChild(GameObject child) { }

	// RVA: 0x2000DB0 Offset: 0x2000DB0 VA: 0x2000DB0
	private CameraState CalculateNewState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x2002A74 Offset: 0x2002A74 VA: 0x2002A74
	private CinemachineCore.Stage AdvancePipelineStage(ref CameraState state, float deltaTime, CinemachineCore.Stage curStage, int maxStage, bool hasAim) { }

	// RVA: 0x2002B74 Offset: 0x2002B74 VA: 0x2002B74
	public void SetStateRawPosition(Vector3 pos) { }

	// RVA: 0x2002BF8 Offset: 0x2002BF8 VA: 0x2002BF8 Slot: 38
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x2002DBC Offset: 0x2002DBC VA: 0x2002DBC Slot: 31
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x2003014 Offset: 0x2003014 VA: 0x2003014
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CreatePipelineDelegate : MulticastDelegate // TypeDefIndex: 1447
{

	// Methods

	// RVA: 0x200340C Offset: 0x200340C VA: 0x200340C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2003520 Offset: 0x2003520 VA: 0x2003520 Slot: 13
	public virtual Transform Invoke(CinemachineVirtualCamera vcam, string name, CinemachineComponentBase[] copyFrom);

	// RVA: 0x2003534 Offset: 0x2003534 VA: 0x2003534 Slot: 14
	public virtual IAsyncResult BeginInvoke(CinemachineVirtualCamera vcam, string name, CinemachineComponentBase[] copyFrom, AsyncCallback callback, object object);

	// RVA: 0x2003590 Offset: 0x2003590 VA: 0x2003590 Slot: 15
	public virtual Transform EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DestroyPipelineDelegate : MulticastDelegate // TypeDefIndex: 1448
{

	// Methods

	// RVA: 0x2003620 Offset: 0x2003620 VA: 0x2003620
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20036D4 Offset: 0x20036D4 VA: 0x20036D4 Slot: 13
	public virtual void Invoke(GameObject pipeline);

	// RVA: 0x20036E8 Offset: 0x20036E8 VA: 0x20036E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject pipeline, AsyncCallback callback, object object);

	// RVA: 0x2003738 Offset: 0x2003738 VA: 0x2003738 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 1449
{

	// Fields
	public static readonly CinemachineVirtualCamera.<>c <>9; // 0x0
	public static Comparison<CinemachineComponentBase> <>9__39_0; // 0x8

	// Methods

	// RVA: 0x2003744 Offset: 0x2003744 VA: 0x2003744
	private static void .cctor() { }

	// RVA: 0x20037A8 Offset: 0x20037A8 VA: 0x20037A8
	public void .ctor() { }

	// RVA: 0x20037B0 Offset: 0x20037B0 VA: 0x20037B0
	internal int <UpdateComponentPipeline>b__39_0(CinemachineComponentBase c1, CinemachineComponentBase c2) { }
}
