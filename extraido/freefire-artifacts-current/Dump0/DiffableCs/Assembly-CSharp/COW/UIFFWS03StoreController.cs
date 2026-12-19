// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFFWS03StoreController : UIBigEventStoreBaseController, IUIModelDataChangeObserver // TypeDefIndex: 14921
{

	// Fields
	private UIFFWS03StoreView m_View; // 0x148
	private List<LimitedEventStore> m_StoreDataList; // 0x150
	private UIModelBigEvent m_ModelBigEvent; // 0x158
	private UIModelFFWS03 m_ModelFFWS03; // 0x160
	private UIFFWS03TopBtnController m_TopBtnCtrl; // 0x168
	private GameObject[] m_RedPointArray; // 0x170
	private UIFFWS03StoreController.ETabType m_StoreTabType; // 0x178

	// Methods

	// RVA: 0x17A5DBC Offset: 0x17A5DBC VA: 0x17A5DBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x17A5E68 Offset: 0x17A5E68 VA: 0x17A5E68 Slot: 78
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x17A5EC0 Offset: 0x17A5EC0 VA: 0x17A5EC0 Slot: 80
	public override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x17A5F18 Offset: 0x17A5F18 VA: 0x17A5F18 Slot: 83
	public override UIBigEventStoreItemBaseController GetStoreItemController() { }

	// RVA: 0x17A6004 Offset: 0x17A6004 VA: 0x17A6004 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17A685C Offset: 0x17A685C VA: 0x17A685C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17A68E0 Offset: 0x17A68E0 VA: 0x17A68E0
	private void RefreshView() { }

	// RVA: 0x17A7200 Offset: 0x17A7200 VA: 0x17A7200
	private void OnBtnSwitchRedPointClick() { }

	// RVA: 0x17A72DC Offset: 0x17A72DC VA: 0x17A72DC
	private void OnBtnRuleClick() { }

	// RVA: 0x17A6ED8 Offset: 0x17A6ED8 VA: 0x17A6ED8
	private void OnTopTabSelect(UIFFWS03StoreController.ETabType tabType, bool isForce = false) { }

	// RVA: 0x17A7440 Offset: 0x17A7440 VA: 0x17A7440 Slot: 84
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17A7790 Offset: 0x17A7790 VA: 0x17A7790 Slot: 85
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17A7844 Offset: 0x17A7844 VA: 0x17A7844
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17A784C Offset: 0x17A784C VA: 0x17A784C
	private void <OnUIInit>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x17A7858 Offset: 0x17A7858 VA: 0x17A7858
	private void <OnUIInit>b__12_1() { }

	[CompilerGenerated]
	// RVA: 0x17A7864 Offset: 0x17A7864 VA: 0x17A7864
	private void <RefreshView>b__14_0() { }

	// RVA: 0x17A789C Offset: 0x17A789C VA: 0x17A789C
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x17A78A4 Offset: 0x17A78A4 VA: 0x17A78A4
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }

	// RVA: 0x17A78AC Offset: 0x17A78AC VA: 0x17A78AC
	public UIBigEventStoreItemBaseController <>iFixBaseProxy_GetStoreItemController() { }

	// RVA: 0x17A78B4 Offset: 0x17A78B4 VA: 0x17A78B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17A78BC Offset: 0x17A78BC VA: 0x17A78BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETabType // TypeDefIndex: 14919
{

	// Fields
	public int value__; // 0x0
	public const UIFFWS03StoreController.ETabType None = 0;
	public const UIFFWS03StoreController.ETabType Store1 = 1;
	public const UIFFWS03StoreController.ETabType Store2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14920
{

	// Fields
	public static readonly UIFFWS03StoreController.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x17A78C4 Offset: 0x17A78C4 VA: 0x17A78C4
	private static void .cctor() { }

	// RVA: 0x17A7928 Offset: 0x17A7928 VA: 0x17A7928
	public void .ctor() { }

	// RVA: 0x17A7930 Offset: 0x17A7930 VA: 0x17A7930
	internal CommonRewardItemInfo <OnDataChanged>b__18_0(BaseItemInfo item) { }
}
