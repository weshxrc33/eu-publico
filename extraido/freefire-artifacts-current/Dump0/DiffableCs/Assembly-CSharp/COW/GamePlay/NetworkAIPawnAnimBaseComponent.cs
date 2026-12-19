// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class NetworkAIPawnAnimBaseComponent : MonoBehaviour // TypeDefIndex: 34114
{

	// Fields
	protected NetworkAIPawn BOKIFJDOJLO; // 0x20
	public bool SkipDeathAnim; // 0x28
	protected float PJDNNDPCNFC; // 0x2C
	protected float NMOEOOBEGOA; // 0x30

	// Properties
	public virtual Animation JPNGJEOLEDC { get; }
	public virtual Animator PAKGIIFFAIL { get; }

	// Methods

	//  Slot: 4
	public abstract void Init(NetworkAIPawn CPPADHGBCEG, Animation NCOBGNGIFOG, Animator MMJINPKFLFA);

	// RVA: 0x5D524A4 Offset: 0x5D524A4 VA: 0x5D524A4 Slot: 5
	public virtual Animation get_Animation() { }

	// RVA: 0x5D524FC Offset: 0x5D524FC VA: 0x5D524FC Slot: 6
	public virtual Animator get_Animator() { }

	// RVA: 0x5D5255C Offset: 0x5D5255C VA: 0x5D5255C Slot: 7
	public virtual void PlayAttack() { }

	// RVA: 0x5D525B8 Offset: 0x5D525B8 VA: 0x5D525B8 Slot: 8
	public virtual void PlayHitfly() { }

	// RVA: 0x5D52614 Offset: 0x5D52614 VA: 0x5D52614 Slot: 9
	public virtual void StopHitfly(bool HJBFKDAEBJE) { }

	//  Slot: 10
	public abstract void Dead(bool IFMANLDLCEO, bool KPFHLNKIFNN);

	//  Slot: 11
	public abstract void ChangeToKnockdownBev(bool PAANFJADHOE);

	//  Slot: 12
	public abstract void EnableKnockdownRefCollider(bool NKJBGGDEANL);

	//  Slot: 13
	public abstract void SetSpeed(float KJFCIJHFHHM);

	// RVA: 0x5D52678 Offset: 0x5D52678 VA: 0x5D52678
	protected void OFADCGKGOPA() { }

	//  Slot: 14
	public abstract bool PlaySkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, float KMMNAAAMEPD, float BLIPENIAGCB, bool FHPAFCFGJAO);

	// RVA: 0x5D52874 Offset: 0x5D52874 VA: 0x5D52874 Slot: 15
	public virtual bool UpdateSkillAnim(HFNHHJILEMM EEMKBMKGCBG, HNKALMBMGOK FOAFECACGKC, int IFEBNKNOCCH, float MFADCLLBMHB) { }

	// RVA: 0x5D52904 Offset: 0x5D52904 VA: 0x5D52904 Slot: 16
	public virtual void UpdateAnimSpeed(float PACALFLMOPP) { }

	// RVA: 0x5D52974 Offset: 0x5D52974 VA: 0x5D52974 Slot: 17
	public virtual void OnDismemberPartsChanged(Dictionary<int, bool> GKBFDBHCABE, bool PAANFJADHOE) { }

	// RVA: 0x5D529E4 Offset: 0x5D529E4 VA: 0x5D529E4 Slot: 18
	public virtual void PlayBeHitAnim(FIDHDOHBNGM NFGODEOKJDM, bool NJLFNGOPKAG) { }

	// RVA: 0x5D52A5C Offset: 0x5D52A5C VA: 0x5D52A5C
	protected void .ctor() { }
}
