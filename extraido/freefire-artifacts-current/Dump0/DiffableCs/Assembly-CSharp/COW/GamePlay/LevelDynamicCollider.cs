// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelDynamicCollider : BaseLevelObject // TypeDefIndex: 35486
{

	// Fields
	public static Dictionary<uint, uint> PendingEntityGameID2RepID; // 0x0
	public bool isDynamic; // 0x138
	public LKLFAEOFLBG colliderType; // 0x13C
	public GameObject hideModelOrVFX; // 0x140
	protected const uint IGJEPDGCDPM = 2;
	private Collider[] NBFGOIHFKEO; // 0x148
	public bool blockInitialValue; // 0x150
	public int DisableInLevelID; // 0x154
	public bool isDestructive; // 0x158
	public string prefabColliderResName; // 0x160
	private ResourceID LBMNDPPMOKN; // 0x168
	private uint AOJBPKLBMGP; // 0x16C
	private EntityVisualEffectManager OJALKDKIIOI; // 0x170
	private VisualInstanceHolder DNICHOPIBPG; // 0x178
	private uint FBHNCPDBMPG; // 0x180
	private float ACHJLLDIGMN; // 0x184
	private GameObject GAKLMJNMPIB; // 0x188

	// Properties
	public bool OLAFOBOLEIC { get; }

	// Methods

	// RVA: 0x639D568 Offset: 0x639D568 VA: 0x639D568
	public static void AddEntityGameID2RepID(uint IENLEFDKNNK, uint NBPIGFEDFMD) { }

	// RVA: 0x639D6C8 Offset: 0x639D6C8 VA: 0x639D6C8
	public static void RemoveEntityGameID2RepID(uint KFGDEKIJMHF) { }

	// RVA: 0x639D780 Offset: 0x639D780 VA: 0x639D780
	private EntityVisualEffectManager BNPEIJKAJJN() { }

	// RVA: 0x639D814 Offset: 0x639D814 VA: 0x639D814 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x639D89C Offset: 0x639D89C VA: 0x639D89C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x639DA0C Offset: 0x639DA0C VA: 0x639DA0C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x639DBFC Offset: 0x639DBFC VA: 0x639DBFC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x639DD9C Offset: 0x639DD9C VA: 0x639DD9C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x639DF0C Offset: 0x639DF0C VA: 0x639DF0C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x639DF6C Offset: 0x639DF6C VA: 0x639DF6C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x639E5C0 Offset: 0x639E5C0 VA: 0x639E5C0
	public void UpdatePropEnable() { }

	// RVA: 0x639E63C Offset: 0x639E63C VA: 0x639E63C
	public bool get_DynamicColliderEnable() { }

	// RVA: 0x639E734 Offset: 0x639E734 VA: 0x639E734
	private void BEAGMDEHNFB(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x639E7C8 Offset: 0x639E7C8 VA: 0x639E7C8
	private void IIOJPKGFLJE(bool PKDCMPPAHPC) { }

	// RVA: 0x639EAB0 Offset: 0x639EAB0 VA: 0x639EAB0 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x639EC94 Offset: 0x639EC94 VA: 0x639EC94 Slot: 89
	public virtual void SetIsEnabled(bool OCGPBOOMGCP) { }

	// RVA: 0x639EF0C Offset: 0x639EF0C VA: 0x639EF0C Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x639E284 Offset: 0x639E284 VA: 0x639E284
	public bool RegisterCustomStyleVfx(ResourceID AHDBPDKJKHK) { }

	// RVA: 0x639E868 Offset: 0x639E868 VA: 0x639E868
	private void FFIJAAEFDFJ() { }

	// RVA: 0x639EF84 Offset: 0x639EF84 VA: 0x639EF84
	private void IFBJACAOLJH(uint MABNMDCDBOG, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x639EE14 Offset: 0x639EE14 VA: 0x639EE14
	private void KCCOIAIFPJO(bool NKJBGGDEANL) { }

	// RVA: 0x639F81C Offset: 0x639F81C VA: 0x639F81C
	private void LKFINMLDOGJ(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x639F9D8 Offset: 0x639F9D8 VA: 0x639F9D8
	private VisualInstanceHolder BPGHFLMCGIL() { }

	// RVA: 0x639DB28 Offset: 0x639DB28 VA: 0x639DB28
	private void HPJBMNBOCCJ() { }

	// RVA: 0x639F634 Offset: 0x639F634 VA: 0x639F634
	private void HLPIDPJAHML() { }

	// RVA: 0x639DC90 Offset: 0x639DC90 VA: 0x639DC90
	private void BJFPMEKCEGN() { }

	// RVA: 0x639FA90 Offset: 0x639FA90 VA: 0x639FA90
	public void .ctor() { }

	// RVA: 0x639FB0C Offset: 0x639FB0C VA: 0x639FB0C
	private static void .cctor() { }

	// RVA: 0x639FBA0 Offset: 0x639FBA0 VA: 0x639FBA0
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x639FBA8 Offset: 0x639FBA8 VA: 0x639FBA8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x639FBB0 Offset: 0x639FBB0 VA: 0x639FBB0
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x639FBB8 Offset: 0x639FBB8 VA: 0x639FBB8
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x639FBC0 Offset: 0x639FBC0 VA: 0x639FBC0
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x639FBC8 Offset: 0x639FBC8 VA: 0x639FBC8
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x639FBD0 Offset: 0x639FBD0 VA: 0x639FBD0
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x639FBD8 Offset: 0x639FBD8 VA: 0x639FBD8
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PFBOAGEBBAJ // TypeDefIndex: 35485
{

	// Fields
	public int value__; // 0x0
	public const LevelDynamicCollider.PFBOAGEBBAJ Add = 0;
}
