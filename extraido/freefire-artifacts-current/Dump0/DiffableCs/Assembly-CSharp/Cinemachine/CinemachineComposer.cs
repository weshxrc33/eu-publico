// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[SaveDuringPlay]
[AddComponentMenu("")]
[DocumentationSorting]
public class CinemachineComposer : CinemachineComponentBase // TypeDefIndex: 1452
{

	// Fields
	[Tooltip("Target offset from the target object's center in target-local space. Use this to fine-tune the tracking target position when the desired area is not the tracked object's center.")]
	public Vector3 m_TrackedObjectOffset; // 0x58
	[Space]
	[Tooltip("This setting will instruct the composer to adjust its target offset based on the motion of the target.  The composer will look at a point where it estimates the target will be this many seconds into the future.  Note that this setting is sensitive to noisy animation, and can amplify the noise, resulting in undesirable camera jitter.  If the camera jitters unacceptably when the target is in motion, turn down this setting, or animate the target more smoothly.")]
	[Range(0, 1)]
	public float m_LookaheadTime; // 0x64
	[Tooltip("Controls the smoothness of the lookahead algorithm.  Larger values smooth out jittery predictions and also increase prediction lag")]
	[Range(3, 30)]
	public float m_LookaheadSmoothing; // 0x68
	[Tooltip("If checked, movement along the Y axis will be ignored for lookahead calculations")]
	public bool m_LookaheadIgnoreY; // 0x6C
	[Space]
	[Tooltip("How aggressively the camera tries to follow the target in the screen-horizontal direction. Small numbers are more responsive, rapidly orienting the camera to keep the target in the dead zone. Larger numbers give a more heavy slowly responding camera. Using different vertical and horizontal settings can yield a wide range of camera behaviors.")]
	[Range(0, 20)]
	public float m_HorizontalDamping; // 0x70
	[Tooltip("How aggressively the camera tries to follow the target in the screen-vertical direction. Small numbers are more responsive, rapidly orienting the camera to keep the target in the dead zone. Larger numbers give a more heavy slowly responding camera. Using different vertical and horizontal settings can yield a wide range of camera behaviors.")]
	[Range(0, 20)]
	public float m_VerticalDamping; // 0x74
	[Space]
	[Tooltip("Horizontal screen position for target. The camera will rotate to position the tracked object here.")]
	[Range(0, 1)]
	public float m_ScreenX; // 0x78
	[Tooltip("Vertical screen position for target, The camera will rotate to position the tracked object here.")]
	[Range(0, 1)]
	public float m_ScreenY; // 0x7C
	[Range(0, 1)]
	[Tooltip("Camera will not rotate horizontally if the target is within this range of the position.")]
	public float m_DeadZoneWidth; // 0x80
	[Tooltip("Camera will not rotate vertically if the target is within this range of the position.")]
	[Range(0, 1)]
	public float m_DeadZoneHeight; // 0x84
	[Range(0, 2)]
	[Tooltip("When target is within this region, camera will gradually rotate horizontally to re-align towards the desired position, depending on the damping speed.")]
	public float m_SoftZoneWidth; // 0x88
	[Range(0, 2)]
	[Tooltip("When target is within this region, camera will gradually rotate vertically to re-align towards the desired position, depending on the damping speed.")]
	public float m_SoftZoneHeight; // 0x8C
	[Tooltip("A non-zero bias will move the target position horizontally away from the center of the soft zone.")]
	[Range(-0.5, 0.5)]
	public float m_BiasX; // 0x90
	[Tooltip("A non-zero bias will move the target position vertically away from the center of the soft zone.")]
	[Range(-0.5, 0.5)]
	public float m_BiasY; // 0x94
	[Tooltip("Force target to center of screen when this camera activates.  If false, will clamp target to the edges of the dead zone")]
	public bool m_CenterOnActivate; // 0x98
	[CompilerGenerated]
	private Vector3 <TrackedPoint>k__BackingField; // 0x9C
	private Vector3 m_CameraPosPrevFrame; // 0xA8
	private Vector3 m_LookAtPrevFrame; // 0xB4
	private Vector2 m_ScreenOffsetPrevFrame; // 0xC0
	private Quaternion m_CameraOrientationPrevFrame; // 0xC8
	internal PositionPredictor m_Predictor; // 0xD8
	private CinemachineComposer.FovCache mCache; // 0xE0

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	public Vector3 TrackedPoint { get; set; }
	public Rect SoftGuideRect { get; set; }
	public Rect HardGuideRect { get; set; }

	// Methods

	// RVA: 0x2003814 Offset: 0x2003814 VA: 0x2003814 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x20038B8 Offset: 0x20038B8 VA: 0x20038B8 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	[CompilerGenerated]
	// RVA: 0x20038C0 Offset: 0x20038C0 VA: 0x20038C0
	public Vector3 get_TrackedPoint() { }

	[CompilerGenerated]
	// RVA: 0x20038CC Offset: 0x20038CC VA: 0x20038CC
	private void set_TrackedPoint(Vector3 value) { }

	// RVA: 0x20038D8 Offset: 0x20038D8 VA: 0x20038D8 Slot: 10
	protected virtual Vector3 GetLookAtPointAndSetTrackedPoint(Vector3 lookAt, Vector3 up, float deltaTime) { }

	// RVA: 0x2003AA0 Offset: 0x2003AA0 VA: 0x2003AA0 Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x2003BBC Offset: 0x2003BBC VA: 0x2003BBC Slot: 5
	public override void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x2003CD8 Offset: 0x2003CD8 VA: 0x2003CD8 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x200446C Offset: 0x200446C VA: 0x200446C
	public Rect get_SoftGuideRect() { }

	// RVA: 0x2004AE8 Offset: 0x2004AE8 VA: 0x2004AE8
	public void set_SoftGuideRect(Rect value) { }

	// RVA: 0x2004488 Offset: 0x2004488 VA: 0x2004488
	public Rect get_HardGuideRect() { }

	// RVA: 0x2004B38 Offset: 0x2004B38 VA: 0x2004B38
	public void set_HardGuideRect(Rect value) { }

	// RVA: 0x2004814 Offset: 0x2004814 VA: 0x2004814
	private void RotateToScreenBounds(ref CameraState state, Rect screenRect, Vector3 trackedPoint, ref Quaternion rigOrientation, float fov, float fovH, float deltaTime) { }

	// RVA: 0x2004C34 Offset: 0x2004C34 VA: 0x2004C34
	private bool ClampVerticalBounds(ref Rect r, Vector3 dir, Vector3 up, float fov) { }

	// RVA: 0x2004D40 Offset: 0x2004D40 VA: 0x2004D40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct FovCache // TypeDefIndex: 1451
{

	// Fields
	public Rect mFovSoftGuideRect; // 0x0
	public Rect mFovHardGuideRect; // 0x10
	public float mFovH; // 0x20
	public float mFov; // 0x24
	private float mOrthoSizeOverDistance; // 0x28
	private float mAspect; // 0x2C
	private Rect mSoftGuideRect; // 0x30
	private Rect mHardGuideRect; // 0x40

	// Methods

	// RVA: 0x20044B4 Offset: 0x20044B4 VA: 0x20044B4
	public void UpdateCache(LensSettings lens, Rect softGuide, Rect hardGuide, float targetDistance) { }

	// RVA: 0x2004EC8 Offset: 0x2004EC8 VA: 0x2004EC8
	private Rect ScreenToFOV(Rect rScreen, float fov, float fovH, float aspect) { }
}
