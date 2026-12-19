// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQRCodeScanWindowController : UIPopupWindowController, QRCodeMgr.IDecodeHandler // TypeDefIndex: 23172
{

	// Fields
	private UIQRCodeScanWindowView m_View; // 0xF0
	private UIModelQRCode m_ModelQRCode; // 0xF8
	private QRCodeScanLogType m_FromType; // 0x100
	private string m_CacheUrl; // 0x108
	private bool m_IsNeedCloseDecoding; // 0x110
	private UIQRCodeScanWindowController.QRCodeScanEvent m_QRCodeScanEvent; // 0x118
	private const string BugReportKeyStreamingDecode = "QRCodeMgrForStreamingDecode";
	private const string BugReportKeyOneShotDecode = "QRCodeMgrForOneShotDecode";
	private const string FirebaseAnalyticsEventQRCodeScanSession = "QRCodeScanSession";

	// Methods

	// RVA: 0x3E67E90 Offset: 0x3E67E90 VA: 0x3E67E90
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E67F3C Offset: 0x3E67F3C VA: 0x3E67F3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E68548 Offset: 0x3E68548 VA: 0x3E68548
	private static void LogQRCodeMgr(string action, QRCodeMgr qrCodeMgr) { }

	// RVA: 0x3E688E4 Offset: 0x3E688E4 VA: 0x3E688E4
	private void OnAlbumBtnClick() { }

	// RVA: 0x3E68B90 Offset: 0x3E68B90 VA: 0x3E68B90
	private void OnImageSelected(string path) { }

	// RVA: 0x3E68FC8 Offset: 0x3E68FC8 VA: 0x3E68FC8
	private void ProcessImageBytes(byte[] bytes) { }

	// RVA: 0x3E68E68 Offset: 0x3E68E68 VA: 0x3E68E68
	private void ResumeDecodingIfNeeded() { }

	// RVA: 0x3E698E4 Offset: 0x3E698E4 VA: 0x3E698E4
	public void SetType(QRCodeScanLogType type) { }

	// RVA: 0x3E69944 Offset: 0x3E69944 VA: 0x3E69944 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x3E699A4 Offset: 0x3E699A4 VA: 0x3E699A4
	private void Update() { }

	// RVA: 0x3E69D54 Offset: 0x3E69D54 VA: 0x3E69D54 Slot: 78
	private void COW.OpSysExt.QRCodeMgr.IDecodeHandler.OnDecoding(Texture texture) { }

	// RVA: 0x3E69E6C Offset: 0x3E69E6C VA: 0x3E69E6C Slot: 79
	private bool COW.OpSysExt.QRCodeMgr.IDecodeHandler.OnDecoded(string text) { }

	// RVA: 0x3E69508 Offset: 0x3E69508 VA: 0x3E69508
	private bool ResultProcess(string result, bool isFromAlbum = false, bool isFromStreamingDecode = false) { }

	// RVA: 0x3E6A15C Offset: 0x3E6A15C VA: 0x3E6A15C Slot: 80
	private void COW.OpSysExt.QRCodeMgr.IDecodeHandler.OnTextureUVRectUpdated(Rect rect) { }

	// RVA: 0x3E687B4 Offset: 0x3E687B4 VA: 0x3E687B4
	private void RegisterUICameraCustomInput(UICamera.OnCustomInput handler) { }

	// RVA: 0x3E6A36C Offset: 0x3E6A36C VA: 0x3E6A36C
	private void UnRegisterUICameraCustomInput(UICamera.OnCustomInput handler) { }

	// RVA: 0x3E6A49C Offset: 0x3E6A49C VA: 0x3E6A49C
	private void OnUICameraCustomInput() { }

	// RVA: 0x3E6AA98 Offset: 0x3E6AA98 VA: 0x3E6AA98
	private Vector2 ConvertToNormalizedCoord(Vector2 position) { }

	// RVA: 0x3E6AB6C Offset: 0x3E6AB6C VA: 0x3E6AB6C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E6ACD8 Offset: 0x3E6ACD8 VA: 0x3E6ACD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E6AE94 Offset: 0x3E6AE94 VA: 0x3E6AE94 Slot: 40
	public override void Hide() { }

	// RVA: 0x3E6AF14 Offset: 0x3E6AF14 VA: 0x3E6AF14
	private void ClearStreamingDecodeBugReportContext() { }

	// RVA: 0x3E69CE8 Offset: 0x3E69CE8 VA: 0x3E69CE8
	private void EndStreamingDecodeTracking() { }

	// RVA: 0x3E6B380 Offset: 0x3E6B380 VA: 0x3E6B380
	public void .ctor() { }

	// RVA: 0x3E6B3EC Offset: 0x3E6B3EC VA: 0x3E6B3EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E6B3F4 Offset: 0x3E6B3F4 VA: 0x3E6B3F4
	public int <>iFixBaseProxy_MinGroupDepth() { }

	// RVA: 0x3E6B3FC Offset: 0x3E6B3FC VA: 0x3E6B3FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3E6B404 Offset: 0x3E6B404 VA: 0x3E6B404
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3E6B40C Offset: 0x3E6B40C VA: 0x3E6B40C
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class QRCodeScanEvent // TypeDefIndex: 23170
{

	// Fields
	public string DecodeBackendName; // 0x10
	public float StartTime; // 0x18
	public long CallbackCount; // 0x20
	public bool Succeeded; // 0x28
	public bool HasObservedDecodeActive; // 0x29
	private float _ActiveSegmentStartTime; // 0x2C
	private float _ActiveDurationSeconds; // 0x30
	private bool _IsTimingActive; // 0x34

	// Methods

	// RVA: 0x3E6871C Offset: 0x3E6871C VA: 0x3E6871C
	public void Start(string decodeBackendName) { }

	// RVA: 0x3E6A090 Offset: 0x3E6A090 VA: 0x3E6A090
	public void OnDecodeCallback() { }

	// RVA: 0x3E6A0F8 Offset: 0x3E6A0F8 VA: 0x3E6A0F8
	public void MarkDecodeSucceeded() { }

	// RVA: 0x3E69C84 Offset: 0x3E69C84 VA: 0x3E69C84
	public void MarkDecodeActive() { }

	// RVA: 0x3E68AF0 Offset: 0x3E68AF0 VA: 0x3E68AF0
	public void Pause() { }

	// RVA: 0x3E6986C Offset: 0x3E6986C VA: 0x3E6986C
	public void Resume() { }

	// RVA: 0x3E6B01C Offset: 0x3E6B01C VA: 0x3E6B01C
	public void End() { }

	// RVA: 0x3E68714 Offset: 0x3E68714 VA: 0x3E68714
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CameraPermissionHandler : QRCodeMgr.PermissionHandler // TypeDefIndex: 23171
{

	// Methods

	// RVA: 0x3E6B414 Offset: 0x3E6B414 VA: 0x3E6B414 Slot: 4
	public override Nullable<bool> Check(bool request) { }

	// RVA: 0x3E6870C Offset: 0x3E6870C VA: 0x3E6870C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E6B654 Offset: 0x3E6B654 VA: 0x3E6B654
	private void <Check>b__0_0(Dictionary<int, bool> requestResults) { }
}
