// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSShopSkinDataManager : SingletonModule<CSShopSkinDataManager> // TypeDefIndex: 11422
{

	// Fields
	private Dictionary<uint, CSShopSkin> m_SkinDatas; // 0x18
	public const uint SKIN_TYPE_DEFAULT = 0;

	// Methods

	// RVA: 0x4761D5C Offset: 0x4761D5C VA: 0x4761D5C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4762014 Offset: 0x4762014 VA: 0x4762014 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x476209C Offset: 0x476209C VA: 0x476209C
	public bool GetTitleLabelColor(out Color color) { }

	// RVA: 0x4762368 Offset: 0x4762368 VA: 0x4762368
	public bool GetTitleLabelOffset(out Vector3 offset) { }

	// RVA: 0x4762460 Offset: 0x4762460 VA: 0x4762460
	public bool GetBuyLabelColor(out Color color) { }

	// RVA: 0x4762584 Offset: 0x4762584 VA: 0x4762584
	public bool GetDisableBuyLabelColor(out Color color) { }

	// RVA: 0x47626A8 Offset: 0x47626A8 VA: 0x47626A8
	public bool GetAskLabelColor(out Color color) { }

	// RVA: 0x47627CC Offset: 0x47627CC VA: 0x47627CC
	public bool GetCountDownColor(out Color color) { }

	// RVA: 0x47628F0 Offset: 0x47628F0 VA: 0x47628F0
	public bool GetCloseBtnLocalPos(out Vector3 lp) { }

	// RVA: 0x47629E8 Offset: 0x47629E8 VA: 0x47629E8
	public bool GetCountDownLocalPos(out Vector3 lp) { }

	// RVA: 0x47621C0 Offset: 0x47621C0 VA: 0x47621C0
	public CSShopSkin GetSkinData() { }

	// RVA: 0x4762AE0 Offset: 0x4762AE0 VA: 0x4762AE0
	public CSShopSkin GetSkinDataByType(uint skinType) { }

	// RVA: 0x4762B9C Offset: 0x4762B9C VA: 0x4762B9C
	public CSShopSkinnedItemData GetSkinnedItemDataByFiler(uint filter) { }

	// RVA: 0x4762D44 Offset: 0x4762D44 VA: 0x4762D44
	public void .ctor() { }
}
