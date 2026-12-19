// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class LReplicationEntity : LEntity // TypeDefIndex: 38608
{

	// Fields
	protected bool m_IsPRIRecivedFirstTime; // 0x70
	protected IPRIDataPool m_PRIDataPool; // 0x78
	[CompilerGenerated]
	private OLNBGFLBAHA <ReplicationEntityTag>k__BackingField; // 0x80

	// Properties
	public OLNBGFLBAHA ReplicationEntityTag { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x70E4384 Offset: 0x70E4384 VA: 0x70E4384
	public OLNBGFLBAHA get_ReplicationEntityTag() { }

	[CompilerGenerated]
	// RVA: 0x70E438C Offset: 0x70E438C VA: 0x70E438C
	public void set_ReplicationEntityTag(OLNBGFLBAHA value) { }

	// RVA: 0x70E4394 Offset: 0x70E4394 VA: 0x70E4394 Slot: 20
	public override void Init() { }

	// RVA: 0x70E439C Offset: 0x70E439C VA: 0x70E439C Slot: 6
	public override void OnRelease() { }

	// RVA: 0x70E43DC Offset: 0x70E43DC VA: 0x70E43DC Slot: 33
	public override void OnStart() { }

	// RVA: 0x70E4614 Offset: 0x70E4614 VA: 0x70E4614 Slot: 34
	public override void OnDestroy() { }

	// RVA: 0x70E4458 Offset: 0x70E4458 VA: 0x70E4458
	public void OnReplicationBind(uint replicationID) { }

	// RVA: 0x70E47BC Offset: 0x70E47BC VA: 0x70E47BC
	public void OnSyncReplicationMsg(JENCKHDAKIP entityMsg) { }

	// RVA: 0x70E4928 Offset: 0x70E4928 VA: 0x70E4928
	public void OnSyncReplicationData(FastBinaryReader reader) { }

	// RVA: 0x70E4A94 Offset: 0x70E4A94 VA: 0x70E4A94
	public uint GetReplicationID() { }

	// RVA: 0x70E45C8 Offset: 0x70E45C8 VA: 0x70E45C8
	private void InvokeInitialCallback() { }

	// RVA: 0x70E46E4 Offset: 0x70E46E4 VA: 0x70E46E4
	private void ClearReplicationPool() { }

	// RVA: 0x70E4B70 Offset: 0x70E4B70 VA: 0x70E4B70 Slot: 45
	protected virtual void OnUserDefineReplicationInfo() { }

	// RVA: 0x70E4B74 Offset: 0x70E4B74 VA: 0x70E4B74 Slot: 46
	protected virtual void OnPRIInitialized() { }

	//  Slot: 47
	protected abstract int GetMaxRepDataCount();

	//  Slot: 48
	protected abstract bool IsLocalEntity();

	//  Slot: 49
	protected abstract void RegisterEntity();

	//  Slot: 50
	protected abstract void UnRegisterEntity();

	// RVA: 0x70E4B78 Offset: 0x70E4B78 VA: 0x70E4B78
	protected void .ctor() { }
}
