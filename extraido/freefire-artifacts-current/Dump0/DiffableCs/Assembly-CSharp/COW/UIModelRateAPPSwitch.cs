// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRateAPPSwitch : UIBaseModel // TypeDefIndex: 26891
{

	// Fields
	private const string SHOW_RATEAPP_POPUP_DAYOFYEAR_KEY = "SHOW_RATEAPP_POPUP_DAYOFYEAR";
	private bool m_Ready; // 0x1C
	private uint m_Cooldown; // 0x20
	private List<UIModelRateAPPSwitch.ModeRankRequirement> m_Requirements; // 0x28
	public bool IOSOpen; // 0x30
	public bool GPOpen; // 0x31
	public bool HuaweiOpen; // 0x32
	public bool ThirdPartyOpen; // 0x33

	// Methods

	// RVA: 0x4C2AE20 Offset: 0x4C2AE20 VA: 0x4C2AE20
	public void ProcessRateAppSwitch(CSGetRateAppSwitchRes data) { }

	// RVA: 0x4C2B1AC Offset: 0x4C2B1AC VA: 0x4C2B1AC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C2B27C Offset: 0x4C2B27C VA: 0x4C2B27C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C2B2DC Offset: 0x4C2B2DC VA: 0x4C2B2DC
	private bool CanRateApp() { }

	// RVA: 0x4C2B334 Offset: 0x4C2B334 VA: 0x4C2B334
	private int GetPopupDayOfYear() { }

	// RVA: 0x4C2B3E4 Offset: 0x4C2B3E4 VA: 0x4C2B3E4
	private bool IsPopupCooldownFinished() { }

	// RVA: 0x4C2B5B8 Offset: 0x4C2B5B8 VA: 0x4C2B5B8
	public void SetPopupDayOfYear() { }

	// RVA: 0x4C2B6E8 Offset: 0x4C2B6E8 VA: 0x4C2B6E8
	public bool IsRateAppAvailable(MatchStats matchStats) { }

	// RVA: 0x4C2BB68 Offset: 0x4C2BB68 VA: 0x4C2BB68
	public void .ctor() { }

	// RVA: 0x4C2BB70 Offset: 0x4C2BB70 VA: 0x4C2BB70
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ModeRankRequirement // TypeDefIndex: 26890
{

	// Fields
	private uint m_Mode; // 0x10
	private uint m_Rank; // 0x14

	// Methods

	// RVA: 0x4C2B0AC Offset: 0x4C2B0AC VA: 0x4C2B0AC
	public void .ctor(uint mode, uint rank) { }

	// RVA: 0x4C2BA74 Offset: 0x4C2BA74 VA: 0x4C2BA74
	public bool IsRequirementMeet(uint mode, uint rank) { }
}
