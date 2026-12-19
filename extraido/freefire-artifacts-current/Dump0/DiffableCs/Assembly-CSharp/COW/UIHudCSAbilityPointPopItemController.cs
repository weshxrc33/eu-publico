// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSAbilityPointPopItemController : UIBaseController // TypeDefIndex: 16247
{

	// Fields
	private UIHudCSAbilityPointPopItemView m_View; // 0xB0
	private uint m_Level; // 0xB8
	private uint m_SetId; // 0xBC
	private string m_UpHalfLineSpriteDefault; // 0xC0
	private string m_DownHalfLineSpriteDefault; // 0xC8
	private string m_ActiveBgSpriteDefault; // 0xD0
	private string m_DeactiveBgSpriteDefault; // 0xD8
	private bool m_PendingRefresh; // 0xE0

	// Methods

	// RVA: 0x1C9E3C4 Offset: 0x1C9E3C4 VA: 0x1C9E3C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C9E470 Offset: 0x1C9E470 VA: 0x1C9E470 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C9EC78 Offset: 0x1C9EC78 VA: 0x1C9EC78
	public void SetLevelData(uint level) { }

	// RVA: 0x1C9E65C Offset: 0x1C9E65C VA: 0x1C9E65C
	private void RecordDefaultSkinInfo() { }

	// RVA: 0x1C9E8CC Offset: 0x1C9E8CC VA: 0x1C9E8CC
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1C9EE2C Offset: 0x1C9EE2C VA: 0x1C9EE2C
	private void RefreshSetIcon() { }

	// RVA: 0x1C9F050 Offset: 0x1C9F050 VA: 0x1C9F050
	private void RefreshState() { }

	// RVA: 0x1C9F180 Offset: 0x1C9F180 VA: 0x1C9F180
	private void OnUpdateCSAbilityPointInfo() { }

	// RVA: 0x1C9F214 Offset: 0x1C9F214 VA: 0x1C9F214 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C9F2BC Offset: 0x1C9F2BC VA: 0x1C9F2BC
	public void .ctor() { }

	// RVA: 0x1C9F344 Offset: 0x1C9F344 VA: 0x1C9F344
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C9F34C Offset: 0x1C9F34C VA: 0x1C9F34C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
