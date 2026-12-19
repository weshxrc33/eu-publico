// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelVehicle : BaseLevelObject, IEventContext // TypeDefIndex: 35968
{

	// Fields
	public Transform VehicleChipEffectParentNode; // 0x138
	private LevelShield CBHGHDIAKLN; // 0x140
	private VehicleMarkController OECMJNEPOIF; // 0x148
	private EntityVisualEffectManager FENACDPKLDI; // 0x150
	private uint AOOIOAFFPAK; // 0x158
	private ResourceID JBLKIBAPELE; // 0x15C
	private bool HDFNIEGOMGE; // 0x160
	private uint GJPMEDACAPG; // 0x164
	private bool BGHGKDAANNH; // 0x168
	private const float GLKGDCNLAKL = 1;
	private float JDJKPLKODOA; // 0x16C
	private bool ICGPBPNCLNP; // 0x170
	private bool BGLPADBKACC; // 0x171
	private VisualInstanceHolder MKLEPCFPADL; // 0x178
	private VisualInstanceHolder KOOCLMLMAME; // 0x180
	public Transform OverdriveAccEffect_Head; // 0x188
	public Transform OverdriveAccEffect_Left; // 0x190
	public Transform OverdriveAccEffect_Right; // 0x198
	public Transform OverdriveDccEffect_Right; // 0x1A0
	public Transform OverdriveDccEffect_Left; // 0x1A8
	public Transform OverdriveDccEffect_Back; // 0x1B0
	public Transform OverdriveDccEffect_Wheel_1; // 0x1B8
	public Transform OverdriveDccEffect_Wheel_2; // 0x1C0
	public static LevelVehicle.FDGKJOOBBDB vehicleActionGetOn; // 0x0
	public static LevelVehicle.JDJFJIDLJCG vehicleActionGetOff; // 0x8
	public static LevelVehicle.GCOPBDEBIHH vehicleActionInitState; // 0x10
	public static LevelVehicle.ONJJDCKOOOK vehicleActionSyncState; // 0x18
	public static LevelVehicle.MFHAJCHGELM vehicleActionSyncDead; // 0x20
	public static LevelVehicle.NDPGPEIBIGG vehicleActionForceSyncState; // 0x28
	public static LevelVehicle.MFCPKINKKPH vehicleActionExplode; // 0x30
	public static LevelVehicle.COBINIPJNMH vehicleActionInvSync; // 0x38
	public static LevelVehicle.OIJBJAMOHJN vehicleActionInvPickup; // 0x40
	public static LevelVehicle.LNPJLICCMLP vehicleActionInvDrop; // 0x48
	public static LevelVehicle.ICHDMMNGDLD vehicleActionInvChange; // 0x50
	public static LevelVehicle.NHEGMNNNGGF vehicleActionChangeAuth; // 0x58
	public static LevelVehicle.CPKIBDIDAIC vehicleActionChangeSeat; // 0x60
	public static LevelVehicle.FCEBFMOFDON vehicleActionSyncPostion; // 0x68
	public static LevelVehicle.IAHIDKNPFLC vehicleActionInvUse; // 0x70
	public static LevelVehicle.NKELDHEJKNI vehicleActionInvStopUse; // 0x78
	public static LevelVehicle.OJCEMNFCBBL vehicleActionOverdrive; // 0x80
	public static LevelVehicle.GNJICJEFKEC vehicleStateChangeEvent; // 0x88
	[CompilerGenerated]
	private static Action DGNLICALHKL; // 0x90
	private VehicleControllerInfo PIKIOJEMJIC; // 0x1C8
	private UGCVehicleRepItem HMGEHMMBANL; // 0x1D0
	private UGCCarVehicleRepItem IDDMNHHPDPH; // 0x1D8
	private UGCBumperVehicleRepItem MCEJJPKHAJP; // 0x1E0
	private UGCHelicopterRepItem MNBBJPJKKJP; // 0x1E8
	private UGCCarRepItem BGILFANEDCK; // 0x1F0
	private UGCHorseRepItem HHAFLJPPMDH; // 0x1F8
	[CompilerGenerated]
	private UGCAimAssistEntityRepItem <OGIKDMDBAFE>k__BackingField; // 0x200
	public Vehicle m_Vehicle; // 0x208
	public bool IsLocalPlayerEnteredTrigger; // 0x210
	private JFBJGJIGPGD OBLDMCJDNGE; // 0x218
	private uint DLDNNNAICJJ; // 0x220
	private bool IIPGJLMMHFN; // 0x224
	private ResourceID HKFEHOJGOOM; // 0x228
	private GameObject OHJGMNGGBEK; // 0x230
	private GameObject EHDBLPNIHJP; // 0x238
	private ResourceID LOKHJFIDGNL; // 0x240
	private uint GOILCEMCFOO; // 0x244
	private ResourceID BOPJBHAFCOC; // 0x248
	[CompilerGenerated]
	private bool <CLIBBDOJHGN>k__BackingField; // 0x24C
	public bool IsInOverdrive; // 0x24D
	public LevelVehicle.GMBHABGOIGF CurrentOverdriveState; // 0x250
	public float OverdriveCooldownEndTime; // 0x254
	public float OverdriveAccelerationEndTime; // 0x258
	public float OverdriveDecelerationEndTime; // 0x25C
	private uint EGGLMPMCDEB; // 0x260
	private uint BOKEPHKIICM; // 0x264
	private uint HOINPNNKBGF; // 0x268
	private VehicleOverdriveAccEffectInfo FCKIEAKHKOB; // 0x270
	private VehicleOverdriveDccEffectInfo LKEEFBJJBMD; // 0x278
	private GameObject GOPCMCLIJGN; // 0x280
	private readonly List<BoneNameRef> HMOJABBNAAG; // 0x288
	private uint EEAKKFEPPAN; // 0x290
	private uint KDPPJPHABDL; // 0x294
	private AudioPlaybackParams_Unity EBLPALEFLMF; // 0x298
	private uint BFAGIABMCJF; // 0x2A0
	private uint LADMPDKAODM; // 0x2A4

	// Properties
	public LevelShield OCKJKGNKPGH { get; }
	public UGCAimAssistEntityRepItem CEHNGJAHFGE { get; set; }
	public JFBJGJIGPGD AACOHFNEAJJ { get; }
	public bool NKHKLHCODEL { get; }
	public int NHPCKJECEIP { get; set; }
	public int KPHGGGLKECP { get; set; }
	public byte JEEMGENIBBM { get; set; }
	public byte OIKBMOJDNBJ { get; set; }
	public byte LGLIGLBMFDH { get; set; }
	public uint DEHFEBJMHIO { get; set; }
	public bool MDKKFMADEHN { get; }
	public bool EFJELEPLOKI { get; set; }

	// Methods

	// RVA: 0x65C47BC Offset: 0x65C47BC VA: 0x65C47BC
	public LevelShield get_Shield() { }

	[CompilerGenerated]
	// RVA: 0x65C4814 Offset: 0x65C4814 VA: 0x65C4814
	public static void add_OverdriveAvailabilityChanged(Action JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x65C4904 Offset: 0x65C4904 VA: 0x65C4904
	public static void remove_OverdriveAvailabilityChanged(Action JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x65C49F4 Offset: 0x65C49F4 VA: 0x65C49F4
	public UGCAimAssistEntityRepItem get_AimAssistRepItem() { }

	[CompilerGenerated]
	// RVA: 0x65C49FC Offset: 0x65C49FC VA: 0x65C49FC
	private void EMHNAHBNAKH(UGCAimAssistEntityRepItem JMBIHKHIHFF) { }

	// RVA: 0x65C4A08 Offset: 0x65C4A08 VA: 0x65C4A08 Slot: 75
	public override void RegisterThis(DJPPHMNBDGN NFGODEOKJDM, uint MGLNGCPFCNP) { }

	// RVA: 0x65C4AE4 Offset: 0x65C4AE4 VA: 0x65C4AE4
	public JFBJGJIGPGD get_InventoryManager() { }

	// RVA: 0x65C4BC4 Offset: 0x65C4BC4 VA: 0x65C4BC4
	public bool get_InventoryManagerInited() { }

	// RVA: 0x65C4C24 Offset: 0x65C4C24 VA: 0x65C4C24
	public bool IsEquipped(CKDLPOMNIAL BMAAIPMCDNF) { }

	// RVA: 0x65C4CA4 Offset: 0x65C4CA4 VA: 0x65C4CA4
	public bool UseEquipped(CKDLPOMNIAL BMAAIPMCDNF) { }

	// RVA: 0x65C4D24 Offset: 0x65C4D24 VA: 0x65C4D24
	public void SetVehicleData(LDDOLCACKHH BHALEMFNGJN, int KEBDLGKGDKF) { }

	// RVA: 0x65C5180 Offset: 0x65C5180 VA: 0x65C5180 Slot: 86
	public override void OnCameraCullingMaskChanged() { }

	// RVA: 0x65C51DC Offset: 0x65C51DC VA: 0x65C51DC
	public void SetVisibility(uint GCDNEOOIDCF, bool LMMICKKKMFH) { }

	// RVA: 0x65C53BC Offset: 0x65C53BC VA: 0x65C53BC
	private void MPMFINFMJFD() { }

	// RVA: 0x65C5454 Offset: 0x65C5454 VA: 0x65C5454
	private bool ENAJCBMADLB() { }

	// RVA: 0x65C5524 Offset: 0x65C5524 VA: 0x65C5524
	public void OnHitIceWall(bool NJLFNGOPKAG) { }

	// RVA: 0x65C5590 Offset: 0x65C5590 VA: 0x65C5590 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65C5618 Offset: 0x65C5618 VA: 0x65C5618
	public byte GetTeamID() { }

	// RVA: 0x65C56E4 Offset: 0x65C56E4 VA: 0x65C56E4 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65C61D8 Offset: 0x65C61D8 VA: 0x65C61D8 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65C7A38 Offset: 0x65C7A38 VA: 0x65C7A38 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x65C7A98 Offset: 0x65C7A98 VA: 0x65C7A98
	public int get_CurHP() { }

	// RVA: 0x65C7BA8 Offset: 0x65C7BA8 VA: 0x65C7BA8
	public void set_CurHP(int JMBIHKHIHFF) { }

	// RVA: 0x65C7CC4 Offset: 0x65C7CC4 VA: 0x65C7CC4
	public int get_MaxHP() { }

	// RVA: 0x65C7DD4 Offset: 0x65C7DD4 VA: 0x65C7DD4
	public void set_MaxHP(int JMBIHKHIHFF) { }

	// RVA: 0x65C7EF0 Offset: 0x65C7EF0 VA: 0x65C7EF0
	public byte get_Shape() { }

	// RVA: 0x65C8004 Offset: 0x65C8004 VA: 0x65C8004
	public void set_Shape(byte JMBIHKHIHFF) { }

	// RVA: 0x65C8120 Offset: 0x65C8120 VA: 0x65C8120
	public byte get_ParachuteState() { }

	// RVA: 0x65C822C Offset: 0x65C822C VA: 0x65C822C
	public void set_ParachuteState(byte JMBIHKHIHFF) { }

	// RVA: 0x65C8348 Offset: 0x65C8348 VA: 0x65C8348
	public byte get_AirDropState() { }

	// RVA: 0x65C845C Offset: 0x65C845C VA: 0x65C845C
	public void set_AirDropState(byte JMBIHKHIHFF) { }

	// RVA: 0x65C8578 Offset: 0x65C8578 VA: 0x65C8578
	public uint get_SkinID() { }

	// RVA: 0x65C8684 Offset: 0x65C8684 VA: 0x65C8684
	public void set_SkinID(uint JMBIHKHIHFF) { }

	// RVA: 0x65C8798 Offset: 0x65C8798 VA: 0x65C8798
	public bool get_IsStable() { }

	// RVA: 0x65C88AC Offset: 0x65C88AC VA: 0x65C88AC Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65C997C Offset: 0x65C997C VA: 0x65C997C Slot: 89
	protected virtual void NMAOJIFFCHK(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x65C9DB8 Offset: 0x65C9DB8 VA: 0x65C9DB8 Slot: 90
	protected virtual void GANDEICHIED(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x65C9B40 Offset: 0x65C9B40 VA: 0x65C9B40
	public void PlayDamageEffectAndSound() { }

	// RVA: 0x65C9F1C Offset: 0x65C9F1C VA: 0x65C9F1C
	private void COFIPJCCMBB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65C9FB8 Offset: 0x65C9FB8 VA: 0x65C9FB8
	private void IBDINHIMECD(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CA054 Offset: 0x65CA054 VA: 0x65CA054
	private void BNOIKCNMGCI(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CA0F0 Offset: 0x65CA0F0 VA: 0x65CA0F0
	private void HNANPPMMPAN(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x65CA190 Offset: 0x65CA190 VA: 0x65CA190
	private void EOOEJOFDNID(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65CA22C Offset: 0x65CA22C VA: 0x65CA22C
	private void IPFCEPCCHDM(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65CA2B4 Offset: 0x65CA2B4 VA: 0x65CA2B4
	public void OnVehicleGearVFXReceived() { }

	// RVA: 0x65CA314 Offset: 0x65CA314 VA: 0x65CA314
	private void INAPDANIMFO(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65CA39C Offset: 0x65CA39C VA: 0x65CA39C
	private void PBMMEMCIHAJ(sbyte AFLOKFJINHC, sbyte PJNPMDCNNCA) { }

	// RVA: 0x65CA6A0 Offset: 0x65CA6A0 VA: 0x65CA6A0
	private void DKGEDCOEFHG(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CA7F4 Offset: 0x65CA7F4 VA: 0x65CA7F4
	public byte GetHealState() { }

	// RVA: 0x65CA900 Offset: 0x65CA900 VA: 0x65CA900
	private void INIAJJOHPHK(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CABC8 Offset: 0x65CABC8 VA: 0x65CABC8
	private void DAJDCOAFOKB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CAF7C Offset: 0x65CAF7C VA: 0x65CAF7C
	private ResourceID IJPDBBCBHMI() { }

	// RVA: 0x65CB1F4 Offset: 0x65CB1F4 VA: 0x65CB1F4
	private void PJAKGDGMDEE(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CB26C Offset: 0x65CB26C VA: 0x65CB26C
	private void EFBAMBCHJBJ(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65CB4C0 Offset: 0x65CB4C0 VA: 0x65CB4C0
	private void GBPCKMGMOOE(sbyte AFLOKFJINHC, sbyte PJNPMDCNNCA) { }

	// RVA: 0x65CB61C Offset: 0x65CB61C VA: 0x65CB61C
	public byte GetVehicleRouteID() { }

	// RVA: 0x65CB730 Offset: 0x65CB730 VA: 0x65CB730
	private uint GHBAMLNMMPP() { }

	// RVA: 0x65CB844 Offset: 0x65CB844 VA: 0x65CB844
	public bool IsInLockState() { }

	// RVA: 0x65CB958 Offset: 0x65CB958 VA: 0x65CB958
	private void DPDOGLOAFIO(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x65CBBA8 Offset: 0x65CBBA8 VA: 0x65CBBA8
	private void APNKFOJMGOP(bool ODFDOPMFIIE, uint AHCAKIGAIEC) { }

	// RVA: 0x65CC770 Offset: 0x65CC770 VA: 0x65CC770
	private Vector3 JOINHDAEPHL() { }

	// RVA: 0x65CC878 Offset: 0x65CC878 VA: 0x65CC878
	public void ShowVehicleChipScanEffect(ResourceID FDFPKMCDEIL, float LGLKKFLPMAJ) { }

	// RVA: 0x65CCD1C Offset: 0x65CCD1C VA: 0x65CCD1C
	public Vector3 GetScanEffectScaleForVehicleType() { }

	// RVA: 0x65CC0AC Offset: 0x65CC0AC VA: 0x65CC0AC
	public void RefreshVehicleChipAttribute(bool ODFDOPMFIIE, uint BMJFIFFMHCJ) { }

	// RVA: 0x65CCE1C Offset: 0x65CCE1C VA: 0x65CCE1C
	public void SomeoneChangeSeat(bool GKAJIAAGLDF, Player GMDLNNBJEIN) { }

	// RVA: 0x65CD474 Offset: 0x65CD474 VA: 0x65CD474
	private void JAJPBGAGEOJ(bool GKAJIAAGLDF, Player GMDLNNBJEIN) { }

	// RVA: 0x65CD70C Offset: 0x65CD70C VA: 0x65CD70C
	public void HideAirDropEffect() { }

	// RVA: 0x65CD78C Offset: 0x65CD78C VA: 0x65CD78C
	public void EnableShield(bool BKHCOOMNIGN = false) { }

	// RVA: 0x65CDAF8 Offset: 0x65CDAF8 VA: 0x65CDAF8
	public void Init(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x65CDF9C Offset: 0x65CDF9C VA: 0x65CDF9C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x65CE108 Offset: 0x65CE108 VA: 0x65CE108 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x65CE190 Offset: 0x65CE190 VA: 0x65CE190 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65CEB80 Offset: 0x65CEB80 VA: 0x65CEB80 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x65CECC8 Offset: 0x65CECC8 VA: 0x65CECC8 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x65CEDC4 Offset: 0x65CEDC4 VA: 0x65CEDC4
	public sbyte GetVehicleLevel() { }

	// RVA: 0x65CEED8 Offset: 0x65CEED8 VA: 0x65CEED8
	private void AKJKLGNPFPL(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x65CF01C Offset: 0x65CF01C VA: 0x65CF01C
	private void DIECDEELGAA(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x65CF5EC Offset: 0x65CF5EC VA: 0x65CF5EC
	public bool IsSlowDownBySpeedChangeZone() { }

	[CompilerGenerated]
	// RVA: 0x65CF708 Offset: 0x65CF708 VA: 0x65CF708
	public void set_IsLockInput(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x65CF710 Offset: 0x65CF710 VA: 0x65CF710
	public bool get_IsLockInput() { }

	[IDTag(0)]
	// RVA: 0x65CF718 Offset: 0x65CF718 VA: 0x65CF718
	public bool TryReplace(out string NGJBMPCPOEN) { }

	[IDTag(1)]
	// RVA: 0x65CF9F0 Offset: 0x65CF9F0 VA: 0x65CF9F0
	public void TryReplace(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x65CFC9C Offset: 0x65CFC9C VA: 0x65CFC9C
	public void CreateUGC(string HJECHGABIOD, string AKMFDNIBALH) { }

	// RVA: 0x65D031C Offset: 0x65D031C VA: 0x65D031C Slot: 57
	public override void OnUGCEntityCreated(string GFHCKJJNHMI, string NNKBJEOGBEO) { }

	// RVA: 0x65D0E9C Offset: 0x65D0E9C VA: 0x65D0E9C
	public void SyncUGCDataStore2VehicleControllerInfo() { }

	// RVA: 0x65D05DC Offset: 0x65D05DC VA: 0x65D05DC
	public void SyncVehicleControllerInfo2UGCDataStore() { }

	// RVA: 0x65D1CB8 Offset: 0x65D1CB8 VA: 0x65D1CB8 Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x65D1A28 Offset: 0x65D1A28 VA: 0x65D1A28
	public void RefreshVehicleSkin() { }

	// RVA: 0x65D2B60 Offset: 0x65D2B60 VA: 0x65D2B60
	public uint GetAutoChooseRouteTime() { }

	// RVA: 0x65D2D10 Offset: 0x65D2D10 VA: 0x65D2D10
	public bool IsInvincible() { }

	// RVA: 0x65D2E1C Offset: 0x65D2E1C VA: 0x65D2E1C
	private void DHMKKGJPJJM(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65D31C4 Offset: 0x65D31C4 VA: 0x65D31C4
	private void LGELHDLDJBO(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65D32E0 Offset: 0x65D32E0 VA: 0x65D32E0
	public void RequestOverDrive() { }

	// RVA: 0x65D345C Offset: 0x65D345C VA: 0x65D345C
	public void TickOverdrive() { }

	// RVA: 0x65D3D98 Offset: 0x65D3D98 VA: 0x65D3D98
	public bool IsModeAllowOverdrive() { }

	// RVA: 0x65C7258 Offset: 0x65C7258 VA: 0x65C7258
	public void StartOverdrive(float LPFOFGOGOEL, bool GPCAPCPCBOA) { }

	// RVA: 0x65D491C Offset: 0x65D491C VA: 0x65D491C
	private void CAIBCMDKPHG(GameObject APDNDLCPIGF) { }

	// RVA: 0x65D4324 Offset: 0x65D4324 VA: 0x65D4324
	private void BFGNNPHDGMP() { }

	// RVA: 0x65D3F2C Offset: 0x65D3F2C VA: 0x65D3F2C
	private ResourceID BCBBOEBMDAF() { }

	// RVA: 0x65D41AC Offset: 0x65D41AC VA: 0x65D41AC
	private ResourceID EOEHOIBLKMJ() { }

	// RVA: 0x65D4558 Offset: 0x65D4558 VA: 0x65D4558
	private ResourceID FEMAFODILNL(bool HCAKBAJDDEA) { }

	// RVA: 0x65CD304 Offset: 0x65CD304 VA: 0x65CD304
	private ResourceID FKEOALACLHK() { }

	// RVA: 0x65D356C Offset: 0x65D356C VA: 0x65D356C
	private void AKIGFGGCCHF() { }

	// RVA: 0x65D4C54 Offset: 0x65D4C54 VA: 0x65D4C54
	public void ReapplyOverdriveBoost() { }

	// RVA: 0x65C6DE8 Offset: 0x65C6DE8 VA: 0x65C6DE8
	private void ANLHMICCMGD() { }

	// RVA: 0x65CE840 Offset: 0x65CE840 VA: 0x65CE840
	public void RecycleOverdriveEffect() { }

	// RVA: 0x65D4F58 Offset: 0x65D4F58 VA: 0x65D4F58
	public void PlayEffect(uint EPAFLCAHJMH) { }

	// RVA: 0x65C5358 Offset: 0x65C5358 VA: 0x65C5358
	private void JMBAIFHEIPD() { }

	// RVA: 0x65C4E64 Offset: 0x65C4E64 VA: 0x65C4E64
	public void RefreshMishaVehicleAura() { }

	// RVA: 0x65CA618 Offset: 0x65CA618 VA: 0x65CA618
	public EntityVisualEffectManager GetEffectManager() { }

	// RVA: 0x65D4FF8 Offset: 0x65D4FF8 VA: 0x65D4FF8 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x65D5190 Offset: 0x65D5190 VA: 0x65D5190
	public void .ctor() { }

	// RVA: 0x65D5260 Offset: 0x65D5260 VA: 0x65D5260
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x65D56F4 Offset: 0x65D56F4 VA: 0x65D56F4
	private void BHFDHJNHLJJ() { }

	[CompilerGenerated]
	// RVA: 0x65D57E8 Offset: 0x65D57E8 VA: 0x65D57E8
	private bool BNFCNLMHNJD() { }

	[CompilerGenerated]
	// RVA: 0x65D5BAC Offset: 0x65D5BAC VA: 0x65D5BAC
	private void JMMNNBFHMNK(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	[CompilerGenerated]
	// RVA: 0x65D5CD8 Offset: 0x65D5CD8 VA: 0x65D5CD8
	private void JACGPOACJKJ(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x65D5DC0 Offset: 0x65D5DC0 VA: 0x65D5DC0
	public void <>iFixBaseProxy_RegisterThis(DJPPHMNBDGN P0, uint P1) { }

	// RVA: 0x65D5DC8 Offset: 0x65D5DC8 VA: 0x65D5DC8
	public void <>iFixBaseProxy_OnCameraCullingMaskChanged() { }

	// RVA: 0x65D5DD0 Offset: 0x65D5DD0 VA: 0x65D5DD0
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x65D5DD8 Offset: 0x65D5DD8 VA: 0x65D5DD8
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x65D5DE0 Offset: 0x65D5DE0 VA: 0x65D5DE0
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x65D5DE8 Offset: 0x65D5DE8 VA: 0x65D5DE8
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x65D5DF0 Offset: 0x65D5DF0 VA: 0x65D5DF0
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x65D5DF8 Offset: 0x65D5DF8 VA: 0x65D5DF8
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x65D5E00 Offset: 0x65D5E00 VA: 0x65D5E00
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65D5E08 Offset: 0x65D5E08 VA: 0x65D5E08
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x65D5E10 Offset: 0x65D5E10 VA: 0x65D5E10
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x65D5E18 Offset: 0x65D5E18 VA: 0x65D5E18
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x65D5E20 Offset: 0x65D5E20 VA: 0x65D5E20
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }

	// RVA: 0x65D5E28 Offset: 0x65D5E28 VA: 0x65D5E28
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class PLEFMDGMDAD // TypeDefIndex: 35946
{

	// Fields
	public LevelVehicle.KOPMDBBEANK PNMDDDFOILN; // 0x10

	// Methods

	// RVA: 0x65ED934 Offset: 0x65ED934 VA: 0x65ED934
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FDGKJOOBBDB : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35947
{

	// Fields
	public HMGPJFPFGNN FOJGBPIKPAM; // 0x18
	public int JNCLBNONCCH; // 0x30
	public uint MNJEDOIMHJK; // 0x34

	// Methods

	// RVA: 0x65ED93C Offset: 0x65ED93C VA: 0x65ED93C
	public LevelVehicle.FDGKJOOBBDB ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, HMGPJFPFGNN DCCJNGLBDCG, int BFLGDMDPLCA, uint DJJIKEJCNJG) { }

	// RVA: 0x65ED9F4 Offset: 0x65ED9F4 VA: 0x65ED9F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JDJFJIDLJCG : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35948
{

	// Fields
	public HMGPJFPFGNN EBJFCDMDKEM; // 0x18
	public Vector3 DDJNJHKNOED; // 0x30

	// Methods

	// RVA: 0x65ED9FC Offset: 0x65ED9FC VA: 0x65ED9FC
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, HMGPJFPFGNN DCCJNGLBDCG, Vector3 BFLGDMDPLCA) { }

	// RVA: 0x65EDAC8 Offset: 0x65EDAC8 VA: 0x65EDAC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GCOPBDEBIHH : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35949
{

	// Fields
	public MFIFPHKCDAB NAMFLEDCGNB; // 0x18
	public EIAKNGOKEOJ OKGMOEJNIAC; // 0x20
	public bool HPPPANPFIFF; // 0x28
	public List<FDLLJBAIAKK> ENMPKNBCMAA; // 0x30

	// Methods

	// RVA: 0x65EDAD0 Offset: 0x65EDAD0 VA: 0x65EDAD0
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, MFIFPHKCDAB DCCJNGLBDCG, EIAKNGOKEOJ BFLGDMDPLCA, bool DJJIKEJCNJG, List<FDLLJBAIAKK> OEOINLLJIOL) { }

	// RVA: 0x65EDBA0 Offset: 0x65EDBA0 VA: 0x65EDBA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ONJJDCKOOOK : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35950
{

	// Fields
	public KBGMFEENKON MFLPPNKPDJO; // 0x18
	public uint OPDKCEKJAFJ; // 0x20

	// Methods

	// RVA: 0x65EDBA8 Offset: 0x65EDBA8 VA: 0x65EDBA8
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, KBGMFEENKON DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x65EDC3C Offset: 0x65EDC3C VA: 0x65EDC3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MFHAJCHGELM : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35951
{

	// Fields
	public uint EDCCJIGLFEK; // 0x14

	// Methods

	// RVA: 0x65EDC44 Offset: 0x65EDC44 VA: 0x65EDC44
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, uint DCCJNGLBDCG) { }

	// RVA: 0x65EDCBC Offset: 0x65EDCBC VA: 0x65EDCBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NDPGPEIBIGG : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35952
{

	// Fields
	public MFIFPHKCDAB NAMFLEDCGNB; // 0x18
	public EIAKNGOKEOJ OKGMOEJNIAC; // 0x20
	public byte ODDAOLJPJOH; // 0x28

	// Methods

	// RVA: 0x65EDCC4 Offset: 0x65EDCC4 VA: 0x65EDCC4
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, MFIFPHKCDAB DCCJNGLBDCG, EIAKNGOKEOJ BFLGDMDPLCA, byte DJJIKEJCNJG) { }

	// RVA: 0x65EDD7C Offset: 0x65EDD7C VA: 0x65EDD7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MFCPKINKKPH : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35953
{

	// Fields
	public Vector3 NAMFLEDCGNB; // 0x14
	public Quaternion OKGMOEJNIAC; // 0x20
	public uint FJEKAPJANOD; // 0x30

	// Methods

	// RVA: 0x65EDD84 Offset: 0x65EDD84 VA: 0x65EDD84
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, Vector3 DCCJNGLBDCG, Quaternion BFLGDMDPLCA, uint DJJIKEJCNJG) { }

	// RVA: 0x65EDE78 Offset: 0x65EDE78 VA: 0x65EDE78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class COBINIPJNMH : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35954
{

	// Fields
	public List<KCJGMFCNILI> IBDIHCNDLIG; // 0x18

	// Methods

	// RVA: 0x65EDE80 Offset: 0x65EDE80 VA: 0x65EDE80
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, List<KCJGMFCNILI> DCCJNGLBDCG) { }

	// RVA: 0x65EDF08 Offset: 0x65EDF08 VA: 0x65EDF08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OIJBJAMOHJN : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35955
{

	// Fields
	public PILMNGLGENF FHCLADBCCPK; // 0x18

	// Methods

	// RVA: 0x65EDF10 Offset: 0x65EDF10 VA: 0x65EDF10
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, PILMNGLGENF DCCJNGLBDCG) { }

	// RVA: 0x65EDF98 Offset: 0x65EDF98 VA: 0x65EDF98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LNPJLICCMLP : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35956
{

	// Fields
	public MOHFHHOKLHE COJDPMLGLMP; // 0x18

	// Methods

	// RVA: 0x65EDFA0 Offset: 0x65EDFA0 VA: 0x65EDFA0
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, MOHFHHOKLHE DCCJNGLBDCG) { }

	// RVA: 0x65EE028 Offset: 0x65EE028 VA: 0x65EE028
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ICHDMMNGDLD : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35957
{

	// Fields
	public LLIMCIAFOBM EGBKKOJDKEF; // 0x18

	// Methods

	// RVA: 0x65EE030 Offset: 0x65EE030 VA: 0x65EE030
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, LLIMCIAFOBM DCCJNGLBDCG) { }

	// RVA: 0x65EE0B8 Offset: 0x65EE0B8 VA: 0x65EE0B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NHEGMNNNGGF : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35958
{

	// Fields
	public bool AOHNJAJCNIN; // 0x14
	public uint JDMMEAKMMJA; // 0x18

	// Methods

	// RVA: 0x65EE0C0 Offset: 0x65EE0C0 VA: 0x65EE0C0
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, bool DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x65EE148 Offset: 0x65EE148 VA: 0x65EE148
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CPKIBDIDAIC : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35959
{

	// Fields
	public FDLLJBAIAKK KDBEECBLKGE; // 0x18
	public FDLLJBAIAKK EIENHLODFGA; // 0x20
	public float EAEOFDEMINO; // 0x28

	// Methods

	// RVA: 0x65EE150 Offset: 0x65EE150 VA: 0x65EE150
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, FDLLJBAIAKK DCCJNGLBDCG, FDLLJBAIAKK BFLGDMDPLCA, float DJJIKEJCNJG) { }

	// RVA: 0x65EE208 Offset: 0x65EE208 VA: 0x65EE208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FCEBFMOFDON : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35960
{

	// Fields
	public HLKJJEAPHKC FAKAFDHGPFN; // 0x18
	public uint OPDKCEKJAFJ; // 0x20

	// Methods

	// RVA: 0x65EE210 Offset: 0x65EE210 VA: 0x65EE210
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, HLKJJEAPHKC DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x65EE2A4 Offset: 0x65EE2A4 VA: 0x65EE2A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IAHIDKNPFLC : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35961
{

	// Fields
	public ELEJDHLEKFC JPGAJHBLPCM; // 0x18

	// Methods

	// RVA: 0x65EE2AC Offset: 0x65EE2AC VA: 0x65EE2AC
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, ELEJDHLEKFC DCCJNGLBDCG) { }

	// RVA: 0x65EE334 Offset: 0x65EE334 VA: 0x65EE334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NKELDHEJKNI : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35962
{

	// Fields
	public CBGGLMAICFG JPGAJHBLPCM; // 0x18

	// Methods

	// RVA: 0x65EE33C Offset: 0x65EE33C VA: 0x65EE33C
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, CBGGLMAICFG DCCJNGLBDCG) { }

	// RVA: 0x65EE3C4 Offset: 0x65EE3C4 VA: 0x65EE3C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OJCEMNFCBBL : LevelVehicle.PLEFMDGMDAD // TypeDefIndex: 35963
{

	// Fields
	public float PEAIBLFBPON; // 0x14
	public bool LHMMHIKFEIN; // 0x18
	public bool CDCFNLEGPBH; // 0x19

	// Methods

	[IDTag(1)]
	// RVA: 0x65EE3CC Offset: 0x65EE3CC VA: 0x65EE3CC
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, float LPFOFGOGOEL) { }

	[IDTag(0)]
	// RVA: 0x65EE44C Offset: 0x65EE44C VA: 0x65EE44C
	public LevelVehicle.PLEFMDGMDAD ABHCFALJGHO(LevelVehicle.KOPMDBBEANK BHGFJPDDIAD, float LPFOFGOGOEL, bool GJPDGFAHGIE, bool GPCAPCPCBOA) { }

	// RVA: 0x65EE4EC Offset: 0x65EE4EC VA: 0x65EE4EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GNJICJEFKEC : GEvent // TypeDefIndex: 35964
{

	// Fields
	public uint FKNJNHNACPN; // 0x10
	public bool OMFGGCKMOCC; // 0x14

	// Methods

	// RVA: 0x65EE4F4 Offset: 0x65EE4F4 VA: 0x65EE4F4
	public GEvent ABHCFALJGHO(uint KKCMLFDNNCD, bool CHLGBMDGPBB) { }

	// RVA: 0x65EE570 Offset: 0x65EE570 VA: 0x65EE570
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OGCAALCFJIA // TypeDefIndex: 35965
{

	// Fields
	public int value__; // 0x0
	public const LevelVehicle.OGCAALCFJIA VehicleEffectNone = 0;
	public const LevelVehicle.OGCAALCFJIA VehicleEffectHighFall = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KOPMDBBEANK // TypeDefIndex: 35966
{

	// Fields
	public int value__; // 0x0
	public const LevelVehicle.KOPMDBBEANK GET_ON = 0;
	public const LevelVehicle.KOPMDBBEANK GET_OFF = 1;
	public const LevelVehicle.KOPMDBBEANK INIT_STATE = 2;
	public const LevelVehicle.KOPMDBBEANK FORCE_SYNC_STATE = 3;
	public const LevelVehicle.KOPMDBBEANK SYNC_STATE = 4;
	public const LevelVehicle.KOPMDBBEANK DEAD = 5;
	public const LevelVehicle.KOPMDBBEANK EXPLODE = 6;
	public const LevelVehicle.KOPMDBBEANK INV_SYNC = 7;
	public const LevelVehicle.KOPMDBBEANK INV_PICKUP = 8;
	public const LevelVehicle.KOPMDBBEANK INV_DROP = 9;
	public const LevelVehicle.KOPMDBBEANK INV_CHANGE = 10;
	public const LevelVehicle.KOPMDBBEANK CHANGE_AUTH = 11;
	public const LevelVehicle.KOPMDBBEANK CHANGE_SEAT = 12;
	public const LevelVehicle.KOPMDBBEANK SYNC_POSITION = 13;
	public const LevelVehicle.KOPMDBBEANK INV_USE = 14;
	public const LevelVehicle.KOPMDBBEANK INV_STOP_USE = 15;
	public const LevelVehicle.KOPMDBBEANK OVERDRIVE = 16;
	public const LevelVehicle.KOPMDBBEANK FORCEBRAKE = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GMBHABGOIGF // TypeDefIndex: 35967
{

	// Fields
	public int value__; // 0x0
	public const LevelVehicle.GMBHABGOIGF None = 0;
	public const LevelVehicle.GMBHABGOIGF Acc = 1;
	public const LevelVehicle.GMBHABGOIGF Dcc = 2;
}
