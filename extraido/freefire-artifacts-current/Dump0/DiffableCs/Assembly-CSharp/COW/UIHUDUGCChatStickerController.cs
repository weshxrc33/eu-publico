// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGCChatStickerController : UIBaseController // TypeDefIndex: 19523
{

	// Fields
	private UIHUDUGCChatStickerView m_View; // 0xB0
	private UIModelChat m_ModelChat; // 0xB8
	private GameObject m_LockMask; // 0xC0
	private readonly List<StickerSpriteView> m_StickerSpriteViewList; // 0xC8
	private readonly List<StickerTabView> m_StickerTabViewList; // 0xD0
	private readonly List<UGCChatStickerTabData> m_CustomStickerTabList; // 0xD8
	private readonly List<UGCChatStickerTabData> m_CurrentStickerTabList; // 0xE0
	private readonly HashSet<uint> m_LockedDefaultStickerTabIDs; // 0xE8
	private bool m_ShowDefaultUnlockedStickerTabs; // 0xF0
	private uint m_CurrentSelectStickerTabID; // 0xF4

	// Methods

	// RVA: 0x2C0E64C Offset: 0x2C0E64C VA: 0x2C0E64C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C0E700 Offset: 0x2C0E700 VA: 0x2C0E700 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C0EA44 Offset: 0x2C0EA44 VA: 0x2C0EA44
	public void RefreshStickerView() { }

	// RVA: 0x2C0FEE8 Offset: 0x2C0FEE8 VA: 0x2C0FEE8
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x2C0EAD0 Offset: 0x2C0EAD0 VA: 0x2C0EAD0
	private void ReadStickerSettingsFromSocialModule() { }

	// RVA: 0x2C0EEA0 Offset: 0x2C0EEA0 VA: 0x2C0EEA0
	private void BuildCurrentStickerTabList() { }

	// RVA: 0x2C100BC Offset: 0x2C100BC VA: 0x2C100BC
	private int CompareDefaultStickerTabs(UGCChatStickerTabData a, UGCChatStickerTabData b) { }

	// RVA: 0x2C0FF9C Offset: 0x2C0FF9C VA: 0x2C0FF9C
	private bool HasCustomStickerTab(uint tabID) { }

	// RVA: 0x2C0F2EC Offset: 0x2C0F2EC VA: 0x2C0F2EC
	private void RefreshStickerTabs() { }

	// RVA: 0x2C0F964 Offset: 0x2C0F964 VA: 0x2C0F964
	private void RefreshSelectedStickerList() { }

	// RVA: 0x2C101D0 Offset: 0x2C101D0 VA: 0x2C101D0
	private void SetStickerTabData(StickerTabView tabView, UGCChatStickerTabData tabData) { }

	// RVA: 0x2C10404 Offset: 0x2C10404 VA: 0x2C10404
	private void SetStickerData(StickerSpriteView stickerView, ChatStickerData stickerData) { }

	// RVA: 0x2C1053C Offset: 0x2C1053C VA: 0x2C1053C
	private void OnStickerTabClick(StickerTabView tabView) { }

	// RVA: 0x2C1065C Offset: 0x2C1065C VA: 0x2C1065C
	private void OnLockBtnClick() { }

	// RVA: 0x2C1075C Offset: 0x2C1075C VA: 0x2C1075C
	private void OnStickerSpriteClick(ChatStickerData stickerData) { }

	// RVA: 0x2C10A64 Offset: 0x2C10A64 VA: 0x2C10A64
	private bool IsCustomSticker(ChatStickerData stickerData) { }

	// RVA: 0x2C10BC8 Offset: 0x2C10BC8 VA: 0x2C10BC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2C10DA4 Offset: 0x2C10DA4 VA: 0x2C10DA4
	private bool <RefreshStickerTabs>b__18_0(UGCChatStickerTabData tab) { }

	[CompilerGenerated]
	// RVA: 0x2C10DC8 Offset: 0x2C10DC8 VA: 0x2C10DC8
	private bool <RefreshStickerTabs>b__18_1(UGCChatStickerTabData tab) { }

	[CompilerGenerated]
	// RVA: 0x2C10DEC Offset: 0x2C10DEC VA: 0x2C10DEC
	private bool <RefreshSelectedStickerList>b__19_0(UGCChatStickerTabData tab) { }

	// RVA: 0x2C10E10 Offset: 0x2C10E10 VA: 0x2C10E10
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 19520
{

	// Fields
	public uint tabID; // 0x10

	// Methods

	// RVA: 0x2C10E18 Offset: 0x2C10E18 VA: 0x2C10E18
	public void .ctor() { }

	// RVA: 0x2C10E20 Offset: 0x2C10E20 VA: 0x2C10E20
	internal bool <HasCustomStickerTab>b__0(UGCChatStickerTabData tab) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 19521
{

	// Fields
	public StickerTabView clickedTabView; // 0x10
	public UIHUDUGCChatStickerController <>4__this; // 0x18

	// Methods

	// RVA: 0x2C10E44 Offset: 0x2C10E44 VA: 0x2C10E44
	public void .ctor() { }

	// RVA: 0x2C10E4C Offset: 0x2C10E4C VA: 0x2C10E4C
	internal void <RefreshStickerTabs>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 19522
{

	// Fields
	public StickerSpriteView clickedStickerView; // 0x10
	public UIHUDUGCChatStickerController <>4__this; // 0x18

	// Methods

	// RVA: 0x2C10E70 Offset: 0x2C10E70 VA: 0x2C10E70
	public void .ctor() { }

	// RVA: 0x2C10E78 Offset: 0x2C10E78 VA: 0x2C10E78
	internal void <RefreshSelectedStickerList>b__1() { }
}
