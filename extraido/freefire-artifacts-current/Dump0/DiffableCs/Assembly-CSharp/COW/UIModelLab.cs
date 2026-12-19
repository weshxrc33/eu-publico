// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLab : UIBaseModel // TypeDefIndex: 26293
{

	// Fields
	private List<LabDesc> m_LabSystemDesc; // 0x20
	public const uint PropID_LabReady = 1;
	public const string PlayerPresKey_LabLobbyEntrance_Time = "LabLobbyEntranceTime_{0}";
	public const string PlayerPresKey_LabLobbyEntrance_NewTips = "LabLobbyEntranceNewTips_{0}";
	public const string PlayerPresKey_LabLobbyEntrance_LengenCloth = "LabLobbyEntrance_LengenCloth_{0}";
	public const string PlayerPresKey_LabLobbyEntrance_HyperBook = "LabLobbyEntrance_HyperBook_{0}";
	public const string PlayerPresKey_LabLobbyEntrance_VirtualBrand = "LabLobbyEntrance_VirtualBrand_{0}";

	// Properties
	private bool IsReady { get; }

	// Methods

	// RVA: 0x497EFBC Offset: 0x497EFBC VA: 0x497EFBC
	private bool get_IsReady() { }

	// RVA: 0x497F01C Offset: 0x497F01C VA: 0x497F01C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x497F07C Offset: 0x497F07C VA: 0x497F07C Slot: 4
	public override void Init() { }

	// RVA: 0x497F0E0 Offset: 0x497F0E0 VA: 0x497F0E0 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x497F144 Offset: 0x497F144 VA: 0x497F144 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x497F230 Offset: 0x497F230 VA: 0x497F230
	public void RequestLabSetting(bool silence, LoadingType loadingType = 0, bool isLogin = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x497F548 Offset: 0x497F548 VA: 0x497F548
	private void OnRequestLabSettingFinished(HttpErrorCode errorCode, object result) { }

	// RVA: 0x497F67C Offset: 0x497F67C VA: 0x497F67C
	private void OnRequestLabSettingFinishedForLogin(HttpErrorCode errorCode, object result, HttpManager.EHttpChannel channel) { }

	// RVA: 0x497F7A0 Offset: 0x497F7A0 VA: 0x497F7A0
	public bool ResendRequestIfPreviousFailed() { }

	// RVA: 0x497F8B4 Offset: 0x497F8B4 VA: 0x497F8B4
	private static UIModelLab.LabEntranceState GetLabEntranceStateInternal(LabDesc desc) { }

	// RVA: 0x497F9D4 Offset: 0x497F9D4 VA: 0x497F9D4
	private static bool IsLabEntranceStateVisibleInternal(UIModelLab.LabEntranceState state) { }

	// RVA: 0x497FA34 Offset: 0x497FA34 VA: 0x497FA34
	public bool IsSystemAvailable() { }

	// RVA: 0x497FAB4 Offset: 0x497FAB4 VA: 0x497FAB4
	public int GetVisibleLabEntranceCount() { }

	// RVA: 0x497FD18 Offset: 0x497FD18 VA: 0x497FD18
	public UIModelLab.LabEntranceState GetLabEntranceStateByID(uint systemID) { }

	// RVA: 0x497FF24 Offset: 0x497FF24 VA: 0x497FF24
	public uint GetLabEntranceSortID(uint systemID) { }

	// RVA: 0x498011C Offset: 0x498011C VA: 0x498011C
	public long GetLabEntranceOpenTime(uint systemID) { }

	// RVA: 0x4980308 Offset: 0x4980308 VA: 0x4980308
	public LabDesc GetCollabIPDesc(uint systemID) { }

	// RVA: 0x4980550 Offset: 0x4980550 VA: 0x4980550
	public void UpdateLabRedTips() { }

	// RVA: 0x4980D8C Offset: 0x4980D8C VA: 0x4980D8C
	public void .ctor() { }

	// RVA: 0x4980D94 Offset: 0x4980D94 VA: 0x4980D94
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4980D9C Offset: 0x4980D9C VA: 0x4980D9C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4980DA4 Offset: 0x4980DA4 VA: 0x4980DA4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LabEntranceState // TypeDefIndex: 26291
{

	// Fields
	public int value__; // 0x0
	public const UIModelLab.LabEntranceState Unknown = 0;
	public const UIModelLab.LabEntranceState NotFound = 1;
	public const UIModelLab.LabEntranceState BeforePre = 2;
	public const UIModelLab.LabEntranceState Pre = 3;
	public const UIModelLab.LabEntranceState Open = 4;
	public const UIModelLab.LabEntranceState Closed = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 26292
{

	// Fields
	public UIModelLab <>4__this; // 0x10
	public HttpManager.EHttpChannel channel; // 0x18

	// Methods

	// RVA: 0x49CB690 Offset: 0x49CB690 VA: 0x49CB690
	public void .ctor() { }

	// RVA: 0x49CB698 Offset: 0x49CB698 VA: 0x49CB698
	internal void <RequestLabSetting>b__0(HttpErrorCode err, object res) { }
}
