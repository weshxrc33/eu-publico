// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FightClubShopSkinDataManager : SingletonModule<FightClubShopSkinDataManager> // TypeDefIndex: 11465
{

	// Fields
	private Dictionary<uint, FightClubShopSkinData> m_SkinDatas; // 0x18
	public const uint SKIN_TYPE_DEFAULT = 0;

	// Methods

	// RVA: 0x4886F88 Offset: 0x4886F88 VA: 0x4886F88 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4887240 Offset: 0x4887240 VA: 0x4887240 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x48872C8 Offset: 0x48872C8 VA: 0x48872C8
	public bool GetTitleLabelColor(out Color color) { }

	// RVA: 0x4887594 Offset: 0x4887594 VA: 0x4887594
	public bool GetTitleLabelOffset(out Vector3 offset) { }

	// RVA: 0x488768C Offset: 0x488768C VA: 0x488768C
	public bool GetBuyLabelColor(out Color color) { }

	// RVA: 0x48877B0 Offset: 0x48877B0 VA: 0x48877B0
	public bool GetCloseBtnLocalPos(out Vector3 lp) { }

	// RVA: 0x48873EC Offset: 0x48873EC VA: 0x48873EC
	public FightClubShopSkinData GetSkinData() { }

	// RVA: 0x48878A8 Offset: 0x48878A8 VA: 0x48878A8
	public FightClubShopSkinData GetSkinDataByType(uint skinType) { }

	// RVA: 0x4887964 Offset: 0x4887964 VA: 0x4887964
	public FightClubShopSkinnedItemData GetSkinnedItemDataByFiler(uint filter) { }

	// RVA: 0x4887B0C Offset: 0x4887B0C VA: 0x4887B0C
	public void .ctor() { }
}
