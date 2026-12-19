// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameModeOpenDetailsController : UIBaseController // TypeDefIndex: 21005
{

	// Fields
	private UIGameModeOpenDetailsView m_View; // 0xB0
	private Vector3 m_DefaultOpenPos; // 0xB8
	private MapModeData m_SelectedMapData; // 0xC8
	private UIModelMapOpeningInfo m_ModelMap; // 0xD0

	// Methods

	// RVA: 0x3369764 Offset: 0x3369764 VA: 0x3369764 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33697C8 Offset: 0x33697C8 VA: 0x33697C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3369A10 Offset: 0x3369A10 VA: 0x3369A10 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3369A74 Offset: 0x3369A74 VA: 0x3369A74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3369B20 Offset: 0x3369B20 VA: 0x3369B20 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3369B7C Offset: 0x3369B7C VA: 0x3369B7C
	public void SetUIData(MapModeData mapModeData) { }

	// RVA: 0x336A050 Offset: 0x336A050 VA: 0x336A050
	public bool CheckOpenTimeIsActive() { }

	// RVA: 0x3369C60 Offset: 0x3369C60 VA: 0x3369C60
	public void SetOpenTimeUI() { }

	// RVA: 0x336A0CC Offset: 0x336A0CC VA: 0x336A0CC
	public void .ctor() { }

	// RVA: 0x336A154 Offset: 0x336A154 VA: 0x336A154
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x336A15C Offset: 0x336A15C VA: 0x336A15C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x336A164 Offset: 0x336A164 VA: 0x336A164
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x336A16C Offset: 0x336A16C VA: 0x336A16C
	public ResourceID <>iFixBaseProxy_GetResID() { }
}
