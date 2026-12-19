// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class PetAnimResManager : MonoBehaviour // TypeDefIndex: 36614
{

	// Fields
	private static PetAnimResManager PGIGLBIHIEB; // 0x0
	private IResourceRefCacheWithOwner EJDAGANIJJH; // 0x20
	private Dictionary<object, PetAnimResManager.ODFPKKGKNDE> GLHKPEPNBFF; // 0x28
	private Dictionary<uint, PetAnimResManager.ODFPKKGKNDE> OGLLCOHGOCJ; // 0x30

	// Properties
	public static PetAnimResManager FHBPFMOLADE { get; }

	// Methods

	// RVA: 0x694DDB8 Offset: 0x694DDB8 VA: 0x694DDB8
	public static PetAnimResManager get_Instance() { }

	// RVA: 0x6951C44 Offset: 0x6951C44 VA: 0x6951C44
	private void BNADPKBHBPA() { }

	// RVA: 0x6951D60 Offset: 0x6951D60 VA: 0x6951D60
	private void OnDestroy() { }

	// RVA: 0x6951EA8 Offset: 0x6951EA8 VA: 0x6951EA8
	public void OnUnInitWithInGameReload() { }

	// RVA: 0x6951F88 Offset: 0x6951F88 VA: 0x6951F88
	private void Update() { }

	// RVA: 0x695208C Offset: 0x695208C VA: 0x695208C
	private void HMDCIKBFJMG() { }

	// RVA: 0x694DF34 Offset: 0x694DF34 VA: 0x694DF34
	public Dictionary<uint, List<EFPHBFPDAAF>> CreateAnimDic(object CPPADHGBCEG, PetData BHALEMFNGJN, List<PetActionData> AMBDNNNPDID) { }

	// RVA: 0x69522F0 Offset: 0x69522F0 VA: 0x69522F0
	public Object GetResource(object CPPADHGBCEG, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x6952198 Offset: 0x6952198 VA: 0x6952198
	public void RegisterResource(object CPPADHGBCEG, Object APLOHOJKLAG) { }

	// RVA: 0x694EB50 Offset: 0x694EB50 VA: 0x694EB50
	public void ReleaseResources(object CPPADHGBCEG) { }

	// RVA: 0x694F8C4 Offset: 0x694F8C4 VA: 0x694F8C4
	public bool LoadAnimClip(object CPPADHGBCEG, EFPHBFPDAAF BILEJLBGMDO) { }

	// RVA: 0x695240C Offset: 0x695240C VA: 0x695240C
	public AnimationClip GetAnimClip(object CPPADHGBCEG, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x695264C Offset: 0x695264C VA: 0x695264C
	private PetAnimResManager.ODFPKKGKNDE JCLBFJGOJNN(object CPPADHGBCEG) { }

	// RVA: 0x6952708 Offset: 0x6952708 VA: 0x6952708
	private void GCBJANNOAIG(PetAnimResManager.ODFPKKGKNDE BILEJLBGMDO) { }

	// RVA: 0x6952880 Offset: 0x6952880 VA: 0x6952880
	private void PPNJALKEAEI(object CPPADHGBCEG, uint EIECGJDANGA) { }

	// RVA: 0x694FC74 Offset: 0x694FC74 VA: 0x694FC74
	public void CancelAsyncRequrests(object CPPADHGBCEG) { }

	// RVA: 0x6952950 Offset: 0x6952950 VA: 0x6952950
	private void MFAHKKCHOAH(object CPPADHGBCEG, uint EIECGJDANGA) { }

	// RVA: 0x694EC6C Offset: 0x694EC6C VA: 0x694EC6C
	public void PreloadIfNotLoading(object CPPADHGBCEG, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x694FCF8 Offset: 0x694FCF8 VA: 0x694FCF8
	public void LoadAnimClipAsyncOnceAtATime(object CPPADHGBCEG, EFPHBFPDAAF BILEJLBGMDO, Action<EFPHBFPDAAF> PKDILIFGKIM) { }

	// RVA: 0x6952A68 Offset: 0x6952A68 VA: 0x6952A68
	private void BGNBPDBLCIB(object CPPADHGBCEG, ResourceID IJNPKCNDFGJ, EFPHBFPDAAF BILEJLBGMDO, Action<EFPHBFPDAAF> PKDILIFGKIM) { }

	// RVA: 0x6952C90 Offset: 0x6952C90 VA: 0x6952C90
	private void IPDJJHEAPCC(uint EIECGJDANGA, Object APLOHOJKLAG) { }

	// RVA: 0x6952E74 Offset: 0x6952E74 VA: 0x6952E74
	private bool CPJDKMOHMDH(EFPHBFPDAAF BILEJLBGMDO, Object APLOHOJKLAG) { }

	// RVA: 0x6952FF8 Offset: 0x6952FF8 VA: 0x6952FF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ODFPKKGKNDE // TypeDefIndex: 36613
{

	// Fields
	public object OJFPLOFMLHL; // 0x10
	public uint PFLHBLKGPNB; // 0x18
	public ResourceID OFDPHCELFID; // 0x1C
	public EFPHBFPDAAF PNDMHBOGHJP; // 0x20
	public Action<EFPHBFPDAAF> APOLBIACGIE; // 0x28

	// Methods

	// RVA: 0x6952C88 Offset: 0x6952C88 VA: 0x6952C88
	public void .ctor() { }
}
