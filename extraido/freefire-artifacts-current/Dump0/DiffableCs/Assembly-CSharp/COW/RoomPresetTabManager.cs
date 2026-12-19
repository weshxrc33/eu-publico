// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomPresetTabManager // TypeDefIndex: 18482
{

	// Fields
	private UIModelRoomPreset m_PresetModel; // 0x10
	private UIModelCustomRoom m_CustomRoomModel; // 0x18
	private RoomPresetEditSession m_EditSession; // 0x20
	private readonly List<UIRoomPresetTabItemController> m_TabControllers; // 0x28
	private readonly List<UIRoomRuleTagPreviewItemController> m_TagControllers; // 0x30
	private ulong m_SelectedPresetId; // 0x38
	private bool m_SelectedIsSystem; // 0x40
	private DropListConfigInfo m_SelectedSystemDrop; // 0x48
	private RoomPresetRecord m_CurrentRoomPreset; // 0x50
	private bool m_IsRoomMaster; // 0x58
	private Action m_OnSelectionChanged; // 0x60
	private Action<RoomPresetRecord> m_OnRenameRequested; // 0x68
	private Action<RoomPresetRecord> m_OnDeleteRequested; // 0x70
	public Func<Action, bool> ConfirmSelectionChange; // 0x78

	// Properties
	public ulong SelectedPresetId { get; }
	public bool SelectedIsSystem { get; }
	public RoomPresetEditSession EditSession { get; }

	// Methods

	// RVA: 0x2795B40 Offset: 0x2795B40 VA: 0x2795B40
	public ulong get_SelectedPresetId() { }

	// RVA: 0x2795B98 Offset: 0x2795B98 VA: 0x2795B98
	public bool get_SelectedIsSystem() { }

	// RVA: 0x2795BF0 Offset: 0x2795BF0 VA: 0x2795BF0
	public RoomPresetEditSession get_EditSession() { }

	// RVA: 0x2795C48 Offset: 0x2795C48 VA: 0x2795C48
	public void Init(UIModelRoomPreset presetModel, UIModelCustomRoom customRoomModel, bool isRoomMaster, Action onSelectionChanged, Action<RoomPresetRecord> onRenameRequested, Action<RoomPresetRecord> onDeleteRequested) { }

	// RVA: 0x2795DA4 Offset: 0x2795DA4 VA: 0x2795DA4
	public void RefreshCustomPresetTabs(Transform tabParent, UIBaseController hostController, uint gameMode, bool showOwnPresets) { }

	// RVA: 0x2796A9C Offset: 0x2796A9C VA: 0x2796A9C
	public void RefreshCurrentRoomPreset(RoomPresetRecord record, DropListConfigInfo drop) { }

	// RVA: 0x2796E54 Offset: 0x2796E54 VA: 0x2796E54
	public int RefreshPresetTags(Transform tagParent, UIBaseController hostController) { }

	// RVA: 0x2796D84 Offset: 0x2796D84 VA: 0x2796D84
	public void SelectSystemPreset(DropListConfigInfo dropInfo) { }

	// RVA: 0x27975B8 Offset: 0x27975B8 VA: 0x27975B8
	public void SelectCustomPreset(ulong presetId) { }

	// RVA: 0x2797684 Offset: 0x2797684 VA: 0x2797684
	public string GetFriendUsageSummary(uint systemPresetId) { }

	// RVA: 0x2797880 Offset: 0x2797880 VA: 0x2797880
	public RoomPresetFriendUsageInfo GetFriendUsageInfo(uint systemPresetId) { }

	// RVA: 0x27967B0 Offset: 0x27967B0 VA: 0x27967B0
	private UIRoomPresetTabItemController GetOrCreateTab(int index, Transform parent, UIBaseController host) { }

	// RVA: 0x2797544 Offset: 0x2797544 VA: 0x2797544
	public DropListConfigInfo GetSelectedSystemDrop() { }

	// RVA: 0x27978F8 Offset: 0x27978F8 VA: 0x27978F8
	private void OnTabSelected(UIRoomPresetTabItemController tab) { }

	// RVA: 0x2797AA4 Offset: 0x2797AA4 VA: 0x2797AA4
	private void ApplyTabSelection(UIRoomPresetTabItemController tab) { }

	// RVA: 0x2797D14 Offset: 0x2797D14 VA: 0x2797D14
	private void OnTabRename(UIRoomPresetTabItemController tab) { }

	// RVA: 0x2797E28 Offset: 0x2797E28 VA: 0x2797E28
	private void OnTabDelete(UIRoomPresetTabItemController tab) { }

	// RVA: 0x2797F3C Offset: 0x2797F3C VA: 0x2797F3C
	public void Clear() { }

	// RVA: 0x279803C Offset: 0x279803C VA: 0x279803C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 18481
{

	// Fields
	public RoomPresetTabManager <>4__this; // 0x10
	public UIRoomPresetTabItemController tab; // 0x18

	// Methods

	// RVA: 0x27B2218 Offset: 0x27B2218 VA: 0x27B2218
	public void .ctor() { }

	// RVA: 0x27B2220 Offset: 0x27B2220 VA: 0x27B2220
	internal void <OnTabSelected>b__0() { }
}
