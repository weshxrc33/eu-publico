// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTemplateUploadController : UIPopupWindowController // TypeDefIndex: 18818
{

	// Fields
	private UIHudSceneEditTemplateUploadView m_View; // 0xF0
	private IGADFDKGMEI m_Data; // 0xF8
	private Action m_Callback; // 0x100
	private string m_Name; // 0x108
	private string m_Desc; // 0x110
	private string m_Path; // 0x118
	private EShopMainCategory m_MainCategory; // 0x120
	private int m_CategoryId; // 0x124
	private List<string> m_TipsPublic; // 0x128
	private List<string> m_TipsModification; // 0x130
	private UIPopMenuSmallControler m_CategoryMenuCtrl; // 0x138
	private List<PopMenuData> m_CategoryDataList; // 0x140
	private const int OBJECT_CATEGORY = 10001;
	private const int DROP_LIST_WIDTH = 428;
	private const int NAME_MIN_LENGTH = 3;
	private const int NAME_MAX_LENGTH = 20;
	private BNOIPMIBMLF m_Game; // 0x148
	private UISceneEditGameScene m_Scene; // 0x150

	// Methods

	// RVA: 0x2900220 Offset: 0x2900220 VA: 0x2900220
	public static ResourceID GetResourceID() { }

	// RVA: 0x29002CC Offset: 0x29002CC VA: 0x29002CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29009F0 Offset: 0x29009F0 VA: 0x29009F0
	public void SetData(IGADFDKGMEI templateData, string templateFilePath, Action action) { }

	// RVA: 0x2901064 Offset: 0x2901064 VA: 0x2901064
	private void RefreshEditState(NABKKNAMJHA templateType) { }

	// RVA: 0x29011A0 Offset: 0x29011A0 VA: 0x29011A0
	private void GenerateCategoryMenuData() { }

	// RVA: 0x29015E8 Offset: 0x29015E8 VA: 0x29015E8
	private void OnCategorySelected(object obj) { }

	// RVA: 0x29016B0 Offset: 0x29016B0 VA: 0x29016B0
	private void OnNameReset() { }

	// RVA: 0x29017BC Offset: 0x29017BC VA: 0x29017BC
	private void OnNameSubmit() { }

	// RVA: 0x29019B0 Offset: 0x29019B0 VA: 0x29019B0
	private void OnDescReset() { }

	// RVA: 0x2901ABC Offset: 0x2901ABC VA: 0x2901ABC
	private void OnDescSubmit() { }

	// RVA: 0x2901B3C Offset: 0x2901B3C VA: 0x2901B3C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2901C04 Offset: 0x2901C04 VA: 0x2901C04
	private void OnBtnUploadClick() { }

	// RVA: 0x2901E1C Offset: 0x2901E1C VA: 0x2901E1C
	private void OnTipsPublicClick() { }

	// RVA: 0x2901F48 Offset: 0x2901F48 VA: 0x2901F48
	private void OnTipsModificationClick() { }

	// RVA: 0x2902074 Offset: 0x2902074 VA: 0x2902074
	public void .ctor() { }

	// RVA: 0x290214C Offset: 0x290214C VA: 0x290214C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2902154 Offset: 0x2902154 VA: 0x2902154
	public void <>iFixBaseProxy_OnUIClose() { }
}
