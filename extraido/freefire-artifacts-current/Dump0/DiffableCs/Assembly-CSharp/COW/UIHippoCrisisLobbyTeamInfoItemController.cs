// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyTeamInfoItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16957
{

	// Fields
	public static readonly uint WEAPONCNT; // 0x0
	public static readonly uint ARMORCNT; // 0x4
	public static readonly uint OTHERCNT; // 0x8
	private UIHippoCrisisLobbyTeamInfoItemView m_View; // 0xB0
	private uint m_Value; // 0xB8
	private List<UIHippoCrisisLobbyTeamEquipInfoController> m_EquipInfoItems; // 0xC0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xC8
	private GroupMemberInfo m_Member; // 0xD0

	// Methods

	// RVA: 0x201CB28 Offset: 0x201CB28 VA: 0x201CB28
	public static ResourceID GetResourceID() { }

	// RVA: 0x201CBD4 Offset: 0x201CBD4 VA: 0x201CBD4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x201D900 Offset: 0x201D900 VA: 0x201D900 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x201D964 Offset: 0x201D964 VA: 0x201D964
	public uint GetValue() { }

	// RVA: 0x201D9C4 Offset: 0x201D9C4 VA: 0x201D9C4
	public void SetViewData(GroupMemberInfo member) { }

	// RVA: 0x201DF44 Offset: 0x201DF44 VA: 0x201DF44
	public void RefreshSelfEquipView() { }

	// RVA: 0x201DE4C Offset: 0x201DE4C VA: 0x201DE4C
	private void RefreshMemberName() { }

	// RVA: 0x201E1AC Offset: 0x201E1AC VA: 0x201E1AC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x201E238 Offset: 0x201E238 VA: 0x201E238 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x201CE14 Offset: 0x201CE14 VA: 0x201CE14
	private void InitEmptyView() { }

	// RVA: 0x201E368 Offset: 0x201E368 VA: 0x201E368
	private int GetShowIndexBySlot(EHippoCrisisEquipmentSlot slot) { }

	// RVA: 0x201E3F0 Offset: 0x201E3F0 VA: 0x201E3F0
	public void .ctor() { }

	// RVA: 0x201E4A8 Offset: 0x201E4A8 VA: 0x201E4A8
	private static void .cctor() { }

	// RVA: 0x201E504 Offset: 0x201E504 VA: 0x201E504
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x201E50C Offset: 0x201E50C VA: 0x201E50C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 16956
{

	// Fields
	public UIHippoCrisisLobbyTeamEquipInfoController equipInfoItem; // 0x10

	// Methods

	// RVA: 0x201E1A4 Offset: 0x201E1A4 VA: 0x201E1A4
	public void .ctor() { }

	// RVA: 0x201E514 Offset: 0x201E514 VA: 0x201E514
	internal bool <SetViewData>b__0(HippoInventoryEquipItem item) { }
}
