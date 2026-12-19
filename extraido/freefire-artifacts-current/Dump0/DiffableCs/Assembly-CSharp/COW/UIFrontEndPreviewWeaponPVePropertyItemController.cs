// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewWeaponPVePropertyItemController : UIBaseController // TypeDefIndex: 20520
{

	// Fields
	private UIFrontEndPreviewWeaponPVePropertyItemView m_View; // 0xB0
	private Color COLOR_SCORE_RED; // 0xB8
	private Color COLOR_SCORE_GREEN; // 0xC8
	private Color COLOR_WEAPONMAIN_BG; // 0xD8

	// Methods

	// RVA: 0x30F2370 Offset: 0x30F2370 VA: 0x30F2370
	public static ResourceID GetResourceID() { }

	// RVA: 0x30F241C Offset: 0x30F241C VA: 0x30F241C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30F25B8 Offset: 0x30F25B8 VA: 0x30F25B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30F09F8 Offset: 0x30F09F8 VA: 0x30F09F8
	public void SetUIData(WeaponScoreName scoreName, uint wpid, uint skinId = 0, UIFrontEndPreviewWeaponPropertyItemStyle style = 0, WeaponPropertyPanelMaxFrom from = 0) { }

	// RVA: 0x30F261C Offset: 0x30F261C VA: 0x30F261C
	public void SetArrowOffSet(int x) { }

	// RVA: 0x30EFF0C Offset: 0x30EFF0C VA: 0x30EFF0C
	public void RefreshUIByStyleAndFrom(UIFrontEndPreviewWeaponPropertyItemStyle style, WeaponPropertyPanelMaxFrom from) { }

	// RVA: 0x30F26F0 Offset: 0x30F26F0 VA: 0x30F26F0
	private void SetBarBgColor(Color color) { }

	// RVA: 0x30F27A0 Offset: 0x30F27A0 VA: 0x30F27A0
	public void .ctor() { }

	// RVA: 0x30F285C Offset: 0x30F285C VA: 0x30F285C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30F2864 Offset: 0x30F2864 VA: 0x30F2864
	public void <>iFixBaseProxy_OnUIDestory() { }
}
