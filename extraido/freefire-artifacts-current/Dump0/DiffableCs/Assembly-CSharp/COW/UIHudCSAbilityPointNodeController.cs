// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSAbilityPointNodeController : UIBaseController // TypeDefIndex: 16246
{

	// Fields
	protected UIHudCSAbilityPointNodeView m_View; // 0xB0
	private uint m_Level; // 0xB8
	private uint m_SetId; // 0xBC
	private bool m_IsRandomNode; // 0xC0
	private bool m_IsChoose; // 0xC1
	private bool m_StateDirty; // 0xC2
	private string m_DisableGgSpriteDefault; // 0xC8
	private string m_EnableBGSpriteDefault; // 0xD0
	private ResourceID m_PowerUpAbilityPointUnlockFXDefault; // 0xD8

	// Methods

	// RVA: 0x1C9C628 Offset: 0x1C9C628 VA: 0x1C9C628
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C9C6D4 Offset: 0x1C9C6D4 VA: 0x1C9C6D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C9D214 Offset: 0x1C9D214 VA: 0x1C9D214
	public void SetData(uint level) { }

	// RVA: 0x1C9CC90 Offset: 0x1C9CC90 VA: 0x1C9CC90
	private void RecordDefaultSkinInfo() { }

	// RVA: 0x1C9D9D8 Offset: 0x1C9D9D8 VA: 0x1C9D9D8
	private static ResourceID GetVFXHelperDefaultResId(VFXCreateHelper vfxHelper) { }

	// RVA: 0x1C9CE18 Offset: 0x1C9CE18 VA: 0x1C9CE18
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1C9DB8C Offset: 0x1C9DB8C VA: 0x1C9DB8C
	public void TryPlayRandomAnim() { }

	// RVA: 0x1C9D314 Offset: 0x1C9D314 VA: 0x1C9D314
	private void RefreshSetIcon() { }

	// RVA: 0x1C9D4F8 Offset: 0x1C9D4F8 VA: 0x1C9D4F8
	private void RefreshState() { }

	// RVA: 0x1C9DC0C Offset: 0x1C9DC0C VA: 0x1C9DC0C
	private void ResetChoosedItemContainers() { }

	// RVA: 0x1C9DCA4 Offset: 0x1C9DCA4 VA: 0x1C9DCA4
	private void RefreshChoosedItemState() { }

	// RVA: 0x1C9DF2C Offset: 0x1C9DF2C VA: 0x1C9DF2C
	private void OnAbilityPointSelected(uint level) { }

	// RVA: 0x1C9DFB0 Offset: 0x1C9DFB0 VA: 0x1C9DFB0
	private void OnItemSelected(uint selectedItemId, uint selectedPurchaseCnt) { }

	// RVA: 0x1C9E04C Offset: 0x1C9E04C VA: 0x1C9E04C
	private void OnUpdateCSAbilityPointInfo() { }

	// RVA: 0x1C9E0A8 Offset: 0x1C9E0A8 VA: 0x1C9E0A8
	private void OnCSAbilityPointChanged(int newValue, int oldValue) { }

	// RVA: 0x1C9E120 Offset: 0x1C9E120 VA: 0x1C9E120
	private void OnCSAbilityPointCanChooseLevelChanged(uint newValue, uint oldValue) { }

	// RVA: 0x1C9E198 Offset: 0x1C9E198 VA: 0x1C9E198
	private void LateUpdate() { }

	// RVA: 0x1C9E20C Offset: 0x1C9E20C VA: 0x1C9E20C
	private void OnAbilityPointBtnClick() { }

	// RVA: 0x1C9E2E0 Offset: 0x1C9E2E0 VA: 0x1C9E2E0
	public void .ctor() { }

	// RVA: 0x1C9E3BC Offset: 0x1C9E3BC VA: 0x1C9E3BC
	public void <>iFixBaseProxy_OnUIInit() { }
}
