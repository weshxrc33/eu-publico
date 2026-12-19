// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRShopSkinDataManager : SingletonModule<BRShopSkinDataManager> // TypeDefIndex: 11300
{

	// Fields
	private Dictionary<uint, BRShopSkin> m_SkinDatas; // 0x18
	public const uint SKIN_TYPE_DEFAULT = 0;

	// Methods

	// RVA: 0x45145F0 Offset: 0x45145F0 VA: 0x45145F0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x45148A8 Offset: 0x45148A8 VA: 0x45148A8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4514930 Offset: 0x4514930 VA: 0x4514930
	public BRShopSkin GetSkinDataByType(uint skinType) { }

	// RVA: 0x45149EC Offset: 0x45149EC VA: 0x45149EC
	public bool GetBuyBtnLabelColor(uint skinType, out Color color) { }

	// RVA: 0x4514B6C Offset: 0x4514B6C VA: 0x4514B6C
	public bool GetDisabledBuyBtnLabelColor(uint skinType, out Color color) { }

	// RVA: 0x4514A84 Offset: 0x4514A84 VA: 0x4514A84
	private bool TryGetColor(uint[] colorData, out Color color) { }

	// RVA: 0x4514C04 Offset: 0x4514C04 VA: 0x4514C04
	public void .ctor() { }
}
