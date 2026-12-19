// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public sealed class CinemachineCore // TypeDefIndex: 1477
{

	// Fields
	public static readonly int kStreamingVersion; // 0x0
	public static readonly string kVersionString; // 0x8
	private static CinemachineCore sInstance; // 0x10
	public static bool sShowHiddenObjects; // 0x18
	public static CinemachineCore.AxisInputDelegate GetInputAxis; // 0x20
	public static CinemachineCore.GetBlendOverrideDelegate GetBlendOverride; // 0x28
	public static CinemachineBrain.BrainEvent CameraUpdatedEvent; // 0x30
	private List<CinemachineBrain> mActiveBrains; // 0x10
	private List<CinemachineVirtualCameraBase> mActiveCameras; // 0x18
	private List<List<CinemachineVirtualCameraBase>> mAllCameras; // 0x20
	private CinemachineVirtualCameraBase mRoundRobinVcamLastFrame; // 0x28
	private static float mLastUpdateTime; // 0x38
	[CompilerGenerated]
	private static int <FixedFrameCount>k__BackingField; // 0x3C
	private static Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus> mUpdateStatus; // 0x40
	[CompilerGenerated]
	private CinemachineCore.UpdateFilter <CurrentUpdateFilter>k__BackingField; // 0x30

	// Properties
	public static CinemachineCore Instance { get; }
	public int BrainCount { get; }
	public int VirtualCameraCount { get; }
	private static int FixedFrameCount { get; set; }
	internal CinemachineCore.UpdateFilter CurrentUpdateFilter { get; set; }

	// Methods

	// RVA: 0x20F5BE4 Offset: 0x20F5BE4 VA: 0x20F5BE4
	public static CinemachineCore get_Instance() { }

	// RVA: 0x20F5DF8 Offset: 0x20F5DF8 VA: 0x20F5DF8
	public int get_BrainCount() { }

	// RVA: 0x20F5E44 Offset: 0x20F5E44 VA: 0x20F5E44
	public CinemachineBrain GetActiveBrain(int index) { }

	// RVA: 0x20F5EA8 Offset: 0x20F5EA8 VA: 0x20F5EA8
	internal void AddActiveBrain(CinemachineBrain brain) { }

	// RVA: 0x20F5F64 Offset: 0x20F5F64 VA: 0x20F5F64
	internal void RemoveActiveBrain(CinemachineBrain brain) { }

	// RVA: 0x20F5FC8 Offset: 0x20F5FC8 VA: 0x20F5FC8
	public int get_VirtualCameraCount() { }

	// RVA: 0x20F6014 Offset: 0x20F6014 VA: 0x20F6014
	public CinemachineVirtualCameraBase GetVirtualCamera(int index) { }

	// RVA: 0x20F6078 Offset: 0x20F6078 VA: 0x20F6078
	internal void AddActiveCamera(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F61B4 Offset: 0x20F61B4 VA: 0x20F61B4
	internal void RemoveActiveCamera(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F6218 Offset: 0x20F6218 VA: 0x20F6218
	internal void CameraAwakened(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F65D8 Offset: 0x20F65D8 VA: 0x20F65D8
	internal void CameraDestroyed(CinemachineVirtualCameraBase vcam) { }

	[CompilerGenerated]
	// RVA: 0x20F6694 Offset: 0x20F6694 VA: 0x20F6694
	private static int get_FixedFrameCount() { }

	[CompilerGenerated]
	// RVA: 0x20F6710 Offset: 0x20F6710 VA: 0x20F6710
	private static void set_FixedFrameCount(int value) { }

	// RVA: 0x20F679C Offset: 0x20F679C VA: 0x20F679C
	internal void UpdateAllActiveVirtualCameras(int layerMask, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x20F6F08 Offset: 0x20F6F08 VA: 0x20F6F08
	internal void UpdateVirtualCamera(CinemachineVirtualCameraBase vcam, Vector3 worldUp, float deltaTime) { }

	[RuntimeInitializeOnLoadMethod]
	// RVA: 0x20F77C0 Offset: 0x20F77C0 VA: 0x20F77C0
	private static void InitializeModule() { }

	[CompilerGenerated]
	// RVA: 0x20F7864 Offset: 0x20F7864 VA: 0x20F7864
	internal CinemachineCore.UpdateFilter get_CurrentUpdateFilter() { }

	[CompilerGenerated]
	// RVA: 0x20F786C Offset: 0x20F786C VA: 0x20F786C
	internal void set_CurrentUpdateFilter(CinemachineCore.UpdateFilter value) { }

	// RVA: 0x20F73A8 Offset: 0x20F73A8 VA: 0x20F73A8
	private static Transform GetUpdateTarget(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F7874 Offset: 0x20F7874 VA: 0x20F7874
	public UpdateTracker.UpdateClock GetVcamUpdateStatus(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F6DB0 Offset: 0x20F6DB0 VA: 0x20F6DB0
	public bool IsLive(ICinemachineCamera vcam) { }

	// RVA: 0x20F797C Offset: 0x20F797C VA: 0x20F797C
	public void GenerateCameraActivationEvent(ICinemachineCamera vcam, ICinemachineCamera vcamFrom) { }

	// RVA: 0x20F7AF8 Offset: 0x20F7AF8 VA: 0x20F7AF8
	public void GenerateCameraCutEvent(ICinemachineCamera vcam) { }

	// RVA: 0x20F7C64 Offset: 0x20F7C64 VA: 0x20F7C64
	public CinemachineBrain FindPotentialTargetBrain(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x20F5CC4 Offset: 0x20F5CC4 VA: 0x20F5CC4
	public void .ctor() { }

	// RVA: 0x20F7F68 Offset: 0x20F7F68 VA: 0x20F7F68
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Stage // TypeDefIndex: 1472
{

	// Fields
	public int value__; // 0x0
	public const CinemachineCore.Stage Body = 0;
	public const CinemachineCore.Stage Aim = 1;
	public const CinemachineCore.Stage Noise = 2;
	public const CinemachineCore.Stage Finalize = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AxisInputDelegate : MulticastDelegate // TypeDefIndex: 1473
{

	// Methods

	// RVA: 0x20F811C Offset: 0x20F811C VA: 0x20F811C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20F82AC Offset: 0x20F82AC VA: 0x20F82AC Slot: 13
	public virtual float Invoke(string axisName);

	// RVA: 0x20F82C0 Offset: 0x20F82C0 VA: 0x20F82C0 Slot: 14
	public virtual IAsyncResult BeginInvoke(string axisName, AsyncCallback callback, object object);

	// RVA: 0x20F8310 Offset: 0x20F8310 VA: 0x20F8310 Slot: 15
	public virtual float EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GetBlendOverrideDelegate : MulticastDelegate // TypeDefIndex: 1474
{

	// Methods

	// RVA: 0x20F86D0 Offset: 0x20F86D0 VA: 0x20F86D0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20F87E4 Offset: 0x20F87E4 VA: 0x20F87E4 Slot: 13
	public virtual CinemachineBlendDefinition Invoke(ICinemachineCamera fromVcam, ICinemachineCamera toVcam, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner);

	// RVA: 0x20F87F8 Offset: 0x20F87F8 VA: 0x20F87F8 Slot: 14
	public virtual IAsyncResult BeginInvoke(ICinemachineCamera fromVcam, ICinemachineCamera toVcam, CinemachineBlendDefinition defaultBlend, MonoBehaviour owner, AsyncCallback callback, object object);

	// RVA: 0x20F88CC Offset: 0x20F88CC VA: 0x20F88CC Slot: 15
	public virtual CinemachineBlendDefinition EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UpdateStatus // TypeDefIndex: 1475
{

	// Fields
	public int lastUpdateFrame; // 0x10
	public int lastUpdateFixedFrame; // 0x14
	public UpdateTracker.UpdateClock lastUpdateMode; // 0x18

	// Methods

	// RVA: 0x20F7788 Offset: 0x20F7788 VA: 0x20F7788
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum UpdateFilter // TypeDefIndex: 1476
{

	// Fields
	public int value__; // 0x0
	public const CinemachineCore.UpdateFilter Fixed = 0;
	public const CinemachineCore.UpdateFilter Late = 1;
	public const CinemachineCore.UpdateFilter Smart = 8;
	public const CinemachineCore.UpdateFilter SmartFixed = 8;
	public const CinemachineCore.UpdateFilter SmartLate = 9;
}
