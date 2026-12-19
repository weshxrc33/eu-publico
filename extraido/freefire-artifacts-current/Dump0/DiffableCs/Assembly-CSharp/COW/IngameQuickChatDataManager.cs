// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameQuickChatDataManager : SingletonModule<IngameQuickChatDataManager> // TypeDefIndex: 11578
{

	// Fields
	private List<IngameQuickChatData> m_SortedAllBasicData; // 0x18
	private Dictionary<uint, IngameQuickChatData> m_BasicDataItemIdMap; // 0x20
	private Dictionary<uint, List<IngameQuickChatItemData>> m_CustomizationDataGroupIdMap; // 0x28
	private Dictionary<uint, uint> m_CustomizationDataGroupPriorityMap; // 0x30
	private Dictionary<uint, IngameQuickChatItemData> m_CustomizationDataItemIdMap; // 0x38
	private Dictionary<uint, IngameQuickChatItemData> m_NewCustomizationDataItemIdMap; // 0x40
	private bool m_SoundSettingTabRed; // 0x48
	private HashSet<uint> m_FakeMsgIdsSet; // 0x50
	private const int FixedListMsgNum = 12;
	private const int FixedRouletteMsgNum = 8;
	private bool m_IsProcessInGameQuickChatItemDesc; // 0x58
	private bool m_IsRequestBackpack; // 0x59
	private CSVAsyncDataMap<int, PraiseKeyData> m_PraiseKeyDataDict; // 0x60

	// Methods

	// RVA: 0x4B3ABF4 Offset: 0x4B3ABF4 VA: 0x4B3ABF4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4B3AE58 Offset: 0x4B3AE58 VA: 0x4B3AE58 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4B3AF98 Offset: 0x4B3AF98 VA: 0x4B3AF98
	private void InitIngameQuickChatData() { }

	// RVA: 0x4B3B45C Offset: 0x4B3B45C VA: 0x4B3B45C
	public void GetDefaultEquippedMsgList(List<uint> result, EQuickChatCategory category, bool getListMsg) { }

	// RVA: 0x4B3B994 Offset: 0x4B3B994 VA: 0x4B3B994
	public IngameQuickChatData GetBasicMsgData(uint id) { }

	// RVA: 0x4B3BA74 Offset: 0x4B3BA74 VA: 0x4B3BA74
	public Dictionary<uint, List<uint>> GetBasicMsgDataDict(EQuickChatCategory category) { }

	// RVA: 0x4B3BE40 Offset: 0x4B3BE40 VA: 0x4B3BE40
	public void ProcessInGameQuickChatItemDesc(List<InGameQuickChatItemDesc> inGameQuickChatItemDescs) { }

	// RVA: 0x4B3C590 Offset: 0x4B3C590 VA: 0x4B3C590
	public void UpdateIngameQuickChatItemData() { }

	// RVA: 0x4B3CDA8 Offset: 0x4B3CDA8 VA: 0x4B3CDA8
	public List<IngameQuickChatItemData> GetCustomizationDataListByGroupId(uint groupId) { }

	// RVA: 0x4B3D0A8 Offset: 0x4B3D0A8 VA: 0x4B3D0A8
	public EQuickChatPriority GetCustomizationGroupStateByGroupId(uint groupId) { }

	// RVA: 0x4B3D188 Offset: 0x4B3D188 VA: 0x4B3D188
	public List<uint> GetCustomizationDataGroupIdList(bool needSort = true) { }

	// RVA: 0x4B3D544 Offset: 0x4B3D544 VA: 0x4B3D544
	private int SortCustomizationDataGroupId(uint a, uint b) { }

	// RVA: 0x4B3CCE4 Offset: 0x4B3CCE4 VA: 0x4B3CCE4
	private int GetQuickChatQualityPriorityByItemQualityType(int itemQualityType) { }

	// RVA: 0x4B3D858 Offset: 0x4B3D858 VA: 0x4B3D858
	public IngameQuickChatItemData GetCustomizationDataByItemId(uint itemId, bool includeHidden = false) { }

	// RVA: 0x4B3D948 Offset: 0x4B3D948 VA: 0x4B3D948
	public void OnBackpackChanged(List<Item> items) { }

	// RVA: 0x4B3DDDC Offset: 0x4B3DDDC VA: 0x4B3DDDC
	public Color GetQuickChatSplitItemQualityBgColor(int quality) { }

	// RVA: 0x4B3DF2C Offset: 0x4B3DF2C VA: 0x4B3DF2C
	public bool GetItemIsShowRedTip(uint itemId) { }

	// RVA: 0x4B3DFDC Offset: 0x4B3DFDC VA: 0x4B3DFDC
	public void SetItemRedTip(uint itemId) { }

	// RVA: 0x4B3E0B8 Offset: 0x4B3E0B8 VA: 0x4B3E0B8
	public bool GetCustomizationTabItemIsShowRedTip(uint groupId) { }

	// RVA: 0x4B3E314 Offset: 0x4B3E314 VA: 0x4B3E314
	public bool GetCustomizationTabIsShowRedTip() { }

	// RVA: 0x4B3E4BC Offset: 0x4B3E4BC VA: 0x4B3E4BC
	public bool GetSoundSettingTabIsShowRedTip() { }

	// RVA: 0x4B3E668 Offset: 0x4B3E668 VA: 0x4B3E668
	public void SetSoundSettingTabRedTipKey() { }

	// RVA: 0x4B3E560 Offset: 0x4B3E560 VA: 0x4B3E560
	private static bool IsQuickMsgSettingEntryVisible() { }

	// RVA: 0x4B3E6C8 Offset: 0x4B3E6C8 VA: 0x4B3E6C8
	private bool CheckFakeIdCanUse(uint id) { }

	// RVA: 0x4B3E7AC Offset: 0x4B3E7AC VA: 0x4B3E7AC
	public uint GetFakeMsgId() { }

	// RVA: 0x4B3ADC4 Offset: 0x4B3ADC4 VA: 0x4B3ADC4
	public void ClearFakeMsgList() { }

	// RVA: 0x4B3E8F0 Offset: 0x4B3E8F0 VA: 0x4B3E8F0
	public bool CheckMsgIdIsFakeId(uint msgId) { }

	// RVA: 0x4B3E9B0 Offset: 0x4B3E9B0 VA: 0x4B3E9B0
	public PraiseKeyData GetPraiseKeyData() { }

	// RVA: 0x4B3EBFC Offset: 0x4B3EBFC VA: 0x4B3EBFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11577
{

	// Fields
	public static readonly IngameQuickChatDataManager.<>c <>9; // 0x0
	public static Comparison<IngameQuickChatData> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x4B3EC54 Offset: 0x4B3EC54 VA: 0x4B3EC54
	private static void .cctor() { }

	// RVA: 0x4B3ECB8 Offset: 0x4B3ECB8 VA: 0x4B3ECB8
	public void .ctor() { }

	// RVA: 0x4B3ECC0 Offset: 0x4B3ECC0 VA: 0x4B3ECC0
	internal int <InitIngameQuickChatData>b__15_0(IngameQuickChatData a, IngameQuickChatData b) { }
}
