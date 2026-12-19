// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelSpaceShield : BaseLevelObject // TypeDefIndex: 35863
{

	// Fields
	private PhyXShield CBHGHDIAKLN; // 0x138
	private bool MGHDLFDAJBP; // 0x140
	private HMGPJFPFGNN LIFHDAALINH; // 0x148
	public GameObject MeshColliderObj; // 0x160
	public GameObject SphereColliderObj; // 0x168
	public GameObject ColliderObject; // 0x170
	public Animation ShieldEffectAnim; // 0x178
	public Animator ShieldEndAnimator; // 0x180
	public MeshRenderer LowQualityMeshRenderer; // 0x188
	public MeshRenderer[] QualityMeshRenderer; // 0x190
	public GameObject LowHPVisualObject; // 0x198
	public string ANIMATION_CLIP_FRIEND_NAME; // 0x1A0
	public string ANIMATION_CLIP_ENEMY_NAME; // 0x1A8
	public const string ANIMATION_CLIP_FOLLOWSPACESHIELD_FRIEND_NAME = "AnimClip_FollowSpaceShield_Friend";
	public const string ANIMATION_CLIP_FOLLOWSPACESHIELD_ENEMY_NAME = "AnimClip_FollowSpaceShield_Enemy";
	public const string ANIMATION_CLIP_SUMMONER_START_NAME = "SF50_GP_Ingame_Summoner_Shield_Start";
	public const string ANIMATION_CLIP_SUMMONER_END_NAME = "SF50_GP_Ingame_Summoner_Shield_End";
	public const string ANIMATION_CLIP_MAPTHROWER_NAME = "VFX_Bounty_Shield_Start03";
	public const string ANIMATION_CLIP_TEAMGATHER_NAME = "VFX_TeamGather_Shield_Holder";
	public const string ANIMATION_CLIP_NBDEFENCESHIELD_NAME = "VFX_NBDefence_Shield_Start";
	private GameObject OGGPHLHOFNC; // 0x1B0
	private GameObject ADIBCEKECOC; // 0x1B8
	private const float FJGFKCLOCNP = 1;
	private static float DBOAJAFLBIN; // 0x0
	private MHEDBHOKOKH OPDFJNECAMA; // 0x1C0
	private float EDDJHFBOLDN; // 0x1C4
	private ResourceID OJDNKPLMJPM; // 0x1C8
	private string KIPMHOFKBCK; // 0x1D0
	private string CKBPGJJPBEG; // 0x1D8
	private bool DGFIMDLPHKA; // 0x1E0
	[CompilerGenerated]
	private uint <MEBGFCEGLME>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private uint <LNKAJCDJOBM>k__BackingField; // 0x1E8
	private const int LCEHBOKFKGL = 1;
	private bool ADACOJEHEDA; // 0x1EC
	private bool IJIBKBPIAII; // 0x1ED
	private bool CEDFLOEFBAA; // 0x1EE
	private uint BNJGPLIIILA; // 0x1F0
	[CompilerGenerated]
	private uint <NIIEELCNJKI>k__BackingField; // 0x1F4
	[CompilerGenerated]
	private GJDKFJLFOOI <PJBOHICLCJA>k__BackingField; // 0x1F8
	private VisualInstanceHolder GCFCGJLBBBD; // 0x200

	// Properties
	public HMGPJFPFGNN JHDICKMKFNC { get; }
	public MHEDBHOKOKH FPMGOCHMFJE { get; }
	public float FLGEOEJEMDI { get; set; }
	public uint CPDLPFMMJKO { get; set; }
	public uint ODAFMBHJDDB { get; set; }
	public uint KPHGGGLKECP { get; set; }
	public GJDKFJLFOOI IIELNCOJKOK { get; set; }

	// Methods

	// RVA: 0x656519C Offset: 0x656519C VA: 0x656519C
	public HMGPJFPFGNN get_OwnerPlayerID() { }

	// RVA: 0x656520C Offset: 0x656520C VA: 0x656520C
	public MHEDBHOKOKH get_SpaceShieldType() { }

	// RVA: 0x6565264 Offset: 0x6565264 VA: 0x6565264
	public float get_ShieldScale() { }

	// RVA: 0x65652C4 Offset: 0x65652C4 VA: 0x65652C4
	public void set_ShieldScale(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6565330 Offset: 0x6565330 VA: 0x6565330
	public uint get_HP() { }

	[CompilerGenerated]
	// RVA: 0x6565338 Offset: 0x6565338 VA: 0x6565338
	private void BHKOCFICFKK(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6565340 Offset: 0x6565340 VA: 0x6565340
	public uint get_m_EnableCollider() { }

	[CompilerGenerated]
	// RVA: 0x6565348 Offset: 0x6565348 VA: 0x6565348
	private void LBDDJKEMIML(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6565350 Offset: 0x6565350 VA: 0x6565350
	public uint get_MaxHP() { }

	[CompilerGenerated]
	// RVA: 0x6565358 Offset: 0x6565358 VA: 0x6565358
	private void LNNDMFDNOBL(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6565360 Offset: 0x6565360 VA: 0x6565360
	public GJDKFJLFOOI get_CurrentState() { }

	[CompilerGenerated]
	// RVA: 0x6565368 Offset: 0x6565368 VA: 0x6565368
	private void FOLNFKAJPII(GJDKFJLFOOI JMBIHKHIHFF) { }

	// RVA: 0x6565370 Offset: 0x6565370 VA: 0x6565370 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65653F8 Offset: 0x65653F8 VA: 0x65653F8 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6565458 Offset: 0x6565458 VA: 0x6565458
	public void Init(uint NCFPBOCHHOK, uint OJFBFONFOHF) { }

	// RVA: 0x6565ADC Offset: 0x6565ADC VA: 0x6565ADC
	public void InitPhyx() { }

	// RVA: 0x6565E68 Offset: 0x6565E68 VA: 0x6565E68 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6566084 Offset: 0x6566084 VA: 0x6566084 Slot: 89
	protected virtual void NMAOJIFFCHK(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x65663DC Offset: 0x65663DC VA: 0x65663DC Slot: 90
	protected virtual void OFPHPLBFDAP(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6566478 Offset: 0x6566478 VA: 0x6566478
	private static ResourceID HBCEAOFDLOB(MHEDBHOKOKH BPNHPIBNCJG, string IPHNBABODBE, string MILJNFJCBGD, bool AIHMIDOALMF = false) { }

	// RVA: 0x6566860 Offset: 0x6566860 VA: 0x6566860
	public static LevelSpaceShield CreateSpaceShiled(uint KMCEKOCGLNJ, uint FHGPCBHPPGL, uint NCFPBOCHHOK, uint OJFBFONFOHF, Vector3 NAMFLEDCGNB, Quaternion PKBAEGBAOEG, bool AIHMIDOALMF, bool FCLOLGIFKLN, int NCDDKNLPCIA, HMGPJFPFGNN HOFPBFNPHPD, MHEDBHOKOKH BPNHPIBNCJG = 0, string IPHNBABODBE, Nullable<Vector3> MIKKIMGJLHB, string MILJNFJCBGD) { }

	// RVA: 0x65677C4 Offset: 0x65677C4 VA: 0x65677C4
	public void PlayExtraVFX(string NPMLOFIILGN) { }

	// RVA: 0x65679B8 Offset: 0x65679B8 VA: 0x65679B8
	private void KICPDCLOKJH() { }

	// RVA: 0x6567A38 Offset: 0x6567A38 VA: 0x6567A38
	private bool HLFDIMBCBEK() { }

	// RVA: 0x6565D68 Offset: 0x6565D68 VA: 0x6565D68
	private void NJDGHHANIIC() { }

	// RVA: 0x6567C98 Offset: 0x6567C98 VA: 0x6567C98
	private void OHGPKEJFDCK(bool CAPDFCKBDLH) { }

	// RVA: 0x6567E0C Offset: 0x6567E0C VA: 0x6567E0C
	public void PlayStartAnim() { }

	// RVA: 0x6567F80 Offset: 0x6567F80 VA: 0x6567F80
	public bool IsShieldEffectVisible() { }

	// RVA: 0x656731C Offset: 0x656731C VA: 0x656731C
	public void SetShieldHighQuality(bool NKJBGGDEANL) { }

	// RVA: 0x65659BC Offset: 0x65659BC VA: 0x65659BC
	private void NDOBKMFIJLN() { }

	// RVA: 0x656615C Offset: 0x656615C VA: 0x656615C
	public void SetDecalEffect(bool NKJBGGDEANL) { }

	// RVA: 0x65680C8 Offset: 0x65680C8 VA: 0x65680C8 Slot: 39
	protected override void UnRegisterEntity() { }

	// RVA: 0x656813C Offset: 0x656813C VA: 0x656813C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65686E8 Offset: 0x65686E8 VA: 0x65686E8 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x656820C Offset: 0x656820C VA: 0x656820C
	public void DestroyShield(LNGCEMJLFII MKAGLAHMEAL) { }

	// RVA: 0x656980C Offset: 0x656980C VA: 0x656980C
	private void NGJMODJOBNI() { }

	// RVA: 0x6569A24 Offset: 0x6569A24 VA: 0x6569A24
	private void DPNGHDEPFMB() { }

	// RVA: 0x6569C00 Offset: 0x6569C00 VA: 0x6569C00 Slot: 71
	public override ResourceID GetOverrideMarkIconResId() { }

	// RVA: 0x65675F8 Offset: 0x65675F8 VA: 0x65675F8
	public void OnSpaceShieldCreate() { }

	// RVA: 0x6569D00 Offset: 0x6569D00 VA: 0x6569D00
	public static void PlayTechAirdropBreakSound(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x656744C Offset: 0x656744C VA: 0x656744C
	public void PlaySummonerShieldSound() { }

	// RVA: 0x65689C8 Offset: 0x65689C8 VA: 0x65689C8
	public void StopSummonerShieldSound() { }

	// RVA: 0x6568D68 Offset: 0x6568D68 VA: 0x6568D68
	private void ADCJANACMCA() { }

	// RVA: 0x6568EB0 Offset: 0x6568EB0 VA: 0x6568EB0
	private void EDFHPDGKEJB(float KJFCIJHFHHM) { }

	// RVA: 0x6568B78 Offset: 0x6568B78 VA: 0x6568B78
	private void FPJJPMIOIEM() { }

	// RVA: 0x6569E8C Offset: 0x6569E8C VA: 0x6569E8C Slot: 21
	public override void OnReUse() { }

	// RVA: 0x6569080 Offset: 0x6569080 VA: 0x6569080
	private void IEFPOEGONHC() { }

	// RVA: 0x65672B8 Offset: 0x65672B8 VA: 0x65672B8
	private bool OEPIEKFEFCA() { }

	// RVA: 0x6569FF8 Offset: 0x6569FF8 VA: 0x6569FF8 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x656A104 Offset: 0x656A104 VA: 0x656A104 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x656A1E4 Offset: 0x656A1E4 VA: 0x656A1E4
	private void GKBCINGCMJG() { }

	// RVA: 0x656A468 Offset: 0x656A468 VA: 0x656A468
	private void JEDFDOGMHBD() { }

	// RVA: 0x656A5D0 Offset: 0x656A5D0 VA: 0x656A5D0
	private string ILMDEOCMDAI() { }

	// RVA: 0x656564C Offset: 0x656564C VA: 0x656564C
	private void OGFOLMGIHAK() { }

	// RVA: 0x656A6E0 Offset: 0x656A6E0 VA: 0x656A6E0
	public void OnOwnerVisibleFlagChangeInTranningMode(int EGGNALLPGMI) { }

	// RVA: 0x6567AF4 Offset: 0x6567AF4 VA: 0x6567AF4
	public bool IsNeedShowSkillEffect() { }

	// RVA: 0x656AA78 Offset: 0x656AA78 VA: 0x656AA78
	private bool GLJJPPEAPCO(Player HKHKMGCPHAN) { }

	// RVA: 0x656AC00 Offset: 0x656AC00 VA: 0x656AC00
	private uint DFBOKKJIHNL(ResourceID MGLNGCPFCNP, Vector3 MIKKIMGJLHB, float LGLKKFLPMAJ = 2) { }

	// RVA: 0x6568754 Offset: 0x6568754 VA: 0x6568754
	private void KMDAGIIAHID(LNGCEMJLFII MKAGLAHMEAL) { }

	// RVA: 0x656ADF0 Offset: 0x656ADF0 VA: 0x656ADF0
	public void .ctor() { }

	// RVA: 0x656AEC4 Offset: 0x656AEC4 VA: 0x656AEC4
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x656AECC Offset: 0x656AECC VA: 0x656AECC
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x656AED4 Offset: 0x656AED4 VA: 0x656AED4
	public void <>iFixBaseProxy_UnRegisterEntity() { }

	// RVA: 0x656AEDC Offset: 0x656AEDC VA: 0x656AEDC
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x656AEE4 Offset: 0x656AEE4 VA: 0x656AEE4
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x656AEEC Offset: 0x656AEEC VA: 0x656AEEC
	public ResourceID <>iFixBaseProxy_GetOverrideMarkIconResId() { }

	// RVA: 0x656AEF4 Offset: 0x656AEF4 VA: 0x656AEF4
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x656AEFC Offset: 0x656AEFC VA: 0x656AEFC
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x656AF04 Offset: 0x656AF04 VA: 0x656AF04
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }
}
