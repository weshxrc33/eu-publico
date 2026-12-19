// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelHitAndExplodeGiftBox : BaseLevelObject, FDAJGPHKDCE, GALPJGEKELA // TypeDefIndex: 35560
{

	// Fields
	private const string FIOONENAFIJ = "Physics";
	private const string BOFGINOAFIK = "Graphics";
	private static readonly int LDLFIOLDIKO; // 0x0
	public Transform PhysicsRoot; // 0x138
	public Transform GraphicsRoot; // 0x140
	private HMGPJFPFGNN MIFNKOCPOPK; // 0x148
	private PIOHGKDIIHP FGBIKCMGDJC; // 0x160
	private ResourceID FMBCDFMOHIO; // 0x164
	private GameObject GNDFFCPPGIA; // 0x168
	private HitDetectColliderHelper OAPHNPNBFOH; // 0x170
	private Collider FEEDLKHFFHE; // 0x178
	private GameObject GPJOLBFGCKJ; // 0x180
	private Animator OOCGEBHFMHE; // 0x188
	private ICMNDJIGFLD FGPIAEFCDDF; // 0x190
	private float KPMOBAKDPCC; // 0x198
	private int KBDOCDAEFCI; // 0x19C
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x1A0

	// Properties
	protected override Transform JKBJKAJFIOM { get; }
	public bool MGGJOOBMILN { get; }
	public Collider JJIHKPIGKFK { get; set; }
	public bool DAHBOABJLAI { get; }
	public bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x63D8308 Offset: 0x63D8308 VA: 0x63D8308
	private void CMFCECHBMFA() { }

	// RVA: 0x63D849C Offset: 0x63D849C VA: 0x63D849C Slot: 54
	protected override Transform NNMKLHOHPGF() { }

	// RVA: 0x63D84FC Offset: 0x63D84FC VA: 0x63D84FC Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63D8584 Offset: 0x63D8584 VA: 0x63D8584 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x63D8EC8 Offset: 0x63D8EC8 VA: 0x63D8EC8 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x63D920C Offset: 0x63D920C VA: 0x63D920C Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x63D9310 Offset: 0x63D9310 VA: 0x63D9310 Slot: 17
	public override void ReUse() { }

	// RVA: 0x63D94A4 Offset: 0x63D94A4 VA: 0x63D94A4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63D97C0 Offset: 0x63D97C0 VA: 0x63D97C0 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63D9BDC Offset: 0x63D9BDC VA: 0x63D9BDC Slot: 92
	public bool IsVisible() { }

	// RVA: 0x63D9C44 Offset: 0x63D9C44 VA: 0x63D9C44 Slot: 93
	public bool IsStreamerVisible() { }

	// RVA: 0x63D9CB0 Offset: 0x63D9CB0 VA: 0x63D9CB0 Slot: 94
	public bool get_IsDead() { }

	// RVA: 0x63D9D18 Offset: 0x63D9D18 VA: 0x63D9D18 Slot: 95
	public float GetAttackableRadius() { }

	// RVA: 0x63D9D80 Offset: 0x63D9D80 VA: 0x63D9D80 Slot: 96
	public Vector3 GetAttackableCenterWS() { }

	// RVA: 0x63D9DFC Offset: 0x63D9DFC VA: 0x63D9DFC Slot: 97
	public Vector3 GetHitDamagePos() { }

	[CompilerGenerated]
	// RVA: 0x63D9E78 Offset: 0x63D9E78 VA: 0x63D9E78 Slot: 98
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x63D9E80 Offset: 0x63D9E80 VA: 0x63D9E80 Slot: 99
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x63D9E8C Offset: 0x63D9E8C VA: 0x63D9E8C Slot: 100
	public bool NeedAssit() { }

	// RVA: 0x63D9EE8 Offset: 0x63D9EE8 VA: 0x63D9EE8 Slot: 101
	public bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x63D9F60 Offset: 0x63D9F60 VA: 0x63D9F60 Slot: 102
	public bool IsSameTeamWithPlayerID(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x63D9FD4 Offset: 0x63D9FD4 VA: 0x63D9FD4 Slot: 103
	public bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x63DA030 Offset: 0x63DA030 VA: 0x63DA030 Slot: 104
	public bool get_IsMovableEntity() { }

	// RVA: 0x63DA08C Offset: 0x63DA08C VA: 0x63DA08C Slot: 105
	public bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x63DA0FC Offset: 0x63DA0FC VA: 0x63DA0FC Slot: 106
	public string GetUGCEntityID() { }

	// RVA: 0x63DA160 Offset: 0x63DA160 VA: 0x63DA160 Slot: 107
	public uint GetAttackableID() { }

	// RVA: 0x63DA1C4 Offset: 0x63DA1C4 VA: 0x63DA1C4 Slot: 108
	public JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x63DA220 Offset: 0x63DA220 VA: 0x63DA220 Slot: 109
	public void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x63DA6A0 Offset: 0x63DA6A0 VA: 0x63DA6A0
	private void PJEOECPKCLN(Vector3 LGBGNCDABPC) { }

	// RVA: 0x63DA8DC Offset: 0x63DA8DC VA: 0x63DA8DC Slot: 110
	public void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x63DAA58 Offset: 0x63DAA58 VA: 0x63DAA58 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63DAAB8 Offset: 0x63DAAB8 VA: 0x63DAAB8
	private void ONFCEBLILJA() { }

	// RVA: 0x63DAE48 Offset: 0x63DAE48 VA: 0x63DAE48
	private void NDNGJNKMIAM() { }

	// RVA: 0x63DAF84 Offset: 0x63DAF84 VA: 0x63DAF84
	private void FEBHMECPBKJ() { }

	// RVA: 0x63DB1BC Offset: 0x63DB1BC VA: 0x63DB1BC
	private void FDAKMIEHKIG() { }

	// RVA: 0x63D9518 Offset: 0x63D9518 VA: 0x63D9518
	private void NKHNODPIAMB() { }

	// RVA: 0x63DB5D4 Offset: 0x63DB5D4 VA: 0x63DB5D4
	private void COGAFDAMEEL(PIOHGKDIIHP BJGHPPJHNGP) { }

	// RVA: 0x63D937C Offset: 0x63D937C VA: 0x63D937C
	private void KGPLDJGNNBB() { }

	// RVA: 0x63D9834 Offset: 0x63D9834 VA: 0x63D9834
	private void MFEABJHBLKF() { }

	// RVA: 0x63DB6FC Offset: 0x63DB6FC VA: 0x63DB6FC
	private void FNHHMHOJHFP(LOKDKMGPAEF HKFDKOHDDEG) { }

	// RVA: 0x63D8A94 Offset: 0x63D8A94 VA: 0x63D8A94
	private void DHHLMHCIIHB(PIOHGKDIIHP FFLEOEHFAPG, PIOHGKDIIHP IHINFJPCEPJ) { }

	// RVA: 0x63DB7F0 Offset: 0x63DB7F0 VA: 0x63DB7F0
	private void KNFMFIFOCMG(PIOHGKDIIHP HNPLGIGIANI) { }

	// RVA: 0x63DB878 Offset: 0x63DB878 VA: 0x63DB878
	private void DEMPLFCEOJL(PIOHGKDIIHP FFLEOEHFAPG, PIOHGKDIIHP IHINFJPCEPJ) { }

	// RVA: 0x63DBCE4 Offset: 0x63DBCE4 VA: 0x63DBCE4
	private void LKEAFFNBMGA() { }

	// RVA: 0x63D88E0 Offset: 0x63D88E0 VA: 0x63D88E0
	private void AGNMMKPLGCG(IKPAFABMPHG LADAKFINDGC, ICMNDJIGFLD BNBFBFKBGMC) { }

	// RVA: 0x63D8CD4 Offset: 0x63D8CD4 VA: 0x63D8CD4
	private void OIFFAJEDPPG(ResourceID HDCDFLMHJPI, ResourceID DHGPHGIBOAB) { }

	// RVA: 0x63D9910 Offset: 0x63D9910 VA: 0x63D9910
	private bool MKPMMMIILEC() { }

	// RVA: 0x63DBEA0 Offset: 0x63DBEA0 VA: 0x63DBEA0
	private void KBLLHENGOHG() { }

	// RVA: 0x63DA634 Offset: 0x63DA634 VA: 0x63DA634 Slot: 111
	public bool CheckStateValid() { }

	// RVA: 0x63DC030 Offset: 0x63DC030 VA: 0x63DC030 Slot: 112
	public void SendHoldingMessage(bool DKDGGAAMLGE) { }

	// RVA: 0x63DC138 Offset: 0x63DC138 VA: 0x63DC138
	public float GetUsePrepareTime() { }

	// RVA: 0x63DC198 Offset: 0x63DC198 VA: 0x63DC198
	public void .ctor() { }

	// RVA: 0x63DC29C Offset: 0x63DC29C VA: 0x63DC29C
	private static void .cctor() { }

	// RVA: 0x63DC310 Offset: 0x63DC310 VA: 0x63DC310 Slot: 91
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }

	// RVA: 0x63DC374 Offset: 0x63DC374 VA: 0x63DC374
	public Transform <>iFixBaseProxy_NNMKLHOHPGF() { }

	// RVA: 0x63DC37C Offset: 0x63DC37C VA: 0x63DC37C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x63DC384 Offset: 0x63DC384 VA: 0x63DC384
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x63DC38C Offset: 0x63DC38C VA: 0x63DC38C
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }

	// RVA: 0x63DC394 Offset: 0x63DC394 VA: 0x63DC394
	public void <>iFixBaseProxy_ReUse() { }

	// RVA: 0x63DC39C Offset: 0x63DC39C VA: 0x63DC39C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63DC3A4 Offset: 0x63DC3A4 VA: 0x63DC3A4
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63DC3AC Offset: 0x63DC3AC VA: 0x63DC3AC
	public void <>iFixBaseProxy_OnAwake() { }
}
