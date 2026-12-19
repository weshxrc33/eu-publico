// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCameraConfigRepItem // TypeDefIndex: 13942
{

	// Fields
	public const int PROP_ID_CAMERATYPE = -148000;
	public const int PROP_ID_FOV = -148001;
	public const int PROP_ID_OFFSET = -148002;
	public const int PROP_ID_OFFSET2 = -148003;
	public const int PROP_ID_PITCH = -148004;
	public const int PROP_ID_YAW = -148005;
	public const int PROP_ID_DISTANCE = -148006;
	public const int PROP_ID_FOLLOWTARGET = -148007;
	public const int PROP_ID_FOCUSTARGET = -148008;
	public const int PROP_ID_USEENTITIES = -148009;
	public const int PROP_ID_CAMERATRANSITIONTYPE = -148010;
	public const int PROP_ID_CAMERATRANSITIONTIME = -148011;
	public const int PROP_ID_CAMERABLOCKMODE = -148012;
	public const int PROP_ID_CAMERAPROJECTIONMODE = -148013;
	public const int PROP_ID_FOLLOWCOORDINATETYPE = -148014;
	public const int PROP_ID_FOCUSCOORDINATETYPE = -148015;
	public const int PROP_ID_CULLINGMASK = -148016;
	public const int PROP_ID_VIEWINGANGLERESTRICTION = -148017;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnCameraTypeChangeEvent; // 0x18
	public Action<float> OnFovChangeEvent; // 0x20
	public Action<Vector3> OnOffsetChangeEvent; // 0x28
	public Action<Vector3> OnOffset2ChangeEvent; // 0x30
	public Action<float> OnPitchChangeEvent; // 0x38
	public Action<float> OnYawChangeEvent; // 0x40
	public Action<float> OnDistanceChangeEvent; // 0x48
	public Action<string> OnFollowTargetChangeEvent; // 0x50
	public Action<string> OnFocusTargetChangeEvent; // 0x58
	public Action<int> OnCameraTransitionTypeChangeEvent; // 0x60
	public Action<float> OnCameraTransitionTimeChangeEvent; // 0x68
	public Action<int> OnCameraBlockModeChangeEvent; // 0x70
	public Action<int> OnCameraProjectionModeChangeEvent; // 0x78
	public Action<int> OnFollowCoordinateTypeChangeEvent; // 0x80
	public Action<int> OnFocusCoordinateTypeChangeEvent; // 0x88
	public Action<int> OnCullingMaskChangeEvent; // 0x90
	public Action<int> OnViewingAngleRestrictionChangeEvent; // 0x98
	[CompilerGenerated]
	private int <CameraType>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <Fov>k__BackingField; // 0xA4
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0xA8
	[CompilerGenerated]
	private Vector3 <Offset2>k__BackingField; // 0xB4
	[CompilerGenerated]
	private float <Pitch>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <Yaw>k__BackingField; // 0xC4
	[CompilerGenerated]
	private float <Distance>k__BackingField; // 0xC8
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0xD0
	[CompilerGenerated]
	private string <FocusTarget>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <CameraTransitionType>k__BackingField; // 0xE0
	[CompilerGenerated]
	private float <CameraTransitionTime>k__BackingField; // 0xE4
	[CompilerGenerated]
	private int <CameraBlockMode>k__BackingField; // 0xE8
	[CompilerGenerated]
	private int <CameraProjectionMode>k__BackingField; // 0xEC
	[CompilerGenerated]
	private int <FollowCoordinateType>k__BackingField; // 0xF0
	[CompilerGenerated]
	private int <FocusCoordinateType>k__BackingField; // 0xF4
	[CompilerGenerated]
	private int <CullingMask>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <ViewingAngleRestriction>k__BackingField; // 0xFC
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x100

	// Properties
	public int CameraType { get; set; }
	public float Fov { get; set; }
	public Vector3 Offset { get; set; }
	public Vector3 Offset2 { get; set; }
	public float Pitch { get; set; }
	public float Yaw { get; set; }
	public float Distance { get; set; }
	public string FollowTarget { get; set; }
	public string FocusTarget { get; set; }
	public int CameraTransitionType { get; set; }
	public float CameraTransitionTime { get; set; }
	public int CameraBlockMode { get; set; }
	public int CameraProjectionMode { get; set; }
	public int FollowCoordinateType { get; set; }
	public int FocusCoordinateType { get; set; }
	public int CullingMask { get; set; }
	public int ViewingAngleRestriction { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAFF90 Offset: 0x6EAFF90 VA: 0x6EAFF90
	public int get_CameraType() { }

	[CompilerGenerated]
	// RVA: 0x6EAFF98 Offset: 0x6EAFF98 VA: 0x6EAFF98
	private void set_CameraType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFFA0 Offset: 0x6EAFFA0 VA: 0x6EAFFA0
	public float get_Fov() { }

	[CompilerGenerated]
	// RVA: 0x6EAFFA8 Offset: 0x6EAFFA8 VA: 0x6EAFFA8
	private void set_Fov(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFFB0 Offset: 0x6EAFFB0 VA: 0x6EAFFB0
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x6EAFFBC Offset: 0x6EAFFBC VA: 0x6EAFFBC
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFFC8 Offset: 0x6EAFFC8 VA: 0x6EAFFC8
	public Vector3 get_Offset2() { }

	[CompilerGenerated]
	// RVA: 0x6EAFFD4 Offset: 0x6EAFFD4 VA: 0x6EAFFD4
	private void set_Offset2(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFFE0 Offset: 0x6EAFFE0 VA: 0x6EAFFE0
	public float get_Pitch() { }

	[CompilerGenerated]
	// RVA: 0x6EAFFE8 Offset: 0x6EAFFE8 VA: 0x6EAFFE8
	private void set_Pitch(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFFF0 Offset: 0x6EAFFF0 VA: 0x6EAFFF0
	public float get_Yaw() { }

	[CompilerGenerated]
	// RVA: 0x6EAFFF8 Offset: 0x6EAFFF8 VA: 0x6EAFFF8
	private void set_Yaw(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0000 Offset: 0x6EB0000 VA: 0x6EB0000
	public float get_Distance() { }

	[CompilerGenerated]
	// RVA: 0x6EB0008 Offset: 0x6EB0008 VA: 0x6EB0008
	private void set_Distance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0010 Offset: 0x6EB0010 VA: 0x6EB0010
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x6EB0018 Offset: 0x6EB0018 VA: 0x6EB0018
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0020 Offset: 0x6EB0020 VA: 0x6EB0020
	public string get_FocusTarget() { }

	[CompilerGenerated]
	// RVA: 0x6EB0028 Offset: 0x6EB0028 VA: 0x6EB0028
	private void set_FocusTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0030 Offset: 0x6EB0030 VA: 0x6EB0030
	public int get_CameraTransitionType() { }

	[CompilerGenerated]
	// RVA: 0x6EB0038 Offset: 0x6EB0038 VA: 0x6EB0038
	private void set_CameraTransitionType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0040 Offset: 0x6EB0040 VA: 0x6EB0040
	public float get_CameraTransitionTime() { }

	[CompilerGenerated]
	// RVA: 0x6EB0048 Offset: 0x6EB0048 VA: 0x6EB0048
	private void set_CameraTransitionTime(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0050 Offset: 0x6EB0050 VA: 0x6EB0050
	public int get_CameraBlockMode() { }

	[CompilerGenerated]
	// RVA: 0x6EB0058 Offset: 0x6EB0058 VA: 0x6EB0058
	private void set_CameraBlockMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0060 Offset: 0x6EB0060 VA: 0x6EB0060
	public int get_CameraProjectionMode() { }

	[CompilerGenerated]
	// RVA: 0x6EB0068 Offset: 0x6EB0068 VA: 0x6EB0068
	private void set_CameraProjectionMode(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0070 Offset: 0x6EB0070 VA: 0x6EB0070
	public int get_FollowCoordinateType() { }

	[CompilerGenerated]
	// RVA: 0x6EB0078 Offset: 0x6EB0078 VA: 0x6EB0078
	private void set_FollowCoordinateType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0080 Offset: 0x6EB0080 VA: 0x6EB0080
	public int get_FocusCoordinateType() { }

	[CompilerGenerated]
	// RVA: 0x6EB0088 Offset: 0x6EB0088 VA: 0x6EB0088
	private void set_FocusCoordinateType(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB0090 Offset: 0x6EB0090 VA: 0x6EB0090
	public int get_CullingMask() { }

	[CompilerGenerated]
	// RVA: 0x6EB0098 Offset: 0x6EB0098 VA: 0x6EB0098
	private void set_CullingMask(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB00A0 Offset: 0x6EB00A0 VA: 0x6EB00A0
	public int get_ViewingAngleRestriction() { }

	[CompilerGenerated]
	// RVA: 0x6EB00A8 Offset: 0x6EB00A8 VA: 0x6EB00A8
	private void set_ViewingAngleRestriction(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB00B0 Offset: 0x6EB00B0 VA: 0x6EB00B0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB00B8 Offset: 0x6EB00B8 VA: 0x6EB00B8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB00C4 Offset: 0x6EB00C4 VA: 0x6EB00C4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB0494 Offset: 0x6EB0494 VA: 0x6EB0494
	public void OnDestroy() { }

	// RVA: 0x6EB068C Offset: 0x6EB068C VA: 0x6EB068C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
