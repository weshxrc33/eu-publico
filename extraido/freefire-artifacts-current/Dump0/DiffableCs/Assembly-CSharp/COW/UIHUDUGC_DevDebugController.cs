// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_DevDebugController : UIPopupWindowController // TypeDefIndex: 22213
{

	// Fields
	private UIHUDUGC_DevDebugView m_View; // 0xF0
	private bool m_exportingData; // 0xF8

	// Methods

	// RVA: 0x39B887C Offset: 0x39B887C VA: 0x39B887C
	public static ResourceID GetResourceID() { }

	// RVA: 0x39B8928 Offset: 0x39B8928 VA: 0x39B8928 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39B8E10 Offset: 0x39B8E10 VA: 0x39B8E10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39B8C18 Offset: 0x39B8C18 VA: 0x39B8C18
	private void InitViewData() { }

	// RVA: 0x39B8E7C Offset: 0x39B8E7C VA: 0x39B8E7C
	private void OnBtnCloseClick() { }

	// RVA: 0x39B8EF0 Offset: 0x39B8EF0 VA: 0x39B8EF0
	private void OnBtnCreateMatchClick() { }

	// RVA: 0x39B9664 Offset: 0x39B9664 VA: 0x39B9664
	private void OnBtnJoinMatchClick() { }

	// RVA: 0x39B91D0 Offset: 0x39B91D0 VA: 0x39B91D0
	private void SaveGsConfig(UIHUDUGC_DevDebugController.UGCGSConnectInfo info) { }

	// RVA: 0x39B8FB4 Offset: 0x39B8FB4 VA: 0x39B8FB4
	private UIHUDUGC_DevDebugController.UGCGSConnectInfo ParseGSConnectInfo() { }

	// RVA: 0x39B9330 Offset: 0x39B9330 VA: 0x39B9330
	private void ConnectMatch(UIHUDUGC_DevDebugController.UGCGSConnectInfo info) { }

	// RVA: 0x39B971C Offset: 0x39B971C VA: 0x39B971C
	public void .ctor() { }

	// RVA: 0x39B9724 Offset: 0x39B9724 VA: 0x39B9724
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39B972C Offset: 0x39B972C VA: 0x39B972C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct UGCGSConnectInfo // TypeDefIndex: 22211
{

	// Fields
	public string IP; // 0x0
	public uint Port; // 0x8
	public uint ClientCount; // 0xC
	public uint TeamID; // 0x10
	public ulong MatchID; // 0x18
	public uint MapID; // 0x20
	public bool FillBot; // 0x24
	public bool StrictMode; // 0x25
	public string MapURL; // 0x28
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 22212
{

	// Fields
	public UIHUDUGC_DevDebugController <>4__this; // 0x10
	public BNOIPMIBMLF game; // 0x18
	public UIModelSceneEdit sceneEdit; // 0x20
	public UIHUDUGC_DevDebugController.UGCGSConnectInfo info; // 0x28

	// Methods

	// RVA: 0x39B9864 Offset: 0x39B9864 VA: 0x39B9864
	public void .ctor() { }

	// RVA: 0x39B986C Offset: 0x39B986C VA: 0x39B986C
	internal void <ConnectMatch>b__0(bool result) { }
}
