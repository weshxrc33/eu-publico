// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NetworkAIPawnAnimComponent_BossDragon : NetworkAIPawnAnimComponent // TypeDefIndex: 34121
{

	// Fields
	[Header("Dragon Animation --------------------------------------------------------")]
	public Animation BodyAnimation; // 0x78
	public Animation LeftHeadAnimation; // 0x80
	public Animation RightHeadAnimation; // 0x88
	public Animation CombineHeadAnimation; // 0x90
	public DynamicBone LeftHeadDynamicBone; // 0x98
	public DynamicBone RightHeadDynamicBone; // 0xA0
	public List<AnimationClipInfo> BodyAnimationClipInfos; // 0xA8
	public List<AnimationClipInfo> LeftHeadAnimationClipInfos; // 0xB0
	public List<AnimationClipInfo> RightHeadAnimationClipInfos; // 0xB8
	public List<AnimationClipInfo> CombineHeadAnimationClipInfos; // 0xC0
	private Dictionary<int, List<AnimationClipInfo>> HOHCBJDJIJK; // 0xC8
	private Dictionary<int, Dictionary<int, Dictionary<int, List<AnimationClip>>>> JMHBKHNPMEA; // 0xD0
	private NetworkAIDragonBoss JKIOICLAADB; // 0xD8
	[Header("Dragon SkillAnims--------------------------------------------------------")]
	public List<SkillAnim> m_BodySkillAnimList; // 0xE0
	public List<SkillAnim> m_LeftHeadSkillAnimList; // 0xE8
	public List<SkillAnim> m_RightHeadSkillAnimList; // 0xF0
	public List<SkillAnim> m_CombineHeadSkillAnimList; // 0xF8
	public List<SkillAnim> m_BodyLeftClawAnimList; // 0x100
	public List<SkillAnim> m_BodyRightClawAnimList; // 0x108
	public List<SkillAnim> m_CombineHead_LeftClawAnimList; // 0x110
	public List<SkillAnim> m_CombineHead_RightClawAnimList; // 0x118
	private uint BLIHPGBOAMB; // 0x120
	private uint NNPDHNBKCGB; // 0x124
	private DBBOAEAJOCA LNHEJLCDPNJ; // 0x128

	// Methods

	// RVA: 0x5D56378 Offset: 0x5D56378 VA: 0x5D56378 Slot: 4
	public override void Init(NetworkAIPawn CPPADHGBCEG, Animation NCOBGNGIFOG, Animator MMJINPKFLFA) { }

	// RVA: 0x5D5658C Offset: 0x5D5658C VA: 0x5D5658C
	private void OEBKAEDKBNC() { }

	// RVA: 0x5D569B8 Offset: 0x5D569B8 VA: 0x5D569B8
	private void GCJIOLAOONB(Animation EACFPDMKJBL, List<AnimationClipInfo> BLGBJDJHIJO) { }

	// RVA: 0x5D56BBC Offset: 0x5D56BBC VA: 0x5D56BBC
	private void JMPENEJGMMI(Animation BFOKKICAOGA) { }

	// RVA: 0x5D56800 Offset: 0x5D56800 VA: 0x5D56800
	private void JKAJPCEEGHK() { }

	// RVA: 0x5D56FDC Offset: 0x5D56FDC VA: 0x5D56FDC
	private AnimationClip OJKCGLHAHDL(NNOGGLOKFIH JBHEOGJJMGB, KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D57358 Offset: 0x5D57358 VA: 0x5D57358
	private string EECILMEGPKK(NNOGGLOKFIH JBHEOGJJMGB, KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D5713C Offset: 0x5D5713C VA: 0x5D5713C
	private ResourceID CEJIEILFICM(NNOGGLOKFIH JBHEOGJJMGB, KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D574C4 Offset: 0x5D574C4 VA: 0x5D574C4 Slot: 10
	public override void Dead(bool IFMANLDLCEO, bool KPFHLNKIFNN) { }

	// RVA: 0x5D57604 Offset: 0x5D57604 VA: 0x5D57604
	private void GCKHAIMELCB(NNOGGLOKFIH JBHEOGJJMGB, Animation MDDDEDIPOHL) { }

	// RVA: 0x5D57738 Offset: 0x5D57738 VA: 0x5D57738 Slot: 13
	public override void SetSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5D577E4 Offset: 0x5D577E4 VA: 0x5D577E4
	private void DBHGIKMKOGB(NNOGGLOKFIH HPAKIALMFKN, Animation MDDDEDIPOHL) { }

	// RVA: 0x5D57A54 Offset: 0x5D57A54 VA: 0x5D57A54
	public void PlayRebornAnim(uint HOHDGPIKBAF, DPGINMMHDNN ABIBENFFNPK, uint NHCBLHKCIPO) { }

	// RVA: 0x5D566D0 Offset: 0x5D566D0 VA: 0x5D566D0
	private void KONONBPOHIM() { }

	// RVA: 0x5D58310 Offset: 0x5D58310 VA: 0x5D58310
	private void FHHBOCJIALI(NNOGGLOKFIH HPAKIALMFKN, List<SkillAnim> ECEDEGBKNOM, Animation EACFPDMKJBL) { }

	// RVA: 0x5D58B60 Offset: 0x5D58B60 VA: 0x5D58B60 Slot: 14
	public override bool PlaySkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, float KMMNAAAMEPD, float BLIPENIAGCB, bool FHPAFCFGJAO) { }

	// RVA: 0x5D595E0 Offset: 0x5D595E0 VA: 0x5D595E0
	private bool CCLLNLPKPCN(HFNHHJILEMM EEMKBMKGCBG) { }

	// RVA: 0x5D59348 Offset: 0x5D59348 VA: 0x5D59348
	private bool IAAOIGHBNKF(NNOGGLOKFIH HPAKIALMFKN, Animation EACFPDMKJBL, HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, float KMMNAAAMEPD, float BLIPENIAGCB, bool FHPAFCFGJAO) { }

	// RVA: 0x5D5988C Offset: 0x5D5988C VA: 0x5D5988C
	private void CJOCNMONJDI(Animation EACFPDMKJBL, List<AnimationClip> GPFGINDGGAJ, float KMMNAAAMEPD, float BLIPENIAGCB) { }

	// RVA: 0x5D5965C Offset: 0x5D5965C VA: 0x5D5965C
	private void PBEELJCEILC(Animation EACFPDMKJBL, List<AnimationClip> GPFGINDGGAJ, float KMMNAAAMEPD, float BLIPENIAGCB) { }

	// RVA: 0x5D59BA8 Offset: 0x5D59BA8 VA: 0x5D59BA8 Slot: 15
	public override bool UpdateSkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, int IFEBNKNOCCH, float MFADCLLBMHB) { }

	// RVA: 0x5D59E78 Offset: 0x5D59E78 VA: 0x5D59E78
	private void LPDDANKFHMM(NNOGGLOKFIH HPAKIALMFKN, Animation EACFPDMKJBL, HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, int IFEBNKNOCCH, float MFADCLLBMHB) { }

	// RVA: 0x5D5A138 Offset: 0x5D5A138 VA: 0x5D5A138
	public DBBOAEAJOCA GetCurCastingHead() { }

	// RVA: 0x5D5A190 Offset: 0x5D5A190 VA: 0x5D5A190
	public void OnHeadRebornStart(int KNAACMDDJFE) { }

	// RVA: 0x5D5A2D0 Offset: 0x5D5A2D0 VA: 0x5D5A2D0
	public void OnHeadRebornEnd(int KNAACMDDJFE) { }

	// RVA: 0x5D5A40C Offset: 0x5D5A40C VA: 0x5D5A40C
	public void .ctor() { }

	// RVA: 0x5D5A5A8 Offset: 0x5D5A5A8 VA: 0x5D5A5A8
	public void <>iFixBaseProxy_Init(NetworkAIPawn P0, Animation P1, Animator P2) { }

	// RVA: 0x5D5A5AC Offset: 0x5D5A5AC VA: 0x5D5A5AC
	public void <>iFixBaseProxy_Dead(bool P0, bool P1) { }

	// RVA: 0x5D5A5B0 Offset: 0x5D5A5B0 VA: 0x5D5A5B0
	public void <>iFixBaseProxy_SetSpeed(float P0) { }

	// RVA: 0x5D5A5B4 Offset: 0x5D5A5B4 VA: 0x5D5A5B4
	public bool <>iFixBaseProxy_PlaySkillAnim(HFNHHJILEMM P0, HNKALMBMGOK P1, float P2, float P3, bool P4) { }

	// RVA: 0x5D5A5B8 Offset: 0x5D5A5B8 VA: 0x5D5A5B8
	public bool <>iFixBaseProxy_UpdateSkillAnim(HFNHHJILEMM P0, HNKALMBMGOK P1, int P2, float P3) { }
}
