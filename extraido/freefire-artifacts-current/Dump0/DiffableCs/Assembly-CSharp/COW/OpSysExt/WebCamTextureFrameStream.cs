// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal sealed class WebCamTextureFrameStream // TypeDefIndex: 32444
{

	// Fields
	private static readonly object _SharedStreamLock; // 0x0
	private static WebCamTextureFrameStream _SharedStream; // 0x8
	private static long _NextOwnerId; // 0x10
	private readonly object _Lock; // 0x10
	private WebCamTexture _WebCamTexture; // 0x18
	private WebCamTextureFrameStream.Observer _Observer; // 0x20
	private Color32[] _FramePixels; // 0x28
	private QRCodeMgr.DecodeOptions _Options; // 0x30
	private string _OwnerName; // 0x38
	private int _SourceFrameCount; // 0x40
	private int _DirectFrameDispatchCount; // 0x44
	private int _SharedFrameDispatchCount; // 0x48
	private readonly HashSet<QRCodeMgr.StreamingDecodeSession> _Sessions; // 0x50
	private readonly List<QRCodeMgr.StreamingDecodeSession> _SessionSnapshot; // 0x58

	// Properties
	public static bool HasCameraDevice { get; }
	public bool HasReference { get; }
	public Texture CameraTexture { get; }
	public Rect UVRect { get; }
	public bool CanSetAutoFocusPoint { get; }
	public Nullable<Vector2> AutoFocusPoint { get; set; }

	// Methods

	// RVA: 0x55F67CC Offset: 0x55F67CC VA: 0x55F67CC
	public static bool get_HasCameraDevice() { }

	// RVA: 0x55F80D4 Offset: 0x55F80D4 VA: 0x55F80D4
	public static WebCamTextureFrameStream GetShared() { }

	// RVA: 0x55F7FC8 Offset: 0x55F7FC8 VA: 0x55F7FC8
	public static string CreateOwnerName(string backendName) { }

	// RVA: 0x560AFA0 Offset: 0x560AFA0 VA: 0x560AFA0
	public bool get_HasReference() { }

	// RVA: 0x55F6A00 Offset: 0x55F6A00 VA: 0x55F6A00
	public Texture get_CameraTexture() { }

	// RVA: 0x55F7308 Offset: 0x55F7308 VA: 0x55F7308
	public Rect get_UVRect() { }

	// RVA: 0x55F6B8C Offset: 0x55F6B8C VA: 0x55F6B8C
	public bool get_CanSetAutoFocusPoint() { }

	// RVA: 0x55F6E7C Offset: 0x55F6E7C VA: 0x55F6E7C
	public Nullable<Vector2> get_AutoFocusPoint() { }

	// RVA: 0x55F70F0 Offset: 0x55F70F0 VA: 0x55F70F0
	public void set_AutoFocusPoint(Nullable<Vector2> value) { }

	// RVA: 0x55F82E0 Offset: 0x55F82E0 VA: 0x55F82E0
	public void Retain(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55FE68C Offset: 0x55FE68C VA: 0x55FE68C
	public void Release(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55F8478 Offset: 0x55F8478 VA: 0x55F8478
	public void Start(QRCodeMgr.DecodeOptions options, string ownerName, bool forceRestart) { }

	// RVA: 0x55FB45C Offset: 0x55FB45C VA: 0x55FB45C
	public void Pause(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55FB800 Offset: 0x55FB800 VA: 0x55FB800
	public void Resume(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x560BCE0 Offset: 0x560BCE0 VA: 0x560BCE0
	private bool ShouldPauseCameraLocked() { }

	// RVA: 0x560B4A0 Offset: 0x560B4A0 VA: 0x560B4A0
	private void ApplyPauseStateLocked() { }

	// RVA: 0x560BEE4 Offset: 0x560BEE4 VA: 0x560BEE4
	private int GetActiveSessionCountLocked() { }

	// RVA: 0x560B410 Offset: 0x560B410 VA: 0x560B410
	private bool ShouldReleaseSharedFramePixelsLocked() { }

	// RVA: 0x560B6E8 Offset: 0x560B6E8 VA: 0x560B6E8
	private static QRCodeMgr.DecodeOptions CloneOptions(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x560B5C0 Offset: 0x560B5C0 VA: 0x560B5C0
	private static bool IsSameConfig(QRCodeMgr.DecodeOptions a, QRCodeMgr.DecodeOptions b) { }

	// RVA: 0x560B7AC Offset: 0x560B7AC VA: 0x560B7AC
	private void CreateLocked(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x560C06C Offset: 0x560C06C VA: 0x560C06C
	private static bool ResolveIsFrontFacing(string cameraName) { }

	// RVA: 0x560C218 Offset: 0x560C218 VA: 0x560C218
	private void OnFrameUpdated(WebCamTexture texture) { }

	// RVA: 0x560CABC Offset: 0x560CABC VA: 0x560CABC
	private void OnUVRectUpdated(Rect rect) { }

	// RVA: 0x560B214 Offset: 0x560B214 VA: 0x560B214
	private void DestroyLocked() { }

	// RVA: 0x560B0F4 Offset: 0x560B0F4 VA: 0x560B0F4
	public void .ctor() { }

	// RVA: 0x560CEEC Offset: 0x560CEEC VA: 0x560CEEC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Observer : MonoBehaviour // TypeDefIndex: 32443
{

	// Fields
	public WebCamTexture Target; // 0x20
	public Action<WebCamTexture> TargetFrameUpdateTrigger; // 0x28
	public Action<Rect> TargetRectUpdateTrigger; // 0x30
	public bool IsFrontFacing; // 0x38
	private static readonly Rect UV_RECT_DEFAULT; // 0x0
	[CompilerGenerated]
	private Rect <UVRect>k__BackingField; // 0x3C

	// Properties
	public Rect UVRect { get; set; }

	// Methods

	// RVA: 0x5615EEC Offset: 0x5615EEC VA: 0x5615EEC
	public void Start() { }

	// RVA: 0x5615FCC Offset: 0x5615FCC VA: 0x5615FCC
	public void Update() { }

	// RVA: 0x56161E8 Offset: 0x56161E8 VA: 0x56161E8
	private void _UpdateUVRect() { }

	[CompilerGenerated]
	// RVA: 0x561648C Offset: 0x561648C VA: 0x561648C
	public Rect get_UVRect() { }

	[CompilerGenerated]
	// RVA: 0x5616498 Offset: 0x5616498 VA: 0x5616498
	private void set_UVRect(Rect value) { }

	// RVA: 0x56164A4 Offset: 0x56164A4 VA: 0x56164A4
	public void .ctor() { }

	// RVA: 0x56164AC Offset: 0x56164AC VA: 0x56164AC
	private static void .cctor() { }
}
