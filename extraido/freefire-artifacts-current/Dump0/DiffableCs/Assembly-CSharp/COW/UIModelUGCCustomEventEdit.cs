// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCCustomEventEdit : UIBaseModel, IUGCEditor<KDMOCHADNFE> // TypeDefIndex: 27352
{

	// Fields
	public const uint PropID_CurSelectEventChanged = 1;
	public const uint PropID_EventParamListChanged = 2;
	public const uint PropID_EventListChanged = 4;
	public KDMOCHADNFE CustomEventData; // 0x20
	internal UGCEditorManager UGCEditorManager; // 0x28
	private BHBCEDEGICE m_CurSelectEvent; // 0x30
	private KDMOCHADNFE m_OldCopy; // 0x38
	private Dictionary<int, List<BHBCEDEGICE>> m_ExternalEventItems; // 0x40

	// Properties
	public BHBCEDEGICE CurSelectEvent { get; set; }

	// Methods

	// RVA: 0x4D8BF1C Offset: 0x4D8BF1C VA: 0x4D8BF1C
	public BHBCEDEGICE get_CurSelectEvent() { }

	// RVA: 0x4D8BF74 Offset: 0x4D8BF74 VA: 0x4D8BF74
	public void set_CurSelectEvent(BHBCEDEGICE value) { }

	// RVA: 0x4D8C058 Offset: 0x4D8C058 VA: 0x4D8C058 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D8C0B8 Offset: 0x4D8C0B8 VA: 0x4D8C0B8
	public void SetSomethingToSave() { }

	// RVA: 0x4D8C18C Offset: 0x4D8C18C VA: 0x4D8C18C
	public BHBCEDEGICE GetEventItemById(string id) { }

	// RVA: 0x4D8C2A4 Offset: 0x4D8C2A4 VA: 0x4D8C2A4
	public BHBCEDEGICE CreateCustomEvent() { }

	// RVA: 0x4D8C658 Offset: 0x4D8C658 VA: 0x4D8C658
	public BHBCEDEGICE CreateCustomEventCopy(BHBCEDEGICE origin) { }

	// RVA: 0x4D8CB2C Offset: 0x4D8CB2C VA: 0x4D8CB2C
	public void RemoveCustomEvent(BHBCEDEGICE eventItem) { }

	// RVA: 0x4D8CCAC Offset: 0x4D8CCAC VA: 0x4D8CCAC
	public List<string> GetDuplicatedNameEventItemUid() { }

	// RVA: 0x4D8D038 Offset: 0x4D8D038 VA: 0x4D8D038
	public int CalculateCustomEventBlockCount(BlockEditGraphs blockGraphs) { }

	// RVA: 0x4D8D19C Offset: 0x4D8D19C VA: 0x4D8D19C
	public LELBPAGNCNN CreateEventParam(BHBCEDEGICE eventItem) { }

	// RVA: 0x4D8D570 Offset: 0x4D8D570 VA: 0x4D8D570 Slot: 14
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCUserCustomEventData>.LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x4D8D7D8 Offset: 0x4D8D7D8 VA: 0x4D8D7D8
	private static void MigrateDeprecatedParamTypes(KDMOCHADNFE data) { }

	// RVA: 0x4D8DF44 Offset: 0x4D8DF44 VA: 0x4D8DF44 Slot: 15
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCUserCustomEventData>.UnloadProject() { }

	// RVA: 0x4D8DFBC Offset: 0x4D8DFBC VA: 0x4D8DFBC Slot: 16
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCUserCustomEventData>.Export(out byte[] projectDataBytes, out KDMOCHADNFE runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x4D8E098 Offset: 0x4D8E098 VA: 0x4D8E098 Slot: 17
	private bool COW.Gameplay.UGC.IUGCEditor<message.UGCUserCustomEventData>.CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x4D8C8F4 Offset: 0x4D8C8F4 VA: 0x4D8C8F4
	private BHBCEDEGICE CopyEventItem(BHBCEDEGICE eventItem) { }

	// RVA: 0x4D8E100 Offset: 0x4D8E100 VA: 0x4D8E100
	private LELBPAGNCNN CopyEventItemParam(LELBPAGNCNN param) { }

	// RVA: 0x4D8E1D0 Offset: 0x4D8E1D0 VA: 0x4D8E1D0
	public void CreateOldCopy() { }

	// RVA: 0x4D8E390 Offset: 0x4D8E390 VA: 0x4D8E390
	public bool IsInOldCopy(string eventUid) { }

	// RVA: 0x4D8E488 Offset: 0x4D8E488 VA: 0x4D8E488
	public List<string> GetDirtyEventItemsUid() { }

	// RVA: 0x4D8E6CC Offset: 0x4D8E6CC VA: 0x4D8E6CC
	private bool Equals(BHBCEDEGICE item1, BHBCEDEGICE item2) { }

	// RVA: 0x4D8D988 Offset: 0x4D8D988 VA: 0x4D8D988
	public void ClearExternalEventItem() { }

	// RVA: 0x4D8DD60 Offset: 0x4D8DD60 VA: 0x4D8DD60
	public void AddExternalEventItem(EUGCUserCustomEventSource source, BHBCEDEGICE eventItem) { }

	// RVA: 0x4D8E8A0 Offset: 0x4D8E8A0 VA: 0x4D8E8A0
	public List<BHBCEDEGICE> GetExternalEventItems(EUGCUserCustomEventSource source) { }

	// RVA: 0x4D8E9BC Offset: 0x4D8E9BC VA: 0x4D8E9BC
	public BHBCEDEGICE GetExternalEventItem(EUGCUserCustomEventSource source, string eventId) { }

	// RVA: 0x4D8DA10 Offset: 0x4D8DA10 VA: 0x4D8DA10
	public BHBCEDEGICE ConvertECAEventDefine(ECAEventDefine ecaEvent) { }

	// RVA: 0x4D8EC50 Offset: 0x4D8EC50 VA: 0x4D8EC50
	public void .ctor() { }
}
