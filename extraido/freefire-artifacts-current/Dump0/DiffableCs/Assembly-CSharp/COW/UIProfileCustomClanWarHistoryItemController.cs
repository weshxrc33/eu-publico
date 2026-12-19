// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomClanWarHistoryItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 18325
{

	// Fields
	private UIProfileCustomClanWarHistoryItemView m_View; // 0xD8
	private ProfileCustomClanHistoryLeaderBoardData m_Data; // 0xE0
	private UIModelClan m_ModelClan; // 0xE8
	private UIModelUser m_ModelUser; // 0xF0
	private bool m_IsClanHonorRegionGet; // 0xF8
	private bool m_IsClanHonorGlobalGet; // 0xF9
	private bool m_IsClanHonorWarTitleGet; // 0xFA
	private int m_GloryNum; // 0xFC

	// Methods

	// RVA: 0x2710838 Offset: 0x2710838 VA: 0x2710838
	public static ResourceID GetResourceID() { }

	// RVA: 0x27108E4 Offset: 0x27108E4 VA: 0x27108E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2710D0C Offset: 0x2710D0C VA: 0x2710D0C Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x2710F3C Offset: 0x2710F3C VA: 0x2710F3C Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2710FA4 Offset: 0x2710FA4 VA: 0x2710FA4 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x271100C Offset: 0x271100C VA: 0x271100C Slot: 63
	public override void ShowBgByBriefBox() { }

	// RVA: 0x2711088 Offset: 0x2711088 VA: 0x2711088
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x271127C Offset: 0x271127C VA: 0x271127C
	private void OnGotoGloryBtnClick() { }

	// RVA: 0x2711408 Offset: 0x2711408 VA: 0x2711408
	private void RefreshClanGloryItem() { }

	// RVA: 0x271155C Offset: 0x271155C VA: 0x271155C
	private void OnClanHonorLeaderBoardUpdate(int value) { }

	// RVA: 0x271163C Offset: 0x271163C VA: 0x271163C
	public void .ctor() { }

	// RVA: 0x2711644 Offset: 0x2711644 VA: 0x2711644
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x271164C Offset: 0x271164C VA: 0x271164C
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }

	// RVA: 0x2711654 Offset: 0x2711654 VA: 0x2711654
	public void <>iFixBaseProxy_ShowBgByBriefBox() { }
}
