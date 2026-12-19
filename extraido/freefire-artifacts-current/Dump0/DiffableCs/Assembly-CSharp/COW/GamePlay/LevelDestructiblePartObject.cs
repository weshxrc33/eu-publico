// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelDestructiblePartObject : BaseLevelObject // TypeDefIndex: 35465
{

	// Fields
	public uint PartDataID; // 0x138
	public GameObject ServerCollider; // 0x140
	private bool MCHKFEJPNHK; // 0x148
	private GameObject JJEIDDCKKKO; // 0x150
	private ResourceID HFCOAFOCOCF; // 0x158
	private bool MHMHBELNLEO; // 0x15C
	private DestructibleObjectConfigData JCNBNEANJOF; // 0x160
	private uint OJFBFONFOHF; // 0x168
	private uint CLEPDOLALMD; // 0x16C
	protected BitArrayBoolean PIFFEEMFDCA; // 0x170

	// Properties
	public bool MCFKLGEEIBJ { set; }

	// Methods

	// RVA: 0x638DAEC Offset: 0x638DAEC VA: 0x638DAEC
	public void set_IsUGCCreated(bool JMBIHKHIHFF) { }

	// RVA: 0x638DB4C Offset: 0x638DB4C VA: 0x638DB4C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x638DBD4 Offset: 0x638DBD4 VA: 0x638DBD4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x638DE50 Offset: 0x638DE50 VA: 0x638DE50
	public void SetInitialHP(uint FENPMJCFAGF) { }

	// RVA: 0x638DEB0 Offset: 0x638DEB0 VA: 0x638DEB0 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x638E094 Offset: 0x638E094 VA: 0x638E094
	public int GetCurHP() { }

	// RVA: 0x638E1A8 Offset: 0x638E1A8 VA: 0x638E1A8
	public void SetHP(int HJDJFBHCNLJ) { }

	// RVA: 0x638E3E4 Offset: 0x638E3E4 VA: 0x638E3E4
	public uint GetStatus() { }

	// RVA: 0x638E4F8 Offset: 0x638E4F8 VA: 0x638E4F8
	public void onStatusChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x638F144 Offset: 0x638F144 VA: 0x638F144 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x638DD60 Offset: 0x638DD60 VA: 0x638DD60
	public void SetNormalState() { }

	// RVA: 0x638E5C0 Offset: 0x638E5C0 VA: 0x638E5C0
	public void OnBroken() { }

	// RVA: 0x638E8DC Offset: 0x638E8DC VA: 0x638E8DC
	public bool OnNeedDestroy() { }

	// RVA: 0x638F1A4 Offset: 0x638F1A4 VA: 0x638F1A4
	public void RecycleModel() { }

	// RVA: 0x638F328 Offset: 0x638F328 VA: 0x638F328
	public void LoadModel(bool CAPDFCKBDLH) { }

	// RVA: 0x638F650 Offset: 0x638F650 VA: 0x638F650 Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x638F6C8 Offset: 0x638F6C8 VA: 0x638F6C8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x638F77C Offset: 0x638F77C VA: 0x638F77C
	private void JMEEBNILCOC() { }

	// RVA: 0x638F8B8 Offset: 0x638F8B8 VA: 0x638F8B8
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x638F8C0 Offset: 0x638F8C0 VA: 0x638F8C0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x638F8C8 Offset: 0x638F8C8 VA: 0x638F8C8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x638F8D0 Offset: 0x638F8D0 VA: 0x638F8D0
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
