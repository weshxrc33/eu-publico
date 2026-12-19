// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisEquipmentController : UIBaseController // TypeDefIndex: 21478
{

	// Fields
	private UIHudHippoCrisiMainWeaponController m_UIMainWeapon1; // 0xB0
	private UIHudHippoCrisiMainWeaponController m_UIMainWeapon2; // 0xB8
	private UIHudHippoCrisisSmallWeaponController m_SecondaryWeapon; // 0xC0
	private UIHudHippoCrisisSmallWeaponController m_MeleeWeapon; // 0xC8
	private UIHudHippoCrisisEquipmentItemController m_Backpack; // 0xD0
	private UIHudHippoCrisisEquipmentItemController m_SkillChip; // 0xD8
	private UIHudHippoCrisisEquipmentItemController m_Helmet; // 0xE0
	private UIHudHippoCrisisEquipmentItemController m_BodyArmor; // 0xE8
	private UIHudHippoCrisisEquipmentView m_View; // 0xF0
	private UIModelHippoCrisis m_modelHippoCrisis; // 0xF8
	private List<uint> m_ConditionList; // 0x100
	private IHippoCrisisEquipmentBackpackData m_Data; // 0x108
	private bool IsOpenFromPrestart; // 0x110

	// Methods

	// RVA: 0x35BEF88 Offset: 0x35BEF88 VA: 0x35BEF88
	public static ResourceID GetResourceID() { }

	// RVA: 0x35BF034 Offset: 0x35BF034 VA: 0x35BF034 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35BF550 Offset: 0x35BF550 VA: 0x35BF550
	private void RefreshTitle() { }

	// RVA: 0x35BF73C Offset: 0x35BF73C VA: 0x35BF73C
	private void RefreshBottom() { }

	// RVA: 0x35BDB00 Offset: 0x35BDB00 VA: 0x35BDB00
	public void SetData(IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x35BD3C8 Offset: 0x35BD3C8 VA: 0x35BD3C8
	public void OnDragStart(IHippoCrisisBackPackItemUIData dragData) { }

	// RVA: 0x35C15A8 Offset: 0x35C15A8 VA: 0x35C15A8
	private void OnDragStart_Attach(IHippoCrisisBackPackItemUIData dragData) { }

	// RVA: 0x35C0068 Offset: 0x35C0068 VA: 0x35C0068
	private void OpenChildUI() { }

	// RVA: 0x35C1A84 Offset: 0x35C1A84 VA: 0x35C1A84
	public UIWidget GetDragWidgetBySlot(EHippoCrisisDragWidgetType slot) { }

	// RVA: 0x35BDDE8 Offset: 0x35BDDE8 VA: 0x35BDDE8
	public void RefreshData(IHippoCrisisEquipmentBackpackData data) { }

	// RVA: 0x35C1FD8 Offset: 0x35C1FD8 VA: 0x35C1FD8
	private void OnRepairClick() { }

	// RVA: 0x35BDCE0 Offset: 0x35BDCE0 VA: 0x35BDCE0
	public void SetOpenFromPrestart() { }

	// RVA: 0x35C1D34 Offset: 0x35C1D34 VA: 0x35C1D34
	private void RefreshEmptyWarning() { }

	// RVA: 0x35C24E8 Offset: 0x35C24E8 VA: 0x35C24E8
	private void OnClickCostItem() { }

	// RVA: 0x35C13CC Offset: 0x35C13CC VA: 0x35C13CC
	private void RefreshTotalValueLimit() { }

	// RVA: 0x35C25AC Offset: 0x35C25AC VA: 0x35C25AC
	private void OnValueTipsClick() { }

	// RVA: 0x35C26C4 Offset: 0x35C26C4 VA: 0x35C26C4
	private void OnMissionTokenChanged() { }

	// RVA: 0x35C2724 Offset: 0x35C2724 VA: 0x35C2724
	private void OnPreStartConditionGoto(uint conditionType) { }

	// RVA: 0x35BE600 Offset: 0x35BE600 VA: 0x35BE600
	public void SetGuideMaskState(bool show) { }

	// RVA: 0x35C2954 Offset: 0x35C2954 VA: 0x35C2954
	public void .ctor() { }

	// RVA: 0x35C2A0C Offset: 0x35C2A0C VA: 0x35C2A0C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21477
{

	// Fields
	public static readonly UIHudHippoCrisisEquipmentController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__16_0; // 0x8

	// Methods

	// RVA: 0x35C2A14 Offset: 0x35C2A14 VA: 0x35C2A14
	private static void .cctor() { }

	// RVA: 0x35C2A78 Offset: 0x35C2A78 VA: 0x35C2A78
	public void .ctor() { }

	// RVA: 0x35C2A80 Offset: 0x35C2A80 VA: 0x35C2A80
	internal bool <RefreshBottom>b__16_0(uint x) { }
}
