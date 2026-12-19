// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class UGCLevelWaterZone : BaseAutoGenIDLevelObject // TypeDefIndex: 36111
{

	// Fields
	private UGCTransformRepItem FDMFHBNPFGI; // 0x138
	private List<HMGPJFPFGNN> KDPKFEJOBJK; // 0x140
	private List<HMGPJFPFGNN> MPNDKCOKCIG; // 0x148
	private const float BEIGFPKPGPA = 0.8;
	private const float MOJEGBAKMGL = 1;
	private const float FGEECIMNGPD = 0.5;
	private const float JDIPLKGNJPC = 2;
	private const float BAMJDDPMECE = 0.01;
	private const float FEDBNCDFGGC = 1;
	private const string CEHNLLLNPDH = "shoal";
	private const string MNJIPOGHDBH = "water";
	private const string CLOFIKNCJKN = "waterland";
	public Collider ShoalTrigger; // 0x150
	public Collider WaterTrigger; // 0x158
	public Collider LandCollider; // 0x160
	private bool KGKCNJKDPGM; // 0x168
	private float FGAOKEOJNIO; // 0x16C

	// Properties
	public float NNNGJBLAALG { get; }

	// Methods

	// RVA: 0x664FA74 Offset: 0x664FA74 VA: 0x664FA74
	public float get_SwimSpeedScale() { }

	// RVA: 0x664FAD4 Offset: 0x664FAD4 VA: 0x664FAD4 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x664FB5C Offset: 0x664FB5C VA: 0x664FB5C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x664FBD4 Offset: 0x664FBD4 VA: 0x664FBD4
	private void EOAKLBBPHML() { }

	// RVA: 0x664FF28 Offset: 0x664FF28 VA: 0x664FF28
	private bool EMOLFFLLCPK() { }

	// RVA: 0x66502E8 Offset: 0x66502E8 VA: 0x66502E8
	private void OnDisable() { }

	// RVA: 0x6650784 Offset: 0x6650784 VA: 0x6650784 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x665035C Offset: 0x665035C VA: 0x665035C
	private void GALEPAPPBIA() { }

	// RVA: 0x665056C Offset: 0x665056C VA: 0x665056C
	private void PMDCFHGKDDE() { }

	// RVA: 0x6650988 Offset: 0x6650988 VA: 0x6650988
	public void AddPlayerInWater(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x6650CA0 Offset: 0x6650CA0 VA: 0x6650CA0
	public void AddPlayerInShoal(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x6650824 Offset: 0x6650824 VA: 0x6650824
	public void RevertPlayerSwimScale(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x6650B34 Offset: 0x6650B34 VA: 0x6650B34
	private void FOEBHDONAAD(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x6650E4C Offset: 0x6650E4C VA: 0x6650E4C Slot: 57
	public override void OnUGCEntityCreated(string GFHCKJJNHMI, string NNKBJEOGBEO) { }

	// RVA: 0x6650FD8 Offset: 0x6650FD8 VA: 0x6650FD8 Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x6651050 Offset: 0x6651050 VA: 0x6651050
	private void JKLOLEEDFCJ(Vector3 LMMICKKKMFH) { }

	// RVA: 0x66510EC Offset: 0x66510EC VA: 0x66510EC
	public void UpdateCollider(Vector3 LMMICKKKMFH) { }

	// RVA: 0x66512F0 Offset: 0x66512F0 VA: 0x66512F0 Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x6651404 Offset: 0x6651404 VA: 0x6651404
	public void .ctor() { }

	// RVA: 0x66514BC Offset: 0x66514BC VA: 0x66514BC
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x66514C4 Offset: 0x66514C4 VA: 0x66514C4
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x66514CC Offset: 0x66514CC VA: 0x66514CC
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x66514D4 Offset: 0x66514D4 VA: 0x66514D4
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x66514DC Offset: 0x66514DC VA: 0x66514DC
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x66514E4 Offset: 0x66514E4 VA: 0x66514E4
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
