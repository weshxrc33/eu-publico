// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NetworkAIPawnAnimComponent : NetworkAIPawnAnimBaseComponent // TypeDefIndex: 34119
{

	// Fields
	public bool IsOptAnimFrameRate; // 0x34
	public bool IsCrossFadeDeadAnim; // 0x35
	[Header("DefaultAnimationClipType--------------------------------------")]
	public KMLJEDKGJGF DefaultAnimationClipType; // 0x38
	[Header("NormalAnims---------------------------------------------------")]
	public List<AnimationClipInfo> AnimationClipInfos; // 0x40
	[Header("SkillAnims--------------------------------------------------------")]
	public List<SkillAnim> m_SkillAnimList; // 0x48
	[Header("DismemberRef---------------------------------------------------")]
	public List<AIDismemberConfig> m_DismemberConfig; // 0x50
	[Header("DismemberShaderRef---------------------------------------------------")]
	public SkinnedMeshRenderer m_DismemberSMR; // 0x58
	private Dictionary<int, Dictionary<int, List<AnimationClip>>> BJECNJGKPKK; // 0x60
	private Animation BFOKKICAOGA; // 0x68
	protected const float KJOIDDPGOJN = 15;
	public Collider KnockdownBevRefCollider; // 0x70

	// Properties
	public override Animation JPNGJEOLEDC { get; }

	// Methods

	// RVA: 0x5D52B8C Offset: 0x5D52B8C VA: 0x5D52B8C Slot: 5
	public override Animation get_Animation() { }

	// RVA: 0x5D52BEC Offset: 0x5D52BEC VA: 0x5D52BEC Slot: 4
	public override void Init(NetworkAIPawn CPPADHGBCEG, Animation NCOBGNGIFOG, Animator MMJINPKFLFA) { }

	// RVA: 0x5D53AE0 Offset: 0x5D53AE0 VA: 0x5D53AE0
	private void JKAJPCEEGHK() { }

	// RVA: 0x5D53D6C Offset: 0x5D53D6C VA: 0x5D53D6C
	private string EECILMEGPKK(KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D53E94 Offset: 0x5D53E94 VA: 0x5D53E94
	private ResourceID CEJIEILFICM(KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D53C58 Offset: 0x5D53C58 VA: 0x5D53C58
	private AnimationClip OJKCGLHAHDL(KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D53074 Offset: 0x5D53074 VA: 0x5D53074
	private void JMPENEJGMMI() { }

	// RVA: 0x5D54070 Offset: 0x5D54070 VA: 0x5D54070 Slot: 16
	public override void UpdateAnimSpeed(float PACALFLMOPP) { }

	// RVA: 0x5D54180 Offset: 0x5D54180 VA: 0x5D54180 Slot: 7
	public override void PlayAttack() { }

	// RVA: 0x5D54220 Offset: 0x5D54220 VA: 0x5D54220
	public void CrossFadeByClipType(KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D542BC Offset: 0x5D542BC VA: 0x5D542BC
	public void CrossFadeQueuedByClipType(KMLJEDKGJGF DCBLKMDBHHL) { }

	// RVA: 0x5D54358 Offset: 0x5D54358 VA: 0x5D54358 Slot: 8
	public override void PlayHitfly() { }

	// RVA: 0x5D543C8 Offset: 0x5D543C8 VA: 0x5D543C8 Slot: 9
	public override void StopHitfly(bool HJBFKDAEBJE) { }

	// RVA: 0x5D54458 Offset: 0x5D54458 VA: 0x5D54458 Slot: 10
	public override void Dead(bool IFMANLDLCEO, bool KPFHLNKIFNN) { }

	// RVA: 0x5D54600 Offset: 0x5D54600 VA: 0x5D54600 Slot: 13
	public override void SetSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5D54734 Offset: 0x5D54734 VA: 0x5D54734
	private string MAEJEDKJOCM(float KJFCIJHFHHM) { }

	// RVA: 0x5D534A0 Offset: 0x5D534A0 VA: 0x5D534A0
	private void NMDBDOMAOGK() { }

	// RVA: 0x5D5490C Offset: 0x5D5490C VA: 0x5D5490C Slot: 14
	public override bool PlaySkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, float KMMNAAAMEPD, float BLIPENIAGCB, bool FHPAFCFGJAO) { }

	// RVA: 0x5D54CF8 Offset: 0x5D54CF8 VA: 0x5D54CF8
	private void CJOCNMONJDI(List<AnimationClip> GPFGINDGGAJ, float KMMNAAAMEPD, float BLIPENIAGCB) { }

	// RVA: 0x5D54AC4 Offset: 0x5D54AC4 VA: 0x5D54AC4
	private void PBEELJCEILC(List<AnimationClip> GPFGINDGGAJ, float KMMNAAAMEPD, float BLIPENIAGCB) { }

	// RVA: 0x5D55028 Offset: 0x5D55028 VA: 0x5D55028 Slot: 15
	public override bool UpdateSkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, int IFEBNKNOCCH, float MFADCLLBMHB) { }

	// RVA: 0x5D5529C Offset: 0x5D5529C VA: 0x5D5529C Slot: 17
	public override void OnDismemberPartsChanged(Dictionary<int, bool> GKBFDBHCABE, bool PAANFJADHOE) { }

	// RVA: 0x5D55984 Offset: 0x5D55984 VA: 0x5D55984
	private void CAHPIEKPBFP(ref Vector4 HPAKIALMFKN, int ONDAHBAMEEP, bool JBIJFIGOFMH) { }

	// RVA: 0x5D55A84 Offset: 0x5D55A84 VA: 0x5D55A84 Slot: 18
	public override void PlayBeHitAnim(FIDHDOHBNGM NFGODEOKJDM, bool NJLFNGOPKAG) { }

	// RVA: 0x5D55C5C Offset: 0x5D55C5C VA: 0x5D55C5C Slot: 11
	public override void ChangeToKnockdownBev(bool PAANFJADHOE) { }

	// RVA: 0x5D55D90 Offset: 0x5D55D90 VA: 0x5D55D90 Slot: 12
	public override void EnableKnockdownRefCollider(bool JBIJFIGOFMH) { }

	// RVA: 0x5D55E84 Offset: 0x5D55E84 VA: 0x5D55E84
	public void .ctor() { }

	// RVA: 0x5D5601C Offset: 0x5D5601C VA: 0x5D5601C
	public Animation <>iFixBaseProxy_get_Animation() { }

	// RVA: 0x5D56074 Offset: 0x5D56074 VA: 0x5D56074
	public void <>iFixBaseProxy_UpdateAnimSpeed(float P0) { }

	// RVA: 0x5D560E4 Offset: 0x5D560E4 VA: 0x5D560E4
	public void <>iFixBaseProxy_PlayAttack() { }

	// RVA: 0x5D56140 Offset: 0x5D56140 VA: 0x5D56140
	public void <>iFixBaseProxy_PlayHitfly() { }

	// RVA: 0x5D5619C Offset: 0x5D5619C VA: 0x5D5619C
	public void <>iFixBaseProxy_StopHitfly(bool P0) { }

	// RVA: 0x5D56200 Offset: 0x5D56200 VA: 0x5D56200
	public bool <>iFixBaseProxy_UpdateSkillAnim(HFNHHJILEMM P0, HNKALMBMGOK P1, int P2, float P3) { }

	// RVA: 0x5D56290 Offset: 0x5D56290 VA: 0x5D56290
	public void <>iFixBaseProxy_OnDismemberPartsChanged(Dictionary<int, bool> P0, bool P1) { }

	// RVA: 0x5D56300 Offset: 0x5D56300 VA: 0x5D56300
	public void <>iFixBaseProxy_PlayBeHitAnim(FIDHDOHBNGM P0, bool P1) { }
}
