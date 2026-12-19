// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2LobbySwitchBtnController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22612
{

	// Fields
	private UILobbyV2LobbySwitchBtnView m_View; // 0xB0
	private static ulong s_LastSwitchTime; // 0x0
	private static string IsDefault3DLobbyKey; // 0x8
	private UIModelOptionalDownload m_ModelDownload; // 0xB8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xC0
	private float m_NextCheckTime; // 0xC8

	// Methods

	// RVA: 0x3BBF4E4 Offset: 0x3BBF4E4 VA: 0x3BBF4E4
	public static bool IsLobbySocialAreaSwitchInCD() { }

	// RVA: 0x3BBF618 Offset: 0x3BBF618 VA: 0x3BBF618
	public static void UpdateLobbySocialAreaSwitchTime() { }

	// RVA: 0x3BBF70C Offset: 0x3BBF70C VA: 0x3BBF70C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BBF7C0 Offset: 0x3BBF7C0 VA: 0x3BBF7C0
	public static bool CanShowSocialHall3DEntrance() { }

	// RVA: 0x3BBF84C Offset: 0x3BBF84C VA: 0x3BBF84C
	public static bool IsDefault3DLobby() { }

	// RVA: 0x3BBF9B4 Offset: 0x3BBF9B4 VA: 0x3BBF9B4
	public static bool IsSettedDefault3DLobby() { }

	// RVA: 0x3BBFB30 Offset: 0x3BBFB30 VA: 0x3BBFB30
	public static void SetDefault3DLobby(bool isDefault3DLobby) { }

	// RVA: 0x3BBFDBC Offset: 0x3BBFDBC VA: 0x3BBFDBC
	private void FixedUpdate() { }

	// RVA: 0x3BBFF38 Offset: 0x3BBFF38 VA: 0x3BBFF38
	private void RefreshDownloadState() { }

	// RVA: 0x3BC0518 Offset: 0x3BC0518 VA: 0x3BC0518
	private void OnDownloadStateChangeCallback() { }

	// RVA: 0x3BC040C Offset: 0x3BC040C VA: 0x3BC040C
	private void SetDownloadContainerVisable(bool isShow) { }

	// RVA: 0x3BC05AC Offset: 0x3BC05AC VA: 0x3BC05AC
	private bool IsNinthResDownloadReady() { }

	// RVA: 0x3BC066C Offset: 0x3BC066C VA: 0x3BC066C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3BC0738 Offset: 0x3BC0738 VA: 0x3BC0738 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3BC07C4 Offset: 0x3BC07C4 VA: 0x3BC07C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BC0B7C Offset: 0x3BC0B7C VA: 0x3BC0B7C
	public void LogClick(string posfix) { }

	// RVA: 0x3BC0CD8 Offset: 0x3BC0CD8 VA: 0x3BC0CD8
	private void OnSwitchBtnClick() { }

	// RVA: 0x3BC10E4 Offset: 0x3BC10E4 VA: 0x3BC10E4
	public void .ctor() { }

	// RVA: 0x3BC117C Offset: 0x3BC117C VA: 0x3BC117C
	private static void .cctor() { }

	// RVA: 0x3BC11EC Offset: 0x3BC11EC VA: 0x3BC11EC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 22611
{

	// Fields
	public UILobbyV2LobbySwitchBtnController <>4__this; // 0x10
	public UIModelMatch matchModel; // 0x18

	// Methods

	// RVA: 0x3BC10DC Offset: 0x3BC10DC VA: 0x3BC10DC
	public void .ctor() { }

	// RVA: 0x3BC11F4 Offset: 0x3BC11F4 VA: 0x3BC11F4
	internal void <OnSwitchBtnClick>b__0() { }
}
