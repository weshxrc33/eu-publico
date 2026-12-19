// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILocationSettingBaseController : UIPopupWindowController // TypeDefIndex: 27823
{

	// Fields
	protected UILocationSettingView m_View; // 0xF0
	protected UIPopMenuSmallControler m_CountryFilterPopMenu; // 0xF8
	protected UIPopMenuSmallControler m_ProvinceFilterPopMenu; // 0x100
	protected UIPopMenuSmallControler m_CityFilterPopMenu; // 0x108
	protected List<LocationAreaDes> m_CountryList; // 0x110
	protected uint m_ChooseCountryID; // 0x118
	protected uint m_ChooseProvinceID; // 0x11C
	protected uint m_ChooseCityID; // 0x120
	protected UILocationSettingBaseController.CountryClickState m_CountryClickState; // 0x124
	protected UILocationSettingBaseController.ProvinceClickState m_ProvinceClickState; // 0x128
	protected UILocationSettingBaseController.CityClickState m_CityClickState; // 0x12C
	protected BaseLeaderBoardAreaData m_AreaData; // 0x130
	protected LeaderBoardLocationBtnStateInfoCache m_BtnStateInfoCache; // 0x138
	protected bool m_IsDuringFirstCountDown; // 0x140
	protected bool m_IsFirstCountDownFinished; // 0x141
	protected uint m_CountDownTime; // 0x144
	protected uint m_CountDownDelayCall; // 0x148

	// Methods

	// RVA: 0x4F942D0 Offset: 0x4F942D0 VA: 0x4F942D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F94D10 Offset: 0x4F94D10 VA: 0x4F94D10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4F9461C Offset: 0x4F9461C VA: 0x4F9461C
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x4F9529C Offset: 0x4F9529C VA: 0x4F9529C
	public void SetViewData() { }

	// RVA: 0x4F9604C Offset: 0x4F9604C VA: 0x4F9604C Slot: 78
	protected virtual void ChangeTipLabel() { }

	// RVA: 0x4F960A8 Offset: 0x4F960A8 VA: 0x4F960A8 Slot: 79
	protected virtual bool ShowCsPeakTip() { }

	// RVA: 0x4F953F0 Offset: 0x4F953F0 VA: 0x4F953F0
	protected void RefreshBtnState() { }

	// RVA: 0x4F96104 Offset: 0x4F96104 VA: 0x4F96104
	protected void SetCityStateByDesc() { }

	// RVA: 0x4F961E0 Offset: 0x4F961E0 VA: 0x4F961E0
	protected void SetProvinceStateByDesc() { }

	// RVA: 0x4F95CEC Offset: 0x4F95CEC VA: 0x4F95CEC
	protected void RefreshDefaultProvinceFilterState(bool isDisable) { }

	// RVA: 0x4F95C00 Offset: 0x4F95C00 VA: 0x4F95C00
	protected void RefreshDefaultCountryFilterState(bool isDisable) { }

	// RVA: 0x4F95E9C Offset: 0x4F95E9C VA: 0x4F95E9C
	protected void RefreshDefaultCityFilterState(bool isDisable) { }

	// RVA: 0x4F94DD8 Offset: 0x4F94DD8 VA: 0x4F94DD8
	protected void SetConfirmBtnState(bool canClick, bool init = false) { }

	// RVA: 0x4F94754 Offset: 0x4F94754 VA: 0x4F94754
	private void InitPopMenuInfo() { }

	// RVA: 0x4F966AC Offset: 0x4F966AC VA: 0x4F966AC
	private void GenerateCountryFilterData() { }

	// RVA: 0x4F96AD4 Offset: 0x4F96AD4 VA: 0x4F96AD4
	private void GenerateProvinceFilterData() { }

	// RVA: 0x4F97028 Offset: 0x4F97028 VA: 0x4F97028
	private void GenerateCityFilterData() { }

	// RVA: 0x4F962E4 Offset: 0x4F962E4 VA: 0x4F962E4
	protected void OnClickCountryFilter(object data) { }

	// RVA: 0x4F9749C Offset: 0x4F9749C VA: 0x4F9749C
	private void OnClickProvinceFilter(object data) { }

	// RVA: 0x4F977E4 Offset: 0x4F977E4 VA: 0x4F977E4
	private void OnClickCityFilter(object data) { }

	// RVA: 0x4F978D4 Offset: 0x4F978D4 VA: 0x4F978D4
	protected void OnConfirmBtnClick() { }

	// RVA: 0x4F97AB4 Offset: 0x4F97AB4 VA: 0x4F97AB4
	private void OnCountryTipsBtnClick() { }

	// RVA: 0x4F97BFC Offset: 0x4F97BFC VA: 0x4F97BFC
	private void OnProvinceTipsBtnClick() { }

	// RVA: 0x4F97D8C Offset: 0x4F97D8C VA: 0x4F97D8C
	private void OnCityTipsBtnClick() { }

	// RVA: 0x4F97F2C Offset: 0x4F97F2C VA: 0x4F97F2C Slot: 80
	protected virtual void HandleChangeLocation(uint areaId) { }

	// RVA: 0x4F98008 Offset: 0x4F98008 VA: 0x4F98008 Slot: 81
	protected virtual List<LocationAreaDes> GetAllCountryList() { }

	// RVA: 0x4F98108 Offset: 0x4F98108 VA: 0x4F98108 Slot: 82
	protected virtual List<LocationAreaDes> GetProvinceListByCountryID() { }

	// RVA: 0x4F98208 Offset: 0x4F98208 VA: 0x4F98208 Slot: 83
	protected virtual List<LocationAreaDes> GetCityListByProvinceID() { }

	// RVA: 0x4F98308 Offset: 0x4F98308 VA: 0x4F98308 Slot: 84
	protected virtual bool HasCityAreaDescByProvinceID() { }

	// RVA: 0x4F983C0 Offset: 0x4F983C0 VA: 0x4F983C0 Slot: 85
	protected virtual bool HasProvinceAreaDescByCountryID() { }

	// RVA: 0x4F98478 Offset: 0x4F98478 VA: 0x4F98478 Slot: 86
	protected virtual void InitBtnStateInfo() { }

	// RVA: 0x4F9853C Offset: 0x4F9853C VA: 0x4F9853C
	public void .ctor() { }

	// RVA: 0x4F9854C Offset: 0x4F9854C VA: 0x4F9854C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F98554 Offset: 0x4F98554 VA: 0x4F98554
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum CountryClickState // TypeDefIndex: 27819
{

	// Fields
	public int value__; // 0x0
	public const UILocationSettingBaseController.CountryClickState CanChoose = 0;
	public const UILocationSettingBaseController.CountryClickState AutoSelect = 1;
	public const UILocationSettingBaseController.CountryClickState HasNoCountry = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum ProvinceClickState // TypeDefIndex: 27820
{

	// Fields
	public int value__; // 0x0
	public const UILocationSettingBaseController.ProvinceClickState CanChoose = 0;
	public const UILocationSettingBaseController.ProvinceClickState AutoSelect = 1;
	public const UILocationSettingBaseController.ProvinceClickState NotChooseCountry = 2;
	public const UILocationSettingBaseController.ProvinceClickState HasNoProvince = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum CityClickState // TypeDefIndex: 27821
{

	// Fields
	public int value__; // 0x0
	public const UILocationSettingBaseController.CityClickState CanChoose = 0;
	public const UILocationSettingBaseController.CityClickState AutoSelect = 1;
	public const UILocationSettingBaseController.CityClickState NotChooseProvince = 2;
	public const UILocationSettingBaseController.CityClickState NotChooseCountry = 3;
	public const UILocationSettingBaseController.CityClickState HasNoCity = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 27822
{

	// Fields
	public UILocationSettingBaseController <>4__this; // 0x10
	public string key; // 0x18

	// Methods

	// RVA: 0x4F985E0 Offset: 0x4F985E0 VA: 0x4F985E0
	public void .ctor() { }

	// RVA: 0x4F985E8 Offset: 0x4F985E8 VA: 0x4F985E8
	internal void <SetConfirmBtnState>b__0() { }
}
