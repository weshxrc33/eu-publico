// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelQRCode : UIBaseModel // TypeDefIndex: 26867
{

	// Fields
	private bool isCameraPermissionRequesting; // 0x1C

	// Methods

	// RVA: 0x4C052E4 Offset: 0x4C052E4 VA: 0x4C052E4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C05344 Offset: 0x4C05344 VA: 0x4C05344 Slot: 4
	public override void Init() { }

	// RVA: 0x4C054C4 Offset: 0x4C054C4 VA: 0x4C054C4 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4C0553C Offset: 0x4C0553C VA: 0x4C0553C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C0541C Offset: 0x4C0541C VA: 0x4C0541C
	private void InitQRCodeMgrImplsAfterLogin() { }

	// RVA: 0x4C055AC Offset: 0x4C055AC VA: 0x4C055AC
	public Texture2D CreateQRCode(QRCodeType type, string deeplink) { }

	// RVA: 0x4C0574C Offset: 0x4C0574C VA: 0x4C0574C
	public void TryOpenScanWindow(QRCodeScanLogType type) { }

	// RVA: 0x4C05A98 Offset: 0x4C05A98 VA: 0x4C05A98
	public bool ProcessScanResult(string deepLink, QRCodeScanLogType fromType = 0, uint isFromAlbum = 0) { }

	// RVA: 0x4C065E4 Offset: 0x4C065E4 VA: 0x4C065E4
	public bool ShowTipsForRoomInvite(ref string tips) { }

	[IDTag(0)]
	// RVA: 0x4C066F0 Offset: 0x4C066F0 VA: 0x4C066F0
	public string GenerateQRCodeNotifyDeepLink(QRCodeType type, string[] data) { }

	[IDTag(1)]
	// RVA: 0x4C073F0 Offset: 0x4C073F0 VA: 0x4C073F0
	public string GenerateQRCodeNotifyDeepLink(QRCodeType type, QRCodeGenerationChannel qRCodeGenerationChannel, string[] data) { }

	// RVA: 0x4C0686C Offset: 0x4C0686C VA: 0x4C0686C
	private string MakeQRCodeUrl(string urlTemplate, QRCodeType type, string[] data, QRCodeGenerationChannel qRCodeGenerationChannel = 0) { }

	// RVA: 0x4C07590 Offset: 0x4C07590 VA: 0x4C07590
	private void ShowDenailTips() { }

	// RVA: 0x4C064CC Offset: 0x4C064CC VA: 0x4C064CC
	private GroupAndRoomState GetCurrentState() { }

	// RVA: 0x4C0783C Offset: 0x4C0783C VA: 0x4C0783C
	private void OnQRCodeCheckVersionFailed() { }

	// RVA: 0x4C07924 Offset: 0x4C07924 VA: 0x4C07924
	private bool OnQRCodeWillProcessFailed(string url) { }

	// RVA: 0x4C07A28 Offset: 0x4C07A28 VA: 0x4C07A28
	public void .ctor() { }

	// RVA: 0x4C07A30 Offset: 0x4C07A30 VA: 0x4C07A30
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4C07A38 Offset: 0x4C07A38 VA: 0x4C07A38
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4C07A40 Offset: 0x4C07A40 VA: 0x4C07A40
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 26865
{

	// Fields
	public UICommonCountDownBoxController ctrl; // 0x10

	// Methods

	// RVA: 0x4C07834 Offset: 0x4C07834 VA: 0x4C07834
	public void .ctor() { }

	// RVA: 0x4C07A48 Offset: 0x4C07A48 VA: 0x4C07A48
	internal void <ShowDenailTips>b__0() { }

	// RVA: 0x4C07AD8 Offset: 0x4C07AD8 VA: 0x4C07AD8
	internal void <ShowDenailTips>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 26866
{

	// Fields
	public QRCodeScanLogType type; // 0x10
	public UIModelQRCode <>4__this; // 0x18

	// Methods

	// RVA: 0x4C05A90 Offset: 0x4C05A90 VA: 0x4C05A90
	public void .ctor() { }

	// RVA: 0x4C07AF4 Offset: 0x4C07AF4 VA: 0x4C07AF4
	internal void <TryOpenScanWindow>b__0(Dictionary<int, bool> requestResults) { }
}
