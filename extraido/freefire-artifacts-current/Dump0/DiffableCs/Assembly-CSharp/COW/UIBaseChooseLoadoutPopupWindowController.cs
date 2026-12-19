// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseChooseLoadoutPopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19834
{

	// Fields
	public List<UIBaseChooseLoadoutItemController> m_LoadOutItemCtrls; // 0xF0
	public List<UILabel> m_TagsLabel; // 0xF8
	public List<UISprite> m_TagsSprite; // 0x100
	public UIModelLoadout m_ModelLoadout; // 0x108
	public UIModelMall m_ModelMall; // 0x110
	public UIModelInventory m_ModelInventory; // 0x118
	public UIGrid m_Grid; // 0x120
	public UILabel m_LoadoutNameLabel; // 0x128
	public UISprite m_TagSprite1; // 0x130
	public UISprite m_TagSprite2; // 0x138
	public UISprite m_TagSprite3; // 0x140
	public UILabel m_TagLabel1; // 0x148
	public UILabel m_TagLabel2; // 0x150
	public UILabel m_TagLabel3; // 0x158
	public UITable m_TagTable; // 0x160
	public UITable m_DescriptionTable; // 0x168
	public UILabel m_BRLabel; // 0x170
	public UILabel m_BRDescriptionLabel; // 0x178
	public UILabel m_CSLabel; // 0x180
	public UILabel m_CSDescriptionLabel; // 0x188
	public UILabel m_EmptyLabel; // 0x190
	public GameObject m_LoadoutDesc; // 0x198
	public UIButton m_BuyBtn; // 0x1A0
	public UISprite m_AdjustIcon; // 0x1A8
	public UIButton m_AdjustBtn; // 0x1B0
	protected UIButton m_V1Btn; // 0x1B8
	protected UIButton m_V2Btn; // 0x1C0
	protected Transform m_V1; // 0x1C8
	protected Transform m_V2; // 0x1D0
	protected GameObject m_Tab; // 0x1D8
	protected GameObject m_V1Select; // 0x1E0
	protected GameObject m_V1Unselect; // 0x1E8
	protected GameObject m_V2Unselect; // 0x1F0
	protected GameObject m_V2Select; // 0x1F8
	public UIButton m_BtnBR; // 0x200
	public UIButton m_BtnCS; // 0x208
	public GameObject m_BRSelect; // 0x210
	public GameObject m_BRUnselect; // 0x218
	public GameObject m_CSSelect; // 0x220
	public GameObject m_CSUnselect; // 0x228
	public UILabel m_DescriptionLabel; // 0x230
	public UINetworkTexture m_CDNTextureTutorials; // 0x238
	public UILabel m_BRTabLabel; // 0x240
	public UILabel m_CSTabLabel; // 0x248
	public UILabel m_BRTabUnselectLabel; // 0x250
	public UILabel m_CSTabUnselectLabel; // 0x258
	public int m_SelectIndex; // 0x260
	public bool m_IsBRSelect; // 0x264
	public int m_EquipIndex; // 0x268
	protected bool m_IsV2Open; // 0x26C
	private bool m_IsOnlyShowV2; // 0x26D
	private bool m_IsCurShowV1; // 0x26E
	protected UIBaseChooseLoadoutV2Controller m_V2Ctrl; // 0x270
	private bool m_IsCSBPMode; // 0x278

	// Properties
	public bool IsCSBPMode { get; set; }

	// Methods

	// RVA: 0x2D9026C Offset: 0x2D9026C VA: 0x2D9026C
	public bool get_IsCSBPMode() { }

	// RVA: 0x2D902CC Offset: 0x2D902CC VA: 0x2D902CC
	public void set_IsCSBPMode(bool value) { }

	// RVA: 0x2D90340 Offset: 0x2D90340 VA: 0x2D90340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D90CA0 Offset: 0x2D90CA0 VA: 0x2D90CA0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D90D28 Offset: 0x2D90D28 VA: 0x2D90D28 Slot: 80
	protected virtual void InitView() { }

	// RVA: 0x2D90D84 Offset: 0x2D90D84 VA: 0x2D90D84 Slot: 81
	protected virtual void InitV1ViewWhenV2Open() { }

	// RVA: 0x2D90DE0 Offset: 0x2D90DE0 VA: 0x2D90DE0 Slot: 82
	protected virtual void RefreshLoadout() { }

	// RVA: 0x2D90E78 Offset: 0x2D90E78 VA: 0x2D90E78 Slot: 83
	protected virtual void RefreshLoadoutV1() { }

	// RVA: 0x2D91170 Offset: 0x2D91170 VA: 0x2D91170 Slot: 84
	protected virtual void RefreshLoadoutV2() { }

	// RVA: 0x2D91258 Offset: 0x2D91258 VA: 0x2D91258 Slot: 85
	protected virtual void InitLoadoutV2Ctrl() { }

	// RVA: 0x2D912B4 Offset: 0x2D912B4 VA: 0x2D912B4 Slot: 86
	protected virtual void BuildLoadoutsUI(List<Item> loadoutList) { }

	// RVA: 0x2D916B8 Offset: 0x2D916B8 VA: 0x2D916B8 Slot: 87
	protected virtual void OnSelectLoadout(int itemIdx) { }

	// RVA: 0x2D919B4 Offset: 0x2D919B4 VA: 0x2D919B4 Slot: 88
	protected virtual UIBaseChooseLoadoutItemController GetItemController() { }

	// RVA: 0x2D91A6C Offset: 0x2D91A6C VA: 0x2D91A6C Slot: 89
	protected virtual void RefreshDesc() { }

	// RVA: 0x2D9203C Offset: 0x2D9203C VA: 0x2D9203C Slot: 90
	protected virtual void OnAdjustBtnClick() { }

	// RVA: 0x2D921E8 Offset: 0x2D921E8 VA: 0x2D921E8 Slot: 91
	protected virtual void OnShopBtnClick() { }

	// RVA: 0x2D9253C Offset: 0x2D9253C VA: 0x2D9253C
	private void OnBtnV1Click() { }

	// RVA: 0x2D925CC Offset: 0x2D925CC VA: 0x2D925CC
	private void OnBtnV2Click() { }

	// RVA: 0x2D9265C Offset: 0x2D9265C VA: 0x2D9265C
	private void OnBtnBRClick() { }

	// RVA: 0x2D926D8 Offset: 0x2D926D8 VA: 0x2D926D8
	private void OnBtnCSClick() { }

	// RVA: 0x2D92750 Offset: 0x2D92750 VA: 0x2D92750 Slot: 92
	protected virtual void ChangeEquipIndex(int itemIdx) { }

	// RVA: 0x2D927B8 Offset: 0x2D927B8 VA: 0x2D927B8 Slot: 93
	protected virtual void SetShopBtn(bool state) { }

	// RVA: 0x2D92838 Offset: 0x2D92838 VA: 0x2D92838 Slot: 94
	protected virtual void RequestEquipLoadout() { }

	// RVA: 0x2D92A78 Offset: 0x2D92A78 VA: 0x2D92A78 Slot: 95
	protected virtual bool IsItemShow(Item item) { }

	// RVA: 0x2D92B28 Offset: 0x2D92B28 VA: 0x2D92B28 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D92CF8 Offset: 0x2D92CF8 VA: 0x2D92CF8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D92DB4 Offset: 0x2D92DB4 VA: 0x2D92DB4
	public void .ctor() { }

	// RVA: 0x2D92F00 Offset: 0x2D92F00 VA: 0x2D92F00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D92F08 Offset: 0x2D92F08 VA: 0x2D92F08
	public void <>iFixBaseProxy_OnUIClose() { }
}
