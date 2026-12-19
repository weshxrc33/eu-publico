// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public abstract class QRCodeMgr // TypeDefIndex: 32423
{

	// Fields
	private const int DIAGNOSTIC_LOG_INTERVAL = 120;
	private const float MEMORY_METRICS_UPDATE_INTERVAL_SECONDS = 1;
	public static Action<string> OnLog; // 0x0
	private static readonly object _InstanceLock; // 0x8
	private static QRCodeMgr _I; // 0x10
	private long _NextStreamingDecodeRequestId; // 0x10
	private QRCodeMgr.PermissionHandler _ActiveCameraPermissionHandler; // 0x18
	[CompilerGenerated]
	private QRCodeMgr.PermissionHandler <CameraPermissionHandler>k__BackingField; // 0x20
	private List<QRCodeMgr.IDecodeHandler> _DecodeHandlers; // 0x28
	private readonly object _StreamingDecodeSessionLock; // 0x30
	private QRCodeMgr.StreamingDecodeSession _ActiveStreamingDecodeSession; // 0x38

	// Properties
	public static QRCodeMgr I { get; }
	public static QRCodeMgr ZXing { get; }
	public static QRCodeMgr MLKit { get; }
	public static QRCodeMgr MLKit_Camera2 { get; }
	public static QRCodeMgr ZXing_Camera2 { get; }
	public static QRCodeMgr System { get; }
	public virtual bool CanEncode { get; }
	public virtual bool CanDecode { get; }
	protected virtual bool MustOccupyCamera { get; }
	public virtual bool CanFixDecodingAbility { get; }
	public QRCodeMgr.PermissionHandler CameraPermissionHandler { get; set; }
	protected static bool HasCameraDevice { get; }
	private WebCamTextureFrameStream ActiveFrameStream { get; }
	public virtual Texture CameraTexture { get; }
	public virtual bool CanSetAutoFocusPoint { get; }
	public virtual Nullable<Vector2> AutoFocusPoint { get; set; }
	public virtual Rect CameraTextureUVRect { get; }
	public virtual bool IsStreamingDecodeActive { get; }
	protected virtual bool IsWorking { get; }
	public virtual double StreamingDecodeThreadAverageElapsedMs { get; }
	public virtual double StreamingDecodePssDeltaMB { get; }
	public virtual double StreamingDecodeVssDeltaMB { get; }
	public virtual string DecodeBackendName { get; }

	// Methods

	// RVA: 0x55F4538 Offset: 0x55F4538 VA: 0x55F4538
	internal static void Log(string format, object[] args) { }

	// RVA: 0x55F4654 Offset: 0x55F4654 VA: 0x55F4654
	protected void .ctor() { }

	// RVA: 0x55F4720 Offset: 0x55F4720 VA: 0x55F4720
	protected static QRCodeMgr.StreamingMemoryStats CaptureStreamingMemoryStats() { }

	// RVA: 0x55F476C Offset: 0x55F476C VA: 0x55F476C
	internal static bool ShouldLogDiagnostic(int count) { }

	// RVA: 0x55F4808 Offset: 0x55F4808 VA: 0x55F4808
	public static QRCodeMgr get_I() { }

	// RVA: 0x55F4898 Offset: 0x55F4898 VA: 0x55F4898
	private static QRCodeMgr _GetInstance() { }

	// RVA: 0x55F4928 Offset: 0x55F4928 VA: 0x55F4928
	private static QRCodeMgr _GetIOSInstance() { }

	// RVA: 0x55F4E44 Offset: 0x55F4E44 VA: 0x55F4E44
	internal static void InitImpls() { }

	// RVA: 0x55F4D24 Offset: 0x55F4D24 VA: 0x55F4D24
	public static QRCodeMgr get_ZXing() { }

	// RVA: 0x55F5058 Offset: 0x55F5058 VA: 0x55F5058
	public static QRCodeMgr get_MLKit() { }

	// RVA: 0x55F5310 Offset: 0x55F5310 VA: 0x55F5310
	public static QRCodeMgr get_MLKit_Camera2() { }

	// RVA: 0x55F557C Offset: 0x55F557C VA: 0x55F557C
	public static QRCodeMgr get_ZXing_Camera2() { }

	// RVA: 0x55F4DB4 Offset: 0x55F4DB4 VA: 0x55F4DB4
	public static QRCodeMgr get_System() { }

	// RVA: 0x55F5A00 Offset: 0x55F5A00 VA: 0x55F5A00 Slot: 4
	public virtual bool get_CanEncode() { }

	// RVA: 0x55F5A54 Offset: 0x55F5A54 VA: 0x55F5A54 Slot: 5
	public virtual bool get_CanDecode() { }

	// RVA: 0x55F5AB0 Offset: 0x55F5AB0 VA: 0x55F5AB0 Slot: 6
	protected virtual bool get_MustOccupyCamera() { }

	// RVA: 0x55F5B0C Offset: 0x55F5B0C VA: 0x55F5B0C Slot: 7
	public virtual bool get_CanFixDecodingAbility() { }

	// RVA: 0x55F5B68 Offset: 0x55F5B68 VA: 0x55F5B68 Slot: 8
	public virtual void TryFixDecodingAbility(Action<bool> callback) { }

	// RVA: 0x55F5C04 Offset: 0x55F5C04 VA: 0x55F5C04 Slot: 9
	public virtual Texture2D Encode(string text, QRCodeMgr.EncodeOptions options) { }

	// RVA: 0x55F5C78 Offset: 0x55F5C78 VA: 0x55F5C78
	internal QRCodeMgr.StreamingDecodeRequest _CreateStreamingDecodeRequest(QRCodeMgr.DecodeOptions decodeOptions) { }

	// RVA: 0x55F5DB0 Offset: 0x55F5DB0 VA: 0x55F5DB0
	internal void _BeginCameraPermissionRequest(QRCodeMgr.PermissionHandler permissionHandler, QRCodeMgr.StreamingDecodeRequest decodeRequest) { }

	// RVA: 0x55F5EA8 Offset: 0x55F5EA8 VA: 0x55F5EA8
	protected void _CancelCameraPermissionRequest() { }

	// RVA: 0x55F5F24 Offset: 0x55F5F24 VA: 0x55F5F24
	private void _OnCameraPermissionRequested(QRCodeMgr.PermissionHandler permissionHandler, bool permissionResult, QRCodeMgr.StreamingDecodeRequest decodeRequest) { }

	[CompilerGenerated]
	// RVA: 0x55F6024 Offset: 0x55F6024 VA: 0x55F6024
	public QRCodeMgr.PermissionHandler get_CameraPermissionHandler() { }

	[CompilerGenerated]
	// RVA: 0x55F602C Offset: 0x55F602C VA: 0x55F602C
	public void set_CameraPermissionHandler(QRCodeMgr.PermissionHandler value) { }

	// RVA: 0x55F6034 Offset: 0x55F6034 VA: 0x55F6034
	public void Register(QRCodeMgr.IDecodeHandler handler) { }

	// RVA: 0x55F6184 Offset: 0x55F6184 VA: 0x55F6184
	public void Unregister(QRCodeMgr.IDecodeHandler handler) { }

	// RVA: 0x55F626C Offset: 0x55F626C VA: 0x55F626C
	protected void OnDecoding(Texture texture) { }

	// RVA: 0x55F63E4 Offset: 0x55F63E4 VA: 0x55F63E4
	protected void OnTextureUVRRectChanged(Rect rect) { }

	// RVA: 0x55F659C Offset: 0x55F659C VA: 0x55F659C
	protected bool OnDecoded(string text) { }

	// RVA: 0x55F6734 Offset: 0x55F6734 VA: 0x55F6734
	protected static bool get_HasCameraDevice() { }

	// RVA: 0x55F6838 Offset: 0x55F6838 VA: 0x55F6838
	private WebCamTextureFrameStream get_ActiveFrameStream() { }

	// RVA: 0x55F698C Offset: 0x55F698C VA: 0x55F698C Slot: 10
	public virtual Texture get_CameraTexture() { }

	// RVA: 0x55F6B18 Offset: 0x55F6B18 VA: 0x55F6B18 Slot: 11
	public virtual bool get_CanSetAutoFocusPoint() { }

	// RVA: 0x55F6DF0 Offset: 0x55F6DF0 VA: 0x55F6DF0 Slot: 12
	public virtual Nullable<Vector2> get_AutoFocusPoint() { }

	// RVA: 0x55F7054 Offset: 0x55F7054 VA: 0x55F7054 Slot: 13
	public virtual void set_AutoFocusPoint(Nullable<Vector2> value) { }

	// RVA: 0x55F7294 Offset: 0x55F7294 VA: 0x55F7294 Slot: 14
	public virtual Rect get_CameraTextureUVRect() { }

	// RVA: 0x55F74F8 Offset: 0x55F74F8 VA: 0x55F74F8 Slot: 15
	public virtual bool get_IsStreamingDecodeActive() { }

	// RVA: 0x55F7558 Offset: 0x55F7558 VA: 0x55F7558 Slot: 16
	protected virtual bool get_IsWorking() { }

	// RVA: 0x55F75E4 Offset: 0x55F75E4 VA: 0x55F75E4 Slot: 17
	public virtual double get_StreamingDecodeThreadAverageElapsedMs() { }

	// RVA: 0x55F77CC Offset: 0x55F77CC VA: 0x55F77CC Slot: 18
	public virtual double get_StreamingDecodePssDeltaMB() { }

	// RVA: 0x55F79B4 Offset: 0x55F79B4 VA: 0x55F79B4 Slot: 19
	public virtual double get_StreamingDecodeVssDeltaMB() { }

	// RVA: 0x55F7B9C Offset: 0x55F7B9C VA: 0x55F7B9C
	protected bool IsActiveStreamingDecodeSession(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55F7CF4 Offset: 0x55F7CF4 VA: 0x55F7CF4 Slot: 20
	protected virtual void StartFrameStream(QRCodeMgr.StreamingDecodeSession session, bool forceRestart) { }

	// RVA: 0x55F8864 Offset: 0x55F8864 VA: 0x55F8864 Slot: 21
	protected virtual void ReleaseFrameStream(QRCodeMgr.StreamingDecodeSession session) { }

	[IDTag(0)]
	// RVA: 0x55F89A8 Offset: 0x55F89A8 VA: 0x55F89A8
	protected void OnFrameUpdated(QRCodeMgr.StreamingDecodeSession session, WebCamTexture texture) { }

	[IDTag(1)]
	// RVA: 0x55F9408 Offset: 0x55F9408 VA: 0x55F9408
	protected void OnFrameUpdated(QRCodeMgr.StreamingDecodeSession session, Color32[] pixels, int width, int height) { }

	// RVA: 0x55F8D24 Offset: 0x55F8D24 VA: 0x55F8D24
	private void RecordCapturedFrame(QRCodeMgr.StreamingDecodeSession session, string route, int width, int height, bool cached) { }

	// RVA: 0x55F9700 Offset: 0x55F9700 VA: 0x55F9700
	private static void UpdateStreamingMemoryMetrics(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55F9144 Offset: 0x55F9144 VA: 0x55F9144
	private void RecordDecodeSignal(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55F9AF8 Offset: 0x55F9AF8 VA: 0x55F9AF8 Slot: 22
	public virtual void StartDecoding(QRCodeMgr.DecodeOptions decodeOptions) { }

	// RVA: 0x55F9E70 Offset: 0x55F9E70 VA: 0x55F9E70
	private void _RequestCameraPermission(QRCodeMgr.StreamingDecodeRequest decodeRequest) { }

	// RVA: 0x55F9CE4 Offset: 0x55F9CE4 VA: 0x55F9CE4
	private static QRCodeMgr.DecodeOptions NormalizeDecodeOptions(QRCodeMgr.DecodeOptions decodeOptions) { }

	// RVA: 0x55FA2C4 Offset: 0x55FA2C4 VA: 0x55FA2C4 Slot: 23
	internal virtual void _StartStreamingDecodeRequest(QRCodeMgr.StreamingDecodeRequest decodeRequest) { }

	// RVA: 0x55FAC5C Offset: 0x55FAC5C VA: 0x55FAC5C Slot: 24
	public virtual void StopDecoding() { }

	// RVA: 0x55FB314 Offset: 0x55FB314 VA: 0x55FB314 Slot: 25
	public virtual void PauseDecoding() { }

	// RVA: 0x55FB6B8 Offset: 0x55FB6B8 VA: 0x55FB6B8 Slot: 26
	public virtual void ResumeDecoding() { }

	// RVA: 0x55FBA58 Offset: 0x55FBA58 VA: 0x55FBA58 Slot: 27
	public virtual string DecodeTexture(Texture2D texture) { }

	// RVA: 0x55FBE3C Offset: 0x55FBE3C VA: 0x55FBE3C Slot: 28
	public virtual Texture SwitchCamera(string cameraName) { }

	// RVA: 0x55FBFF4 Offset: 0x55FBFF4 VA: 0x55FBFF4 Slot: 29
	public virtual string get_DecodeBackendName() { }

	// RVA: 0x55FC078 Offset: 0x55FC078 VA: 0x55FC078 Slot: 30
	protected virtual bool WaitForDecodeBuffer(QRCodeMgr.StreamingDecodeSession session, out QRCodeMgr.FrameBuffer decodeBuffer) { }

	//  Slot: 31
	protected abstract QRCodeMgr.IStreamingDecodeProvider CreateStreamingDecodeProvider();

	//  Slot: 32
	protected abstract string DecodeOneShot(Color32[] pixels, int width, int height);

	// RVA: 0x55FC33C Offset: 0x55FC33C VA: 0x55FC33C
	private void _DecodeThread(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x55FB198 Offset: 0x55FB198 VA: 0x55FB198
	private static void OnStreamingDecodeStopped() { }

	// RVA: 0x55FD890 Offset: 0x55FD890 VA: 0x55FD890
	private static void RecordDecodeThreadElapsed(QRCodeMgr.StreamingDecodeSession session, long startTimestamp) { }

	// RVA: 0x55FDF14 Offset: 0x55FDF14 VA: 0x55FDF14
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected internal struct StreamingMemoryStats // TypeDefIndex: 32409
{

	// Fields
	public double PssMB; // 0x0
	public double VssMB; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EncodeOptions // TypeDefIndex: 32410
{

	// Fields
	public TextureFormat Format; // 0x10
	public Color ForegroundColor; // 0x14
	public Color BackgroundColor; // 0x24
	public static readonly QRCodeMgr.EncodeOptions DEFAULT; // 0x0

	// Methods

	// RVA: 0x55FDF94 Offset: 0x55FDF94 VA: 0x55FDF94
	public void .ctor() { }

	// RVA: 0x55FDF9C Offset: 0x55FDF9C VA: 0x55FDF9C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class PermissionHandler // TypeDefIndex: 32411
{

	// Fields
	internal QRCodeMgr.StreamingDecodeRequest Request; // 0x10

	// Methods

	//  Slot: 4
	public abstract Nullable<bool> Check(bool request);

	// RVA: 0x55FE024 Offset: 0x55FE024 VA: 0x55FE024
	protected void OnRequested(bool result) { }

	// RVA: 0x55FE0AC Offset: 0x55FE0AC VA: 0x55FE0AC
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class StreamingDecodeRequest // TypeDefIndex: 32412
{

	// Fields
	public readonly long Id; // 0x10
	public readonly QRCodeMgr Owner; // 0x18
	public readonly QRCodeMgr.DecodeOptions Options; // 0x20
	public bool IsCameraPermissionGranted; // 0x28

	// Methods

	// RVA: 0x55F5D58 Offset: 0x55F5D58 VA: 0x55F5D58
	public void .ctor(long id, QRCodeMgr owner, QRCodeMgr.DecodeOptions options) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IDecodeHandler // TypeDefIndex: 32413
{

	// Methods

	//  Slot: 0
	public abstract void OnDecoding(Texture texture);

	//  Slot: 1
	public abstract bool OnDecoded(string text);

	//  Slot: 2
	public abstract void OnTextureUVRectUpdated(Rect rect);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DecodeOptions // TypeDefIndex: 32414
{

	// Fields
	public string Camera; // 0x10
	public Vector2Int CameraRequestSize; // 0x18
	public float CameraRequestFrameRate; // 0x20

	// Methods

	// RVA: 0x55FA2BC Offset: 0x55FA2BC VA: 0x55FA2BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected internal interface IStreamingDecodeProvider // TypeDefIndex: 32415
{

	// Methods

	//  Slot: 0
	public abstract void Start(QRCodeMgr.DecodeOptions options);

	//  Slot: 1
	public abstract string Decode(QRCodeMgr.FrameBuffer frameBuffer);

	//  Slot: 2
	public abstract void Stop();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected internal sealed class FrameBuffer // TypeDefIndex: 32416
{

	// Fields
	public Color32[] Pixels; // 0x10
	public byte[] RGB24; // 0x18
	private GCHandle _PinnedRGB24; // 0x20
	public int Width; // 0x28
	public int Height; // 0x2C
	public bool Updated; // 0x30

	// Methods

	// RVA: 0x55FE0B4 Offset: 0x55FE0B4 VA: 0x55FE0B4
	private void EnsurePixelCount(int pixelCount) { }

	// RVA: 0x55FE188 Offset: 0x55FE188 VA: 0x55FE188
	private void ClearRGB24() { }

	[IDTag(1)]
	// RVA: 0x55F95F4 Offset: 0x55F95F4 VA: 0x55F95F4
	public bool Cache(Color32[] pixels, int width, int height) { }

	[IDTag(0)]
	// RVA: 0x55F8BB4 Offset: 0x55F8BB4 VA: 0x55F8BB4
	public bool Cache(WebCamTexture texture) { }

	// RVA: 0x55FE20C Offset: 0x55FE20C VA: 0x55FE20C
	public bool CacheRGB24(byte[] rgb24, int width, int height) { }

	// RVA: 0x55FE37C Offset: 0x55FE37C VA: 0x55FE37C
	public IntPtr EnsurePinnedRGB24(int width, int height, out int byteCount) { }

	// RVA: 0x55FE504 Offset: 0x55FE504 VA: 0x55FE504
	public void PublishRGB24(int width, int height) { }

	// RVA: 0x55FC2D8 Offset: 0x55FC2D8 VA: 0x55FC2D8
	public void Reset() { }

	// RVA: 0x55FE588 Offset: 0x55FE588 VA: 0x55FE588
	public void Dispose() { }

	// RVA: 0x55FE61C Offset: 0x55FE61C VA: 0x55FE61C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected internal sealed class StreamingDecodeSession : IDisposable // TypeDefIndex: 32417
{

	// Fields
	public readonly long Id; // 0x10
	public readonly QRCodeMgr.DecodeOptions Options; // 0x18
	public readonly string DecodeBackendName; // 0x20
	public readonly object FrameBuffersLock; // 0x28
	public readonly object MetricsLock; // 0x30
	public readonly AutoResetEvent DecodeTrigger; // 0x38
	public readonly AutoResetEvent HandlerTrigger; // 0x40
	internal WebCamTextureFrameStream FrameStream; // 0x48
	public string FrameStreamOwnerName; // 0x50
	public bool IsPaused; // 0x58
	public Thread DecodeThread; // 0x60
	public Action<WebCamTexture> OnWebCamTextureFrameUpdated; // 0x68
	public Action<Color32[], int, int> OnFrameUpdated; // 0x70
	public Action<Rect> OnUVRectUpdated; // 0x78
	public QRCodeMgr.FrameBuffer CaptureBuffer; // 0x80
	public QRCodeMgr.FrameBuffer DecodeBuffer; // 0x88
	public bool DecodeHandlerResult; // 0x90
	public QRCodeMgr.IStreamingDecodeProvider DecodeProvider; // 0x98
	public double DecodeThreadAverageElapsedMs; // 0xA0
	public int DecodeThreadSampleCount; // 0xA8
	public QRCodeMgr.StreamingMemoryStats BaselineMemoryStats; // 0xB0
	public double StreamingPssDeltaMB; // 0xC0
	public double StreamingVssDeltaMB; // 0xC8
	public float NextMemoryMetricsUpdateTime; // 0xD0
	public int CapturedFrameCount; // 0xD4
	public int DecodeSignalCount; // 0xD8
	public int DecodeAttemptCount; // 0xDC
	public int DecodedResultCount; // 0xE0

	// Methods

	// RVA: 0x55FA968 Offset: 0x55FA968 VA: 0x55FA968
	public void .ctor(long id, QRCodeMgr.DecodeOptions options, string decodeBackendName) { }

	// RVA: 0x55F88DC Offset: 0x55F88DC VA: 0x55F88DC
	public void ReleaseFrameStream() { }

	// RVA: 0x55FAB88 Offset: 0x55FAB88 VA: 0x55FAB88 Slot: 4
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32418
{

	// Fields
	public static readonly QRCodeMgr.<>c <>9; // 0x0
	public static Action <>9__107_0; // 0x8

	// Methods

	// RVA: 0x55FE910 Offset: 0x55FE910 VA: 0x55FE910
	private static void .cctor() { }

	// RVA: 0x55FE974 Offset: 0x55FE974 VA: 0x55FE974
	public void .ctor() { }

	// RVA: 0x55FE97C Offset: 0x55FE97C VA: 0x55FE97C
	internal void <OnStreamingDecodeStopped>b__107_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 32419
{

	// Fields
	public QRCodeMgr <>4__this; // 0x10
	public QRCodeMgr.StreamingDecodeSession session; // 0x18

	// Methods

	// RVA: 0x55FD888 Offset: 0x55FD888 VA: 0x55FD888
	public void .ctor() { }

	// RVA: 0x55FE9E4 Offset: 0x55FE9E4 VA: 0x55FE9E4
	internal void <_DecodeThread>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_1 // TypeDefIndex: 32420
{

	// Fields
	public string decodedText; // 0x10
	public QRCodeMgr.<>c__DisplayClass106_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x55FDA54 Offset: 0x55FDA54 VA: 0x55FDA54
	public void .ctor() { }

	// RVA: 0x55FEA40 Offset: 0x55FEA40 VA: 0x55FEA40
	internal void <_DecodeThread>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 32421
{

	// Fields
	public QRCodeMgr <>4__this; // 0x10
	public QRCodeMgr.StreamingDecodeSession session; // 0x18

	// Methods

	// RVA: 0x55F7FC0 Offset: 0x55F7FC0 VA: 0x55F7FC0
	public void .ctor() { }

	// RVA: 0x55FEE1C Offset: 0x55FEE1C VA: 0x55FEE1C
	internal void <StartFrameStream>b__0(WebCamTexture texture) { }

	// RVA: 0x55FEE40 Offset: 0x55FEE40 VA: 0x55FEE40
	internal void <StartFrameStream>b__1(Color32[] pixels, int width, int height) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 32422
{

	// Fields
	public QRCodeMgr <>4__this; // 0x10
	public QRCodeMgr.StreamingDecodeSession session; // 0x18

	// Methods

	// RVA: 0x55FA960 Offset: 0x55FA960 VA: 0x55FA960
	public void .ctor() { }

	// RVA: 0x55FEE6C Offset: 0x55FEE6C VA: 0x55FEE6C
	internal void <_StartStreamingDecodeRequest>b__0() { }
}
