// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Player_TrainingHumanTarget : Player, IBridgingEntity // TypeDefIndex: 37040
{

	// Fields
	private static ulong FBNDANBEJOK; // 0x0
	private static readonly uint KLIIPIDFPCO; // 0x8
	private const uint JOEJOIEAJAB = 17;
	public static bool CanBeKilled; // 0xC
	public static bool ShowDamageInfo; // 0xD
	public static int TrainingHP; // 0x10
	public static uint MoveType; // 0x14
	public static uint TargetCountType; // 0x18
	public static uint TargetDistanceType; // 0x1C
	public static uint TrainingVestLevel; // 0x20
	public static uint TrainingHelmetLevel; // 0x24
	public static int[] TargetCountByTypes; // 0x28
	public static float[] BotStopMoveTime; // 0x30
	public static float[] BotSlowMoveTime; // 0x38
	public static float[] BotBornTime; // 0x40
	private MatchModelKillData CPCMHOOEHPD; // 0x28C8
	private bool FGEIOOIGFHF; // 0x28D0
	private Camera NPIGAIENJIN; // 0x28D8
	private float FEEMMOGHEBK; // 0x28E0
	private AvatarManager BOMCDKLAAPD; // 0x28E8
	private AACOHFNEAJJ ONKCMFANABC; // 0x28F0
	private uint IFHFEPMMHBL; // 0x28F8
	private uint BEMEDLMKAIK; // 0x28FC
	private Dictionary<uint, uint> NKKEBMKOGOG; // 0x2900
	public int BornPointIndex; // 0x2908
	public bool notShowByGrenadeDamage; // 0x290C
	private uint NMOCHKPMAPF; // 0x2910
	private bool FLPPKOCLEOB; // 0x2914
	private float AHCABFMJLIC; // 0x2918
	private float LHABANEHNLH; // 0x291C
	private string JANJDCFJMDH; // 0x2920
	private uint GPFKAOEKENO; // 0x2928
	private Vector3 NBDOEELKEBG; // 0x292C
	private float DFLGMGAGABA; // 0x2938
	private bool OAAPDJGIADE; // 0x293C
	private UGCEntityDataStore OPKCDKAEJCK; // 0x2940

	// Properties
	public virtual bool JEIGKFKFFBP { get; }
	public virtual bool KIGILIMCAJP { get; }
	public uint PJOEKGMLGAA { get; }

	// Methods

	// RVA: 0x6A68DFC Offset: 0x6A68DFC VA: 0x6A68DFC
	public static ulong GenerateHumanTargetId() { }

	// RVA: 0x6A68E9C Offset: 0x6A68E9C VA: 0x6A68E9C
	public static void ResetValue() { }

	// RVA: 0x6A69450 Offset: 0x6A69450 VA: 0x6A69450 Slot: 161
	public override void OnPlayerBeTouch() { }

	// RVA: 0x6A69598 Offset: 0x6A69598 VA: 0x6A69598 Slot: 440
	public virtual bool get_IsCanBeKilled() { }

	// RVA: 0x6A69644 Offset: 0x6A69644 VA: 0x6A69644 Slot: 441
	public virtual bool get_IsShowDamageInfo() { }

	// RVA: 0x6A696F8 Offset: 0x6A696F8 VA: 0x6A696F8
	public void InitHumanTargetPlayer(Transform CJHOIEMHEFN, HMGPJFPFGNN GNBLICHFLCD) { }

	// RVA: 0x6A69AE0 Offset: 0x6A69AE0 VA: 0x6A69AE0 Slot: 153
	protected override void BNADPKBHBPA() { }

	// RVA: 0x6A6A1B4 Offset: 0x6A6A1B4 VA: 0x6A6A1B4 Slot: 182
	public override int TakeDamage(int KINDDAJAODF, HMGPJFPFGNN JMFBIBMAPGC, AIKKFGIADLN FNIELMFKOPC, int BDKDICJPFBC = -1, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL, EMCCNFPLHJJ NBCEFJNLMLL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x6A6B048 Offset: 0x6A6B048 VA: 0x6A6B048
	public bool TryApplyTrainingProtectHelmet(ref int PPFKFMKGLCL, int BDKDICJPFBC, FIDHDOHBNGM FGIAFHLLFHE, EDIJDIGLEJG LFOBMGEMABE) { }

	// RVA: 0x6A6B7BC Offset: 0x6A6B7BC VA: 0x6A6B7BC Slot: 442
	protected virtual void AILGPMDCNJA(FIDHDOHBNGM FGIAFHLLFHE, int BDKDICJPFBC) { }

	// RVA: 0x6A6BC24 Offset: 0x6A6BC24 VA: 0x6A6BC24
	private void FJMEOPILPDO() { }

	// RVA: 0x6A6C110 Offset: 0x6A6C110 VA: 0x6A6C110 Slot: 443
	protected virtual void ICCFPBJHFAA() { }

	// RVA: 0x6A6C218 Offset: 0x6A6C218 VA: 0x6A6C218 Slot: 238
	public override Vector3 GetCharacterControllerTopPosition() { }

	// RVA: 0x6A6C2F8 Offset: 0x6A6C2F8 VA: 0x6A6C2F8
	private void LateUpdate() { }

	// RVA: 0x6A6C694 Offset: 0x6A6C694 VA: 0x6A6C694
	private void HLBEPIIONCB() { }

	// RVA: 0x6A6C848 Offset: 0x6A6C848 VA: 0x6A6C848 Slot: 65
	public override bool NeedAssit() { }

	// RVA: 0x6A6C8A8 Offset: 0x6A6C8A8 VA: 0x6A6C8A8 Slot: 66
	public override bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x6A6C068 Offset: 0x6A6C068 VA: 0x6A6C068
	private void LIPOKFJHNCO() { }

	// RVA: 0x6A6C9BC Offset: 0x6A6C9BC VA: 0x6A6C9BC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6A6CC04 Offset: 0x6A6CC04 VA: 0x6A6CC04
	private void FJOIPMIGFIF(int JMBIHKHIHFF) { }

	// RVA: 0x6A6CC70 Offset: 0x6A6CC70 VA: 0x6A6CC70
	public void ChangeEquipToggle(ETrainingToggleType PMLKEAFJMDF) { }

	// RVA: 0x6A6CD8C Offset: 0x6A6CD8C VA: 0x6A6CD8C Slot: 444
	public virtual void OnMoveTypeChanged() { }

	// RVA: 0x6A6D110 Offset: 0x6A6D110 VA: 0x6A6D110 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A6D010 Offset: 0x6A6D010 VA: 0x6A6D010
	public uint get_playerMoveType() { }

	// RVA: 0x6A6D318 Offset: 0x6A6D318 VA: 0x6A6D318 Slot: 445
	protected virtual void DIGDEIBKMHG(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A6D97C Offset: 0x6A6D97C VA: 0x6A6D97C
	public void SetTrainingVisible(bool JMBIHKHIHFF) { }

	// RVA: 0x6A6B378 Offset: 0x6A6B378 VA: 0x6A6B378
	private void APKPLGNONEM(ETrainingToggleType COAEPCNOMMO, uint HEAFHFBGPOF) { }

	// RVA: 0x6A6DA24 Offset: 0x6A6DA24 VA: 0x6A6DA24
	private uint AKPHPJOFOGN(ETrainingToggleType COAEPCNOMMO, uint HEAFHFBGPOF) { }

	// RVA: 0x6A69E7C Offset: 0x6A69E7C VA: 0x6A69E7C
	private void EKOCLCOFDJL() { }

	// RVA: 0x6A6DAF4 Offset: 0x6A6DAF4 VA: 0x6A6DAF4 Slot: 437
	public void OnLogicEntityCreated(string GFHCKJJNHMI) { }

	// RVA: 0x6A6AF54 Offset: 0x6A6AF54 VA: 0x6A6AF54 Slot: 436
	public string UGCEntityID() { }

	// RVA: 0x6A6DBE0 Offset: 0x6A6DBE0 VA: 0x6A6DBE0 Slot: 435
	public int BridgingTypeID() { }

	// RVA: 0x6A6DC40 Offset: 0x6A6DC40 VA: 0x6A6DC40
	public void InitByUGC(Transform DNJDEBJMCGP, HMGPJFPFGNN GNBLICHFLCD, int ACFBKCAHHOE, UGCEntityDataStore NCCNCLJHDDA) { }

	// RVA: 0x6A6BF00 Offset: 0x6A6BF00 VA: 0x6A6BF00
	private void KKKFHOKELFG() { }

	// RVA: 0x6A6E094 Offset: 0x6A6E094 VA: 0x6A6E094 Slot: 446
	protected virtual void OADKHICKIMG(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6A6E51C Offset: 0x6A6E51C VA: 0x6A6E51C Slot: 439
	public bool BridgingPropSetter(long NBLFIBFLALM, UGCSimpleValue JMBIHKHIHFF) { }

	// RVA: 0x6A6E738 Offset: 0x6A6E738 VA: 0x6A6E738 Slot: 438
	public IUGCValue BridgingPropGetter(long NBLFIBFLALM) { }

	// RVA: 0x6A6EA48 Offset: 0x6A6EA48 VA: 0x6A6EA48
	public void .ctor() { }

	// RVA: 0x6A6EBBC Offset: 0x6A6EBBC VA: 0x6A6EBBC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6A6EC1C Offset: 0x6A6EC1C VA: 0x6A6EC1C
	private void GEDOBJJPOAH() { }

	// RVA: 0x6A6EC20 Offset: 0x6A6EC20 VA: 0x6A6EC20
	public void <>iFixBaseProxy_OnPlayerBeTouch() { }

	// RVA: 0x6A6EC28 Offset: 0x6A6EC28 VA: 0x6A6EC28
	public void <>iFixBaseProxy_BNADPKBHBPA() { }

	// RVA: 0x6A6EC30 Offset: 0x6A6EC30 VA: 0x6A6EC30
	public int <>iFixBaseProxy_TakeDamage(int P0, HMGPJFPFGNN P1, AIKKFGIADLN P2, int P3, Vector3 P4, Vector3 P5, List<float> P6, EMCCNFPLHJJ P7, uint P8) { }

	// RVA: 0x6A6EC64 Offset: 0x6A6EC64 VA: 0x6A6EC64
	public Vector3 <>iFixBaseProxy_GetCharacterControllerTopPosition() { }

	// RVA: 0x6A6EC6C Offset: 0x6A6EC6C VA: 0x6A6EC6C
	public bool <>iFixBaseProxy_NeedAssit() { }

	// RVA: 0x6A6EC74 Offset: 0x6A6EC74 VA: 0x6A6EC74
	public bool <>iFixBaseProxy_CanAssitByWeapon(Player P0, LLKBKJNHFAO P1) { }

	// RVA: 0x6A6EC7C Offset: 0x6A6EC7C VA: 0x6A6EC7C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6A6EC84 Offset: 0x6A6EC84 VA: 0x6A6EC84
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}
