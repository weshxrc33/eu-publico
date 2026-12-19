// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCellController : UIBaseController // TypeDefIndex: 18319
{

	// Fields
	public const int CELL_LENGTH = 75;
	public const int CELL_LENGTH_WITH_MARGIN = 75;
	private UIProfileCustomCellView m_View; // 0xB0
	public Vector2Int Position; // 0xB8
	public int Index; // 0xC0
	public UIModelProfileCustom.EDataSource DataSource; // 0xC4
	public Bounds BoundsCache; // 0xC8
	public int ModuleID; // 0xE0
	public bool IsHiddenSparkPetPlaceholder; // 0xE4
	private bool m_EnableClick; // 0xE5
	private UIProfileCustomCellController.UIStyle m_Style; // 0xE8
	private bool m_DuringDrag; // 0xEC

	// Properties
	public UIProfileCustomCellController.UIStyle Style { set; }
	public bool DuringDrag { set; }

	// Methods

	// RVA: 0x270A4B4 Offset: 0x270A4B4 VA: 0x270A4B4
	public void set_Style(UIProfileCustomCellController.UIStyle value) { }

	// RVA: 0x270A6E8 Offset: 0x270A6E8 VA: 0x270A6E8
	public void set_DuringDrag(bool value) { }

	// RVA: 0x270A76C Offset: 0x270A76C VA: 0x270A76C
	public static ResourceID GetResourceID() { }

	// RVA: 0x270A818 Offset: 0x270A818 VA: 0x270A818 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x270AA54 Offset: 0x270AA54 VA: 0x270AA54
	public void SetPosAndType(int index, Vector2Int pos, UIModelProfileCustom.EDataSource source, bool enableClick) { }

	// RVA: 0x270A538 Offset: 0x270A538 VA: 0x270A538
	private void RefreshUI() { }

	// RVA: 0x270AAF4 Offset: 0x270AAF4 VA: 0x270AAF4
	public void GenerateBoundsCache(Transform parent) { }

	// RVA: 0x270AB94 Offset: 0x270AB94 VA: 0x270AB94
	private void OnCellClick() { }

	// RVA: 0x270AEC8 Offset: 0x270AEC8 VA: 0x270AEC8
	public void .ctor() { }

	// RVA: 0x270AF60 Offset: 0x270AF60 VA: 0x270AF60
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIStyle // TypeDefIndex: 18318
{

	// Fields
	public int value__; // 0x0
	public const UIProfileCustomCellController.UIStyle Normal = 0;
	public const UIProfileCustomCellController.UIStyle CanDrop = 1;
	public const UIProfileCustomCellController.UIStyle Filled = 2;
}
