// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudVehicleLevelStatsController : UIBaseController // TypeDefIndex: 22255
{

	// Fields
	private UIHudVehicleLevelStatsView m_View; // 0xB0
	private List<CSVBaseData> m_Datas; // 0xB8
	private Dictionary<uint, UIWidget> m_AlphaNodes; // 0xC0
	private Dictionary<uint, GameObject> m_FilledNodes; // 0xC8
	private Dictionary<uint, UILabel> m_LevelDescNodes; // 0xD0
	private const uint MaxLevel = 4;
	private UIClickMask m_ClickMask; // 0xD8

	// Methods

	// RVA: 0x39DE354 Offset: 0x39DE354 VA: 0x39DE354
	public static ResourceID GetResourceID() { }

	// RVA: 0x39DE400 Offset: 0x39DE400 VA: 0x39DE400 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39DE8F0 Offset: 0x39DE8F0 VA: 0x39DE8F0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39DE6C8 Offset: 0x39DE6C8 VA: 0x39DE6C8
	private void BindView() { }

	// RVA: 0x39DE970 Offset: 0x39DE970 VA: 0x39DE970
	public void SetView(uint routeID, uint level, bool showAnim) { }

	// RVA: 0x39DEF7C Offset: 0x39DEF7C VA: 0x39DEF7C
	private VehicleLevelDescribe GetData(uint routeID) { }

	// RVA: 0x39DF168 Offset: 0x39DF168 VA: 0x39DF168
	private string GetLevelDesc(uint routeID, uint level) { }

	// RVA: 0x39DF330 Offset: 0x39DF330 VA: 0x39DF330
	private void SwitchTips(bool show) { }

	// RVA: 0x39DF484 Offset: 0x39DF484 VA: 0x39DF484
	private void OnVehicleIconClick() { }

	// RVA: 0x39DF4E8 Offset: 0x39DF4E8 VA: 0x39DF4E8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39DF648 Offset: 0x39DF648 VA: 0x39DF648
	private void <SwitchTips>b__14_0() { }

	// RVA: 0x39DF650 Offset: 0x39DF650 VA: 0x39DF650
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39DF658 Offset: 0x39DF658 VA: 0x39DF658
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
