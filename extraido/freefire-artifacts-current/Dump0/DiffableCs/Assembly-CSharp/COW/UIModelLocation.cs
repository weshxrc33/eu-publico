// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLocation : UIBaseModel // TypeDefIndex: 26441
{

	// Fields
	public const uint PropID_LocationUpdate = 2;
	public const uint PropID_LocationUpload = 4;
	public const uint PropID_LBSBanInfoUpdate = 8;
	private double m_MyLatitude; // 0x20
	private double m_MyLongitude; // 0x28
	private bool m_HasValidLocation; // 0x30
	private float m_LastUpdateTime; // 0x34
	private float m_LastUploadTime; // 0x38
	private bool m_LastPermissionState; // 0x3C
	private long m_LBSBanUntilTimestamp; // 0x40

	// Properties
	public bool IsLBSFeatureBanned { get; }

	// Methods

	// RVA: 0x4A11D8C Offset: 0x4A11D8C VA: 0x4A11D8C
	public bool get_IsLBSFeatureBanned() { }

	// RVA: 0x4A11EE0 Offset: 0x4A11EE0 VA: 0x4A11EE0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A11F40 Offset: 0x4A11F40 VA: 0x4A11F40 Slot: 4
	public override void Init() { }

	// RVA: 0x4A12038 Offset: 0x4A12038 VA: 0x4A12038 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A120A8 Offset: 0x4A120A8 VA: 0x4A120A8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4A1210C Offset: 0x4A1210C VA: 0x4A1210C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A1217C Offset: 0x4A1217C VA: 0x4A1217C
	public void UpdateLocation(Action onSuccess, Action onError, bool forceUpdate = false) { }

	// RVA: 0x4A12850 Offset: 0x4A12850 VA: 0x4A12850
	public void UploadLocationRequest(bool forceUpload = false) { }

	// RVA: 0x4A127F4 Offset: 0x4A127F4 VA: 0x4A127F4
	private void ResetLocationData() { }

	// RVA: 0x4A12F2C Offset: 0x4A12F2C VA: 0x4A12F2C
	public void ClearLocationRequest() { }

	// RVA: 0x4A131FC Offset: 0x4A131FC VA: 0x4A131FC
	public bool HasValidLocation() { }

	// RVA: 0x4A1325C Offset: 0x4A1325C VA: 0x4A1325C
	public bool TryGetLocation(out double latitude, out double longitude) { }

	// RVA: 0x4A132E8 Offset: 0x4A132E8 VA: 0x4A132E8
	public bool IsLBSEnable() { }

	// RVA: 0x4A1271C Offset: 0x4A1271C VA: 0x4A1271C
	public bool IsLBSFeatureAvailable() { }

	// RVA: 0x4A135E0 Offset: 0x4A135E0 VA: 0x4A135E0
	public void SetLBSFeatureBanned(bool isBanned, long banUntilTimestamp = 0) { }

	// RVA: 0x4A137B0 Offset: 0x4A137B0 VA: 0x4A137B0
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x4A13908 Offset: 0x4A13908 VA: 0x4A13908
	public void OnLocPermissionChanged() { }

	// RVA: 0x4A13AF8 Offset: 0x4A13AF8 VA: 0x4A13AF8
	public void ForceSetLocation(double latitude, double longitude) { }

	// RVA: 0x4A13D70 Offset: 0x4A13D70 VA: 0x4A13D70
	public void RequestLbsInfo() { }

	// RVA: 0x4A13FFC Offset: 0x4A13FFC VA: 0x4A13FFC
	public void OnUpdateLbsBanInfo(UpdateLbsBanInfoNtf ntf) { }

	// RVA: 0x4A142E8 Offset: 0x4A142E8 VA: 0x4A142E8
	private void UpdateLbsBanStatus(LbsBanInfo banInfo) { }

	// RVA: 0x4A14690 Offset: 0x4A14690 VA: 0x4A14690
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4A14714 Offset: 0x4A14714 VA: 0x4A14714
	private void <UploadLocationRequest>b__18_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A149FC Offset: 0x4A149FC VA: 0x4A149FC
	private void <OnApplicationPause>b__26_0(bool hasPermission) { }

	[CompilerGenerated]
	// RVA: 0x4A14A00 Offset: 0x4A14A00 VA: 0x4A14A00
	private void <OnLocPermissionChanged>b__27_0() { }

	[CompilerGenerated]
	// RVA: 0x4A14A98 Offset: 0x4A14A98 VA: 0x4A14A98
	private void <RequestLbsInfo>b__29_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4A14CBC Offset: 0x4A14CBC VA: 0x4A14CBC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4A14CC4 Offset: 0x4A14CC4 VA: 0x4A14CC4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4A14CCC Offset: 0x4A14CCC VA: 0x4A14CCC
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4A14CD4 Offset: 0x4A14CD4 VA: 0x4A14CD4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26439
{

	// Fields
	public static readonly UIModelLocation.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x4A3C20C Offset: 0x4A3C20C VA: 0x4A3C20C
	private static void .cctor() { }

	// RVA: 0x4A3C270 Offset: 0x4A3C270 VA: 0x4A3C270
	public void .ctor() { }

	// RVA: 0x4A3C278 Offset: 0x4A3C278 VA: 0x4A3C278
	internal void <ClearLocationRequest>b__20_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 26440
{

	// Fields
	public UIModelLocation <>4__this; // 0x10
	public Action onSuccess; // 0x18
	public Action onError; // 0x20

	// Methods

	// RVA: 0x4A3C3D8 Offset: 0x4A3C3D8 VA: 0x4A3C3D8
	public void .ctor() { }

	// RVA: 0x4A3C3E0 Offset: 0x4A3C3E0 VA: 0x4A3C3E0
	internal void <UpdateLocation>b__0(GPSLocationData data) { }

	// RVA: 0x4A3C638 Offset: 0x4A3C638 VA: 0x4A3C638
	internal void <UpdateLocation>b__1(string error) { }
}
