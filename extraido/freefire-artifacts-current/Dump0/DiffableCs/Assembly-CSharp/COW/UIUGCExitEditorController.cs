// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCExitEditorController : UIPopupWindowController // TypeDefIndex: 23687
{

	// Fields
	private UIUGCExitEditorView m_View; // 0xF0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xF8
	private UIModelUGCMyWorks m_ModelUGCMyWorks; // 0x100
	private BNOIPMIBMLF m_CurrentGame; // 0x108

	// Properties
	private SceneEditSlotInfo m_CurrentSlotInfo { get; }

	// Methods

	// RVA: 0x408E10C Offset: 0x408E10C VA: 0x408E10C
	private SceneEditSlotInfo get_m_CurrentSlotInfo() { }

	// RVA: 0x408E178 Offset: 0x408E178 VA: 0x408E178
	public static ResourceID GetResourceID() { }

	// RVA: 0x408E22C Offset: 0x408E22C VA: 0x408E22C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x408EA90 Offset: 0x408EA90 VA: 0x408EA90 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x408EB10 Offset: 0x408EB10 VA: 0x408EB10
	private void OnBtnSaveAndPublishClick() { }

	// RVA: 0x408ED3C Offset: 0x408ED3C VA: 0x408ED3C
	private void OnBtnSaveAndExitClick() { }

	// RVA: 0x408EE04 Offset: 0x408EE04 VA: 0x408EE04
	private void OnBtnExitWithoutSavingClick() { }

	// RVA: 0x408EFA4 Offset: 0x408EFA4 VA: 0x408EFA4
	private void OnBtnUpdateClick() { }

	// RVA: 0x408F280 Offset: 0x408F280 VA: 0x408F280
	private void OnBtnExitClick() { }

	// RVA: 0x408F2E4 Offset: 0x408F2E4 VA: 0x408F2E4
	private void OnBgBtnClick() { }

	// RVA: 0x408EBF4 Offset: 0x408EBF4 VA: 0x408EBF4
	private void Save(Action<bool> callback) { }

	// RVA: 0x408F088 Offset: 0x408F088 VA: 0x408F088
	private void OpenPublishWindow(Action<uint, uint, bool> confirmCallback) { }

	// RVA: 0x408EE68 Offset: 0x408EE68 VA: 0x408EE68
	private void ExitToMainMenu(bool saveLocal) { }

	// RVA: 0x408F348 Offset: 0x408F348 VA: 0x408F348
	private void TryPrepareTutorialCongratulationsOnReturnToLobby(bool isPublish) { }

	// RVA: 0x408F3D4 Offset: 0x408F3D4 VA: 0x408F3D4
	public UIWidget GetTutorialSaveAndPublishButtonWidget() { }

	// RVA: 0x408F62C Offset: 0x408F62C VA: 0x408F62C
	public UIWidget GetTutorialUpdateButtonWidget() { }

	// RVA: 0x408F884 Offset: 0x408F884 VA: 0x408F884
	public UIWidget GetTutorialActivePublishEntryButtonWidget() { }

	// RVA: 0x408FA9C Offset: 0x408FA9C VA: 0x408FA9C
	public GameObject GetTutorialSaveAndPublishClickGameObject() { }

	// RVA: 0x408FD08 Offset: 0x408FD08 VA: 0x408FD08
	public GameObject GetTutorialUpdateClickGameObject() { }

	// RVA: 0x408FF74 Offset: 0x408FF74 VA: 0x408FF74
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x408FF7C Offset: 0x408FF7C VA: 0x408FF7C
	private void <OnBtnSaveAndPublishClick>b__9_0(bool isSuccess) { }

	[CompilerGenerated]
	// RVA: 0x4090018 Offset: 0x4090018 VA: 0x4090018
	private void <OnBtnSaveAndPublishClick>b__9_1(uint slotId, uint serverSlotId, bool isPublish) { }

	[CompilerGenerated]
	// RVA: 0x40900C8 Offset: 0x40900C8 VA: 0x40900C8
	private void <OnBtnSaveAndExitClick>b__10_0(bool isSuccess) { }

	[CompilerGenerated]
	// RVA: 0x40900D8 Offset: 0x40900D8 VA: 0x40900D8
	private void <OnBtnUpdateClick>b__12_0(uint slotId, uint serverSlotId, bool isPublish) { }

	// RVA: 0x4090188 Offset: 0x4090188 VA: 0x4090188
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4090190 Offset: 0x4090190 VA: 0x4090190
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 23686
{

	// Fields
	public UIUGCExitEditorController <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4090198 Offset: 0x4090198 VA: 0x4090198
	public void .ctor() { }

	// RVA: 0x40901A0 Offset: 0x40901A0 VA: 0x40901A0
	internal void <Save>b__0(bool success) { }
}
