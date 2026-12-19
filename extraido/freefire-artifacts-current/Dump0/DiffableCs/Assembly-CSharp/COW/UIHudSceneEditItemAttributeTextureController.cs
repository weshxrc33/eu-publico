// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditItemAttributeTextureController : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18520
{

	// Fields
	private UIHudSceneEditItemAttributeTextureView m_View; // 0xC8
	private int mIndex; // 0xD0
	private List<GameObject> mGridContainers; // 0xD8
	private List<UIHudSceneEditActionAttributeItem> mItems; // 0xE0
	private List<GameObject> mCachedDotList; // 0xE8
	private SceneEditObjectBase mCurrentFocusObj; // 0xF0
	private UIHudSceneEditItemAttributeTextureController.EItemType mCurType; // 0xF8
	private string mCurValue; // 0x100

	// Properties
	private string CurValue { get; set; }

	// Methods

	// RVA: 0x27D6D3C Offset: 0x27D6D3C VA: 0x27D6D3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27D6DE8 Offset: 0x27D6DE8 VA: 0x27D6DE8
	private void set_CurValue(string value) { }

	// RVA: 0x27D6FD4 Offset: 0x27D6FD4 VA: 0x27D6FD4
	private string get_CurValue() { }

	// RVA: 0x27D7034 Offset: 0x27D7034 VA: 0x27D7034 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27D72CC Offset: 0x27D72CC VA: 0x27D72CC
	private void ClockMaskClick() { }

	// RVA: 0x27D7330 Offset: 0x27D7330 VA: 0x27D7330 Slot: 39
	public override void Show() { }

	// RVA: 0x27D7530 Offset: 0x27D7530 VA: 0x27D7530
	private void Clear() { }

	// RVA: 0x27D75D0 Offset: 0x27D75D0 VA: 0x27D75D0
	private void GenerateContainer() { }

	// RVA: 0x27D8954 Offset: 0x27D8954 VA: 0x27D8954
	private void OnClickItem(int index, string name) { }

	// RVA: 0x27D8A58 Offset: 0x27D8A58 VA: 0x27D8A58
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x27D8B98 Offset: 0x27D8B98 VA: 0x27D8B98
	private void ShowDotSelected(int index) { }

	// RVA: 0x27D8D68 Offset: 0x27D8D68 VA: 0x27D8D68 Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27D8F70 Offset: 0x27D8F70 VA: 0x27D8F70 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27D9054 Offset: 0x27D9054 VA: 0x27D9054 Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27D92F8 Offset: 0x27D92F8 VA: 0x27D92F8
	public void .ctor() { }

	// RVA: 0x27D94C4 Offset: 0x27D94C4 VA: 0x27D94C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27D94CC Offset: 0x27D94CC VA: 0x27D94CC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x27D94D4 Offset: 0x27D94D4 VA: 0x27D94D4
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EItemType // TypeDefIndex: 18517
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditItemAttributeTextureController.EItemType Texture = 0;
	public const UIHudSceneEditItemAttributeTextureController.EItemType Sprite = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18518
{

	// Fields
	public static readonly UIHudSceneEditItemAttributeTextureController.<>c <>9; // 0x0
	public static Action<GameObject> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x27D9540 Offset: 0x27D9540 VA: 0x27D9540
	private static void .cctor() { }

	// RVA: 0x27D95A4 Offset: 0x27D95A4 VA: 0x27D95A4
	public void .ctor() { }

	// RVA: 0x27D95AC Offset: 0x27D95AC VA: 0x27D95AC
	internal void <GenerateContainer>b__17_0(GameObject data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 18519
{

	// Fields
	public GameObject centerGo; // 0x10

	// Methods

	// RVA: 0x27D8B90 Offset: 0x27D8B90 VA: 0x27D8B90
	public void .ctor() { }

	// RVA: 0x27D95CC Offset: 0x27D95CC VA: 0x27D95CC
	internal bool <GetCenterItem>b__0(GameObject data) { }
}
