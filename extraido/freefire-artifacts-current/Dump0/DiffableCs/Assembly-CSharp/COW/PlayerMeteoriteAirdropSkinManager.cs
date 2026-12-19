// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayerMeteoriteAirdropSkinManager : SingletonModule<PlayerMeteoriteAirdropSkinManager> // TypeDefIndex: 11789
{

	// Fields
	public const uint DefaultSkinID = 0;
	private readonly Dictionary<uint, PlayerMeteoriteAirdropSkin> m_SkinDatas; // 0x18
	private PlayerMeteoriteAirdropSkin m_FallbackSkinData; // 0x20

	// Methods

	// RVA: 0x4F2A600 Offset: 0x4F2A600 VA: 0x4F2A600 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4F2ABC8 Offset: 0x4F2ABC8 VA: 0x4F2ABC8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4F2AC60 Offset: 0x4F2AC60 VA: 0x4F2AC60
	public PlayerMeteoriteAirdropSkin GetSkinData(uint skinID) { }

	// RVA: 0x4F2A8B4 Offset: 0x4F2A8B4 VA: 0x4F2A8B4
	private static PlayerMeteoriteAirdropSkin CreateFallbackSkinData() { }

	// RVA: 0x4F2AECC Offset: 0x4F2AECC VA: 0x4F2AECC
	public void .ctor() { }
}
