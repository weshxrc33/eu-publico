// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[RequireComponent]
public class LevelObjectPOIMission : BaseLevelObject // TypeDefIndex: 35736
{

	// Fields
	public uint MissionType; // 0x138
	public uint TargetShopId; // 0x13C
	public int StartTimeMs; // 0x140
	public float Radis; // 0x144
	public Vector3 RangePosition; // 0x148
	private const float FOABNKHKMLO = 1;
	private float FKLMJLGNCFP; // 0x154
	private uint BCLCBCIOOAC; // 0x158
	private uint LOOCKIENNBP; // 0x15C
	private uint NBBEABNBOGJ; // 0x160
	private uint CJJCJMOKJHD; // 0x164
	private uint BMHOAJHBAIH; // 0x168
	private bool HBMHIFCALJL; // 0x16C
	private bool PBBNDEEJFLN; // 0x16D
	private bool JFFJPGDJCLJ; // 0x16E
	private bool NJMOFAJAHFI; // 0x16F
	public Transform IconTransfrom; // 0x170
	private bool ILDHCENEBGD; // 0x178

	// Properties
	public bool MEPINLIOEPC { get; }

	// Methods

	// RVA: 0x64E022C Offset: 0x64E022C VA: 0x64E022C
	public bool get_MapIconIsShowed() { }

	// RVA: 0x64E028C Offset: 0x64E028C VA: 0x64E028C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x64E0314 Offset: 0x64E0314 VA: 0x64E0314
	public void DestroySelf() { }

	// RVA: 0x64E04FC Offset: 0x64E04FC VA: 0x64E04FC
	public void OnLocalPlayerEnter() { }

	// RVA: 0x64E04A0 Offset: 0x64E04A0 VA: 0x64E04A0
	public void OnLocalPlayerExit() { }

	// RVA: 0x64E055C Offset: 0x64E055C VA: 0x64E055C
	private void COCMFFLCCGG() { }

	// RVA: 0x64E0658 Offset: 0x64E0658 VA: 0x64E0658
	private void BDGDNNEBKCL() { }

	// RVA: 0x64E09E8 Offset: 0x64E09E8 VA: 0x64E09E8
	private void JCCHNGPLKFL() { }

	// RVA: 0x64E0B08 Offset: 0x64E0B08 VA: 0x64E0B08
	private void JAGJHAMGOOL() { }

	// RVA: 0x64E0C30 Offset: 0x64E0C30 VA: 0x64E0C30
	private void JDLJKBMFIFH() { }

	// RVA: 0x64E0C88 Offset: 0x64E0C88 VA: 0x64E0C88 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x64E0728 Offset: 0x64E0728 VA: 0x64E0728
	public bool HasOwnerTeam() { }

	// RVA: 0x64E0EAC Offset: 0x64E0EAC VA: 0x64E0EAC
	public byte OwnerTeam() { }

	// RVA: 0x64E0FAC Offset: 0x64E0FAC VA: 0x64E0FAC
	public bool IsLocalOwnerTeam() { }

	// RVA: 0x64E082C Offset: 0x64E082C VA: 0x64E082C
	public bool IsCompleted() { }

	// RVA: 0x64E10F0 Offset: 0x64E10F0 VA: 0x64E10F0
	private void NPGLMIKIKMD(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x64E1240 Offset: 0x64E1240 VA: 0x64E1240
	private void POKPJOLNBIF() { }

	// RVA: 0x64E16C4 Offset: 0x64E16C4 VA: 0x64E16C4
	private void MDHLBFLMBOA(ResourceID ACCPPACOFOF, Transform IMEILNELMEN, float GIMDBFLPKGG, ref uint BOLGKCEKLJD, bool EFOAPKBHKGO, ManagedVisualInstanceHolder.OnManagedInstanceAttached FBIOEAOAGPK) { }

	// RVA: 0x64E1914 Offset: 0x64E1914 VA: 0x64E1914
	private void ODLJLICAHPG(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x64E1A98 Offset: 0x64E1A98 VA: 0x64E1A98 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x64E149C Offset: 0x64E149C VA: 0x64E149C
	private void OMJMHILFOCK() { }

	// RVA: 0x64E1BC0 Offset: 0x64E1BC0 VA: 0x64E1BC0
	private void NPIIDLGGCNE(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x64E1CE0 Offset: 0x64E1CE0 VA: 0x64E1CE0
	private void NDOJOCHIIMI() { }

	// RVA: 0x64E0924 Offset: 0x64E0924 VA: 0x64E0924
	public bool CheckStart() { }

	// RVA: 0x64E1B5C Offset: 0x64E1B5C VA: 0x64E1B5C
	public bool CheckCanUse() { }

	// RVA: 0x64E1FD8 Offset: 0x64E1FD8 VA: 0x64E1FD8
	public AHJPAEJCLHL GetCanUseReason() { }

	// RVA: 0x64E2094 Offset: 0x64E2094 VA: 0x64E2094
	public bool CheckLocalTeamHasPOIMission() { }

	// RVA: 0x64E215C Offset: 0x64E215C VA: 0x64E215C
	public string GetPOIName() { }

	// RVA: 0x64E26E4 Offset: 0x64E26E4 VA: 0x64E26E4
	public void SetData(uint DKFMGIMBHLD, uint AFPKJHOIJJF, float EKONKOCKGCI, int HKAPBPDPCMH, Vector3 DJLOEBEJDPI, float MIKKIMGJLHB, bool CMLEGOPGGGE = false) { }

	// RVA: 0x64E28C4 Offset: 0x64E28C4 VA: 0x64E28C4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x64E2924 Offset: 0x64E2924 VA: 0x64E2924 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x64E2B84 Offset: 0x64E2B84 VA: 0x64E2B84 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x64E2D14 Offset: 0x64E2D14 VA: 0x64E2D14 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x64E2E90 Offset: 0x64E2E90 VA: 0x64E2E90
	private void GMOGBBENJPI(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x64E3030 Offset: 0x64E3030 VA: 0x64E3030
	private void DDBOACAIBDK(bool PGCDOJFHJOG) { }

	// RVA: 0x64E3134 Offset: 0x64E3134 VA: 0x64E3134 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x64E3210 Offset: 0x64E3210 VA: 0x64E3210 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x64E2BF8 Offset: 0x64E2BF8 VA: 0x64E2BF8
	private void GOBBKBILHGA() { }

	// RVA: 0x64E32F4 Offset: 0x64E32F4 VA: 0x64E32F4
	public void .ctor() { }

	// RVA: 0x64E3304 Offset: 0x64E3304 VA: 0x64E3304
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x64E330C Offset: 0x64E330C VA: 0x64E330C
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x64E3314 Offset: 0x64E3314 VA: 0x64E3314
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x64E331C Offset: 0x64E331C VA: 0x64E331C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x64E3324 Offset: 0x64E3324 VA: 0x64E3324
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x64E332C Offset: 0x64E332C VA: 0x64E332C
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x64E3334 Offset: 0x64E3334 VA: 0x64E3334
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x64E333C Offset: 0x64E333C VA: 0x64E333C
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }
}
