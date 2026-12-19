// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TechAirDropDataManager : SingletonModule<TechAirDropDataManager> // TypeDefIndex: 11933
{

	// Fields
	private Dictionary<uint, TechAirDropSkin> m_SkinDatas; // 0x18
	private Dictionary<uint, TechAirdropTrigger> m_TriggerDatas; // 0x20
	public const uint SKIN_TYPE_DEFAULT = 0;
	public const uint SKIN_TYPE_CSABILITYPOINT_DEFAULT = 13;

	// Methods

	// RVA: 0x50D2244 Offset: 0x50D2244 VA: 0x50D2244 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50D26F0 Offset: 0x50D26F0 VA: 0x50D26F0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50D279C Offset: 0x50D279C VA: 0x50D279C
	public TechAirDropSkin GetSkinData() { }

	// RVA: 0x50D2918 Offset: 0x50D2918 VA: 0x50D2918
	private uint GetSkinType() { }

	// RVA: 0x50D29F0 Offset: 0x50D29F0 VA: 0x50D29F0
	public TechAirDropSkin GetSkinDataByType(uint skinType) { }

	// RVA: 0x50D2AAC Offset: 0x50D2AAC VA: 0x50D2AAC
	public TechAirdropTrigger GetTrigger(uint triggerID) { }

	// RVA: 0x50D2B84 Offset: 0x50D2B84 VA: 0x50D2B84
	public void .ctor() { }
}
