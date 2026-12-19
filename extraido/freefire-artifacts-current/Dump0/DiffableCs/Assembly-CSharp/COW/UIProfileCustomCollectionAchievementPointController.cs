// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionAchievementPointController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 18328
{

	// Fields
	private UIProfileCustomCollectionAchievementPointItemView m_View; // 0xD8
	private AchievementPointData m_Data; // 0xE0
	private UIModelAchievement m_Model; // 0xE8

	// Methods

	// RVA: 0x2712118 Offset: 0x2712118 VA: 0x2712118
	public static ResourceID GetResourceID() { }

	// RVA: 0x27121C4 Offset: 0x27121C4 VA: 0x27121C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2712508 Offset: 0x2712508 VA: 0x2712508 Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x2712570 Offset: 0x2712570 VA: 0x2712570 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x27125D8 Offset: 0x27125D8 VA: 0x27125D8 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x2712748 Offset: 0x2712748 VA: 0x2712748
	private void RefreshAchievementPointView() { }

	// RVA: 0x2712A80 Offset: 0x2712A80 VA: 0x2712A80
	private void RefreshAchievementInfo(uint curType) { }

	// RVA: 0x2712BA4 Offset: 0x2712BA4 VA: 0x2712BA4
	private void RefreshAchievementCDN(EAchievement.Type curType) { }

	// RVA: 0x2712C78 Offset: 0x2712C78 VA: 0x2712C78
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2712E6C Offset: 0x2712E6C VA: 0x2712E6C
	public void .ctor() { }

	// RVA: 0x2712E74 Offset: 0x2712E74 VA: 0x2712E74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2712E7C Offset: 0x2712E7C VA: 0x2712E7C
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }
}
