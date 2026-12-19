// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDeadlootBoardController : UIBaseController // TypeDefIndex: 20341
{

	// Fields
	private UIDeadlootBoardView m_View; // 0xB0
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0xB8
	private const string LocalCustomItemPrefsKeyFormat = "{0}_CUSTOMITEM_{1}";
	private uint m_PlayerID; // 0xC0
	private UIBaseHeadController m_HeadCtrl; // 0xC8
	private bool m_IsUsedInGame; // 0xD0
	[CompilerGenerated]
	private float <CachedDistSqr>k__BackingField; // 0xD4

	// Properties
	public float CachedDistSqr { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x303FADC Offset: 0x303FADC VA: 0x303FADC
	public float get_CachedDistSqr() { }

	[CompilerGenerated]
	// RVA: 0x303FAE4 Offset: 0x303FAE4 VA: 0x303FAE4
	public void set_CachedDistSqr(float value) { }

	// RVA: 0x303FAEC Offset: 0x303FAEC VA: 0x303FAEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x303FDE0 Offset: 0x303FDE0 VA: 0x303FDE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x303FE94 Offset: 0x303FE94 VA: 0x303FE94 Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x303FF60 Offset: 0x303FF60 VA: 0x303FF60
	public void BindDeadBox(uint collectionID, uint playerID) { }

	// RVA: 0x30405A4 Offset: 0x30405A4 VA: 0x30405A4
	public void BindDeadBoxForPreview(uint collectionID) { }

	// RVA: 0x3040A58 Offset: 0x3040A58 VA: 0x3040A58
	public void BindAdminAbusePickupBoard(string message, string from) { }

	// RVA: 0x30400DC Offset: 0x30400DC VA: 0x30400DC
	private void SetBoardView(PlayerData playerData, uint collectionID) { }

	// RVA: 0x3040624 Offset: 0x3040624 VA: 0x3040624
	private void SetBoardViewForPreview(uint collectionID) { }

	// RVA: 0x30412F4 Offset: 0x30412F4 VA: 0x30412F4
	private bool NeedHideHeadPic() { }

	// RVA: 0x3041354 Offset: 0x3041354 VA: 0x3041354
	private bool NeedUseFakeHeadPic() { }

	// RVA: 0x304142C Offset: 0x304142C VA: 0x304142C
	private bool CanShowHeadPic() { }

	// RVA: 0x3040C94 Offset: 0x3040C94 VA: 0x3040C94
	private static string GetCustomMessage(PlayerData playerData, uint collectionID) { }

	// RVA: 0x3040DDC Offset: 0x3040DDC VA: 0x3040DDC
	private bool IsLocalPlayer(PlayerData playerData) { }

	// RVA: 0x3040EAC Offset: 0x3040EAC VA: 0x3040EAC
	private bool IsCollectionOwned(uint collectionID) { }

	// RVA: 0x3040F98 Offset: 0x3040F98 VA: 0x3040F98
	private string GetLocalCustomData(uint collectionID) { }

	[IDTag(1)]
	// RVA: 0x304121C Offset: 0x304121C VA: 0x304121C
	private string GetLootBoxCustomMessage(string custom_info) { }

	[IDTag(0)]
	// RVA: 0x3041158 Offset: 0x3041158 VA: 0x3041158
	private string GetLootBoxCustomMessage(CollectionCustomDesc customDesc) { }

	// RVA: 0x3041650 Offset: 0x3041650 VA: 0x3041650
	private string BuildLootBoxCustomMessage(uint[] sort_id_order) { }

	// RVA: 0x303FD6C Offset: 0x303FD6C VA: 0x303FD6C
	public void SetBoardVisible(bool visible) { }

	// RVA: 0x30419BC Offset: 0x30419BC VA: 0x30419BC
	public void .ctor() { }

	// RVA: 0x3041A44 Offset: 0x3041A44 VA: 0x3041A44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3041A4C Offset: 0x3041A4C VA: 0x3041A4C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3041A54 Offset: 0x3041A54 VA: 0x3041A54
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }
}
