// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCSaveAsNewSlotItemController : UIBaseController // TypeDefIndex: 23772
{

	// Fields
	private UIUGCSaveAsNewSlotItemView m_View; // 0xB0
	private SceneEditSlotInfo m_DestSlotInfo; // 0xB8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xC0
	private SceneEditSlotInfo m_SrcSlotInfo; // 0xC8
	private bool m_ReopenModeSetting; // 0xD0
	private UIUGCSaveAsNewSlotItemController.ESaveAsType m_CurSaveAsType; // 0xD4
	private Action<uint> m_CallBack; // 0xD8
	private bool m_exportingData; // 0xE0

	// Methods

	// RVA: 0x40FBF38 Offset: 0x40FBF38 VA: 0x40FBF38
	public static ResourceID GetResourceID() { }

	// RVA: 0x40FBFE4 Offset: 0x40FBFE4 VA: 0x40FBFE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40FC264 Offset: 0x40FC264 VA: 0x40FC264 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x40FC2D0 Offset: 0x40FC2D0 VA: 0x40FC2D0
	public void SetUIData(SceneEditSlotInfo selectedInfo, SceneEditSlotInfo info, int index, bool reopenModeSetting = true) { }

	// RVA: 0x40FD65C Offset: 0x40FD65C VA: 0x40FD65C
	public void SetCallBack(Action<uint> callback) { }

	// RVA: 0x40FCA8C Offset: 0x40FCA8C VA: 0x40FCA8C
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x40FD218 Offset: 0x40FD218 VA: 0x40FD218
	private void ProcessUnlockContent() { }

	// RVA: 0x40FD6CC Offset: 0x40FD6CC VA: 0x40FD6CC
	private void OnBtnClick() { }

	// RVA: 0x40FDF9C Offset: 0x40FDF9C VA: 0x40FDF9C
	private void OnExportAndSave() { }

	// RVA: 0x40FE12C Offset: 0x40FE12C VA: 0x40FE12C
	private void OnExportAndSaveFinished(BNOIPMIBMLF game, bool success) { }

	// RVA: 0x40FDD34 Offset: 0x40FDD34 VA: 0x40FDD34
	private void ShowLobbySaveAsPop(Action callBack) { }

	// RVA: 0x40FE6F8 Offset: 0x40FE6F8 VA: 0x40FE6F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40FE780 Offset: 0x40FE780 VA: 0x40FE780
	private void <RefreshCDNMapIcon>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x40FE874 Offset: 0x40FE874 VA: 0x40FE874
	private void <RefreshCDNMapIcon>b__14_1() { }

	[CompilerGenerated]
	// RVA: 0x40FE968 Offset: 0x40FE968 VA: 0x40FE968
	private void <RefreshCDNMapIcon>b__14_2() { }

	// RVA: 0x40FEA5C Offset: 0x40FEA5C VA: 0x40FEA5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40FEA64 Offset: 0x40FEA64 VA: 0x40FEA64
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESaveAsType // TypeDefIndex: 23768
{

	// Fields
	public int value__; // 0x0
	public const UIUGCSaveAsNewSlotItemController.ESaveAsType ESaveAsType_Lobby = 0;
	public const UIUGCSaveAsNewSlotItemController.ESaveAsType ESaveAsType_InGame = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 23769
{

	// Fields
	public UIUGCSaveAsNewSlotItemController <>4__this; // 0x10
	public bool needPop; // 0x18

	// Methods

	// RVA: 0x40FEA6C Offset: 0x40FEA6C VA: 0x40FEA6C
	public void .ctor() { }

	// RVA: 0x40FEA74 Offset: 0x40FEA74 VA: 0x40FEA74
	internal void <OnBtnClick>b__0() { }

	// RVA: 0x40FEBD0 Offset: 0x40FEBD0 VA: 0x40FEBD0
	internal void <OnBtnClick>b__1(bool b) { }

	// RVA: 0x40FECE4 Offset: 0x40FECE4 VA: 0x40FECE4
	internal void <OnBtnClick>b__3() { }

	// RVA: 0x40FF078 Offset: 0x40FF078 VA: 0x40FF078
	internal void <OnBtnClick>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_1 // TypeDefIndex: 23770
{

	// Fields
	public bool b; // 0x10
	public UIUGCSaveAsNewSlotItemController.<>c__DisplayClass16_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x40FECDC Offset: 0x40FECDC VA: 0x40FECDC
	public void .ctor() { }

	// RVA: 0x40FF188 Offset: 0x40FF188 VA: 0x40FF188
	internal void <OnBtnClick>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 23771
{

	// Fields
	public UIUGCSaveAsNewSlotItemController <>4__this; // 0x10
	public BNOIPMIBMLF game; // 0x18

	// Methods

	// RVA: 0x40FF58C Offset: 0x40FF58C VA: 0x40FF58C
	public void .ctor() { }

	// RVA: 0x40FF594 Offset: 0x40FF594 VA: 0x40FF594
	internal void <OnExportAndSave>b__0(bool result) { }
}
