// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
public class LevelMetropolisPoint : BaseLevelObject // TypeDefIndex: 36012
{

	// Fields
	public uint PointID; // 0x138
	public List<LevelMetropolisPoint> RelatedPoint; // 0x140
	protected GameObject DGAMPJHIOBB; // 0x148
	protected ResourceID JBOMLEPDLGL; // 0x150
	private ICNJIEAMKEM CBDIMICLONF; // 0x158
	private OFOEAAKAHBH AGMNCHGNILO; // 0x160
	private LevelMetropolisArea AJKOJAEJMBN; // 0x168
	private MOKJNAHGILJ FGBIKCMGDJC; // 0x170

	// Properties
	public ICNJIEAMKEM IPMHJAACANI { get; }
	public OFOEAAKAHBH FLELMMBMNHB { get; set; }
	public LevelMetropolisArea ECAKMOPPBBJ { get; }
	public MOKJNAHGILJ KMGBCFAFDIO { get; set; }

	// Methods

	// RVA: 0x66057E8 Offset: 0x66057E8 VA: 0x66057E8
	public ICNJIEAMKEM get_Config() { }

	// RVA: 0x6605848 Offset: 0x6605848 VA: 0x6605848
	public OFOEAAKAHBH get_PointType() { }

	// RVA: 0x66058A0 Offset: 0x66058A0 VA: 0x66058A0
	protected void DOBANEGNOHF(OFOEAAKAHBH JMBIHKHIHFF) { }

	// RVA: 0x6605908 Offset: 0x6605908 VA: 0x6605908
	public LevelMetropolisArea get_OwnerArea() { }

	// RVA: 0x6605960 Offset: 0x6605960 VA: 0x6605960
	public MOKJNAHGILJ get_State() { }

	// RVA: 0x66059C0 Offset: 0x66059C0 VA: 0x66059C0
	protected void JCAGBEOKJFH(MOKJNAHGILJ JMBIHKHIHFF) { }

	// RVA: 0x6605A28 Offset: 0x6605A28 VA: 0x6605A28
	public void HandleTakeDamage(uint KGNLEDPLCML, ushort PFLFKDEKGKC, uint IBPICOPFHBG, int BDKDICJPFBC) { }

	// RVA: 0x6605AE4 Offset: 0x6605AE4 VA: 0x6605AE4
	public void RegistArea(LevelMetropolisArea MOEPKEDBCNO) { }

	// RVA: 0x6605B54 Offset: 0x6605B54 VA: 0x6605B54
	public void StartAction(HMGPJFPFGNN FOJGBPIKPAM, uint JOOCDPMPJOC) { }

	// RVA: 0x6605C50 Offset: 0x6605C50 VA: 0x6605C50
	public bool CheckStartAction(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6605E20 Offset: 0x6605E20 VA: 0x6605E20
	public bool CheckCanTrackPoint() { }

	// RVA: 0x6605E94 Offset: 0x6605E94 VA: 0x6605E94 Slot: 89
	protected virtual bool KIKBGDELICH() { }

	// RVA: 0x6605EF4 Offset: 0x6605EF4 VA: 0x6605EF4 Slot: 90
	protected virtual void AILGIBEFFII() { }

	// RVA: 0x6606014 Offset: 0x6606014 VA: 0x6606014
	protected void HFHEPBGGJGD() { }

	// RVA: 0x660642C Offset: 0x660642C VA: 0x660642C
	protected void NMBHFLEHAOB() { }

	// RVA: 0x660630C Offset: 0x660630C VA: 0x660630C
	protected void BHDAFGBFHAG() { }

	// RVA: 0x660654C Offset: 0x660654C VA: 0x660654C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x66068D0 Offset: 0x66068D0 VA: 0x66068D0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6606958 Offset: 0x6606958 VA: 0x6606958 Slot: 91
	public virtual ResourceID GetHitSoundResID() { }

	// RVA: 0x6606A0C Offset: 0x6606A0C VA: 0x6606A0C Slot: 92
	protected virtual bool DOAEPMGONIF(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6606A78 Offset: 0x6606A78 VA: 0x6606A78 Slot: 93
	protected virtual void HONJGMAHNIE(HMGPJFPFGNN FOJGBPIKPAM, uint JOOCDPMPJOC) { }

	// RVA: 0x6606AFC Offset: 0x6606AFC VA: 0x6606AFC Slot: 94
	protected virtual void PIICLBMFPKL(uint KGNLEDPLCML, ushort PFLFKDEKGKC, uint IBPICOPFHBG, int BDKDICJPFBC) { }

	// RVA: 0x6606B90 Offset: 0x6606B90 VA: 0x6606B90
	public void .ctor() { }

	// RVA: 0x6606C04 Offset: 0x6606C04 VA: 0x6606C04
	public void <>iFixBaseProxy_OnAwake() { }
}
