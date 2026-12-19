// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal sealed class QRCodeMgr_ZXing_Camera2 : QRCodeMgr // TypeDefIndex: 32442
{

	// Fields
	private const int EventCreate = 1;
	private const int EventUpdate = 2;
	private const int EventRelease = 3;
	private const string VertexShader = "attribute vec2 aPosition;\nattribute vec2 aTexCoord;\nvarying vec2 vTexCoord;\nuniform mat4 uTextureTransform;\nvoid main() { gl_Position = vec4(aPosition, 0.0, 1.0); vTexCoord = (uTextureTransform * vec4(aTexCoord, 0.0, 1.0)).xy; }\n";
	private const string FragmentShader = "#extension GL_OES_EGL_image_external : require\nprecision mediump float;\nvarying vec2 vTexCoord;\nuniform samplerExternalOES uCameraTexture;\nvoid main() { vec4 color = texture2D(uCameraTexture, vTexCoord); gl_FragColor = vec4(color.rgb, 1.0); }\n";
	private static readonly object InstanceLock; // 0x0
	private static QRCodeMgr_ZXing_Camera2 _Instance; // 0x8
	private readonly object _NativeSessionLock; // 0x40
	private QRCodeMgr_ZXing_Camera2.NativeSession _NativeSession; // 0x48

	// Properties
	internal static QRCodeMgr_ZXing_Camera2 Instance { get; }
	internal static bool IsSupported { get; }
	public override bool CanDecode { get; }
	protected override bool MustOccupyCamera { get; }
	public override Texture CameraTexture { get; }
	public override Rect CameraTextureUVRect { get; }

	// Methods

	// RVA: 0x55F5614 Offset: 0x55F5614 VA: 0x55F5614
	internal static QRCodeMgr_ZXing_Camera2 get_Instance() { }

	// RVA: 0x5608CC0 Offset: 0x5608CC0 VA: 0x5608CC0
	private void .ctor() { }

	// RVA: 0x5608D6C Offset: 0x5608D6C VA: 0x5608D6C
	internal static bool get_IsSupported() { }

	// RVA: 0x5608DB4 Offset: 0x5608DB4 VA: 0x5608DB4 Slot: 5
	public override bool get_CanDecode() { }

	// RVA: 0x5608E94 Offset: 0x5608E94 VA: 0x5608E94 Slot: 6
	protected override bool get_MustOccupyCamera() { }

	// RVA: 0x5608F74 Offset: 0x5608F74 VA: 0x5608F74 Slot: 10
	public override Texture get_CameraTexture() { }

	// RVA: 0x56090B0 Offset: 0x56090B0 VA: 0x56090B0 Slot: 14
	public override Rect get_CameraTextureUVRect() { }

	// RVA: 0x5609120 Offset: 0x5609120 VA: 0x5609120 Slot: 31
	protected override QRCodeMgr.IStreamingDecodeProvider CreateStreamingDecodeProvider() { }

	// RVA: 0x56091C4 Offset: 0x56091C4 VA: 0x56091C4 Slot: 32
	protected override string DecodeOneShot(Color32[] pixels, int width, int height) { }

	// RVA: 0x5609380 Offset: 0x5609380 VA: 0x5609380 Slot: 20
	protected override void StartFrameStream(QRCodeMgr.StreamingDecodeSession session, bool forceRestart) { }

	// RVA: 0x560999C Offset: 0x560999C VA: 0x560999C Slot: 21
	protected override void ReleaseFrameStream(QRCodeMgr.StreamingDecodeSession session) { }

	// RVA: 0x5609DD4 Offset: 0x5609DD4 VA: 0x5609DD4 Slot: 30
	protected override bool WaitForDecodeBuffer(QRCodeMgr.StreamingDecodeSession session, out QRCodeMgr.FrameBuffer decodeBuffer) { }

	// RVA: 0x560A2DC Offset: 0x560A2DC VA: 0x560A2DC Slot: 25
	public override void PauseDecoding() { }

	// RVA: 0x560A3A8 Offset: 0x560A3A8 VA: 0x560A3A8 Slot: 26
	public override void ResumeDecoding() { }

	// RVA: 0x560A474 Offset: 0x560A474 VA: 0x560A474 Slot: 28
	public override Texture SwitchCamera(string cameraName) { }

	// RVA: 0x560A1C4 Offset: 0x560A1C4 VA: 0x560A1C4
	private QRCodeMgr_ZXing_Camera2.NativeSession GetNativeSession() { }

	// RVA: 0x560A580 Offset: 0x560A580 VA: 0x560A580
	private void UpdateNativeSession(QRCodeMgr_ZXing_Camera2.NativeSession nativeSession) { }

	// RVA: 0x560A804 Offset: 0x560A804 VA: 0x560A804
	private void EnsurePreviewTexture(QRCodeMgr_ZXing_Camera2.NativeSession nativeSession) { }

	// RVA: 0x560A9C4 Offset: 0x560A9C4 VA: 0x560A9C4
	private static void .cctor() { }

	// RVA: 0x560AA44 Offset: 0x560AA44 VA: 0x560AA44
	public bool <>iFixBaseProxy_get_CanDecode() { }

	// RVA: 0x560AAA0 Offset: 0x560AAA0 VA: 0x560AAA0
	public bool <>iFixBaseProxy_get_MustOccupyCamera() { }

	// RVA: 0x560AAFC Offset: 0x560AAFC VA: 0x560AAFC
	public Texture <>iFixBaseProxy_get_CameraTexture() { }

	// RVA: 0x560AB70 Offset: 0x560AB70 VA: 0x560AB70
	public Rect <>iFixBaseProxy_get_CameraTextureUVRect() { }

	// RVA: 0x560AB74 Offset: 0x560AB74 VA: 0x560AB74
	public void <>iFixBaseProxy_StartFrameStream(QRCodeMgr.StreamingDecodeSession P0, bool P1) { }

	// RVA: 0x560AB78 Offset: 0x560AB78 VA: 0x560AB78
	public void <>iFixBaseProxy_ReleaseFrameStream(QRCodeMgr.StreamingDecodeSession P0) { }

	// RVA: 0x560ABF0 Offset: 0x560ABF0 VA: 0x560ABF0
	public bool <>iFixBaseProxy_WaitForDecodeBuffer(QRCodeMgr.StreamingDecodeSession P0, out QRCodeMgr.FrameBuffer P1) { }

	// RVA: 0x560ABF4 Offset: 0x560ABF4 VA: 0x560ABF4
	public void <>iFixBaseProxy_PauseDecoding() { }

	// RVA: 0x560ABF8 Offset: 0x560ABF8 VA: 0x560ABF8
	public void <>iFixBaseProxy_ResumeDecoding() { }

	// RVA: 0x560ABFC Offset: 0x560ABFC VA: 0x560ABFC
	public Texture <>iFixBaseProxy_SwitchCamera(string P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class NativeSession // TypeDefIndex: 32439
{

	// Fields
	public readonly QRCodeMgr.StreamingDecodeSession DecodeSession; // 0x10
	public readonly int Handle; // 0x18
	public QRCodeMgr_ZXing_Camera2.Observer Observer; // 0x20
	public Texture2D Texture; // 0x28
	public int LastCopiedRgb24FrameVersion; // 0x30

	// Methods

	// RVA: 0x5609954 Offset: 0x5609954 VA: 0x5609954
	public void .ctor(QRCodeMgr.StreamingDecodeSession decodeSession, int handle) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Observer : MonoBehaviour // TypeDefIndex: 32440
{

	// Fields
	public QRCodeMgr_ZXing_Camera2 Owner; // 0x20
	public QRCodeMgr_ZXing_Camera2.NativeSession Session; // 0x28

	// Methods

	// RVA: 0x560AC00 Offset: 0x560AC00 VA: 0x560AC00
	private void Update() { }

	// RVA: 0x560ACDC Offset: 0x560ACDC VA: 0x560ACDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ZXingCamera2StreamingDecodeProvider : QRCodeMgr.IStreamingDecodeProvider // TypeDefIndex: 32441
{

	// Fields
	private BarcodeReader _Reader; // 0x10

	// Methods

	// RVA: 0x560ACE4 Offset: 0x560ACE4 VA: 0x560ACE4 Slot: 4
	public void Start(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x560AE58 Offset: 0x560AE58 VA: 0x560AE58 Slot: 5
	public string Decode(QRCodeMgr.FrameBuffer frameBuffer) { }

	// RVA: 0x560AF38 Offset: 0x560AF38 VA: 0x560AF38 Slot: 6
	public void Stop() { }

	// RVA: 0x56091BC Offset: 0x56091BC VA: 0x56091BC
	public void .ctor() { }
}
