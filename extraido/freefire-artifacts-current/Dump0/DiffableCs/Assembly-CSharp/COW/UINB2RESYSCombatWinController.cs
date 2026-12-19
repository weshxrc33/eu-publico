// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSCombatWinController : UIBaseController // TypeDefIndex: 15066
{

	// Fields
	private UINB2RESYSCombatWinView m_View; // 0xB0
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0xB8
	private UIModelBigEvent m_ModelBigEvent; // 0xC0
	private UINB2RESYSSpine.RoleSpineHelper m_WinSpine; // 0xC8
	public Action OnRoleTalkBtnClick; // 0xD0
	public Action OnShareBtnClick; // 0xD8
	public Action OnReplayBtnClick; // 0xE0

	// Methods

	// RVA: 0x183E89C Offset: 0x183E89C VA: 0x183E89C
	public static ResourceID GetResourceID() { }

	// RVA: 0x183E948 Offset: 0x183E948 VA: 0x183E948 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x183ED24 Offset: 0x183ED24 VA: 0x183ED24 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1837B10 Offset: 0x1837B10 VA: 0x1837B10
	public void RefreshOnShare(bool isShare) { }

	// RVA: 0x1836144 Offset: 0x1836144 VA: 0x1836144
	public void SetSpinePanelDepth(int depth) { }

	// RVA: 0x18361B8 Offset: 0x18361B8 VA: 0x18361B8
	public void RefreshView(UIModelNB2RESYS.CombatResult combatData, UINB2RESYSCombatWinController.EShowMode showMode = 0) { }

	// RVA: 0x183EDBC Offset: 0x183EDBC VA: 0x183EDBC
	private void RestartInAnim() { }

	// RVA: 0x183F1C4 Offset: 0x183F1C4 VA: 0x183F1C4
	private void OnRoleTalkBtn() { }

	// RVA: 0x183F238 Offset: 0x183F238 VA: 0x183F238
	private void OnShareBtn() { }

	// RVA: 0x183F2AC Offset: 0x183F2AC VA: 0x183F2AC
	private void OnReplayBtn() { }

	// RVA: 0x183EF1C Offset: 0x183EF1C VA: 0x183EF1C
	private void LoadWinSpine(UIModelNB2RESYS.CombatResult combatData, UINB2RESYSCombatWinController.EShowMode showMode) { }

	// RVA: 0x183F424 Offset: 0x183F424 VA: 0x183F424
	private void ForceSyncWinSpineAlpha() { }

	// RVA: 0x183F320 Offset: 0x183F320 VA: 0x183F320
	private Transform GetWinSpineTrans(UIModelNB2RESYS.CombatResult combatData) { }

	// RVA: 0x183F548 Offset: 0x183F548 VA: 0x183F548
	public void .ctor() { }

	// RVA: 0x183F5D0 Offset: 0x183F5D0 VA: 0x183F5D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x183F5D8 Offset: 0x183F5D8 VA: 0x183F5D8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShowMode // TypeDefIndex: 15065
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSCombatWinController.EShowMode Normal = 0;
	public const UINB2RESYSCombatWinController.EShowMode Egg = 1;
}
