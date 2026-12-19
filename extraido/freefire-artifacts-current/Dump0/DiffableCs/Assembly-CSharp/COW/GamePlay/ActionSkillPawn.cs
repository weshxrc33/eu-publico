// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[RequireComponent]
internal class ActionSkillPawn : ReusableObject, MPMNEEGFDPD, OPLHPMKNDGE // TypeDefIndex: 37257
{

	// Fields
	private Player LNBDIKIAGFO; // 0x48
	private ActSkillManager LBMKHDEDFII; // 0x50
	private SimpleAnimationSystemComponent MADOAEAKNLL; // 0x58
	private HitDetectColliderHelper[] MLHBMOKGFPD; // 0x60
	[CompilerGenerated]
	private bool <MFFKNBMENMC>k__BackingField; // 0x68
	private AnimationID DDGHJGEHPJG; // 0x6C
	private Dictionary<string, Transform> OFKFCKAEEHD; // 0x70

	// Properties
	public Player LIOJDNLFLBN { get; }
	public bool KPOJFAICGKN { get; }
	public bool BEAOHHINDHN { get; }
	private bool AHKINBDHGIC { get; set; }

	// Methods

	// RVA: 0x6B5DE2C Offset: 0x6B5DE2C VA: 0x6B5DE2C
	public Player get_OwnerPlayer() { }

	// RVA: 0x6B5DE8C Offset: 0x6B5DE8C VA: 0x6B5DE8C
	public bool get_IsSkillRunning() { }

	// RVA: 0x6B5DF64 Offset: 0x6B5DF64 VA: 0x6B5DF64
	public bool get_IsUseSelfAnimComponent() { }

	[CompilerGenerated]
	// RVA: 0x6B5E020 Offset: 0x6B5E020 VA: 0x6B5E020
	private void ICCMLIINDGP(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6B5E028 Offset: 0x6B5E028 VA: 0x6B5E028
	private bool EKLNIBJOGCO() { }

	// RVA: 0x6B5E030 Offset: 0x6B5E030 VA: 0x6B5E030 Slot: 11
	public bool IsUseTransformCameraBackOffset() { }

	// RVA: 0x6B5E090 Offset: 0x6B5E090 VA: 0x6B5E090 Slot: 12
	public void SetUseTransformCameraBackOffset(bool ENDGNNHOMIC) { }

	// RVA: 0x6B5E0F8 Offset: 0x6B5E0F8 VA: 0x6B5E0F8 Slot: 14
	public void RegisterPlayer(Player AJADHCKJJNP, GameObject CDHOHPLEAOL) { }

	// RVA: 0x6B5E670 Offset: 0x6B5E670 VA: 0x6B5E670 Slot: 15
	public void UnregisterPlayer() { }

	// RVA: 0x6B5E768 Offset: 0x6B5E768 VA: 0x6B5E768 Slot: 16
	public Player GetPlayer() { }

	// RVA: 0x6B5E4AC Offset: 0x6B5E4AC VA: 0x6B5E4AC
	public void SetSkillActive(bool MNAPLDAMPPL) { }

	// RVA: 0x6B5E7C8 Offset: 0x6B5E7C8 VA: 0x6B5E7C8 Slot: 13
	public GameObject GameObject() { }

	// RVA: 0x6B5E82C Offset: 0x6B5E82C VA: 0x6B5E82C Slot: 6
	public void OnEnterTransform() { }

	// RVA: 0x6B5E8A0 Offset: 0x6B5E8A0 VA: 0x6B5E8A0 Slot: 7
	public void OnExitTransform() { }

	// RVA: 0x6B5E924 Offset: 0x6B5E924 VA: 0x6B5E924 Slot: 23
	public bool IsRunningSkill() { }

	// RVA: 0x6B5E984 Offset: 0x6B5E984 VA: 0x6B5E984 Slot: 24
	public bool CheckSkillCanCast(int KPOPBJOJPNH) { }

	// RVA: 0x6B5EA78 Offset: 0x6B5EA78 VA: 0x6B5EA78 Slot: 17
	public void UpdateSkill(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6B5ECD0 Offset: 0x6B5ECD0 VA: 0x6B5ECD0 Slot: 19
	public void TryToCastActSkillByIndex(int KPOPBJOJPNH, bool EHEFAJPOBDC = false) { }

	// RVA: 0x6B5ED5C Offset: 0x6B5ED5C VA: 0x6B5ED5C Slot: 20
	public void PlaySkillPhaseAnim(string DBNKNLHIMPK) { }

	// RVA: 0x6B5EEEC Offset: 0x6B5EEEC VA: 0x6B5EEEC Slot: 18
	public void OnActSkillFinished(NLLCNBMIGEC EEMKBMKGCBG) { }

	// RVA: 0x6B5EDD0 Offset: 0x6B5EDD0 VA: 0x6B5EDD0
	public void PlayAnimByName(string KMJICDOMFEC, float HKKDOBAOLCJ = 0, bool PNFJDPIEJEC = false) { }

	// RVA: 0x6B5F084 Offset: 0x6B5F084 VA: 0x6B5F084
	public void PlayAnimByID(AnimationID JPICNBIKLEM, float HKKDOBAOLCJ = 0, bool PNFJDPIEJEC = false) { }

	// RVA: 0x6B5EB28 Offset: 0x6B5EB28 VA: 0x6B5EB28
	public void UpdatePhysxAnim() { }

	// RVA: 0x6B5F244 Offset: 0x6B5F244 VA: 0x6B5F244
	private bool FCABHNLFNGE(AnimationID KILGLPFKGHM) { }

	// RVA: 0x6B5F55C Offset: 0x6B5F55C VA: 0x6B5F55C Slot: 21
	public void OnPlayerPlayAnim(AnimationID MCDPKMKIMGO) { }

	// RVA: 0x6B5EFF8 Offset: 0x6B5EFF8 VA: 0x6B5EFF8
	public void SyncPlayPlayerAnim(AnimationID MCDPKMKIMGO) { }

	// RVA: 0x6B5E520 Offset: 0x6B5E520 VA: 0x6B5E520
	private void FMGMNJOLBED() { }

	// RVA: 0x6B5F6C8 Offset: 0x6B5F6C8 VA: 0x6B5F6C8 Slot: 22
	public void SetColliderEnable(bool OCGPBOOMGCP, int IAFEKOKHCND) { }

	// RVA: 0x6B5F740 Offset: 0x6B5F740 VA: 0x6B5F740 Slot: 10
	public Transform GetBoneByName(string BLCMAGICAGH) { }

	// RVA: 0x6B5F954 Offset: 0x6B5F954 VA: 0x6B5F954
	public void .ctor() { }
}
