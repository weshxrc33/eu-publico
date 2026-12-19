// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunCarouselItemController : UIBaseController // TypeDefIndex: 16624
{

	// Fields
	private UIEvoGunCarouselItemView m_View; // 0xB0
	[CompilerGenerated]
	private WeaponSkinUpgradeInfoData <SkinUpgradeInfo>k__BackingField; // 0xB8
	private int m_Index; // 0xC0

	// Properties
	public WeaponSkinUpgradeInfoData SkinUpgradeInfo { get; set; }
	public int Index { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1E61DE8 Offset: 0x1E61DE8 VA: 0x1E61DE8
	public WeaponSkinUpgradeInfoData get_SkinUpgradeInfo() { }

	[CompilerGenerated]
	// RVA: 0x1E61DF0 Offset: 0x1E61DF0 VA: 0x1E61DF0
	private void set_SkinUpgradeInfo(WeaponSkinUpgradeInfoData value) { }

	// RVA: 0x1E616A8 Offset: 0x1E616A8 VA: 0x1E616A8
	public int get_Index() { }

	// RVA: 0x1E61DF8 Offset: 0x1E61DF8 VA: 0x1E61DF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E61EA4 Offset: 0x1E61EA4 VA: 0x1E61EA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E60EC0 Offset: 0x1E60EC0 VA: 0x1E60EC0
	public void SetViewData(ResourceID spriteResID, string labelKey, int index) { }

	// RVA: 0x1E61044 Offset: 0x1E61044 VA: 0x1E61044
	public void SetUpgradeInfoData(WeaponSkinUpgradeInfoData info) { }

	// RVA: 0x1E62080 Offset: 0x1E62080 VA: 0x1E62080
	public void .ctor() { }

	// RVA: 0x1E62108 Offset: 0x1E62108 VA: 0x1E62108
	public void <>iFixBaseProxy_OnUIInit() { }
}
