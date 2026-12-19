// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ItemUISkinDataManager : SingletonModule<ItemUISkinDataManager> // TypeDefIndex: 11605
{

	// Fields
	private Dictionary<uint, ItemUISkinData> m_SkinDatas; // 0x18
	public const uint SKIN_TYPE_DEFAULT = 0;

	// Methods

	// RVA: 0x4CA6400 Offset: 0x4CA6400 VA: 0x4CA6400 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CA66B8 Offset: 0x4CA66B8 VA: 0x4CA66B8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CA6740 Offset: 0x4CA6740 VA: 0x4CA6740
	public ItemUISkinData GetSkinDataByType(uint skinType) { }

	// RVA: 0x4CA67FC Offset: 0x4CA67FC VA: 0x4CA67FC
	public bool GetIngameShopDetailBgColor(uint skinType, out Color color) { }

	// RVA: 0x4CA69AC Offset: 0x4CA69AC VA: 0x4CA69AC
	public bool GetIngameShopDetailBgBigColor(uint skinType, out Color color) { }

	// RVA: 0x4CA6894 Offset: 0x4CA6894 VA: 0x4CA6894
	private bool TryParseColor(uint[] rgba, out Color color) { }

	// RVA: 0x4CA6A44 Offset: 0x4CA6A44 VA: 0x4CA6A44
	public void .ctor() { }
}
