// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal sealed class QRCodeMgr_MLKit_Camera2 : QRCodeMgr_MLKit // TypeDefIndex: 32433
{

	// Fields
	private const int EVENT_CREATE = 1;
	private const int EVENT_UPDATE = 2;
	private const int EVENT_RELEASE = 3;
	private const float METRICS_UPDATE_INTERVAL_SECONDS = 1;
	private const string CAMERA2_VERTEX_SHADER = "attribute vec2 aPosition;\nattribute vec2 aTexCoord;\nvarying vec2 vTexCoord;\nuniform mat4 uTextureTransform;\nvoid main() { gl_Position = vec4(aPosition, 0.0, 1.0); vTexCoord = (uTextureTransform * vec4(aTexCoord, 0.0, 1.0)).xy; }\n";
	private const string CAMERA2_FRAGMENT_SHADER = "#extension GL_OES_EGL_image_external : require\nprecision mediump float;\nvarying vec2 vTexCoord;\nuniform samplerExternalOES uCameraTexture;\nvoid main() { vec4 color = texture2D(uCameraTexture, vTexCoord); gl_FragColor = vec4(color.rgb, 1.0); }\n";
	private static readonly object _InstanceLock; // 0x0
	private static QRCodeMgr_MLKit_Camera2 _Instance; // 0x8
	private readonly object _NativeSessionLock; // 0x40
	private QRCodeMgr_MLKit_Camera2.NativeSession _ActiveNativeSession; // 0x48

	// Properties
	internal static QRCodeMgr_MLKit_Camera2 Instance { get; }
	internal static bool IsSupported { get; }
	protected override bool MustOccupyCamera { get; }
	public override bool CanDecode { get; }
	public override Texture CameraTexture { get; }
	public override bool CanSetAutoFocusPoint { get; }
	public override Nullable<Vector2> AutoFocusPoint { get; set; }
	public override Rect CameraTextureUVRect { get; }
	public override bool IsStreamingDecodeActive { get; }
	public override double StreamingDecodeThreadAverageElapsedMs { get; }
	public override double StreamingDecodePssDeltaMB { get; }
	public override double StreamingDecodeVssDeltaMB { get; }

	// Methods

	// RVA: 0x55F53A8 Offset: 0x55F53A8 VA: 0x55F53A8
	internal static QRCodeMgr_MLKit_Camera2 get_Instance() { }

	// RVA: 0x5603D18 Offset: 0x5603D18 VA: 0x5603D18
	internal static bool get_IsSupported() { }

	// RVA: 0x5603C14 Offset: 0x5603C14 VA: 0x5603C14
	private void .ctor() { }

	// RVA: 0x5603D60 Offset: 0x5603D60 VA: 0x5603D60 Slot: 6
	protected override bool get_MustOccupyCamera() { }

	// RVA: 0x5603E40 Offset: 0x5603E40 VA: 0x5603E40 Slot: 5
	public override bool get_CanDecode() { }

	// RVA: 0x5603F40 Offset: 0x5603F40 VA: 0x5603F40 Slot: 10
	public override Texture get_CameraTexture() { }

	// RVA: 0x560407C Offset: 0x560407C VA: 0x560407C Slot: 11
	public override bool get_CanSetAutoFocusPoint() { }

	// RVA: 0x56040D8 Offset: 0x56040D8 VA: 0x56040D8 Slot: 12
	public override Nullable<Vector2> get_AutoFocusPoint() { }

	// RVA: 0x560413C Offset: 0x560413C VA: 0x560413C Slot: 13
	public override void set_AutoFocusPoint(Nullable<Vector2> value) { }

	// RVA: 0x56041B4 Offset: 0x56041B4 VA: 0x56041B4 Slot: 14
	public override Rect get_CameraTextureUVRect() { }

	// RVA: 0x5604224 Offset: 0x5604224 VA: 0x5604224 Slot: 15
	public override bool get_IsStreamingDecodeActive() { }

	// RVA: 0x56043A8 Offset: 0x56043A8 VA: 0x56043A8 Slot: 17
	public override double get_StreamingDecodeThreadAverageElapsedMs() { }

	// RVA: 0x5604424 Offset: 0x5604424 VA: 0x5604424 Slot: 18
	public override double get_StreamingDecodePssDeltaMB() { }

	// RVA: 0x56044A0 Offset: 0x56044A0 VA: 0x56044A0 Slot: 19
	public override double get_StreamingDecodeVssDeltaMB() { }

	// RVA: 0x560451C Offset: 0x560451C VA: 0x560451C Slot: 25
	public override void PauseDecoding() { }

	// RVA: 0x5604594 Offset: 0x5604594 VA: 0x5604594 Slot: 26
	public override void ResumeDecoding() { }

	// RVA: 0x560460C Offset: 0x560460C VA: 0x560460C Slot: 28
	public override Texture SwitchCamera(string cameraName) { }

	// RVA: 0x56046B0 Offset: 0x56046B0 VA: 0x56046B0 Slot: 23
	internal override void _StartStreamingDecodeRequest(QRCodeMgr.StreamingDecodeRequest decodeRequest) { }

	// RVA: 0x5604778 Offset: 0x5604778 VA: 0x5604778 Slot: 24
	public override void StopDecoding() { }

	// RVA: 0x5604CC0 Offset: 0x5604CC0 VA: 0x5604CC0
	private void UpdateNativeSession(QRCodeMgr_MLKit_Camera2.NativeSession session) { }

	// RVA: 0x5604D38 Offset: 0x5604D38 VA: 0x5604D38
	private void UpdateStreamingMetrics(QRCodeMgr_MLKit_Camera2.NativeSession session) { }

	// RVA: 0x5604D9C Offset: 0x5604D9C VA: 0x5604D9C
	private void EnsureCameraTexture(QRCodeMgr_MLKit_Camera2.NativeSession session) { }

	// RVA: 0x5604934 Offset: 0x5604934 VA: 0x5604934
	private void ReleaseNativeSession(QRCodeMgr_MLKit_Camera2.NativeSession session) { }

	// RVA: 0x5604290 Offset: 0x5604290 VA: 0x5604290
	private QRCodeMgr_MLKit_Camera2.NativeSession GetActiveSession() { }

	// RVA: 0x5604E00 Offset: 0x5604E00 VA: 0x5604E00
	private static QRCodeMgr.DecodeOptions NormalizeOptions(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x5604F8C Offset: 0x5604F8C VA: 0x5604F8C
	private static void .cctor() { }

	// RVA: 0x560500C Offset: 0x560500C VA: 0x560500C
	public bool <>iFixBaseProxy_get_MustOccupyCamera() { }

	// RVA: 0x5605068 Offset: 0x5605068 VA: 0x5605068
	public bool <>iFixBaseProxy_get_CanDecode() { }

	// RVA: 0x56050C4 Offset: 0x56050C4 VA: 0x56050C4
	public Texture <>iFixBaseProxy_get_CameraTexture() { }

	// RVA: 0x5605138 Offset: 0x5605138 VA: 0x5605138
	public bool <>iFixBaseProxy_get_CanSetAutoFocusPoint() { }

	// RVA: 0x56051AC Offset: 0x56051AC VA: 0x56051AC
	public Nullable<Vector2> <>iFixBaseProxy_get_AutoFocusPoint() { }

	// RVA: 0x5605238 Offset: 0x5605238 VA: 0x5605238
	public void <>iFixBaseProxy_set_AutoFocusPoint(Nullable<Vector2> P0) { }

	// RVA: 0x56052D4 Offset: 0x56052D4 VA: 0x56052D4
	public Rect <>iFixBaseProxy_get_CameraTextureUVRect() { }

	// RVA: 0x56052D8 Offset: 0x56052D8 VA: 0x56052D8
	public bool <>iFixBaseProxy_get_IsStreamingDecodeActive() { }

	// RVA: 0x5605338 Offset: 0x5605338 VA: 0x5605338
	public double <>iFixBaseProxy_get_StreamingDecodeThreadAverageElapsedMs() { }

	// RVA: 0x560533C Offset: 0x560533C VA: 0x560533C
	public double <>iFixBaseProxy_get_StreamingDecodePssDeltaMB() { }

	// RVA: 0x5605340 Offset: 0x5605340 VA: 0x5605340
	public double <>iFixBaseProxy_get_StreamingDecodeVssDeltaMB() { }

	// RVA: 0x5605344 Offset: 0x5605344 VA: 0x5605344
	public void <>iFixBaseProxy_PauseDecoding() { }

	// RVA: 0x5605348 Offset: 0x5605348 VA: 0x5605348
	public void <>iFixBaseProxy_ResumeDecoding() { }

	// RVA: 0x560534C Offset: 0x560534C VA: 0x560534C
	public Texture <>iFixBaseProxy_SwitchCamera(string P0) { }

	// RVA: 0x5605350 Offset: 0x5605350 VA: 0x5605350
	public void <>iFixBaseProxy__StartStreamingDecodeRequest(QRCodeMgr.StreamingDecodeRequest P0) { }

	// RVA: 0x5605354 Offset: 0x5605354 VA: 0x5605354
	public void <>iFixBaseProxy_StopDecoding() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class NativeSession // TypeDefIndex: 32431
{

	// Fields
	public readonly long RequestId; // 0x10
	public readonly QRCodeMgr.DecodeOptions Options; // 0x18
	public readonly int NativeHandle; // 0x20
	public Texture2D CameraTexture; // 0x28
	public QRCodeMgr_MLKit_Camera2.Observer UpdateObserver; // 0x30
	public bool IsPaused; // 0x38
	public double AverageDecodeElapsedMs; // 0x40
	public QRCodeMgr.StreamingMemoryStats BaselineMemoryStats; // 0x48
	public double StreamingPssDeltaMB; // 0x58
	public double StreamingVssDeltaMB; // 0x60
	public float NextMetricsUpdateTime; // 0x68

	// Methods

	// RVA: 0x5605358 Offset: 0x5605358 VA: 0x5605358
	public void .ctor(long requestId, QRCodeMgr.DecodeOptions options, int nativeHandle, QRCodeMgr.StreamingMemoryStats baselineMemoryStats) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Observer : MonoBehaviour // TypeDefIndex: 32432
{

	// Fields
	public QRCodeMgr_MLKit_Camera2 Owner; // 0x20
	public QRCodeMgr_MLKit_Camera2.NativeSession Session; // 0x28

	// Methods

	// RVA: 0x56053BC Offset: 0x56053BC VA: 0x56053BC
	private void Update() { }

	// RVA: 0x56054F4 Offset: 0x56054F4 VA: 0x56054F4
	public void .ctor() { }
}
