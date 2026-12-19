// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarProfileDataManager : SingletonModule<AvatarProfileDataManager>, IUIModelDataChangeObserver // TypeDefIndex: 24683
{

	// Fields
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x18
	private UIModelInventory m_ModelInventory; // 0x20
	private UIModelAvatar m_ModelAvatar; // 0x28
	private bool m_IsBackpackReady; // 0x30
	private bool m_IsAvatarInfoReady; // 0x31
	private List<ResourceID> m_resourceIDList; // 0x38
	private List<CSVBaseData> m_NPCSuit; // 0x40
	private Dictionary<uint, AvatarSuitData> m_SuitDataDict; // 0x48
	private Dictionary<uint, List<AvatarSuitData>> m_AvatarId2SuitDataDict; // 0x50
	private Dictionary<uint, AvatarProfileData> m_AvatarProfileDataDict; // 0x58

	// Methods

	// RVA: 0x44A6B48 Offset: 0x44A6B48 VA: 0x44A6B48
	public void MultiThreadInit() { }

	// RVA: 0x44A7044 Offset: 0x44A7044 VA: 0x44A7044 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A6CE8 Offset: 0x44A6CE8 VA: 0x44A6CE8
	private void LoadCSVData() { }

	// RVA: 0x44A70A0 Offset: 0x44A70A0 VA: 0x44A70A0
	private void ProcessSuitDataDict() { }

	// RVA: 0x44A74C4 Offset: 0x44A74C4 VA: 0x44A74C4
	public List<AvatarSuitData> GetAvatarSuitDataListByAvatarID(uint avatarId) { }

	// RVA: 0x44A7580 Offset: 0x44A7580 VA: 0x44A7580
	public AvatarSuitData GetDefaultAvatarSuitDataByAvatarID(uint avatarId) { }

	// RVA: 0x44A7774 Offset: 0x44A7774 VA: 0x44A7774
	public AvatarSuitData GetSuitData(uint suitID) { }

	// RVA: 0x44A67A0 Offset: 0x44A67A0 VA: 0x44A67A0
	public Dictionary<uint, AvatarSuitData> GetSuidDict() { }

	// RVA: 0x44A7830 Offset: 0x44A7830 VA: 0x44A7830
	public Dictionary<uint, AvatarProfileData> GetAvatarPorfileDict() { }

	// RVA: 0x44A7888 Offset: 0x44A7888 VA: 0x44A7888 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A78E8 Offset: 0x44A78E8 VA: 0x44A78E8
	public void ClearData() { }

	// RVA: 0x44A7940 Offset: 0x44A7940 VA: 0x44A7940 Slot: 12
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x44A7EF4 Offset: 0x44A7EF4 VA: 0x44A7EF4 Slot: 13
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x44A7FB0 Offset: 0x44A7FB0 VA: 0x44A7FB0
	public void .ctor() { }
}
