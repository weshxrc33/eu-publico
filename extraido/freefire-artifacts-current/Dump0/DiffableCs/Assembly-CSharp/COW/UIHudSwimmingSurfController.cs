// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSwimmingSurfController : UIHudButtonBaseController // TypeDefIndex: 22099
{

	// Fields
	private UIHudSwimmingSurfView m_View; // 0xB8
	private const string SpriteWaterSurfing = "UI_icon_WaterSurfing";
	private const string SpriteWaterSurfingHighlight = "UI_icon_WaterSurfing_Choose";
	private bool mIsHighlight; // 0xC0

	// Methods

	// RVA: 0x392518C Offset: 0x392518C VA: 0x392518C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3925238 Offset: 0x3925238 VA: 0x3925238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x392570C Offset: 0x392570C VA: 0x392570C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39255D4 Offset: 0x39255D4 VA: 0x39255D4
	private void InitIsNewUI() { }

	// RVA: 0x3925848 Offset: 0x3925848 VA: 0x3925848 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x39258D0 Offset: 0x39258D0 VA: 0x39258D0
	private void Update() { }

	// RVA: 0x3925B74 Offset: 0x3925B74 VA: 0x3925B74
	private void OnShowSwimmingSurfHud(bool val) { }

	// RVA: 0x3925A24 Offset: 0x3925A24 VA: 0x3925A24
	private void SetHighLight(bool highlight) { }

	// RVA: 0x3925C14 Offset: 0x3925C14 VA: 0x3925C14
	private void SetSwimmingSurfIconView(string spriteName, bool useHighlightColor = false) { }

	// RVA: 0x39254DC Offset: 0x39254DC VA: 0x39254DC
	private void RefreshCanSurfNoticeVfx() { }

	// RVA: 0x3925DEC Offset: 0x3925DEC VA: 0x3925DEC Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x3925EE4 Offset: 0x3925EE4 VA: 0x3925EE4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3925FC0 Offset: 0x3925FC0 VA: 0x3925FC0
	public void .ctor() { }

	// RVA: 0x3925FC8 Offset: 0x3925FC8 VA: 0x3925FC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3925FD0 Offset: 0x3925FD0 VA: 0x3925FD0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3925FD8 Offset: 0x3925FD8 VA: 0x3925FD8
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x3925FE0 Offset: 0x3925FE0 VA: 0x3925FE0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
