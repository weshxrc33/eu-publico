// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSRandomBuffItemController : UIBaseController // TypeDefIndex: 16271
{

	// Fields
	private UIHudCSRandomBuffItemView m_View; // 0xB0
	private CSRoundPickBuffData m_Data; // 0xB8
	private uint Id; // 0xC0
	private uint LevelUpId; // 0xC4
	private uint RandomNewId; // 0xC8

	// Methods

	// RVA: 0x1CDEC2C Offset: 0x1CDEC2C VA: 0x1CDEC2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CDECD0 Offset: 0x1CDECD0 VA: 0x1CDECD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CDEF68 Offset: 0x1CDEF68 VA: 0x1CDEF68
	public void SetView(uint _Id, bool has) { }

	// RVA: 0x1CDF078 Offset: 0x1CDF078 VA: 0x1CDF078
	private void SetViewInternal() { }

	// RVA: 0x1CDF6FC Offset: 0x1CDF6FC VA: 0x1CDF6FC
	private Color GetColorByType(uint showType) { }

	// RVA: 0x1CDF7A8 Offset: 0x1CDF7A8 VA: 0x1CDF7A8
	private void OnItemClick() { }

	// RVA: 0x1CDF918 Offset: 0x1CDF918 VA: 0x1CDF918
	private void OnItemSelect(UiCsSelectRandombuffContext data) { }

	// RVA: 0x1CDF9C0 Offset: 0x1CDF9C0 VA: 0x1CDF9C0
	public void .ctor() { }

	// RVA: 0x1CDFA48 Offset: 0x1CDFA48 VA: 0x1CDFA48
	public void <>iFixBaseProxy_OnUIInit() { }
}
