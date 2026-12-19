// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class CarAudioComponent : MonoBehaviour // TypeDefIndex: 34144
{

	// Fields
	public CarAudioComponent.ALMJNFPJHKH engineSoundStyle; // 0x20
	public float pitchMultiplier; // 0x24
	public float lowPitchMin; // 0x28
	public float lowPitchMax; // 0x2C
	public float highPitchMultiplier; // 0x30
	public float maxRolloffDistance; // 0x34
	public float dopplerLevel; // 0x38
	public bool useDoppler; // 0x3C
	public string HighAccelerationResourceName; // 0x40
	public string StartUpResourceName; // 0x48
	public string StopResourceName; // 0x50
	public string SkidResourceName; // 0x58
	private AudioSource DAPNNLCOGKC; // 0x60
	private AudioSource LPMOGIBBMNC; // 0x68
	private AudioSource BJMLCHGMIPL; // 0x70
	private AudioSource NCPFJJOHEKP; // 0x78
	private AudioSource HNLFFFGMCPE; // 0x80
	private ResourceID IDDGJFIMGHD; // 0x88
	private ResourceID MDGCCEJGKMN; // 0x8C
	private ResourceID IMGHPBJLLPL; // 0x90
	private bool NONONOBHGMG; // 0x94
	private VehicleControllerInterface KEPMGCOONNJ; // 0x98
	private Vehicle OOMNMDFPGLF; // 0xA0
	private bool JNCGOCBLNLJ; // 0xA8
	private bool KCJAHHMFJFK; // 0xA9
	private Dictionary<ResourceID, AudioSource> LPPEADIOCIG; // 0xB0
	private Dictionary<uint, CarAudioComponent.EGGMMGGCALL> PDIFIDJBGOL; // 0xB8
	private HashSet<AudioSource> DOFKBAKCILJ; // 0xC0
	private int DADCCCIAJLH; // 0xC8
	private bool ANFNHOCDKCJ; // 0xCC
	private bool JIBEGFJIJOC; // 0xCD
	private int EIGGEKJFKAF; // 0xD0
	private bool LAOMIBFLKBO; // 0xD4
	private bool LMHANMPEIBM; // 0xD5

	// Methods

	// RVA: 0x5D65D60 Offset: 0x5D65D60 VA: 0x5D65D60
	public void StartSound(bool FDAFDDJMDLN) { }

	// RVA: 0x5D668D4 Offset: 0x5D668D4 VA: 0x5D668D4
	public void StopSound() { }

	// RVA: 0x5D67190 Offset: 0x5D67190 VA: 0x5D67190
	private void OnDestroy() { }

	// RVA: 0x5D671F0 Offset: 0x5D671F0 VA: 0x5D671F0
	private float FCPGIJHHHNN() { }

	// RVA: 0x5D6746C Offset: 0x5D6746C VA: 0x5D6746C
	public void OnVisibleChanged(bool PKDCMPPAHPC) { }

	// RVA: 0x5D674C8 Offset: 0x5D674C8 VA: 0x5D674C8
	private void KCOILOGBGLA() { }

	// RVA: 0x5D67544 Offset: 0x5D67544 VA: 0x5D67544
	private void Update() { }

	// RVA: 0x5D665F0 Offset: 0x5D665F0 VA: 0x5D665F0
	private AudioSource POPDANHCNJN(ResourceID NEBNNOOHNFG, bool DJNFFNFJHJO = true) { }

	// RVA: 0x5D68724 Offset: 0x5D68724 VA: 0x5D68724
	private AudioSource MPNBBNAAGHO(ResourceID NEBNNOOHNFG) { }

	// RVA: 0x5D69518 Offset: 0x5D69518 VA: 0x5D69518
	private void IPCACMABEIM(ResourceID NEBNNOOHNFG, AudioSource ABOIEBPGOPA, bool DJNFFNFJHJO) { }

	// RVA: 0x5D691C4 Offset: 0x5D691C4 VA: 0x5D691C4
	private void HDLMPKJDHGN(ResourceID NEBNNOOHNFG, AudioSource ABOIEBPGOPA, bool DJNFFNFJHJO) { }

	// RVA: 0x5D6977C Offset: 0x5D6977C VA: 0x5D6977C
	private void PIFKNDEGONL(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5D69004 Offset: 0x5D69004 VA: 0x5D69004
	private void EFIELMMMLFP(AudioSource ABOIEBPGOPA, AudioClip GHEGOIDHCGI, bool DJNFFNFJHJO) { }

	// RVA: 0x5D68588 Offset: 0x5D68588 VA: 0x5D68588
	private void HHJBJBJKLCE(AudioSource ABOIEBPGOPA) { }

	// RVA: 0x5D69A18 Offset: 0x5D69A18 VA: 0x5D69A18
	private void KHEBLILKFLE(AudioSource ABOIEBPGOPA) { }

	// RVA: 0x5D684AC Offset: 0x5D684AC VA: 0x5D684AC
	private void JCICKFODCDG() { }

	// RVA: 0x5D69B68 Offset: 0x5D69B68 VA: 0x5D69B68
	private void BCJAOFKGNGO(AudioSource ABOIEBPGOPA) { }

	// RVA: 0x5D68D1C Offset: 0x5D68D1C VA: 0x5D68D1C
	private void EKGPHFJEKEO(AudioSource ABOIEBPGOPA) { }

	// RVA: 0x5D66BA8 Offset: 0x5D66BA8 VA: 0x5D66BA8
	private void PAMBMNNFMFP() { }

	// RVA: 0x5D66DB4 Offset: 0x5D66DB4 VA: 0x5D66DB4
	private void OBMIABICKBE(ref AudioSource JEIIOGGCMFB, ref AudioSource ABOIEBPGOPA) { }

	// RVA: 0x5D69CC0 Offset: 0x5D69CC0 VA: 0x5D69CC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ALMJNFPJHKH // TypeDefIndex: 34142
{

	// Fields
	public int value__; // 0x0
	public const CarAudioComponent.ALMJNFPJHKH Simple = 0;
	public const CarAudioComponent.ALMJNFPJHKH FourChannel = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EGGMMGGCALL // TypeDefIndex: 34143
{

	// Fields
	public ResourceID HGCNMGCJHNL; // 0x10
	public AudioSource BFPPBDGMAIJ; // 0x18
	public bool MEGOMKIGKED; // 0x20
	public int BIIBHNHCABF; // 0x24

	// Methods

	// RVA: 0x5D69774 Offset: 0x5D69774 VA: 0x5D69774
	public void .ctor() { }
}
