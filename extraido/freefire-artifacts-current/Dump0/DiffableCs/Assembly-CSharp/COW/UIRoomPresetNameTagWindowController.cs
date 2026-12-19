// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomPresetNameTagWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23358
{

	// Fields
	private UIRoomPresetNameTagWindowView m_View; // 0xF0
	private Vector3 m_TagInputPosition; // 0xF8
	private int m_TagInputWidth; // 0x104
	private float m_TagInputRight; // 0x108
	private float m_TagInputLeftPadding; // 0x10C
	private BoxCollider m_TagInputCollider; // 0x110
	private UIModelRoomPreset m_PresetModel; // 0x118
	private bool m_RefreshingName; // 0x120
	private RoomPresetEditSession m_Session; // 0x128
	private bool m_IsCreateMode; // 0x130
	private bool m_IsSharedDraft; // 0x131
	private Action<RoomPresetRecord> m_OnComplete; // 0x138
	private bool m_Waiting; // 0x140
	private bool m_Closed; // 0x141
	private UIRoomRuleTagSelectedItemController m_EditingTagController; // 0x148
	private int m_EditingTagIndex; // 0x150
	private string m_EditingTagOriginalText; // 0x158
	private ERoomPresetTagColor m_EditingTagColor; // 0x160
	private bool m_TagSubmitPending; // 0x164
	private bool m_CheckingTag; // 0x165
	private Action m_AfterTagCheck; // 0x168
	private readonly List<UIRoomRuleTagSelectedItemController> m_SelectedTagControllers; // 0x170
	private readonly List<UIRoomRuleTagItemController> m_RecommendTagControllers; // 0x178

	// Methods

	// RVA: 0x3F37374 Offset: 0x3F37374 VA: 0x3F37374
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F37428 Offset: 0x3F37428 VA: 0x3F37428 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F37AA0 Offset: 0x3F37AA0 VA: 0x3F37AA0
	public void Setup(RoomPresetEditSession session, bool isCreate, Action<RoomPresetRecord> onComplete, bool isSharedDraft = false) { }

	// RVA: 0x3F37B68 Offset: 0x3F37B68 VA: 0x3F37B68
	private void RefreshAll() { }

	// RVA: 0x3F37CF4 Offset: 0x3F37CF4 VA: 0x3F37CF4
	private void RefreshNameCount() { }

	// RVA: 0x3F37E18 Offset: 0x3F37E18 VA: 0x3F37E18
	private void RefreshSelectedTags() { }

	// RVA: 0x3F38818 Offset: 0x3F38818 VA: 0x3F38818
	private void RefreshRecommendations() { }

	// RVA: 0x3F38ED0 Offset: 0x3F38ED0 VA: 0x3F38ED0
	private void ClearErrors() { }

	// RVA: 0x3F38F90 Offset: 0x3F38F90 VA: 0x3F38F90
	private void SetWaiting(bool waiting) { }

	// RVA: 0x3F393D8 Offset: 0x3F393D8 VA: 0x3F393D8
	private void OnNameChanged() { }

	// RVA: 0x3F3957C Offset: 0x3F3957C VA: 0x3F3957C
	private void LateUpdate() { }

	// RVA: 0x3F398D0 Offset: 0x3F398D0 VA: 0x3F398D0
	private void OnTagInputFocus() { }

	// RVA: 0x3F39F34 Offset: 0x3F39F34 VA: 0x3F39F34
	private void OnEditTag(int index) { }

	// RVA: 0x3F3A290 Offset: 0x3F3A290 VA: 0x3F3A290
	private void OnEditingTagSubmit() { }

	// RVA: 0x3F3A2EC Offset: 0x3F3A2EC VA: 0x3F3A2EC
	private void OnEditingTagChanged() { }

	// RVA: 0x3F3A390 Offset: 0x3F3A390 VA: 0x3F3A390
	private void OnCancelNewTag() { }

	// RVA: 0x3F395F8 Offset: 0x3F395F8 VA: 0x3F395F8
	private void CompleteEditingTag(Action onComplete) { }

	// RVA: 0x3F3A5B8 Offset: 0x3F3A5B8 VA: 0x3F3A5B8
	private bool TryApplyTag(string text, ERoomPresetTagColor color, int editingIndex = -1, bool isSystemTag = false) { }

	// RVA: 0x3F3A9FC Offset: 0x3F3A9FC VA: 0x3F3A9FC
	private void OnRemoveTag(int index) { }

	// RVA: 0x3F3ACA8 Offset: 0x3F3ACA8 VA: 0x3F3ACA8
	private void OnRecommendTagClicked(RoomTagRecommendationHelper.RecommendedTag rec) { }

	// RVA: 0x3F3AF2C Offset: 0x3F3AF2C VA: 0x3F3AF2C
	private void OnBtnClose() { }

	// RVA: 0x3F3B290 Offset: 0x3F3B290 VA: 0x3F3B290
	private void OnBtnCancel() { }

	// RVA: 0x3F3B2F0 Offset: 0x3F3B2F0 VA: 0x3F3B2F0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x3F3B358 Offset: 0x3F3B358 VA: 0x3F3B358
	private void OnBtnConfirm() { }

	// RVA: 0x3F3B70C Offset: 0x3F3B70C VA: 0x3F3B70C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F3B884 Offset: 0x3F3B884 VA: 0x3F3B884 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propId, object[] param) { }

	// RVA: 0x3F3B968 Offset: 0x3F3B968 VA: 0x3F3B968 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F3B9D0 Offset: 0x3F3B9D0 VA: 0x3F3B9D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3F3BAB8 Offset: 0x3F3BAB8 VA: 0x3F3BAB8
	private void <OnBtnConfirm>b__46_0(RoomPresetRecord saved) { }

	// RVA: 0x3F3BB1C Offset: 0x3F3BB1C VA: 0x3F3BB1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F3BB24 Offset: 0x3F3BB24 VA: 0x3F3BB24
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x3F3BB2C Offset: 0x3F3BB2C VA: 0x3F3BB2C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 23352
{

	// Fields
	public int index; // 0x10
	public UIRoomPresetNameTagWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x3F391E4 Offset: 0x3F391E4 VA: 0x3F391E4
	public void .ctor() { }

	// RVA: 0x3F3BB34 Offset: 0x3F3BB34 VA: 0x3F3BB34
	internal void <RefreshSelectedTags>b__0() { }

	// RVA: 0x3F3BB54 Offset: 0x3F3BB54 VA: 0x3F3BB54
	internal void <RefreshSelectedTags>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 23353
{

	// Fields
	public RoomTagRecommendationHelper.RecommendedTag rec; // 0x10
	public UIRoomPresetNameTagWindowController <>4__this; // 0x18

	// Methods

	// RVA: 0x3F39318 Offset: 0x3F39318 VA: 0x3F39318
	public void .ctor() { }

	// RVA: 0x3F3BB74 Offset: 0x3F3BB74 VA: 0x3F3BB74
	internal void <RefreshRecommendations>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 23354
{

	// Fields
	public UIRoomPresetNameTagWindowController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x3F3A288 Offset: 0x3F3A288 VA: 0x3F3A288
	public void .ctor() { }

	// RVA: 0x3F3BB94 Offset: 0x3F3BB94 VA: 0x3F3BB94
	internal void <OnEditTag>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 23355
{

	// Fields
	public UIRoomPresetNameTagWindowController <>4__this; // 0x10
	public int index; // 0x18
	public UIRoomRuleTagSelectedItemController ctrl; // 0x20
	public string text; // 0x28
	public ERoomPresetTagColor color; // 0x30

	// Methods

	// RVA: 0x3F3A550 Offset: 0x3F3A550 VA: 0x3F3A550
	public void .ctor() { }

	// RVA: 0x3F3BBB4 Offset: 0x3F3BBB4 VA: 0x3F3BBB4
	internal void <CompleteEditingTag>b__0(bool valid) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 23356
{

	// Fields
	public UIRoomPresetNameTagWindowController <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x3F3ACA0 Offset: 0x3F3ACA0 VA: 0x3F3ACA0
	public void .ctor() { }

	// RVA: 0x3F3BEB4 Offset: 0x3F3BEB4 VA: 0x3F3BEB4
	internal void <OnRemoveTag>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 23357
{

	// Fields
	public UIRoomPresetNameTagWindowController <>4__this; // 0x10
	public RoomTagRecommendationHelper.RecommendedTag rec; // 0x18

	// Methods

	// RVA: 0x3F3AF24 Offset: 0x3F3AF24 VA: 0x3F3AF24
	public void .ctor() { }

	// RVA: 0x3F3BED4 Offset: 0x3F3BED4 VA: 0x3F3BED4
	internal void <OnRecommendTagClicked>b__0() { }
}
