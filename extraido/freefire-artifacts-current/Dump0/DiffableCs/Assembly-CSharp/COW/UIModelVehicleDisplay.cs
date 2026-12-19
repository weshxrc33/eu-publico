// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelVehicleDisplay : UIBaseModel // TypeDefIndex: 27415
{

	// Fields
	public const string HDVEHICLEDISPLAYGUIDE = "HDVEHICLEDISPLAYGUIDE_";
	public const string UILobbyVehicleDisplayGuideKey = "UILOBBYVEHICLEDISPLAYGUIDEKEY_";
	public const string UILobbyVehicleAutoRotateGuideKey = "UILOBBYVEHICLE_AUTOROTATE_GUIDEKEY_";
	[CompilerGenerated]
	private uint <SelectedVehicleSkinID>k__BackingField; // 0x1C
	[CompilerGenerated]
	private bool <GetDataAfterLogin>k__BackingField; // 0x20

	// Properties
	public uint SelectedVehicleSkinID { get; set; }
	public bool GetDataAfterLogin { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4DC8AEC Offset: 0x4DC8AEC VA: 0x4DC8AEC
	public uint get_SelectedVehicleSkinID() { }

	[CompilerGenerated]
	// RVA: 0x4DC8AF4 Offset: 0x4DC8AF4 VA: 0x4DC8AF4
	private void set_SelectedVehicleSkinID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4DC8AFC Offset: 0x4DC8AFC VA: 0x4DC8AFC
	public bool get_GetDataAfterLogin() { }

	[CompilerGenerated]
	// RVA: 0x4DC8B04 Offset: 0x4DC8B04 VA: 0x4DC8B04
	private void set_GetDataAfterLogin(bool value) { }

	// RVA: 0x4DC8B0C Offset: 0x4DC8B0C VA: 0x4DC8B0C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DC8B6C Offset: 0x4DC8B6C VA: 0x4DC8B6C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DC8BE8 Offset: 0x4DC8BE8 VA: 0x4DC8BE8
	public void ProcessData(uint skinID) { }

	// RVA: 0x4DC8CC0 Offset: 0x4DC8CC0 VA: 0x4DC8CC0
	public void RequestSetVehicleSkinID(uint skinID, bool autoRotate = false) { }

	// RVA: 0x4DC8F40 Offset: 0x4DC8F40 VA: 0x4DC8F40
	public void .ctor() { }

	// RVA: 0x4DC8F48 Offset: 0x4DC8F48 VA: 0x4DC8F48
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27414
{

	// Fields
	public static readonly UIModelVehicleDisplay.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x4DC8F50 Offset: 0x4DC8F50 VA: 0x4DC8F50
	private static void .cctor() { }

	// RVA: 0x4DC8FB4 Offset: 0x4DC8FB4 VA: 0x4DC8FB4
	public void .ctor() { }

	// RVA: 0x4DC8FBC Offset: 0x4DC8FBC VA: 0x4DC8FBC
	internal void <RequestSetVehicleSkinID>b__14_0(HttpErrorCode errorCode, object res) { }
}
