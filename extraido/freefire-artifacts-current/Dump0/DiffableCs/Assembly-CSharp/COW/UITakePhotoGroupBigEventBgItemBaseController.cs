// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UITakePhotoGroupBigEventBgItemBaseController : UIEasyListItemController // TypeDefIndex: 23534
{

	// Fields
	protected UIButton SelectBtn; // 0xC8
	protected GameObject Selected; // 0xD0
	protected GameObject SelectedTri; // 0xD8
	protected GameObject NotOwnedContainer; // 0xE0
	protected GameObject LeftTimeContainer; // 0xE8
	protected UILabel LeftTimeLabel; // 0xF0
	protected UIButton GotoBtn; // 0xF8
	protected GameObject NameContainer; // 0x100
	protected UILabel Name; // 0x108
	protected UILabel NotOwnedName; // 0x110
	protected UINetworkTexture TextureCDN; // 0x118
	protected UISprite BackGroundPreviewCDN; // 0x120
	protected UILabel GoPosLabel; // 0x128
	protected PhotoBackGroundData m_PhotoBackGroundData; // 0x130
	private UITakePhotoGroupBaseController m_Parent; // 0x138

	// Properties
	protected UITakePhotoGroupBaseController Parent { get; }

	// Methods

	// RVA: 0x4017FC8 Offset: 0x4017FC8 VA: 0x4017FC8
	protected UITakePhotoGroupBaseController get_Parent() { }

	// RVA: 0x401819C Offset: 0x401819C VA: 0x401819C Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 64
	protected abstract void InitView();

	// RVA: 0x4018404 Offset: 0x4018404 VA: 0x4018404 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4018B54 Offset: 0x4018B54 VA: 0x4018B54 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x40188F8 Offset: 0x40188F8 VA: 0x40188F8
	public void RefreshSelected(uint templateId) { }

	// RVA: 0x4018A38 Offset: 0x4018A38 VA: 0x4018A38
	private void RefreshOwnedStatus(bool isOwned) { }

	// RVA: 0x4019050 Offset: 0x4019050 VA: 0x4019050 Slot: 65
	protected virtual string GetGoPosLabelText() { }

	// RVA: 0x40190E0 Offset: 0x40190E0 VA: 0x40190E0
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40190E8 Offset: 0x40190E8 VA: 0x40190E8
	private void <OnUIInit>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x401911C Offset: 0x401911C VA: 0x401911C
	private void <OnUIInit>b__17_1() { }

	// RVA: 0x401922C Offset: 0x401922C VA: 0x401922C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4019234 Offset: 0x4019234 VA: 0x4019234
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
