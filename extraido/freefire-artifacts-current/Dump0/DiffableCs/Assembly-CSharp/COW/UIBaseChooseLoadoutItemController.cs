// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseChooseLoadoutItemController : UIBaseLoadoutItemController // TypeDefIndex: 19833
{

	// Fields
	public UIButton ItemBtn; // 0x150
	public GameObject EquipedArrow; // 0x158
	public GameObject SelectedHighLight; // 0x160
	public GameObject AdjustRedDot; // 0x168
	public GameObject LockMask; // 0x170
	public GameObject LockIcon; // 0x178
	public int ItemIndex; // 0x180
	public bool IsSelected; // 0x184

	// Properties
	public UIWidget LoadoutItemWidget { get; }
	public UIButton LoadoutItemButton { get; }
	public GameObject Content { get; }

	// Methods

	// RVA: 0x2D8F5CC Offset: 0x2D8F5CC VA: 0x2D8F5CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D8F99C Offset: 0x2D8F99C VA: 0x2D8F99C Slot: 61
	protected override void SetEmptyState() { }

	// RVA: 0x2D8F790 Offset: 0x2D8F790 VA: 0x2D8F790
	public void SetEquiped(bool value) { }

	// RVA: 0x2D8F8A4 Offset: 0x2D8F8A4 VA: 0x2D8F8A4
	public void SetSelected(bool value) { }

	// RVA: 0x2D8FC2C Offset: 0x2D8FC2C VA: 0x2D8FC2C Slot: 62
	public virtual void SetData(uint id, int index) { }

	// RVA: 0x2D8FD58 Offset: 0x2D8FD58 VA: 0x2D8FD58
	private void OnBtnClicked() { }

	// RVA: 0x2D8FF10 Offset: 0x2D8FF10 VA: 0x2D8FF10
	public UIWidget get_LoadoutItemWidget() { }

	// RVA: 0x2D90000 Offset: 0x2D90000 VA: 0x2D90000
	public UIButton get_LoadoutItemButton() { }

	// RVA: 0x2D90060 Offset: 0x2D90060 VA: 0x2D90060
	public GameObject get_Content() { }

	// RVA: 0x2D900C8 Offset: 0x2D900C8 VA: 0x2D900C8
	public bool LoadoutCanGuide(int loadoutId) { }

	// RVA: 0x2D90254 Offset: 0x2D90254 VA: 0x2D90254
	public void .ctor() { }

	// RVA: 0x2D9025C Offset: 0x2D9025C VA: 0x2D9025C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D90264 Offset: 0x2D90264 VA: 0x2D90264
	public void <>iFixBaseProxy_SetEmptyState() { }
}
