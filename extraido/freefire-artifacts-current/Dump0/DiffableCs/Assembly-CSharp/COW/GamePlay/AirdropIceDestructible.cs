// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class AirdropIceDestructible : AirdropNormal // TypeDefIndex: 34106
{

	// Fields
	public const uint AirdropIceDestructibleConfigIDSolo = 10001;
	public const uint AirdropIceDestructibleConfigIDDuo = 10002;
	public const uint AirdropIceDestructibleConfigIDQua = 10003;
	public const uint AirdropIceDestructibleConfigIDCS = 10004;
	public const string BRAirdropIceDestructibleGuideKey = "BRGlooAirdropGuideKey";
	public const string CSAirdropIceDestructibleGuideKey = "CSGlooAirdropGuideKey";
	public GameObject ChangeableBoxModel; // 0xF0
	public BoxCollider AirdropCollision; // 0xF8
	private uint GIFPBBILGFG; // 0x100
	private DestructibleObjectConfigData NLBFAMIPADH; // 0x108
	private GameObject JIFKMGFCDLI; // 0x110
	private readonly EntityVisualEffectManager OJALKDKIIOI; // 0x118
	private uint PAGMEDLFGJP; // 0x120
	private GameObject IDBPKBPKNNA; // 0x128
	private bool IONOKIKELPI; // 0x130
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x138
	private int GPONBONHJAE; // 0x140

	// Properties
	private int BPINEENPAOL { get; }
	public DestructibleObjectConfigData EPFGMPIGJDI { get; }
	public override bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x5D2BA00 Offset: 0x5D2BA00 VA: 0x5D2BA00
	private int LLOLNOICIAO() { }

	// RVA: 0x5D2BAA0 Offset: 0x5D2BAA0 VA: 0x5D2BAA0
	public DestructibleObjectConfigData get_ConfigData() { }

	// RVA: 0x5D2BC44 Offset: 0x5D2BC44 VA: 0x5D2BC44
	public void SyncInitState(uint CHJNLPBINGK) { }

	// RVA: 0x5D2C100 Offset: 0x5D2C100 VA: 0x5D2C100
	public void SyncState(uint CHJNLPBINGK) { }

	// RVA: 0x5D2C56C Offset: 0x5D2C56C VA: 0x5D2C56C
	private void MEIOAAGNHPG() { }

	// RVA: 0x5D2C758 Offset: 0x5D2C758 VA: 0x5D2C758 Slot: 87
	protected virtual void FEDOGHCBMLI(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5D2BCA8 Offset: 0x5D2BCA8 VA: 0x5D2BCA8
	private void JHABOCMMMBM() { }

	// RVA: 0x5D2C18C Offset: 0x5D2C18C VA: 0x5D2C18C
	private void OEODFEPGGEK() { }

	// RVA: 0x5D2CAF0 Offset: 0x5D2CAF0 VA: 0x5D2CAF0 Slot: 79
	public override void SetLevelObjectAirdrop(LevelAirdrop GDDOBFLLJGO) { }

	// RVA: 0x5D2CB60 Offset: 0x5D2CB60 VA: 0x5D2CB60 Slot: 74
	public override uint GetAttackableID() { }

	// RVA: 0x5D2CBC8 Offset: 0x5D2CBC8 VA: 0x5D2CBC8 Slot: 83
	public override Airdrop.ILIBKLMJOJJ GetAiropDropType() { }

	// RVA: 0x5D2CC28 Offset: 0x5D2CC28 VA: 0x5D2CC28 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x5D2D138 Offset: 0x5D2D138 VA: 0x5D2D138 Slot: 80
	public override void OnStable() { }

	// RVA: 0x5D2D1C4 Offset: 0x5D2D1C4 VA: 0x5D2D1C4
	private void HMCIJPNBJBL() { }

	// RVA: 0x5D2C8A4 Offset: 0x5D2C8A4 VA: 0x5D2C8A4
	private void MHNNJHJEFLK() { }

	// RVA: 0x5D2C9C0 Offset: 0x5D2C9C0 VA: 0x5D2C9C0
	private ResourceID LJCBNBAMOJD() { }

	// RVA: 0x5D2D438 Offset: 0x5D2D438 VA: 0x5D2D438 Slot: 77
	public override bool get_IsMovableEntity() { }

	// RVA: 0x5D2CEC0 Offset: 0x5D2CEC0 VA: 0x5D2CEC0
	private void FDOMNCICDNO() { }

	// RVA: 0x5D2D494 Offset: 0x5D2D494 VA: 0x5D2D494
	public void .ctor() { }

	// RVA: 0x5D2D56C Offset: 0x5D2D56C VA: 0x5D2D56C
	public void <>iFixBaseProxy_SetLevelObjectAirdrop(LevelAirdrop P0) { }

	// RVA: 0x5D2D574 Offset: 0x5D2D574 VA: 0x5D2D574
	public uint <>iFixBaseProxy_GetAttackableID() { }

	// RVA: 0x5D2D57C Offset: 0x5D2D57C VA: 0x5D2D57C
	public Airdrop.ILIBKLMJOJJ <>iFixBaseProxy_GetAiropDropType() { }

	// RVA: 0x5D2D5D8 Offset: 0x5D2D5D8 VA: 0x5D2D5D8
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x5D2D5E0 Offset: 0x5D2D5E0 VA: 0x5D2D5E0
	public void <>iFixBaseProxy_OnStable() { }

	// RVA: 0x5D2D634 Offset: 0x5D2D634 VA: 0x5D2D634
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PBIPJKAJFEC // TypeDefIndex: 34105
{

	// Fields
	public AirdropIceDestructible GNOIJAKDDPN; // 0x10
	public string GFHPKLKJEJJ; // 0x18
	public ResourceID IJNPKCNDFGJ; // 0x20
	public Vector3 NAMFLEDCGNB; // 0x24

	// Methods

	// RVA: 0x5D4E59C Offset: 0x5D4E59C VA: 0x5D4E59C
	public void .ctor() { }

	// RVA: 0x5D4E5A4 Offset: 0x5D4E5A4 VA: 0x5D4E5A4
	internal void PBCLKGJPOOL(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}
