// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILocationSettingClanController : UILocationSettingBaseController // TypeDefIndex: 27825
{

	// Fields
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x150
	private UIModelClan m_ModelClan; // 0x158
	private UILocationSettingClanController.EClanLocationPage m_ClanLocationPage; // 0x160

	// Methods

	// RVA: 0x4F987F0 Offset: 0x4F987F0 VA: 0x4F987F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F988EC Offset: 0x4F988EC VA: 0x4F988EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F98998 Offset: 0x4F98998 VA: 0x4F98998
	public void SetClanLocationPage(UILocationSettingClanController.EClanLocationPage page) { }

	// RVA: 0x4F98A00 Offset: 0x4F98A00 VA: 0x4F98A00 Slot: 86
	protected override void InitBtnStateInfo() { }

	// RVA: 0x4F98C2C Offset: 0x4F98C2C VA: 0x4F98C2C Slot: 81
	protected override List<LocationAreaDes> GetAllCountryList() { }

	// RVA: 0x4F98C94 Offset: 0x4F98C94 VA: 0x4F98C94 Slot: 82
	protected override List<LocationAreaDes> GetProvinceListByCountryID() { }

	// RVA: 0x4F98D00 Offset: 0x4F98D00 VA: 0x4F98D00 Slot: 83
	protected override List<LocationAreaDes> GetCityListByProvinceID() { }

	// RVA: 0x4F98D6C Offset: 0x4F98D6C VA: 0x4F98D6C Slot: 84
	protected override bool HasCityAreaDescByProvinceID() { }

	// RVA: 0x4F98DD8 Offset: 0x4F98DD8 VA: 0x4F98DD8 Slot: 85
	protected override bool HasProvinceAreaDescByCountryID() { }

	// RVA: 0x4F98E44 Offset: 0x4F98E44 VA: 0x4F98E44 Slot: 80
	protected override void HandleChangeLocation(uint areaId) { }

	// RVA: 0x4F98F5C Offset: 0x4F98F5C VA: 0x4F98F5C Slot: 78
	protected override void ChangeTipLabel() { }

	// RVA: 0x4F99048 Offset: 0x4F99048 VA: 0x4F99048
	public void .ctor() { }

	// RVA: 0x4F99050 Offset: 0x4F99050 VA: 0x4F99050
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F99058 Offset: 0x4F99058 VA: 0x4F99058
	public void <>iFixBaseProxy_InitBtnStateInfo() { }

	// RVA: 0x4F99060 Offset: 0x4F99060 VA: 0x4F99060
	public List<LocationAreaDes> <>iFixBaseProxy_GetAllCountryList() { }

	// RVA: 0x4F99068 Offset: 0x4F99068 VA: 0x4F99068
	public List<LocationAreaDes> <>iFixBaseProxy_GetProvinceListByCountryID() { }

	// RVA: 0x4F99070 Offset: 0x4F99070 VA: 0x4F99070
	public List<LocationAreaDes> <>iFixBaseProxy_GetCityListByProvinceID() { }

	// RVA: 0x4F99078 Offset: 0x4F99078 VA: 0x4F99078
	public bool <>iFixBaseProxy_HasCityAreaDescByProvinceID() { }

	// RVA: 0x4F99080 Offset: 0x4F99080 VA: 0x4F99080
	public bool <>iFixBaseProxy_HasProvinceAreaDescByCountryID() { }

	// RVA: 0x4F99088 Offset: 0x4F99088 VA: 0x4F99088
	public void <>iFixBaseProxy_HandleChangeLocation(uint P0) { }

	// RVA: 0x4F99090 Offset: 0x4F99090 VA: 0x4F99090
	public void <>iFixBaseProxy_ChangeTipLabel() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClanLocationPage // TypeDefIndex: 27824
{

	// Fields
	public int value__; // 0x0
	public const UILocationSettingClanController.EClanLocationPage LeaderBoard = 0;
	public const UILocationSettingClanController.EClanLocationPage ClanEdit = 1;
}
