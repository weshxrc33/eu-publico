// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudObLocallEventPanelController : UIBaseController // TypeDefIndex: 21736
{

	// Fields
	private UIHudObLocallEventPanelView m_View; // 0xB0
	private List<UIHudObLocallEventPanelController.LocalEventItem> m_EventData; // 0xB8
	private int m_EventIdSelected; // 0xC0
	private UIHudObLocallEventPanelController.LocalEventItem m_EventItemSelected; // 0xC8
	private JCCHEOPPPIP m_EventManager; // 0xD0
	private UITimeLabelHelper m_TimeHelper; // 0xD8
	private bool isCD; // 0xE0

	// Methods

	// RVA: 0x3742BDC Offset: 0x3742BDC VA: 0x3742BDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3742C88 Offset: 0x3742C88 VA: 0x3742C88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3743CF4 Offset: 0x3743CF4 VA: 0x3743CF4
	private void OnMapStateChange(int mapState) { }

	// RVA: 0x3743D84 Offset: 0x3743D84 VA: 0x3743D84 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x37431A4 Offset: 0x37431A4 VA: 0x37431A4
	private void SetUIData() { }

	// RVA: 0x3743FE4 Offset: 0x3743FE4 VA: 0x3743FE4
	private void RefreshCD() { }

	// RVA: 0x3744788 Offset: 0x3744788 VA: 0x3744788
	private void OnCDEndNtf() { }

	// RVA: 0x3744970 Offset: 0x3744970 VA: 0x3744970
	private void Update() { }

	// RVA: 0x3744360 Offset: 0x3744360 VA: 0x3744360
	private void OnToggleBtnClick(object obj, int idx) { }

	// RVA: 0x3744A0C Offset: 0x3744A0C VA: 0x3744A0C
	private void OnEventConfirm(UiLocaleventConfirmContext data) { }

	// RVA: 0x3744CEC Offset: 0x3744CEC VA: 0x3744CEC
	private void OnShowLocalEventPanel() { }

	// RVA: 0x3744DE8 Offset: 0x3744DE8 VA: 0x3744DE8
	private void OnCloseBtnClick() { }

	// RVA: 0x3744EC8 Offset: 0x3744EC8 VA: 0x3744EC8
	private void OnBigmapClose(bool visible) { }

	// RVA: 0x3744F54 Offset: 0x3744F54 VA: 0x3744F54
	public void .ctor() { }

	// RVA: 0x374500C Offset: 0x374500C VA: 0x374500C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3745014 Offset: 0x3745014 VA: 0x3745014
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LocalEventItem // TypeDefIndex: 21735
{

	// Fields
	public GameObject gray; // 0x10
	public UISprite icon; // 0x18
	public UILabel name; // 0x20
	public int eventID; // 0x28
	public UIToggleButton toggle; // 0x30

	// Methods

	// RVA: 0x3744358 Offset: 0x3744358 VA: 0x3744358
	public void .ctor() { }
}
