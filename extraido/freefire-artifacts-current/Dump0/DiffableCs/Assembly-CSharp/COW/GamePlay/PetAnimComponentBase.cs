// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class PetAnimComponentBase : MonoBehaviour, IReusableObjectOwner // TypeDefIndex: 36610
{

	// Fields
	public const bool PlayAnimSounds = false;
	public Animation AnimationComp; // 0x20
	protected List<GameObject> IJEIDHLAACA; // 0x28
	public JNKPELKGKIG m_CurrentAnimType; // 0x30
	public byte m_CurrentAnimIndex; // 0x34
	private bool DIGKLEHCFEB; // 0x35
	public CNBLCPCPFKE m_AnimData; // 0x38
	private EFPHBFPDAAF JOCNNIKILOG; // 0x40
	protected bool KNOHHIGKMCB; // 0x48
	protected bool JCLEHJADEGI; // 0x49
	protected string APCBCMMDGHA; // 0x50
	public bool EnableAsyncLoad; // 0x58
	protected ResourceID NCGLLKPKNLC; // 0x5C
	private PetAnimResManager JNBANBLBCBI; // 0x60
	private bool ANGFBMBOFEN; // 0x68

	// Properties
	protected EFPHBFPDAAF BCFBIHEKGFM { get; }
	protected string GDHGMBBOMBE { get; }
	protected AnimationState DKPJNAJJDAF { get; }

	// Methods

	// RVA: 0x694DB30 Offset: 0x694DB30 VA: 0x694DB30 Slot: 5
	public virtual void Init(PetData BHALEMFNGJN, CNBLCPCPFKE AKDFEBBGMEG, List<PetActionData> MHOEHDPDHOA, bool JDGDMNFJFLC, bool LGPDNIKMDAL = false) { }

	// RVA: 0x6948D28 Offset: 0x6948D28 VA: 0x6948D28
	public void OnOwnerRoleChange(bool ILHIGADHFDM) { }

	// RVA: 0x694D828 Offset: 0x694D828 VA: 0x694D828 Slot: 6
	protected virtual void IPCJHGMGPLF(bool ILHIGADHFDM, out bool BDAFLOKOEEG, out bool CDEAODPNDKA) { }

	// RVA: 0x694EA70 Offset: 0x694EA70 VA: 0x694EA70
	private void OnDestroy() { }

	// RVA: 0x6948928 Offset: 0x6948928 VA: 0x6948928
	public void PreloadAnimClipInNeed(ResourceID DHOAGPPIFPJ) { }

	// RVA: 0x694C9FC Offset: 0x694C9FC VA: 0x694C9FC Slot: 7
	public virtual bool PlayAnim(JNKPELKGKIG COAEPCNOMMO, byte JBHEOGJJMGB, bool MIEDBCEDIEL = false) { }

	// RVA: 0x694F084 Offset: 0x694F084 VA: 0x694F084
	public void UGCPlayClipLoop(AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x694F350 Offset: 0x694F350 VA: 0x694F350
	public void UGCPlayPetActionData(PetActionData BHALEMFNGJN) { }

	// RVA: 0x694EE30 Offset: 0x694EE30 VA: 0x694EE30
	public static bool IsObjectNull(object CGEJAECLJIB) { }

	// RVA: 0x694EEB0 Offset: 0x694EEB0 VA: 0x694EEB0
	private void PPFGJAAHDHE(EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x694F9F0 Offset: 0x694F9F0 VA: 0x694F9F0
	private void PEIHECHBBAP(EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x694FA60 Offset: 0x694FA60 VA: 0x694FA60
	private void DGMBDBJPJPC(EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x694FE80 Offset: 0x694FE80 VA: 0x694FE80
	private void CLBBFKNNIDA(EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x694FEF0 Offset: 0x694FEF0 VA: 0x694FEF0
	protected void GKPFKMHDDII() { }

	// RVA: 0x695009C Offset: 0x695009C VA: 0x695009C
	protected void HAMDCBFJAPH(JNKPELKGKIG COAEPCNOMMO, EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x694F0F8 Offset: 0x694F0F8 VA: 0x694F0F8
	protected void KDHDADNNMHN(AnimationClip GHEGOIDHCGI, bool MIEDBCEDIEL, float KJFCIJHFHHM = 1) { }

	// RVA: 0x694D2A0 Offset: 0x694D2A0 VA: 0x694D2A0
	public void PlayEffect(ResourceID MGLNGCPFCNP, Transform CGBFKGHCDGL) { }

	// RVA: 0x69506DC Offset: 0x69506DC VA: 0x69506DC
	public void PlaySound(ResourceID MGLNGCPFCNP) { }

	// RVA: -1 Offset: -1
	protected T BKLOKDIFJDM<T>(ResourceID MGLNGCPFCNP) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797C300 Offset: 0x797C300 VA: 0x797C300
	|-PetAnimComponentBase.BKLOKDIFJDM<object>
	*/

	// RVA: 0x6950888 Offset: 0x6950888 VA: 0x6950888
	protected EFPHBFPDAAF JPDEAIMCLEF() { }

	// RVA: 0x69508EC Offset: 0x69508EC VA: 0x69508EC
	protected string JDAADCBGGIO() { }

	// RVA: 0x694BDCC Offset: 0x694BDCC VA: 0x694BDCC
	protected AnimationState NFAMMPJPEKF() { }

	// RVA: 0x694C828 Offset: 0x694C828 VA: 0x694C828
	public static bool IsLoop(JNKPELKGKIG BHGFJPDDIAD) { }

	// RVA: 0x6950A14 Offset: 0x6950A14 VA: 0x6950A14
	private void Update() { }

	// RVA: 0x694D904 Offset: 0x694D904 VA: 0x694D904 Slot: 8
	protected virtual void KMJKKNLMECH() { }

	// RVA: 0x694D9BC Offset: 0x694D9BC VA: 0x694D9BC Slot: 9
	protected virtual void JCNBHBCALGL(ResourceID MGLNGCPFCNP) { }

	// RVA: 0x6950AB4 Offset: 0x6950AB4 VA: 0x6950AB4 Slot: 4
	public void OnReusableObjectRecycled(ResourceID NDNMNKMLFIN, GameObject APLOHOJKLAG) { }

	[IDTag(1)]
	// RVA: 0x6950B48 Offset: 0x6950B48 VA: 0x6950B48
	public void PlayAnimEffect(string NLNCPBODMOH) { }

	[IDTag(0)]
	// RVA: 0x6950350 Offset: 0x6950350 VA: 0x6950350
	public void PlayAnimEffect(ResourceID BPKHAGEHPGH, bool DMEBGOGKIHN = true) { }

	// RVA: 0x694BED4 Offset: 0x694BED4 VA: 0x694BED4
	protected void IIBMNCGHNKO(Transform LPBMCDHLCGI, bool NKJBGGDEANL, bool KCDMHJEMJEG) { }

	// RVA: 0x6950D50 Offset: 0x6950D50 VA: 0x6950D50
	private void PADPJKDIGDG(GameObject APDNDLCPIGF) { }

	// RVA: 0x6951258 Offset: 0x6951258 VA: 0x6951258
	private static bool OCIOMIDOELN(GameObject ICEAKIFOLBB) { }

	// RVA: 0x694C458 Offset: 0x694C458 VA: 0x694C458
	protected void COGBHDKHKHF() { }

	// RVA: 0x694D734 Offset: 0x694D734 VA: 0x694D734
	public void .ctor() { }
}
