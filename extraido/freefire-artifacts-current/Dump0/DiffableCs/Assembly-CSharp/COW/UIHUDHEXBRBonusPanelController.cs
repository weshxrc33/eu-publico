// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRBonusPanelController : UIBaseController // TypeDefIndex: 16903
{

	// Fields
	private UIHUDHEXBRBonusPanelView m_View; // 0xB0
	private List<UIHUDHEXBRBonusBuildItemController> m_BuildItemCtrls; // 0xB8
	private List<UIHUDHEXBRBonusEffectRowController> m_EffectRowCtrls; // 0xC0
	private List<UIHUDHEXBRBonusPanelController.EffectRowData> m_EffectRowDatas; // 0xC8
	private const int BuildSlotCount = 5;
	private const int DefaultCloseMaskSize = 2000;
	private const string DmgAddValueKey = "T_55_PD_HEXBR_DMG_ABS";
	private const string DmgAddPctKey = "T_55_PD_HEXBR_DMG_PCT";
	private const string HpAddValueKey = "T_55_PD_HEXBR_HP_ABS";
	private const string HpAddPctKey = "T_55_PD_HEXBR_HP_PCT";

	// Methods

	// RVA: 0x1F9BC78 Offset: 0x1F9BC78 VA: 0x1F9BC78
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F9BD2C Offset: 0x1F9BD2C VA: 0x1F9BD2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F9C340 Offset: 0x1F9C340 VA: 0x1F9C340 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F9C988 Offset: 0x1F9C988 VA: 0x1F9C988
	public void SetViewData() { }

	// RVA: 0x1F9C9E0 Offset: 0x1F9C9E0 VA: 0x1F9C9E0
	private Player GetBuildOwnerPlayer() { }

	// RVA: 0x1F9CB14 Offset: 0x1F9CB14 VA: 0x1F9CB14
	private bool IsReadOnlyDeathObserverState() { }

	// RVA: 0x1F9CC38 Offset: 0x1F9CC38 VA: 0x1F9CC38
	private Player GetDeathObserverTargetPlayer() { }

	// RVA: 0x1F9C184 Offset: 0x1F9C184 VA: 0x1F9C184
	private void ResizeCloseMask() { }

	// RVA: 0x1F9CD3C Offset: 0x1F9CD3C VA: 0x1F9CD3C
	private int GetCloseMaskSize() { }

	// RVA: 0x1F9CF70 Offset: 0x1F9CF70 VA: 0x1F9CF70
	private void HidePanelForHiddenState() { }

	// RVA: 0x1F9C3B4 Offset: 0x1F9C3B4 VA: 0x1F9C3B4
	private void RefreshView() { }

	// RVA: 0x1F9DB28 Offset: 0x1F9DB28 VA: 0x1F9DB28
	private void RefreshEffectList(int hpAddValue, int hpAddPct, int dmgAddValue, int dmgAddPct) { }

	// RVA: 0x1F9DE90 Offset: 0x1F9DE90 VA: 0x1F9DE90
	private void AppendEffectRow(string locKey, int value, bool isPercent) { }

	// RVA: 0x1F9E0B8 Offset: 0x1F9E0B8 VA: 0x1F9E0B8
	private void EnsureEffectRowControllers(int count) { }

	// RVA: 0x1F9D884 Offset: 0x1F9D884 VA: 0x1F9D884
	private void EnsureBuildItemControllers(int count) { }

	// RVA: 0x1F9D038 Offset: 0x1F9D038 VA: 0x1F9D038
	private ushort GetMaxSelectedLevel(Dictionary<byte, uint> selectedBuilds) { }

	// RVA: 0x1F9D1FC Offset: 0x1F9D1FC VA: 0x1F9D1FC
	private List<UIHUDHEXBRBonusPanelController.HexBRBuildSlotData> BuildCardSlots(Dictionary<byte, uint> selectedAttributes) { }

	// RVA: 0x1F9E35C Offset: 0x1F9E35C VA: 0x1F9E35C
	private void OnBtnCloseClick() { }

	// RVA: 0x1F9E3D0 Offset: 0x1F9E3D0 VA: 0x1F9E3D0
	private void OnBtnCloseMask() { }

	// RVA: 0x1F9E444 Offset: 0x1F9E444 VA: 0x1F9E444
	private void OnPendingAttributeUpdate() { }

	// RVA: 0x1F9E4A4 Offset: 0x1F9E4A4 VA: 0x1F9E4A4
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x1F9E50C Offset: 0x1F9E50C VA: 0x1F9E50C
	public void .ctor() { }

	// RVA: 0x1F9E594 Offset: 0x1F9E594 VA: 0x1F9E594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F9E59C Offset: 0x1F9E59C VA: 0x1F9E59C
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HexBRBuildSlotData // TypeDefIndex: 16901
{

	// Fields
	public IHexBuildCardInfo Data; // 0x10
	public bool Visible; // 0x18

	// Methods

	// RVA: 0x1F9E5A4 Offset: 0x1F9E5A4 VA: 0x1F9E5A4
	public void .ctor(IHexBuildCardInfo data, bool visible) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EffectRowData // TypeDefIndex: 16902
{

	// Fields
	public string Name; // 0x10
	public string Value; // 0x18

	// Methods

	// RVA: 0x1F9E5EC Offset: 0x1F9E5EC VA: 0x1F9E5EC
	public void .ctor(string name, string value) { }
}
