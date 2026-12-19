// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSkinModCheck : UIBaseModel // TypeDefIndex: 27165
{

	// Fields
	private const string REFRESH_FLAG = "SKINMOD_POPUPWND";
	private const string FIXTYPEKEY = "SKINMODCHECK_";
	private bool isHacker; // 0x1C
	private HackWarningInfoDesc m_HackWarningInfoDesc; // 0x20

	// Methods

	// RVA: 0x4D159E8 Offset: 0x4D159E8 VA: 0x4D159E8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D15A48 Offset: 0x4D15A48 VA: 0x4D15A48 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D15AC0 Offset: 0x4D15AC0 VA: 0x4D15AC0
	private void RecordNextTimeStamp() { }

	// RVA: 0x4D15D48 Offset: 0x4D15D48 VA: 0x4D15D48
	public bool TimeCheck() { }

	// RVA: 0x4D15FB0 Offset: 0x4D15FB0 VA: 0x4D15FB0
	public bool MD5Check() { }

	// RVA: 0x4D16008 Offset: 0x4D16008 VA: 0x4D16008
	public bool PopUpCheck() { }

	// RVA: 0x4D161E0 Offset: 0x4D161E0 VA: 0x4D161E0
	public void RequestHackerWarningInfo(bool silence = true, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4D166C0 Offset: 0x4D166C0 VA: 0x4D166C0
	private void OnRequestCheckHackBehaviorResFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4D168E0 Offset: 0x4D168E0 VA: 0x4D168E0
	public void ClientPreRecord(ESkinModFixType type) { }

	// RVA: 0x4D16A18 Offset: 0x4D16A18 VA: 0x4D16A18
	public ESkinModFixType GetLastClientPreRecord() { }

	// RVA: 0x4D16B48 Offset: 0x4D16B48 VA: 0x4D16B48
	public void SendFixLog(ESkinModFixType type) { }

	// RVA: 0x4D16858 Offset: 0x4D16858 VA: 0x4D16858
	public void CheckPlayerRepairClientSuccess() { }

	// RVA: 0x4D16C10 Offset: 0x4D16C10 VA: 0x4D16C10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4D16C88 Offset: 0x4D16C88 VA: 0x4D16C88
	private void <RequestHackerWarningInfo>b__10_0(HttpErrorCode errorCode, object result) { }

	// RVA: 0x4D16C8C Offset: 0x4D16C8C VA: 0x4D16C8C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
