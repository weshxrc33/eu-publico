// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanWarEmblemHistoryItemController : UIEasyListItemController // TypeDefIndex: 20120
{

	// Fields
	private UIClanWarEmblemHistoryItemView m_View; // 0xC8
	private UIClanWarEmblemHistoryItemController.GloryData m_GloryData; // 0xD0
	private GuildWarTitleRecordInfo m_TitleData; // 0xD8
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xE0
	private UIModelClanWarV2 m_ModelClanWarV2; // 0xE8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private uint m_titleId; // 0x100
	private bool m_isSelected; // 0x104
	private bool m_CanSelect; // 0x105

	// Methods

	// RVA: 0x2F4817C Offset: 0x2F4817C VA: 0x2F4817C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F48228 Offset: 0x2F48228 VA: 0x2F48228 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F48604 Offset: 0x2F48604 VA: 0x2F48604 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2F47B74 Offset: 0x2F47B74 VA: 0x2F47B74
	public void SetGlory(UIClanWarEmblemHistoryItemController.GloryData gloryData) { }

	// RVA: 0x2F48B80 Offset: 0x2F48B80 VA: 0x2F48B80
	private void OnGloryRuleBtnClick() { }

	// RVA: 0x2F48C98 Offset: 0x2F48C98 VA: 0x2F48C98 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2F48DA4 Offset: 0x2F48DA4 VA: 0x2F48DA4
	private void OnItemSelect(uint titleId) { }

	// RVA: 0x2F48E58 Offset: 0x2F48E58 VA: 0x2F48E58
	public void .ctor() { }

	// RVA: 0x2F48E60 Offset: 0x2F48E60 VA: 0x2F48E60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F48E68 Offset: 0x2F48E68 VA: 0x2F48E68
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GloryData // TypeDefIndex: 20118
{

	// Fields
	public ClanLeaderboardItem item; // 0x10
	public bool isRegion; // 0x18

	// Methods

	// RVA: 0x2F47B24 Offset: 0x2F47B24 VA: 0x2F47B24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanWarEmblemData // TypeDefIndex: 20119
{

	// Fields
	public UIClanWarEmblemHistoryItemController.GloryData gloryData; // 0x10
	public GuildWarTitleRecordInfo guildWarTitleRecordInfo; // 0x18

	// Methods

	// RVA: 0x2F47B2C Offset: 0x2F47B2C VA: 0x2F47B2C
	public void .ctor() { }
}
