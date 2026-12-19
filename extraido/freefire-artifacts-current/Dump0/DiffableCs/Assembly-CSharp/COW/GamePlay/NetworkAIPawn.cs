// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NetworkAIPawn : AttackableEntity, MOIBDFMJKDI, JEIKKKFPCIO // TypeDefIndex: 36825
{

	// Fields
	private float MLJFGBBEMBE; // 0x88
	private bool FEAJICKGAEP; // 0x8C
	private bool NJKPKCOEFNJ; // 0x8D
	private float PIEOHHHFPBN; // 0x90
	private Vector3 IKCBPDLKAMO; // 0x94
	protected Vector3 JBOMOGPIPPE; // 0xA0
	protected float BLHBCDPPKKD; // 0xAC
	protected HMGPJFPFGNN JDDGEGLJPPD; // 0xB0
	[CompilerGenerated]
	private int <FOAMAHBCNEF>k__BackingField; // 0xC8
	protected int FMGPJAHGDNN; // 0xCC
	[CompilerGenerated]
	private bool <BLEBELFHKPA>k__BackingField; // 0xD0
	protected string ELAEOPJOCGD; // 0xD8
	protected bool HKCDPEHEFJF; // 0xE0
	protected ITransformNode BOABJPBOPBA; // 0xE8
	protected ITransformNode GPGBNJFKDKB; // 0xF0
	protected NetworkAIPawnAnimBaseComponent MADOAEAKNLL; // 0xF8
	protected BoxCollider HBBBKAGDLHE; // 0x100
	protected AIPawnBodyMaterialComponent CKELGNBHLGM; // 0x108
	public static float DEFAULT_BODY_RADIUS; // 0x0
	protected CapsuleCollider NDICJKDEIND; // 0x110
	protected NetworkAIPawn.JKPJLEEJCKM DINLOOKGCDN; // 0x118
	protected FAFNICFBPHC HJHEMLPEKLE; // 0x120
	protected CEOIMCHLBJK GMOEBEGCLBB; // 0x160
	protected uint ANAKICFGKPM; // 0x170
	protected CKPLHKHCOHA KLBANNPLPBO; // 0x178
	protected uint DAFELHBDIIL; // 0x1A8
	protected GEAKAEFDPID LHEDCDEIPGK; // 0x1B0
	protected OBJBDFBGKNA NPGMAIDMNCI; // 0x1B8
	protected Dictionary<int, KCDINBPJGMC> FBCMOKIHAEF; // 0x1C0
	protected bool BCDNEEDPNBF; // 0x1C8
	protected uint AILBGIAMODD; // 0x1CC
	protected NetworkAIPawn.FNIOKOCMLBN IDAGHNBHDMD; // 0x1D0
	protected float OMCOFNOLKMK; // 0x1D8
	protected bool DEKIBKNMMDM; // 0x1DC
	[CompilerGenerated]
	private bool <GHHFKNMFINM>k__BackingField; // 0x1DD
	[CompilerGenerated]
	private bool <IKJEDOBPNHP>k__BackingField; // 0x1DE
	private uint LFPBCHGDIGB; // 0x1E0
	private uint JLKKLKDJPOF; // 0x1E4
	[CompilerGenerated]
	private bool <LDDLEAMGMID>k__BackingField; // 0x1E8
	public ILCDINCNHLG m_zombieSyncEvent; // 0x1F0
	[CompilerGenerated]
	private float <MMFKKJMMHPD>k__BackingField; // 0x1F8
	[CompilerGenerated]
	private bool <AGAGMNHMEAL>k__BackingField; // 0x1FC
	[CompilerGenerated]
	private bool <DIJOFHBDHOE>k__BackingField; // 0x1FD
	[CompilerGenerated]
	private bool <GOJJHNFMPNH>k__BackingField; // 0x1FE
	public bool m_IsSkillGod; // 0x1FF
	private int KAHCBEPEKLB; // 0x200
	public string AIName; // 0x208
	protected Dictionary<byte, Vector2> HPCMMJLJIAE; // 0x210
	private GhostShadowEffectPlayer ILLEGGCPGPI; // 0x218
	private bool NABKLCFHGNM; // 0x220
	private int FDEHHHEHKBD; // 0x224
	protected Transform BACAOLJPCMO; // 0x228
	public bool IsNeedFixPostion; // 0x230
	public bool FixPositionForVehicle; // 0x231
	private static readonly Dictionary<int, int> MMGCOFAMAOE; // 0x8
	private Dictionary<int, bool> MIIHFGPKFOP; // 0x238
	protected float IELFCIGJMJL; // 0x240
	protected Vector3 ABKGJBINHHF; // 0x244
	protected float EHOKCJINIGP; // 0x250
	protected bool MAMNCGONHCB; // 0x254
	private GameObject HMAPGPCEFJE; // 0x258
	private Collider[] PMHNALMDOPJ; // 0x260
	private float LJJGGDPAHPN; // 0x268
	protected bool GJBOOOJENFB; // 0x26C
	private List<ReusableObject> PMIDJMHFMOA; // 0x270
	private Coroutine NOJLNCDEFIL; // 0x278
	private string JANJDCFJMDH; // 0x280
	private string NIIIPFIDDCE; // 0x288
	private string BOMDPEONIPO; // 0x290
	private string BLPPIHJOMHH; // 0x298
	private UGCDummyAIPawnAnim GCIHLPPECGF; // 0x2A0
	protected NetworkAIPawnAnimBaseComponent APHIAGHILGG; // 0x2A8
	private UGCAimAssistEntityRepItem PKCIJDONAIC; // 0x2B0
	private UGCAnimationControllerEntity MNPDJMEFGEN; // 0x2B8
	private GameObject AKAKPLMBPGL; // 0x2C0
	private uint BLBJFICHEIN; // 0x2C8
	private ResourceID CFKONLCHJEK; // 0x2CC

	// Properties
	public float CIIPAAFLGGJ { get; set; }
	public float DKIKKPMOPNH { get; }
	public Vector3 HFELBCBHFDM { get; }
	public HMGPJFPFGNN HMGPJFPFGNN { get; set; }
	public int PHCNIJNIOBJ { get; set; }
	public int APPOLPELJDK { get; set; }
	public bool BHKHNIGOFMF { get; set; }
	public string HLBIIMCAOHA { get; set; }
	public NetworkAIPawnAnimBaseComponent DPBOHJHJLCI { get; }
	public AIPawnBodyMaterialComponent ABIMLPHAGKJ { get; }
	public Transform PCKFLLKCCBB { get; }
	public Transform KFCHPDMNEOF { get; }
	public virtual Transform FACGABHEHNM { get; }
	public bool DKCGEDICNJG { get; }
	protected float HMMHJKJCEFO { get; set; }
	public bool GBGCKKJOOJH { get; set; }
	public bool EKJPEPOLIDH { get; set; }
	public uint CELICJLLOMK { get; }
	public uint DHKDHFCIIHK { get; }
	public virtual int HOMEOCNIOMC { get; set; }
	public virtual JEOELELHMJM AEBDMKHLHNP { get; set; }
	public bool ECDIMBLOKGB { get; set; }
	public float OLFECFKNJCN { get; set; }
	public bool DKKENPFFANF { get; set; }
	public bool JEGHCDNFJGK { get; set; }
	public bool HOFNECADIFP { get; set; }
	public bool JMLFJBIFBME { get; set; }
	public int ODANMGIBDMF { get; }
	public bool POJFLFEMNDK { get; }
	public int FOFDCAAGAPP { get; }
	public Vector3 CIIBADFCFHN { get; set; }
	public float PCCNDLAHIBB { get; }
	public override bool APDDBBOIFFM { get; }
	private bool OBINKJOFBHM { get; }

	// Methods

	// RVA: 0x69C41DC Offset: 0x69C41DC VA: 0x69C41DC
	public void set_ExplodeEffectScale(float JMBIHKHIHFF) { }

	// RVA: 0x69C4250 Offset: 0x69C4250 VA: 0x69C4250
	public float get_ExplodeEffectScale() { }

	// RVA: 0x69C42A8 Offset: 0x69C42A8 VA: 0x69C42A8 Slot: 10
	public override void InitEntityInfo() { }

	// RVA: 0x69C43C4 Offset: 0x69C43C4 VA: 0x69C43C4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x69C4424 Offset: 0x69C4424 VA: 0x69C4424
	public float get_TopIconHeight() { }

	// RVA: 0x69C447C Offset: 0x69C447C VA: 0x69C447C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x69C497C Offset: 0x69C497C VA: 0x69C497C Slot: 83
	protected virtual void NMAOJIFFCHK(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x69C4D88 Offset: 0x69C4D88 VA: 0x69C4D88 Slot: 84
	protected virtual void GANDEICHIED(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x69C4A28 Offset: 0x69C4A28 VA: 0x69C4A28
	private void NKGAAJBJJIP(uint JOJKBCJACNO, uint OJFBFONFOHF) { }

	// RVA: 0x69C4EF8 Offset: 0x69C4EF8 VA: 0x69C4EF8 Slot: 78
	public override bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x69C4F98 Offset: 0x69C4F98 VA: 0x69C4F98 Slot: 62
	public override Vector3 GetAttackableCenterWS() { }

	// RVA: 0x69C50E0 Offset: 0x69C50E0 VA: 0x69C50E0 Slot: 63
	public override float GetAttackableRadius() { }

	// RVA: 0x69C5140 Offset: 0x69C5140 VA: 0x69C5140
	public Vector3 get_PlayerHUDHeadPosition() { }

	// RVA: 0x69C51DC Offset: 0x69C51DC VA: 0x69C51DC
	public bool ShowDamageInHitPosition() { }

	// RVA: 0x69C5374 Offset: 0x69C5374 VA: 0x69C5374 Slot: 64
	public override Vector3 GetHitDamagePos() { }

	// RVA: 0x69C4E34 Offset: 0x69C4E34 VA: 0x69C4E34
	public HMGPJFPFGNN get_PlayerID() { }

	// RVA: 0x69C53FC Offset: 0x69C53FC VA: 0x69C53FC
	protected void GBPKPOMAMHB(HMGPJFPFGNN JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5488 Offset: 0x69C5488 VA: 0x69C5488
	public int get_TeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x69C5490 Offset: 0x69C5490 VA: 0x69C5490
	public void set_TeamIndex(int JMBIHKHIHFF) { }

	// RVA: 0x69C436C Offset: 0x69C436C VA: 0x69C436C
	public int get_AIType() { }

	// RVA: 0x69C5498 Offset: 0x69C5498 VA: 0x69C5498
	public void set_AIType(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C54F8 Offset: 0x69C54F8 VA: 0x69C54F8
	public bool get_IsBoss() { }

	[CompilerGenerated]
	// RVA: 0x69C5500 Offset: 0x69C5500 VA: 0x69C5500
	public void set_IsBoss(bool JMBIHKHIHFF) { }

	// RVA: 0x69C5508 Offset: 0x69C5508 VA: 0x69C5508
	public string get_NickName() { }

	// RVA: 0x69C5560 Offset: 0x69C5560 VA: 0x69C5560
	protected void KELIBOOHBEI(string JMBIHKHIHFF) { }

	// RVA: 0x69C55D0 Offset: 0x69C55D0 VA: 0x69C55D0
	public NetworkAIPawnAnimBaseComponent get_AnimComponent() { }

	// RVA: 0x69C5630 Offset: 0x69C5630 VA: 0x69C5630
	public AIPawnBodyMaterialComponent get_AIMatComponent() { }

	// RVA: 0x69C5690 Offset: 0x69C5690 VA: 0x69C5690
	public Transform get_HeadTF() { }

	// RVA: 0x69C579C Offset: 0x69C579C VA: 0x69C579C
	public Transform get_HipTF() { }

	// RVA: 0x69C58A8 Offset: 0x69C58A8 VA: 0x69C58A8 Slot: 85
	public virtual Transform get_SkillSoundTF() { }

	// RVA: 0x69C5918 Offset: 0x69C5918 VA: 0x69C5918
	public bool get_IsPlayingSkill() { }

	// RVA: 0x69C5978 Offset: 0x69C5978 VA: 0x69C5978
	public void set_RecoverFromHitFlyTime(float JMBIHKHIHFF) { }

	// RVA: 0x69C59EC Offset: 0x69C59EC VA: 0x69C59EC
	protected float PHDFGPILBDB() { }

	// RVA: 0x69C5A44 Offset: 0x69C5A44 VA: 0x69C5A44
	protected bool HBNJGJLGAAK() { }

	[CompilerGenerated]
	// RVA: 0x69C5AFC Offset: 0x69C5AFC VA: 0x69C5AFC
	public bool get_IsExploding() { }

	[CompilerGenerated]
	// RVA: 0x69C5B04 Offset: 0x69C5B04 VA: 0x69C5B04
	public void set_IsExploding(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5B0C Offset: 0x69C5B0C VA: 0x69C5B0C
	public bool get_IsExplosiveChasing() { }

	[CompilerGenerated]
	// RVA: 0x69C5B14 Offset: 0x69C5B14 VA: 0x69C5B14
	public void set_IsExplosiveChasing(bool JMBIHKHIHFF) { }

	// RVA: 0x69C5B1C Offset: 0x69C5B1C VA: 0x69C5B1C
	public uint get_MaxHp() { }

	// RVA: 0x69C5B74 Offset: 0x69C5B74 VA: 0x69C5B74
	public uint get_CurrHP() { }

	// RVA: 0x69C5BCC Offset: 0x69C5BCC VA: 0x69C5BCC Slot: 86
	public virtual int get_CurrShieldHP() { }

	// RVA: 0x69C5C28 Offset: 0x69C5C28 VA: 0x69C5C28 Slot: 87
	public virtual void set_CurrShieldHP(int JMBIHKHIHFF) { }

	// RVA: 0x69C5C8C Offset: 0x69C5C8C VA: 0x69C5C8C Slot: 88
	public virtual JEOELELHMJM get_CurrShieldStatus() { }

	// RVA: 0x69C5CE0 Offset: 0x69C5CE0 VA: 0x69C5CE0 Slot: 89
	public virtual void set_CurrShieldStatus(JEOELELHMJM JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5D44 Offset: 0x69C5D44 VA: 0x69C5D44
	public bool get_IsKeepKnockdown() { }

	[CompilerGenerated]
	// RVA: 0x69C5D4C Offset: 0x69C5D4C VA: 0x69C5D4C
	public void set_IsKeepKnockdown(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5D54 Offset: 0x69C5D54 VA: 0x69C5D54
	public float get_SkillHitDamageScale() { }

	[CompilerGenerated]
	// RVA: 0x69C5D5C Offset: 0x69C5D5C VA: 0x69C5D5C
	public void set_SkillHitDamageScale(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5D64 Offset: 0x69C5D64 VA: 0x69C5D64
	public bool get_SimRotationLocally() { }

	[CompilerGenerated]
	// RVA: 0x69C5D6C Offset: 0x69C5D6C VA: 0x69C5D6C
	public void set_SimRotationLocally(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5D74 Offset: 0x69C5D74 VA: 0x69C5D74
	public bool get_SimMovingLocally() { }

	[CompilerGenerated]
	// RVA: 0x69C5D7C Offset: 0x69C5D7C VA: 0x69C5D7C
	public void set_SimMovingLocally(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69C5D84 Offset: 0x69C5D84 VA: 0x69C5D84
	public bool get_SimTeleport() { }

	[CompilerGenerated]
	// RVA: 0x69C5D8C Offset: 0x69C5D8C VA: 0x69C5D8C
	public void set_SimTeleport(bool JMBIHKHIHFF) { }

	// RVA: 0x69C5D94 Offset: 0x69C5D94 VA: 0x69C5D94
	public bool get_IsSkillGod() { }

	// RVA: 0x69C5DF4 Offset: 0x69C5DF4 VA: 0x69C5DF4
	public void set_IsSkillGod(bool JMBIHKHIHFF) { }

	// RVA: 0x69C6088 Offset: 0x69C6088 VA: 0x69C6088
	public int get_AISkinID() { }

	// RVA: 0x69C4EA0 Offset: 0x69C4EA0 VA: 0x69C4EA0
	public bool get_IsShowEliteHP() { }

	// RVA: 0x69C60E0 Offset: 0x69C60E0 VA: 0x69C60E0
	public int get_TransformLevel() { }

	// RVA: 0x69C6140 Offset: 0x69C6140 VA: 0x69C6140 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x69C61B0 Offset: 0x69C61B0 VA: 0x69C61B0 Slot: 90
	public virtual void CreateInit(Transform DNJDEBJMCGP, ENOAOPGJCAB PJCHPJOHBAA) { }

	// RVA: 0x69C6C7C Offset: 0x69C6C7C VA: 0x69C6C7C Slot: 91
	public virtual void ReuseInit(Transform DNJDEBJMCGP, ENOAOPGJCAB PJCHPJOHBAA) { }

	// RVA: 0x69C7C1C Offset: 0x69C7C1C VA: 0x69C7C1C Slot: 92
	protected virtual void NKPNIPEKIPF(ushort GKBFDBHCABE) { }

	// RVA: 0x69C7EBC Offset: 0x69C7EBC VA: 0x69C7EBC Slot: 93
	protected virtual void IJPCJNBAACL(ushort NFGODEOKJDM) { }

	// RVA: 0x69C7B30 Offset: 0x69C7B30 VA: 0x69C7B30
	private void ONKNIMBPNJM() { }

	// RVA: 0x69C625C Offset: 0x69C625C VA: 0x69C625C
	protected void APPFDGHPBMA(ENOAOPGJCAB PJCHPJOHBAA) { }

	// RVA: 0x69C822C Offset: 0x69C822C VA: 0x69C822C Slot: 94
	protected virtual void DLOCABBPOEF() { }

	// RVA: 0x69C8790 Offset: 0x69C8790 VA: 0x69C8790 Slot: 95
	protected virtual void MJFOLHJAOHG(Transform CDHOHPLEAOL) { }

	// RVA: 0x69C8DB0 Offset: 0x69C8DB0 VA: 0x69C8DB0
	protected void OEKDCNDJAPH(NetworkAIPawnAnimComponent MCDCKBMJDCJ) { }

	// RVA: 0x69C8078 Offset: 0x69C8078 VA: 0x69C8078
	protected void FMGMNJOLBED() { }

	// RVA: 0x69C7854 Offset: 0x69C7854 VA: 0x69C7854
	protected void BFAOMNANCDN(List<KHKHBGDCOIM> DKEBKBBOKPJ) { }

	// RVA: 0x69C90D0 Offset: 0x69C90D0 VA: 0x69C90D0
	protected float EIAJCODMHEA(LLKBKJNHFAO.EFGFICOOHDK NFGODEOKJDM) { }

	// RVA: 0x69C8F34 Offset: 0x69C8F34 VA: 0x69C8F34
	private float NMJDGAIKGPI() { }

	// RVA: 0x69C7768 Offset: 0x69C7768 VA: 0x69C7768
	public void SetCollisionEnable(bool NKJBGGDEANL) { }

	// RVA: 0x69C74BC Offset: 0x69C74BC VA: 0x69C74BC
	protected void FHHOFDBPFDN() { }

	// RVA: 0x69C91D4 Offset: 0x69C91D4 VA: 0x69C91D4
	public GameObject GetGameObject() { }

	// RVA: 0x69C9230 Offset: 0x69C9230 VA: 0x69C9230
	public Vector3 get_Velocity() { }

	// RVA: 0x69C9294 Offset: 0x69C9294 VA: 0x69C9294
	public void set_Velocity(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x69C9324 Offset: 0x69C9324 VA: 0x69C9324
	public void SyncAIMove(JGCGIIOOILC DHOAGPPIFPJ) { }

	// RVA: 0x69C97E8 Offset: 0x69C97E8 VA: 0x69C97E8
	public void SyncAISkillData(CFNFENBHFMH DHOAGPPIFPJ) { }

	// RVA: 0x69C9D20 Offset: 0x69C9D20 VA: 0x69C9D20
	public KCDINBPJGMC GetSkill(HFNHHJILEMM NFGODEOKJDM) { }

	// RVA: 0x69C9DEC Offset: 0x69C9DEC VA: 0x69C9DEC
	public void Explode() { }

	// RVA: 0x69C9E40 Offset: 0x69C9E40 VA: 0x69C9E40 Slot: 96
	protected virtual void MJHLOLJPIFI() { }

	// RVA: 0x69C9FAC Offset: 0x69C9FAC VA: 0x69C9FAC
	public void Dead(int DOFLFJHAKDA, HMGPJFPFGNN JMFBIBMAPGC, bool IFMANLDLCEO = false, bool FIJIBANGLBI = false) { }

	// RVA: 0x69CB3A8 Offset: 0x69CB3A8 VA: 0x69CB3A8
	private void CBEKCFOIJBP(bool FIJIBANGLBI) { }

	// RVA: 0x69CB8C0 Offset: 0x69CB8C0 VA: 0x69CB8C0
	private void JJIBELMBDMF(float OIOJACEGEFG) { }

	// RVA: 0x69CB610 Offset: 0x69CB610 VA: 0x69CB610
	private float MPNFONCIGKP() { }

	// RVA: 0x69C7F6C Offset: 0x69C7F6C VA: 0x69C7F6C
	public void ChangeToKnockdownBev(bool PAANFJADHOE) { }

	// RVA: 0x69CBA9C Offset: 0x69CBA9C VA: 0x69CBA9C Slot: 97
	protected virtual void OAKKEAAHEKF() { }

	// RVA: 0x69CBAF0 Offset: 0x69CBAF0 VA: 0x69CBAF0
	public void OnRecyle() { }

	// RVA: 0x69CBFD8 Offset: 0x69CBFD8 VA: 0x69CBFD8 Slot: 39
	protected override void UnRegisterEntity() { }

	// RVA: 0x69CC04C Offset: 0x69CC04C VA: 0x69CC04C Slot: 98
	public virtual void UpdateBehavior(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69CC220 Offset: 0x69CC220 VA: 0x69CC220 Slot: 99
	public virtual void UpdateKinematics(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69CC2E0 Offset: 0x69CC2E0 VA: 0x69CC2E0 Slot: 100
	public virtual void PostUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69CC50C Offset: 0x69CC50C VA: 0x69CC50C Slot: 101
	public virtual void PlayWalkSound() { }

	// RVA: 0x69CC6D0 Offset: 0x69CC6D0 VA: 0x69CC6D0
	private bool AFFGAIEIEBJ() { }

	// RVA: 0x69CC4B8 Offset: 0x69CC4B8 VA: 0x69CC4B8
	private void JMHJPAIHDMP() { }

	// RVA: 0x69CC724 Offset: 0x69CC724 VA: 0x69CC724
	public Vector3 FixPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x69CCA98 Offset: 0x69CCA98 VA: 0x69CCA98
	private bool FMNCMNLLKCC() { }

	// RVA: 0x69CCAF8 Offset: 0x69CCAF8 VA: 0x69CCAF8 Slot: 102
	public virtual void OnSkillPhaseEnter(HNKALMBMGOK OFJEOKKKENL, HFNHHJILEMM EEMKBMKGCBG, float KMMNAAAMEPD, float BLIPENIAGCB, bool FHPAFCFGJAO) { }

	// RVA: 0x69CCC48 Offset: 0x69CCC48 VA: 0x69CCC48 Slot: 103
	public virtual void OnSkillPhaseExit(HNKALMBMGOK OFJEOKKKENL, HFNHHJILEMM EEMKBMKGCBG) { }

	// RVA: 0x69CCCB8 Offset: 0x69CCCB8 VA: 0x69CCCB8
	public void UpdateSkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK OFJEOKKKENL, int IFEBNKNOCCH, float MFADCLLBMHB) { }

	// RVA: 0x69CCDFC Offset: 0x69CCDFC VA: 0x69CCDFC Slot: 104
	protected virtual bool ACECJDHDHIL(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69CCEAC Offset: 0x69CCEAC VA: 0x69CCEAC Slot: 105
	protected virtual bool HBNNLIAHNNE() { }

	// RVA: 0x69CCF70 Offset: 0x69CCF70 VA: 0x69CCF70 Slot: 106
	protected virtual void OEDCBHLNENI(float JGPEBEGNBGC, float JFNNEFJACOK, bool DCKDPDGDGJM) { }

	// RVA: 0x69CD78C Offset: 0x69CD78C VA: 0x69CD78C
	private void GODMKJLELDE() { }

	[IDTag(1)]
	// RVA: 0x69CD838 Offset: 0x69CD838 VA: 0x69CD838 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	[IDTag(0)]
	// RVA: 0x69CD9D8 Offset: 0x69CD9D8 VA: 0x69CD9D8 Slot: 107
	public virtual void TakeDamage(int KINDDAJAODF, HMGPJFPFGNN JMFBIBMAPGC, EMCCNFPLHJJ NBCEFJNLMLL, FIDHDOHBNGM FGIAFHLLFHE = 0, int BDKDICJPFBC = -1, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0, AIKKFGIADLN FNIELMFKOPC) { }

	// RVA: 0x69CE6B8 Offset: 0x69CE6B8 VA: 0x69CE6B8 Slot: 108
	protected virtual void OPCNLCEEKBF(int PPFKFMKGLCL, FIDHDOHBNGM JFIJGNNLLBK) { }

	// RVA: 0x69CE524 Offset: 0x69CE524 VA: 0x69CE524
	private void DFLAPEJGFGM(FIDHDOHBNGM OIMLAEIJDAB, Player LNNELHKPJFC) { }

	// RVA: 0x69CE918 Offset: 0x69CE918 VA: 0x69CE918 Slot: 109
	protected virtual bool LFILJLPFKAC(FIDHDOHBNGM JFIJGNNLLBK) { }

	// RVA: 0x69CAE78 Offset: 0x69CAE78 VA: 0x69CAE78
	public void ShowMatchAICoinAnimation() { }

	// RVA: 0x69CE97C Offset: 0x69CE97C VA: 0x69CE97C
	public bool IsAnimationPlaying(int GMNFOKAPAHO, string AJMECPJJKMB) { }

	// RVA: 0x69CE9F8 Offset: 0x69CE9F8 VA: 0x69CE9F8 Slot: 110
	public virtual Vector3 GetHeadPosition() { }

	// RVA: 0x69CEBE4 Offset: 0x69CEBE4 VA: 0x69CEBE4 Slot: 111
	public virtual Vector3 GetHipPosition() { }

	// RVA: 0x69CEDD0 Offset: 0x69CEDD0 VA: 0x69CEDD0
	public void PushAISyncedStateData(object LADAKFINDGC, uint OPDKCEKJAFJ) { }

	// RVA: 0x69CF084 Offset: 0x69CF084 VA: 0x69CF084
	public void StartHitfly() { }

	// RVA: 0x69CF2C4 Offset: 0x69CF2C4 VA: 0x69CF2C4
	public void StopHitfly() { }

	// RVA: 0x69CF3E8 Offset: 0x69CF3E8 VA: 0x69CF3E8 Slot: 112
	protected virtual bool OAHBONMFJEH() { }

	// RVA: 0x69CF5C4 Offset: 0x69CF5C4 VA: 0x69CF5C4 Slot: 113
	protected virtual bool NJJCJMMGABI() { }

	// RVA: 0x69CF630 Offset: 0x69CF630 VA: 0x69CF630 Slot: 114
	protected virtual bool BAMDFGOKOOO() { }

	// RVA: 0x69CF688 Offset: 0x69CF688 VA: 0x69CF688 Slot: 115
	protected virtual void OGNEJGEBLOA() { }

	// RVA: 0x69C7590 Offset: 0x69C7590 VA: 0x69C7590
	protected void EBENHLOOGHF(ResourceID BPKHAGEHPGH, Vector3 NAMFLEDCGNB, float MIKKIMGJLHB = 1) { }

	[IDTag(0)]
	// RVA: 0x69CB164 Offset: 0x69CB164 VA: 0x69CB164
	public void PlayAshot(ResourceID MGLNGCPFCNP, EAudioGroupType NFGODEOKJDM = 2, bool ACKPKHJGMAJ = true, float MPILFDEDJMJ = 1) { }

	[IDTag(1)]
	// RVA: 0x69CF6DC Offset: 0x69CF6DC VA: 0x69CF6DC
	public void PlayAshot(ResourceID MGLNGCPFCNP, ResourceID FMCAKNKEAAE, EAudioGroupType NFGODEOKJDM = 2, bool ACKPKHJGMAJ = true, float MPILFDEDJMJ = 1) { }

	// RVA: 0x69CF8F8 Offset: 0x69CF8F8 VA: 0x69CF8F8
	public GameObject Play3DLoopSFX(ResourceID MGLNGCPFCNP, float MPILFDEDJMJ = 1) { }

	// RVA: 0x69CFAAC Offset: 0x69CFAAC VA: 0x69CFAAC
	public void Stop3DLoopSFX(GameObject COOLFKKKDAK) { }

	// RVA: 0x69CFBC8 Offset: 0x69CFBC8 VA: 0x69CFBC8 Slot: 74
	public override uint GetAttackableID() { }

	// RVA: 0x69CFCD8 Offset: 0x69CFCD8 VA: 0x69CFCD8 Slot: 75
	public override JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x69CFD38 Offset: 0x69CFD38 VA: 0x69CFD38
	public void PlayEffect(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x69CFEE4 Offset: 0x69CFEE4 VA: 0x69CFEE4
	public void PlayAnimEffect(string NBHIGLOADEJ) { }

	// RVA: 0x69D0004 Offset: 0x69D0004 VA: 0x69D0004
	public void PlayAnimSound(string NBHIGLOADEJ) { }

	// RVA: 0x69D0130 Offset: 0x69D0130 VA: 0x69D0130
	public bool CanUseShadowEffect() { }

	// RVA: 0x69D0270 Offset: 0x69D0270 VA: 0x69D0270
	public void PlayShadowEffect(bool ICDJABHGKAC = true, float BDIDJKMDOPM = 0, float GBGMKCLMFLG = 0) { }

	// RVA: 0x69D03B4 Offset: 0x69D03B4 VA: 0x69D03B4
	public void StopShadowEffect() { }

	// RVA: 0x69D048C Offset: 0x69D048C VA: 0x69D048C
	public void DisActiveExistShadowEffect() { }

	// RVA: 0x69D0564 Offset: 0x69D0564 VA: 0x69D0564
	public void ShowModel() { }

	// RVA: 0x69D0690 Offset: 0x69D0690 VA: 0x69D0690
	public void HideModel() { }

	// RVA: 0x69D07BC Offset: 0x69D07BC VA: 0x69D07BC
	public void DisableColliders() { }

	// RVA: 0x69D0864 Offset: 0x69D0864 VA: 0x69D0864
	public void EnableColliders() { }

	// RVA: 0x69D090C Offset: 0x69D090C VA: 0x69D090C
	public void OnPRIStateIndexChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x69D0A4C Offset: 0x69D0A4C VA: 0x69D0A4C
	public float get_InjureScale() { }

	// RVA: 0x69D0AA4 Offset: 0x69D0AA4 VA: 0x69D0AA4
	protected void DBAHAEFCOML(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x69D0B20 Offset: 0x69D0B20 VA: 0x69D0B20
	public void OnPRITransformLevelChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x69D0C70 Offset: 0x69D0C70 VA: 0x69D0C70
	private void BODGIOODHKL(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x69D0EA0 Offset: 0x69D0EA0 VA: 0x69D0EA0
	public void SkillTryToTransform() { }

	// RVA: 0x69D0BA0 Offset: 0x69D0BA0 VA: 0x69D0BA0
	public void TryToTransform(int CJOCAGOJGOI) { }

	// RVA: 0x69D107C Offset: 0x69D107C VA: 0x69D107C
	public void ClearCurModel() { }

	// RVA: 0x69D0F08 Offset: 0x69D0F08 VA: 0x69D0F08
	public void TransformChangeModel() { }

	// RVA: 0x69D11EC Offset: 0x69D11EC VA: 0x69D11EC
	private void PMPIAELOCND(Transform MEANCEDKFFN, ResourceID DJGOONAPOAE) { }

	// RVA: 0x69C8340 Offset: 0x69C8340 VA: 0x69C8340
	private void FHOJFONFJDM(Transform CDHOHPLEAOL, ResourceID GPKMMKDODMC) { }

	// RVA: 0x69D152C Offset: 0x69D152C VA: 0x69D152C
	public void OnSkillUpdateMsgCome(uint PAAHMDEFMOE, HFNHHJILEMM EEMKBMKGCBG, object EAGECFPGCCI) { }

	// RVA: -1 Offset: -1
	public void RegisterSkillMsgHandler<T>(uint PAAHMDEFMOE, HFNHHJILEMM EEMKBMKGCBG, OBJBDFBGKNA.FABFAICFPHO<T> ODKJMJGIJBF) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797174C Offset: 0x797174C VA: 0x797174C
	|-NetworkAIPawn.RegisterSkillMsgHandler<object>
	|
	|-RVA: 0x79717E0 Offset: 0x79717E0 VA: 0x79717E0
	|-NetworkAIPawn.RegisterSkillMsgHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x69D15EC Offset: 0x69D15EC VA: 0x69D15EC Slot: 116
	public virtual void PostAddedToGame() { }

	// RVA: 0x69D164C Offset: 0x69D164C VA: 0x69D164C
	private void JOGJJMBAKBH() { }

	// RVA: 0x69D1924 Offset: 0x69D1924 VA: 0x69D1924 Slot: 117
	public virtual void OnBossEnterNewPhase(int MLNFLJPCCOC) { }

	// RVA: 0x69D1988 Offset: 0x69D1988 VA: 0x69D1988
	public GameObject GetEffectInstance(ResourceID MGLNGCPFCNP, bool KNHHHOGAOHK = true) { }

	// RVA: 0x69CBCE4 Offset: 0x69CBCE4 VA: 0x69CBCE4
	private void AGMNAABFEOD() { }

	// RVA: 0x69D183C Offset: 0x69D183C VA: 0x69D183C
	private void LBNGJADENBF() { }

	[IteratorStateMachine]
	// RVA: 0x69D1C18 Offset: 0x69D1C18 VA: 0x69D1C18
	private IEnumerator CDBLOLEPECG() { }

	// RVA: 0x69D1CB0 Offset: 0x69D1CB0 VA: 0x69D1CB0 Slot: 118
	public virtual float GetRefPosHeight() { }

	// RVA: 0x69D1D10 Offset: 0x69D1D10 VA: 0x69D1D10 Slot: 119
	public virtual bool HudNameEnemyNeedWorldPos() { }

	// RVA: 0x69D1D64 Offset: 0x69D1D64 VA: 0x69D1D64 Slot: 120
	public virtual ResourceID GetAnimationAudioSourceReourceID() { }

	// RVA: 0x69D1E98 Offset: 0x69D1E98 VA: 0x69D1E98 Slot: 77
	public override bool get_IsMovableEntity() { }

	// RVA: 0x69C89C0 Offset: 0x69C89C0 VA: 0x69C89C0
	private bool PBNKIGFNNEI() { }

	// RVA: 0x69C68A4 Offset: 0x69C68A4 VA: 0x69C68A4
	protected void NHBAOKCBFJA(string GFHCKJJNHMI) { }

	// RVA: 0x69D2174 Offset: 0x69D2174 VA: 0x69D2174 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x69D1EF8 Offset: 0x69D1EF8 VA: 0x69D1EF8
	private void CEBPGAKNICI(long GMHFNMOBLPL, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x69D236C Offset: 0x69D236C VA: 0x69D236C
	public void UGCRefreshVisibility() { }

	// RVA: 0x69D26F0 Offset: 0x69D26F0 VA: 0x69D26F0 Slot: 82
	public void OnCameraCullingMaskChanged() { }

	// RVA: 0x69C8A24 Offset: 0x69C8A24 VA: 0x69C8A24
	private void PDGELDFBKIA() { }

	// RVA: 0x69D27AC Offset: 0x69D27AC VA: 0x69D27AC
	private void DKFKAJEEGPE() { }

	// RVA: 0x69CC0DC Offset: 0x69CC0DC VA: 0x69CC0DC
	private void LFNOAFMLPBN() { }

	// RVA: 0x69D291C Offset: 0x69D291C VA: 0x69D291C Slot: 79
	public string UGCEntityID() { }

	// RVA: 0x69D297C Offset: 0x69D297C VA: 0x69D297C Slot: 80
	public string UGCArchTypeID() { }

	// RVA: 0x69D29DC Offset: 0x69D29DC VA: 0x69D29DC Slot: 81
	private bool COW.GamePlay.IUGCBridgingEntity.IsStatic() { }

	// RVA: 0x69D2A38 Offset: 0x69D2A38 VA: 0x69D2A38
	public void OnResetServerTime() { }

	// RVA: 0x69C733C Offset: 0x69C733C VA: 0x69C733C
	public void InitEliteEffect() { }

	// RVA: 0x69D2A98 Offset: 0x69D2A98 VA: 0x69D2A98
	private void EKDJBIGCMOP(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x69CBE1C Offset: 0x69CBE1C VA: 0x69CBE1C
	public void RecyleEliteEffect() { }

	// RVA: 0x69CACD0 Offset: 0x69CACD0 VA: 0x69CACD0
	private void JLHNKEIODPG() { }

	// RVA: 0x69D2D70 Offset: 0x69D2D70 VA: 0x69D2D70
	public void .ctor() { }

	// RVA: 0x69D2FC0 Offset: 0x69D2FC0 VA: 0x69D2FC0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x69D30E8 Offset: 0x69D30E8 VA: 0x69D30E8
	private void ANHEMIFECDE() { }

	[CompilerGenerated]
	// RVA: 0x69D3174 Offset: 0x69D3174 VA: 0x69D3174
	private void HNNDIAMMCPF() { }

	[CompilerGenerated]
	// RVA: 0x69D329C Offset: 0x69D329C VA: 0x69D329C
	private void BFCAFICLJBL() { }

	[CompilerGenerated]
	// RVA: 0x69D33C4 Offset: 0x69D33C4 VA: 0x69D33C4
	private void LACPHEBPHLK() { }

	[CompilerGenerated]
	// RVA: 0x69D34EC Offset: 0x69D34EC VA: 0x69D34EC
	private void JMJCLJMBBKI() { }

	[CompilerGenerated]
	// RVA: 0x69D3614 Offset: 0x69D3614 VA: 0x69D3614
	private void BACAIIEHCHH() { }

	[CompilerGenerated]
	// RVA: 0x69D373C Offset: 0x69D373C VA: 0x69D373C
	private void DMAIKBONAHG() { }

	[CompilerGenerated]
	// RVA: 0x69D38C8 Offset: 0x69D38C8 VA: 0x69D38C8
	private void JHMGFAPCOHK() { }

	[CompilerGenerated]
	// RVA: 0x69D3954 Offset: 0x69D3954 VA: 0x69D3954
	private void LEPIJHFIMPL() { }

	// RVA: 0x69D3A10 Offset: 0x69D3A10 VA: 0x69D3A10
	public void <>iFixBaseProxy_InitEntityInfo() { }

	// RVA: 0x69D3A18 Offset: 0x69D3A18 VA: 0x69D3A18
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x69D3A20 Offset: 0x69D3A20 VA: 0x69D3A20
	public bool <>iFixBaseProxy_CanAssistByUGC(float P0) { }

	// RVA: 0x69D3A28 Offset: 0x69D3A28 VA: 0x69D3A28
	public Vector3 <>iFixBaseProxy_GetAttackableCenterWS() { }

	// RVA: 0x69D3A30 Offset: 0x69D3A30 VA: 0x69D3A30
	public float <>iFixBaseProxy_GetAttackableRadius() { }

	// RVA: 0x69D3A38 Offset: 0x69D3A38 VA: 0x69D3A38
	public Vector3 <>iFixBaseProxy_GetHitDamagePos() { }

	// RVA: 0x69D3A40 Offset: 0x69D3A40 VA: 0x69D3A40
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x69D3A48 Offset: 0x69D3A48 VA: 0x69D3A48
	public void <>iFixBaseProxy_UnRegisterEntity() { }

	// RVA: 0x69D3A50 Offset: 0x69D3A50 VA: 0x69D3A50
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x69D3A58 Offset: 0x69D3A58 VA: 0x69D3A58
	public uint <>iFixBaseProxy_GetAttackableID() { }

	// RVA: 0x69D3A60 Offset: 0x69D3A60 VA: 0x69D3A60
	public JCLCCLCFPOO <>iFixBaseProxy_GetAttackableType() { }

	// RVA: 0x69D3A68 Offset: 0x69D3A68 VA: 0x69D3A68
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }

	// RVA: 0x69D3A70 Offset: 0x69D3A70 VA: 0x69D3A70
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 36818
{

	// Fields
	public DHHBEHAGFLP HHDLLIIBKFA; // 0x24
	public Vector3 NKJJDGNCAMB; // 0x28
	public Vector3 ANAIGJIFOAK; // 0x34
	public Quaternion NAOHCOCPGBI; // 0x40
	public Quaternion EENNOFPPBCF; // 0x50

	// Methods

	// RVA: 0x69D3A78 Offset: 0x69D3A78 VA: 0x69D3A78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum KDPHJFIICGG // TypeDefIndex: 36819
{

	// Fields
	public int value__; // 0x0
	public const NetworkAIPawn.KDPHJFIICGG None = 0;
	public const NetworkAIPawn.KDPHJFIICGG KnockdownAndKeep = 1;
	public const NetworkAIPawn.KDPHJFIICGG KnockdownAndRise = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JKPJLEEJCKM // TypeDefIndex: 36820
{

	// Fields
	private NetworkAIPawn.EBKDCDNICFA LJFLIEMKKEO; // 0x10
	private Dictionary<uint, NetworkAIPawn.EBKDCDNICFA> BBGAAJLOFPE; // 0x18
	[CompilerGenerated]
	private NetworkAIPawn <NPLGDPBPNIM>k__BackingField; // 0x20

	// Properties
	public NetworkAIPawn OJFPLOFMLHL { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x69D3A80 Offset: 0x69D3A80 VA: 0x69D3A80
	public NetworkAIPawn NKAEGKDHLPP() { }

	[CompilerGenerated]
	// RVA: 0x69D3A88 Offset: 0x69D3A88 VA: 0x69D3A88
	private void ONKDPFDNACK(NetworkAIPawn JMBIHKHIHFF) { }

	// RVA: 0x69D3A90 Offset: 0x69D3A90 VA: 0x69D3A90
	public void .ctor(NetworkAIPawn CPPADHGBCEG) { }

	// RVA: 0x69D3DFC Offset: 0x69D3DFC VA: 0x69D3DFC
	public bool CAPNFCEPMGG(DHHBEHAGFLP CKKNOKIPMGH) { }

	// RVA: 0x69D3E80 Offset: 0x69D3E80 VA: 0x69D3E80
	public void NKFPCCAAGKP(DHHBEHAGFLP NAKPHBBBFJM) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EBKDCDNICFA // TypeDefIndex: 36821
{

	// Fields
	[CompilerGenerated]
	private NetworkAIPawn.JKPJLEEJCKM <IKIOOJOHBPM>k__BackingField; // 0x10
	[CompilerGenerated]
	private DHHBEHAGFLP <OHMDLHANFFM>k__BackingField; // 0x18

	// Properties
	protected NetworkAIPawn.JKPJLEEJCKM NGBNDABMNPN { get; set; }
	protected NetworkAIPawn OJFPLOFMLHL { get; }
	public DHHBEHAGFLP DHOPOCELBFA { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x69D413C Offset: 0x69D413C VA: 0x69D413C
	protected NetworkAIPawn.JKPJLEEJCKM GGHBPMAJDHF() { }

	[CompilerGenerated]
	// RVA: 0x69D4144 Offset: 0x69D4144 VA: 0x69D4144
	private void ILLECJNENKN(NetworkAIPawn.JKPJLEEJCKM JMBIHKHIHFF) { }

	// RVA: 0x69D414C Offset: 0x69D414C VA: 0x69D414C
	protected NetworkAIPawn NKAEGKDHLPP() { }

	// RVA: 0x69D3D00 Offset: 0x69D3D00 VA: 0x69D3D00
	public void .ctor(NetworkAIPawn.JKPJLEEJCKM CNDEFIPMFIA, DHHBEHAGFLP HKFDKOHDDEG) { }

	[CompilerGenerated]
	// RVA: 0x69D41B4 Offset: 0x69D41B4 VA: 0x69D41B4
	public DHHBEHAGFLP OAEABOHGKNE() { }

	[CompilerGenerated]
	// RVA: 0x69D41BC Offset: 0x69D41BC VA: 0x69D41BC
	private void IKGFGJGBJIO(DHHBEHAGFLP JMBIHKHIHFF) { }

	// RVA: 0x69D3D88 Offset: 0x69D3D88 VA: 0x69D3D88
	public void POHDEINNDOA(DHHBEHAGFLP JFPMEAGNLHN) { }

	// RVA: 0x69D40C8 Offset: 0x69D40C8 VA: 0x69D40C8
	public void MNICJGJAAAI(DHHBEHAGFLP MIGJDKNOKIF) { }

	// RVA: 0x69D41C4 Offset: 0x69D41C4 VA: 0x69D41C4 Slot: 4
	protected virtual void HPECLKLODDP(DHHBEHAGFLP MIGJDKNOKIF) { }

	// RVA: 0x69D4220 Offset: 0x69D4220 VA: 0x69D4220 Slot: 5
	protected virtual void PFMMNANCCHK(DHHBEHAGFLP JFPMEAGNLHN) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IMDMEIJDOJI : NetworkAIPawn.EBKDCDNICFA // TypeDefIndex: 36822
{

	// Methods

	// RVA: 0x69D3D48 Offset: 0x69D3D48 VA: 0x69D3D48
	public void .ctor(NetworkAIPawn.JKPJLEEJCKM CNDEFIPMFIA) { }

	// RVA: 0x69D427C Offset: 0x69D427C VA: 0x69D427C Slot: 5
	protected override void PFMMNANCCHK(DHHBEHAGFLP JFPMEAGNLHN) { }

	// RVA: 0x69D4338 Offset: 0x69D4338 VA: 0x69D4338 Slot: 4
	protected override void HPECLKLODDP(DHHBEHAGFLP MIGJDKNOKIF) { }

	// RVA: 0x69D43F4 Offset: 0x69D43F4 VA: 0x69D43F4
	public void <>iFixBaseProxy_PFMMNANCCHK(DHHBEHAGFLP P0) { }

	// RVA: 0x69D4450 Offset: 0x69D4450 VA: 0x69D4450
	public void <>iFixBaseProxy_HPECLKLODDP(DHHBEHAGFLP P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BIIBEDJBCMH // TypeDefIndex: 36823
{

	// Fields
	public GameObject HDCDFLMHJPI; // 0x10

	// Methods

	// RVA: 0x69D44AC Offset: 0x69D44AC VA: 0x69D44AC
	public void .ctor() { }

	// RVA: 0x69D44B4 Offset: 0x69D44B4 VA: 0x69D44B4
	internal void GPOIPNEHKAN() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LILNIJCPHJF : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36824
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x69D4574 Offset: 0x69D4574 VA: 0x69D4574
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x69D45A0 Offset: 0x69D45A0 VA: 0x69D45A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x69D45A4 Offset: 0x69D45A4 VA: 0x69D45A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x69D4664 Offset: 0x69D4664 VA: 0x69D4664 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x69D466C Offset: 0x69D466C VA: 0x69D466C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x69D46AC Offset: 0x69D46AC VA: 0x69D46AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
