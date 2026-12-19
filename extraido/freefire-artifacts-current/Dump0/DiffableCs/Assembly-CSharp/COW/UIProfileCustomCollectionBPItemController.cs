// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionBPItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 18335
{

	// Fields
	private UIProfileCustomCollectionBPItemView m_View; // 0xD8
	private UIModelProfile m_ModelProfile; // 0xE0
	private UIModelBooyahPass m_ModelBP; // 0xE8
	private List<BasicEPInfo> m_AllEpList; // 0xF0
	private UIprofileEpsmallController[] m_EPCtrlList; // 0xF8
	private HashSet<uint> m_EventIDs; // 0x100

	// Methods

	// RVA: 0x2715A98 Offset: 0x2715A98 VA: 0x2715A98
	public static ResourceID GetResourceID() { }

	// RVA: 0x2715B44 Offset: 0x2715B44 VA: 0x2715B44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2715F14 Offset: 0x2715F14 VA: 0x2715F14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2715F78 Offset: 0x2715F78 VA: 0x2715F78 Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2715FE0 Offset: 0x2715FE0 VA: 0x2715FE0 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x2716048 Offset: 0x2716048 VA: 0x2716048 Slot: 61
	protected override void CaclulateItemOffset() { }

	// RVA: 0x2716134 Offset: 0x2716134 VA: 0x2716134 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x2716344 Offset: 0x2716344 VA: 0x2716344
	private void UpdatePersonBpInfo() { }

	// RVA: 0x2716778 Offset: 0x2716778 VA: 0x2716778
	private void UpdateOtherPersonBpInfo(List<BasicEPInfo> list) { }

	// RVA: 0x2716990 Offset: 0x2716990 VA: 0x2716990
	private void UpdateEpAwardUIList(List<BasicEPInfo> historyinfo, int currentEpCnt) { }

	// RVA: 0x271720C Offset: 0x271720C VA: 0x271720C
	private void OnBpBriefClick() { }

	// RVA: 0x2717474 Offset: 0x2717474 VA: 0x2717474
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2717668 Offset: 0x2717668 VA: 0x2717668 Slot: 63
	public override void ShowBgByBriefBox() { }

	// RVA: 0x27176E4 Offset: 0x27176E4 VA: 0x27176E4
	public void .ctor() { }

	// RVA: 0x27177FC Offset: 0x27177FC VA: 0x27177FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2717804 Offset: 0x2717804 VA: 0x2717804
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x271780C Offset: 0x271780C VA: 0x271780C
	public void <>iFixBaseProxy_CaclulateItemOffset() { }

	// RVA: 0x2717814 Offset: 0x2717814 VA: 0x2717814
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }

	// RVA: 0x271781C Offset: 0x271781C VA: 0x271781C
	public void <>iFixBaseProxy_ShowBgByBriefBox() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18334
{

	// Fields
	public static readonly UIProfileCustomCollectionBPItemController.<>c <>9; // 0x0
	public static Comparison<BasicEPInfo> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x2717824 Offset: 0x2717824 VA: 0x2717824
	private static void .cctor() { }

	// RVA: 0x2717888 Offset: 0x2717888 VA: 0x2717888
	public void .ctor() { }

	// RVA: 0x2717890 Offset: 0x2717890 VA: 0x2717890
	internal int <UpdateEpAwardUIList>b__15_0(BasicEPInfo x, BasicEPInfo y) { }
}
