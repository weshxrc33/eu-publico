// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public abstract class LevelObjectIceSculptureBase : BaseLevelObject // TypeDefIndex: 35704
{

	// Fields
	private uint JNOHMIPLACA; // 0x138
	public bool TestDebug; // 0x13C
	private ResourceID BOPJBHAFCOC; // 0x140
	protected int LAHLNMMMMPJ; // 0x144
	protected int NMBJHHMMAHE; // 0x148
	protected float NCNLDGKMKDN; // 0x14C
	protected float FLACELHMIHO; // 0x150
	public Dictionary<HMGPJFPFGNN, int> m_HotPursuitScanDict; // 0x158

	// Properties
	public float HCLGKFIIHIJ { get; }
	public float GCMFFBJCFPM { get; }

	// Methods

	// RVA: 0x64B9FA8 Offset: 0x64B9FA8 VA: 0x64B9FA8 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64BA0BC Offset: 0x64BA0BC VA: 0x64BA0BC
	public ResourceID GetIconRes() { }

	// RVA: 0x64BA1A8 Offset: 0x64BA1A8 VA: 0x64BA1A8 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x64BA310 Offset: 0x64BA310 VA: 0x64BA310
	public void Init(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x64BA370 Offset: 0x64BA370 VA: 0x64BA370 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x64BA3D4 Offset: 0x64BA3D4 VA: 0x64BA3D4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x64B8CD0 Offset: 0x64B8CD0 VA: 0x64B8CD0 Slot: 89
	protected virtual void HANELAHOLGI() { }

	// RVA: 0x64BA4AC Offset: 0x64BA4AC VA: 0x64BA4AC Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x64B4D40 Offset: 0x64B4D40 VA: 0x64B4D40 Slot: 90
	protected virtual void IIMKIFPLHHE(int EPECAJIDFMG, int BIMNBPDIDFC) { }

	// RVA: 0x64BA6C4 Offset: 0x64BA6C4 VA: 0x64BA6C4
	private void HNAFCFAOJNL(int EPECAJIDFMG, int BIMNBPDIDFC) { }

	// RVA: 0x64BA754 Offset: 0x64BA754 VA: 0x64BA754 Slot: 36
	protected override int GetMaxRepDataCount() { }

	//  Slot: 91
	protected abstract FHMJGILHAIH LFMJIOHCKIC();

	// RVA: 0x64BA7B4 Offset: 0x64BA7B4 VA: 0x64BA7B4
	public float get_CDEndTime() { }

	// RVA: 0x64BA80C Offset: 0x64BA80C VA: 0x64BA80C
	public float get_UseCD() { }

	// RVA: 0x64BA86C Offset: 0x64BA86C VA: 0x64BA86C
	public int GetScanEnemyCountByPlayerID(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x64BA954 Offset: 0x64BA954 VA: 0x64BA954
	public void SetScanEnemyCountByPlayerID(HMGPJFPFGNN FOJGBPIKPAM, int MDAPKEGMOFA) { }

	// RVA: 0x64B4FD8 Offset: 0x64B4FD8 VA: 0x64B4FD8
	protected float DCPAKCLCLGG() { }

	// RVA: 0x64B51DC Offset: 0x64B51DC VA: 0x64B51DC
	protected void .ctor() { }

	// RVA: 0x64BAA34 Offset: 0x64BAA34 VA: 0x64BAA34
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x64BAA3C Offset: 0x64BAA3C VA: 0x64BAA3C
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x64BAA44 Offset: 0x64BAA44 VA: 0x64BAA44
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x64BAA4C Offset: 0x64BAA4C VA: 0x64BAA4C
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x64BAA54 Offset: 0x64BAA54 VA: 0x64BAA54
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x64BAA5C Offset: 0x64BAA5C VA: 0x64BAA5C
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }
}
