// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class ReplicationEntity : Entity // TypeDefIndex: 38792
{

	// Fields
	protected bool m_IsPRIRecivedFirstTime; // 0x68
	protected IPRIDataPool m_PRIDataPool; // 0x70
	[CompilerGenerated]
	private OLNBGFLBAHA <ReplicationEntityTag>k__BackingField; // 0x78

	// Properties
	public OLNBGFLBAHA ReplicationEntityTag { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7153A14 Offset: 0x7153A14 VA: 0x7153A14
	public OLNBGFLBAHA get_ReplicationEntityTag() { }

	[CompilerGenerated]
	// RVA: 0x7153A1C Offset: 0x7153A1C VA: 0x7153A1C
	public void set_ReplicationEntityTag(OLNBGFLBAHA value) { }

	// RVA: 0x7153A24 Offset: 0x7153A24 VA: 0x7153A24 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x7153A28 Offset: 0x7153A28 VA: 0x7153A28 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x7153C58 Offset: 0x7153C58 VA: 0x7153C58 Slot: 23
	public override void OnRecycleClearData() { }

	// RVA: 0x7153DEC Offset: 0x7153DEC VA: 0x7153DEC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x7153A9C Offset: 0x7153A9C VA: 0x7153A9C
	public void OnReplicationBind(uint replicationID) { }

	// RVA: 0x7153EA4 Offset: 0x7153EA4 VA: 0x7153EA4
	public void OnSyncReplicationMsg(JENCKHDAKIP entityMsg) { }

	// RVA: 0x7154010 Offset: 0x7154010 VA: 0x7154010
	public void OnSyncReplicationData(FastBinaryReader reader) { }

	// RVA: 0x715417C Offset: 0x715417C VA: 0x715417C
	public uint GetReplicationID() { }

	// RVA: 0x7153C0C Offset: 0x7153C0C VA: 0x7153C0C
	private void InvokeInitialCallback() { }

	// RVA: 0x7153D14 Offset: 0x7153D14 VA: 0x7153D14
	private void ClearReplicationPool() { }

	// RVA: 0x7154258 Offset: 0x7154258 VA: 0x7154258 Slot: 34
	protected virtual void OnUserDefineReplicationInfo() { }

	// RVA: 0x715425C Offset: 0x715425C VA: 0x715425C Slot: 35
	protected virtual void OnPRIInitialized() { }

	//  Slot: 36
	protected abstract int GetMaxRepDataCount();

	//  Slot: 37
	protected abstract bool IsLocalEntity();

	//  Slot: 38
	protected abstract void RegisterEntity();

	//  Slot: 39
	protected abstract void UnRegisterEntity();

	// RVA: 0x7154260 Offset: 0x7154260 VA: 0x7154260
	protected void .ctor() { }
}
