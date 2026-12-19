// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbuseGamePlayTargetSelectionItemController : UIEasyListItemController // TypeDefIndex: 15781
{

	// Fields
	private UIHudAdminAbuseGamePlayTargetSelectionGroupItemView m_View; // 0xC8
	private TargetSelectionPlayerData m_Data; // 0xD0
	private UISprite m_BgSprite; // 0xD8
	private string m_BgDefaultSprite; // 0xE0
	private bool m_IsSingleMode; // 0xE8
	private bool m_IgnoreToggleChange; // 0xE9
	private AdminAbusePlayerBuffIcons m_BuffIcons; // 0xF0
	public static bool IsSingleMode; // 0x0
	public Action<UIHudAdminAbuseGamePlayTargetSelectionItemController> OnClicked; // 0xF8
	public Action<UIHudAdminAbuseGamePlayTargetSelectionItemController> OnUnselected; // 0x100

	// Properties
	internal TargetSelectionPlayerData Data { get; }

	// Methods

	// RVA: 0x1AD34A0 Offset: 0x1AD34A0 VA: 0x1AD34A0
	internal TargetSelectionPlayerData get_Data() { }

	// RVA: 0x1AD6B9C Offset: 0x1AD6B9C VA: 0x1AD6B9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AD6C90 Offset: 0x1AD6C90 VA: 0x1AD6C90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AD73C8 Offset: 0x1AD73C8 VA: 0x1AD73C8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AD702C Offset: 0x1AD702C VA: 0x1AD702C
	private void InjectComponentsFromView() { }

	// RVA: 0x1AD7434 Offset: 0x1AD7434 VA: 0x1AD7434 Slot: 56
	public override void SetViewData(object data, int dataIndex) { }

	// RVA: 0x1AD63F4 Offset: 0x1AD63F4 VA: 0x1AD63F4
	public void RefreshRow(TargetSelectionPlayerData data) { }

	// RVA: 0x1AD1AE4 Offset: 0x1AD1AE4 VA: 0x1AD1AE4
	public void RefreshStateIcons() { }

	// RVA: 0x1AD776C Offset: 0x1AD776C VA: 0x1AD776C
	private void OnBuffStatesClick() { }

	// RVA: 0x1AD7A1C Offset: 0x1AD7A1C VA: 0x1AD7A1C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x1AD7B38 Offset: 0x1AD7B38 VA: 0x1AD7B38 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x1AD7DE0 Offset: 0x1AD7DE0 VA: 0x1AD7DE0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x1AD68C0 Offset: 0x1AD68C0 VA: 0x1AD68C0
	public void SetSelected(bool selected) { }

	// RVA: 0x1AD7E48 Offset: 0x1AD7E48 VA: 0x1AD7E48
	private void OnSelectToggleChanged() { }

	// RVA: 0x1AD7AC0 Offset: 0x1AD7AC0 VA: 0x1AD7AC0
	private void NotifyClicked() { }

	// RVA: 0x1AD7FC4 Offset: 0x1AD7FC4 VA: 0x1AD7FC4
	private void NotifyUnselected() { }

	// RVA: 0x1AD7C1C Offset: 0x1AD7C1C VA: 0x1AD7C1C
	private void ApplySelectedVisual(bool selected) { }

	// RVA: 0x1AD803C Offset: 0x1AD803C VA: 0x1AD803C
	public void .ctor() { }

	// RVA: 0x1AD8044 Offset: 0x1AD8044 VA: 0x1AD8044
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AD804C Offset: 0x1AD804C VA: 0x1AD804C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1AD8054 Offset: 0x1AD8054 VA: 0x1AD8054
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x1AD805C Offset: 0x1AD805C VA: 0x1AD805C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x1AD8064 Offset: 0x1AD8064 VA: 0x1AD8064
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
