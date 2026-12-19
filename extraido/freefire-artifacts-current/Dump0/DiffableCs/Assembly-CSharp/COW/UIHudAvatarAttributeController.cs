// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAvatarAttributeController : UIPopupWindowController // TypeDefIndex: 17010
{

	// Fields
	private UIHudAvatarAttributeView m_View; // 0xF0
	private uint LevelUpId; // 0xF8
	private Dictionary<uint, UIHudAvatarAttributeItemController> m_SelectNewIdToItemController; // 0x100
	private float m_TotalTime; // 0x108
	private float m_EndTime; // 0x10C
	private OAMPACIJBMB phase; // 0x110
	private UITimeLabelHelper m_TimeHelper; // 0x118
	private List<UIHudAvatarAttributeItemController> m_AttributeItemsController; // 0x120
	private int m_CanSelectCount; // 0x128

	// Methods

	// RVA: 0x204CD10 Offset: 0x204CD10 VA: 0x204CD10
	public static ResourceID GetResourceID() { }

	// RVA: 0x204CDBC Offset: 0x204CDBC VA: 0x204CDBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x204D994 Offset: 0x204D994 VA: 0x204D994
	protected void ToggleConfiremBtnState(bool isEnable) { }

	// RVA: 0x204D2C4 Offset: 0x204D2C4 VA: 0x204D2C4
	public void SetView() { }

	// RVA: 0x204E158 Offset: 0x204E158 VA: 0x204E158
	private void ShowTime(uint id, float time) { }

	// RVA: 0x204E25C Offset: 0x204E25C VA: 0x204E25C
	private void Update() { }

	// RVA: 0x204E30C Offset: 0x204E30C VA: 0x204E30C
	private void OnItemSelect(UIHudAvatarAttributeItemController ctx) { }

	// RVA: 0x204E82C Offset: 0x204E82C VA: 0x204E82C
	private void ProcessOnlyOneCanSelect(UIHudAvatarAttributeItemController trySelectItemController, uint randomNewId) { }

	// RVA: 0x204E59C Offset: 0x204E59C VA: 0x204E59C
	private void ProcessMulCanSelect(UIHudAvatarAttributeItemController trySelectItemController, uint randomNewId) { }

	// RVA: 0x204EB30 Offset: 0x204EB30 VA: 0x204EB30
	private void SetSelectCountLabel(int selectedCount = 0) { }

	// RVA: 0x204EC28 Offset: 0x204EC28 VA: 0x204EC28
	private void OnBtnConfirmClick() { }

	// RVA: 0x204F390 Offset: 0x204F390 VA: 0x204F390
	private void PlayConfirmSelectFlyEffect(Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x204F888 Offset: 0x204F888 VA: 0x204F888
	private void OnBtnShowAttributeBag() { }

	// RVA: 0x204F990 Offset: 0x204F990 VA: 0x204F990
	private void OnTryRefreshAttribute() { }

	// RVA: 0x204DA6C Offset: 0x204DA6C VA: 0x204DA6C
	private void ClearSelectInfo() { }

	// RVA: 0x204FA60 Offset: 0x204FA60 VA: 0x204FA60
	private void OnRefreshAttribute() { }

	// RVA: 0x204DB14 Offset: 0x204DB14 VA: 0x204DB14
	private void SetItemView(UIHudAvatarAttributeItemController itemController, uint randomAttrId, List<uint> hasAttrIds, bool isNeedReplayAnim = false) { }

	// RVA: 0x204DD10 Offset: 0x204DD10 VA: 0x204DD10
	private void SetRefreshShowData(DEDMCHFLIMK avatarAttribute) { }

	// RVA: 0x204FD98 Offset: 0x204FD98 VA: 0x204FD98
	public void .ctor() { }

	// RVA: 0x204FE78 Offset: 0x204FE78 VA: 0x204FE78
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 17009
{

	// Fields
	public GameObject vfx; // 0x10

	// Methods

	// RVA: 0x204F880 Offset: 0x204F880 VA: 0x204F880
	public void .ctor() { }

	// RVA: 0x204FE80 Offset: 0x204FE80 VA: 0x204FE80
	internal void <PlayConfirmSelectFlyEffect>b__0() { }
}
