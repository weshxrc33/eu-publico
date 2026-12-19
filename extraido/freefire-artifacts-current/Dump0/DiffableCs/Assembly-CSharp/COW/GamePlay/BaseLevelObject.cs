// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public abstract class BaseLevelObject : COWReplicationEntity, IBridgingEntity, MOIBDFMJKDI, JEIKKKFPCIO, JOOIOMGCLOO // TypeDefIndex: 35249
{

	// Fields
	public string ModelResName; // 0x80
	private ResourceID CFPADOHFAHH; // 0x88
	protected BitArrayBoolean DLDFDIKOFJL; // 0x90
	protected const uint DCNMDOHCINP = 1;
	protected const uint IAPOHKOLNEP = 16777216;
	protected const uint DNPJFINJGMA = 33554432;
	protected const uint HLFOOJAGPKA = 67108864;
	public const uint ISVISIBLE_CUSTOM4 = 134217728;
	public const uint ISVISIBLE_CUSTOM3 = 268435456;
	public const uint ISVISIBLE_CUSTOM2 = 268435456;
	public const uint ISVISIBLE_CUSTOM1 = 268435456;
	[CompilerGenerated]
	private GameObject <MNAIJLBLLDC>k__BackingField; // 0x98
	[CompilerGenerated]
	private bool <ICFNCLBHGII>k__BackingField; // 0xA0
	protected BaseLevelObject EKKKCOLFCBP; // 0xA8
	protected List<BaseLevelObject> APCBEDDLCIF; // 0xB0
	public bool NeedAsyncLoad; // 0xB8
	private ResourceManager.LoadPriority EOEKDNHMLAE; // 0xBC
	protected uint DIDBOPGGCJN; // 0xC0
	protected bool EADHMOKFILA; // 0xC4
	protected DJPPHMNBDGN KIKDNGMNGOF; // 0xC8
	protected uint LMNKMMFJEMN; // 0xCC
	[SerializeField]
	protected string m_UGCEntityID; // 0xD0
	internal UGCAimAssistEntity DNHFFJHIHIP; // 0xD8
	private UGCPlayableController MIIEMLPCLBO; // 0xE0
	[CompilerGenerated]
	private string <HKGDPCPPDCJ>k__BackingField; // 0xE8
	public bool IsUGCStatic; // 0xF0
	public bool FromStaticSubLevel; // 0xF1
	public const int DEFAULT_VISIBILITYLAYER = 0;
	private SceneEditObjectSetScale NAPGDLNNCKI; // 0xF8
	protected bool JOJDEKDMDMF; // 0x100
	protected Quaternion CLIADJFDIKA; // 0x104
	protected bool NPDHMNEMEIA; // 0x114
	protected bool GMKINAMPJDK; // 0x115
	protected bool HCIFBOHBAOP; // 0x116
	[HideInInspector]
	public uint m_PlatformID; // 0x118
	[HideInInspector]
	public Vector3 m_LocalPositionOnPlatform; // 0x11C
	public Quaternion m_LocalRotationOnPlatform; // 0x128

	// Properties
	protected ResourceID KILOGHKCCEL { get; set; }
	protected GameObject BGKEDDNMKNI { get; set; }
	public bool JBNFOBJIBAN { get; set; }
	protected virtual Transform JKBJKAJFIOM { get; }
	public virtual GameObject NNPGPEJINIL { get; }
	public DJPPHMNBDGN EJBPCKMNDPI { get; set; }
	public uint KGBNHMAJOHH { get; set; }
	public string EECEGDHHFHJ { get; set; }
	private OCFCHPGPLOO CMAFKGDMDIM { get; }
	protected UGCRuntime ABGLGPMPFMM { get; }
	public string NKLFLIILECF { get; set; }

	// Methods

	// RVA: 0x61E633C Offset: 0x61E633C VA: 0x61E633C
	protected ResourceID ADEFADKNOOG() { }

	// RVA: 0x61E64E8 Offset: 0x61E64E8 VA: 0x61E64E8
	protected void DKPLAIBBGID(ResourceID JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x61E6548 Offset: 0x61E6548 VA: 0x61E6548
	protected GameObject GPAEDANMDBP() { }

	[CompilerGenerated]
	// RVA: 0x61E6550 Offset: 0x61E6550 VA: 0x61E6550
	private void IOBEHJDAPDA(GameObject JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x61E6558 Offset: 0x61E6558 VA: 0x61E6558
	public bool get_ModelIsShowed() { }

	[CompilerGenerated]
	// RVA: 0x61E6560 Offset: 0x61E6560 VA: 0x61E6560
	private void AAFPMOKNIIO(bool JMBIHKHIHFF) { }

	// RVA: 0x61E6568 Offset: 0x61E6568 VA: 0x61E6568 Slot: 54
	protected virtual Transform NNMKLHOHPGF() { }

	// RVA: 0x61E65C4 Offset: 0x61E65C4 VA: 0x61E65C4 Slot: 55
	public virtual GameObject get_UGCGObjRoot() { }

	// RVA: 0x61E6620 Offset: 0x61E6620 VA: 0x61E6620
	public DJPPHMNBDGN get_ObjectType() { }

	// RVA: 0x61E66E8 Offset: 0x61E66E8 VA: 0x61E66E8
	public void set_ObjectType(DJPPHMNBDGN JMBIHKHIHFF) { }

	// RVA: 0x61E6748 Offset: 0x61E6748 VA: 0x61E6748 Slot: 56
	public uint get_ObjectID() { }

	// RVA: 0x61E6810 Offset: 0x61E6810 VA: 0x61E6810
	public void set_ObjectID(uint JMBIHKHIHFF) { }

	// RVA: 0x61E6888 Offset: 0x61E6888 VA: 0x61E6888
	public string get_UGCEntityID() { }

	// RVA: 0x61E68E0 Offset: 0x61E68E0 VA: 0x61E68E0
	public void set_UGCEntityID(string JMBIHKHIHFF) { }

	// RVA: 0x61E6948 Offset: 0x61E6948 VA: 0x61E6948
	private OCFCHPGPLOO BDIEBCALBCH() { }

	// RVA: 0x61E6A18 Offset: 0x61E6A18 VA: 0x61E6A18
	protected UGCRuntime ANJKDIFCILN() { }

	[CompilerGenerated]
	// RVA: 0x61E6B48 Offset: 0x61E6B48 VA: 0x61E6B48
	public string get_ArchTypeID() { }

	[CompilerGenerated]
	// RVA: 0x61E6B50 Offset: 0x61E6B50 VA: 0x61E6B50
	public void set_ArchTypeID(string JMBIHKHIHFF) { }

	// RVA: 0x61E6B58 Offset: 0x61E6B58 VA: 0x61E6B58 Slot: 57
	public virtual void OnUGCEntityCreated(string GFHCKJJNHMI, string NNKBJEOGBEO) { }

	// RVA: 0x61E701C Offset: 0x61E701C VA: 0x61E701C Slot: 58
	protected virtual void SetRigidbody4ClientEntity(string GFHCKJJNHMI, string NNKBJEOGBEO) { }

	// RVA: 0x61E73E0 Offset: 0x61E73E0 VA: 0x61E73E0
	protected void AFBOIPLJPIK(BaseLevelObject KGMLDLANGOK) { }

	// RVA: 0x61E7524 Offset: 0x61E7524 VA: 0x61E7524
	protected void JEBGLLCBOLB(BaseLevelObject KGMLDLANGOK) { }

	// RVA: 0x61E75C4 Offset: 0x61E75C4 VA: 0x61E75C4
	private void OnCollisionEnter(Collision DKNFKCFMLOI) { }

	// RVA: 0x61E785C Offset: 0x61E785C VA: 0x61E785C
	public void SetAsyncLoadPriority(ResourceManager.LoadPriority IFDAMALPENG) { }

	// RVA: 0x61E78BC Offset: 0x61E78BC VA: 0x61E78BC
	private void OnCollisionExit(Collision DKNFKCFMLOI) { }

	// RVA: 0x61E7B54 Offset: 0x61E7B54 VA: 0x61E7B54 Slot: 59
	public virtual void SetUGCStatic(bool FNCHDBEEMCM) { }

	// RVA: 0x61E6DF0 Offset: 0x61E6DF0 VA: 0x61E6DF0
	private void KEJGPIDCJDJ() { }

	// RVA: 0x61E7BBC Offset: 0x61E7BBC VA: 0x61E7BBC Slot: 60
	public virtual void OnExtraRenderLayerChanged() { }

	// RVA: 0x61E7C10 Offset: 0x61E7C10 VA: 0x61E7C10 Slot: 61
	public virtual void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x61E91B8 Offset: 0x61E91B8 VA: 0x61E91B8 Slot: 62
	public virtual void OnMove() { }

	// RVA: 0x61E9308 Offset: 0x61E9308 VA: 0x61E9308 Slot: 63
	public virtual void OnScale() { }

	// RVA: 0x61E94B0 Offset: 0x61E94B0 VA: 0x61E94B0
	private void KCJIJLINAOH(bool PKDCMPPAHPC) { }

	// RVA: 0x61E95D8 Offset: 0x61E95D8 VA: 0x61E95D8
	public void SetSubLevelStreamingVisible(bool PKDCMPPAHPC) { }

	// RVA: 0x61E9700 Offset: 0x61E9700 VA: 0x61E9700
	public void RefreshVisibleStateByCurrentStreamer() { }

	// RVA: 0x61E983C Offset: 0x61E983C VA: 0x61E983C
	public void RefreshLocalViewerVisibility() { }

	// RVA: 0x61E9A14 Offset: 0x61E9A14 VA: 0x61E9A14
	protected void FILLNLANPLP() { }

	// RVA: 0x61E8FC0 Offset: 0x61E8FC0 VA: 0x61E8FC0
	public void UGCUpdatePropertyForCombine(long JOIAPKGLDKP, object PJNPMDCNNCA) { }

	// RVA: 0x61E9AE8 Offset: 0x61E9AE8 VA: 0x61E9AE8 Slot: 64
	public virtual bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x61E9BA0 Offset: 0x61E9BA0 VA: 0x61E9BA0 Slot: 65
	public virtual bool RemoveDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x61E9F7C Offset: 0x61E9F7C VA: 0x61E9F7C
	protected void AIIJKLJGGMB(string GFHCKJJNHMI) { }

	// RVA: 0x61EA34C Offset: 0x61EA34C VA: 0x61EA34C Slot: 45
	private string COW.GamePlay.IUGCBridgingEntity.UGCEntityID() { }

	// RVA: 0x61EA3CC Offset: 0x61EA3CC VA: 0x61EA3CC Slot: 46
	private string COW.GamePlay.IUGCBridgingEntity.UGCArchTypeID() { }

	// RVA: 0x61EA42C Offset: 0x61EA42C VA: 0x61EA42C Slot: 47
	private bool COW.GamePlay.IUGCBridgingEntity.IsStatic() { }

	// RVA: 0x61EA48C Offset: 0x61EA48C VA: 0x61EA48C Slot: 40
	private int COW.GamePlay.UGCRuntime.IBridgingEntity.BridgingTypeID() { }

	// RVA: 0x61EA4EC Offset: 0x61EA4EC VA: 0x61EA4EC Slot: 41
	private string COW.GamePlay.UGCRuntime.IBridgingEntity.UGCEntityID() { }

	// RVA: 0x61EA56C Offset: 0x61EA56C VA: 0x61EA56C Slot: 42
	private void COW.GamePlay.UGCRuntime.IBridgingEntity.OnLogicEntityCreated(string GFHCKJJNHMI) { }

	// RVA: 0x61EA5D0 Offset: 0x61EA5D0 VA: 0x61EA5D0 Slot: 43
	private IUGCValue COW.GamePlay.UGCRuntime.IBridgingEntity.BridgingPropGetter(long NBLFIBFLALM) { }

	// RVA: 0x61EA714 Offset: 0x61EA714 VA: 0x61EA714 Slot: 44
	private bool COW.GamePlay.UGCRuntime.IBridgingEntity.BridgingPropSetter(long NBLFIBFLALM, UGCSimpleValue JMBIHKHIHFF) { }

	// RVA: 0x61E8B80 Offset: 0x61E8B80 VA: 0x61E8B80
	public void RefreshUGCPhysicalLayer() { }

	// RVA: 0x61EA81C Offset: 0x61EA81C VA: 0x61EA81C
	private void POIFOKFOCHJ(int HFBGECIDPNG, bool CMJKLECGIFB) { }

	// RVA: 0x61EAAC4 Offset: 0x61EAAC4 VA: 0x61EAAC4 Slot: 66
	protected virtual bool IHLJJJILIDE() { }

	// RVA: 0x61EAB18 Offset: 0x61EAB18 VA: 0x61EAB18
	public Vector3 ProcessRotation() { }

	// RVA: 0x61EB068 Offset: 0x61EB068 VA: 0x61EB068 Slot: 67
	public virtual void UpdateAimRotation() { }

	//  Slot: 68
	protected abstract string GetObjectTag();

	// RVA: 0x61EB1CC Offset: 0x61EB1CC VA: 0x61EB1CC Slot: 69
	protected virtual void EIGCNKEDDIM() { }

	// RVA: 0x61EB220 Offset: 0x61EB220 VA: 0x61EB220
	public string GetObjectName() { }

	// RVA: 0x61EB314 Offset: 0x61EB314 VA: 0x61EB314
	public uint GetObjectID() { }

	// RVA: 0x61EB3DC Offset: 0x61EB3DC VA: 0x61EB3DC Slot: 70
	public virtual string GetOverrideMarkIconResName() { }

	// RVA: 0x61EB464 Offset: 0x61EB464 VA: 0x61EB464 Slot: 71
	public virtual ResourceID GetOverrideMarkIconResId() { }

	// RVA: 0x61EB510 Offset: 0x61EB510 VA: 0x61EB510 Slot: 72
	public virtual void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x61EB56C Offset: 0x61EB56C VA: 0x61EB56C Slot: 73
	public virtual void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x61E4504 Offset: 0x61E4504 VA: 0x61E4504 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x61EB5C8 Offset: 0x61EB5C8 VA: 0x61EB5C8 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x61EBA8C Offset: 0x61EBA8C VA: 0x61EBA8C Slot: 23
	public override void OnRecycleClearData() { }

	// RVA: 0x61EBB04 Offset: 0x61EBB04 VA: 0x61EBB04 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x61EBB68 Offset: 0x61EBB68 VA: 0x61EBB68 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x61EBE64 Offset: 0x61EBE64 VA: 0x61EBE64 Slot: 74
	protected virtual void PreRegister() { }

	// RVA: 0x61EC318 Offset: 0x61EC318 VA: 0x61EC318 Slot: 75
	public virtual void RegisterThis(DJPPHMNBDGN NFGODEOKJDM, uint MGLNGCPFCNP) { }

	// RVA: 0x61EB8C4 Offset: 0x61EB8C4 VA: 0x61EB8C4
	public void UnRegisterThis() { }

	// RVA: 0x61EBF20 Offset: 0x61EBF20 VA: 0x61EBF20
	protected void HFBDFAMGEDP() { }

	// RVA: 0x61EC708 Offset: 0x61EC708 VA: 0x61EC708 Slot: 10
	public override void InitEntityInfo() { }

	// RVA: 0x61EC780 Offset: 0x61EC780 VA: 0x61EC780 Slot: 76
	public virtual void Hide() { }

	// RVA: 0x61EC7F0 Offset: 0x61EC7F0 VA: 0x61EC7F0 Slot: 77
	public virtual void Show(bool GCDNEOOIDCF) { }

	// RVA: 0x61EC860 Offset: 0x61EC860 VA: 0x61EC860 Slot: 36
	protected override int GetMaxRepDataCount() { }

	[IDTag(0)]
	// RVA: 0x61EC8BC Offset: 0x61EC8BC VA: 0x61EC8BC Slot: 78
	public virtual void TakeDamage(int PFLFKDEKGKC) { }

	[IDTag(1)]
	// RVA: 0x61EC920 Offset: 0x61EC920 VA: 0x61EC920 Slot: 79
	public virtual void TakeDamage(HMGPJFPFGNN FOJGBPIKPAM, Vector3 LGBGNCDABPC) { }

	// RVA: 0x61EC9BC Offset: 0x61EC9BC VA: 0x61EC9BC Slot: 80
	public virtual void TakeHealing(int HKFNEEKBNFJ, HMGPJFPFGNN CJPKOALJPLH, int MIEKJCOCINK, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL) { }

	// RVA: 0x61ECAA0 Offset: 0x61ECAA0 VA: 0x61ECAA0 Slot: 81
	protected virtual void OnModelShowed() { }

	// RVA: 0x61ECBF0 Offset: 0x61ECBF0 VA: 0x61ECBF0 Slot: 82
	protected virtual void JJLPGKAAMEI() { }

	// RVA: 0x61ECC44 Offset: 0x61ECC44 VA: 0x61ECC44 Slot: 83
	protected virtual void KFOLBPICLED() { }

	// RVA: 0x61ECC98 Offset: 0x61ECC98 VA: 0x61ECC98 Slot: 84
	protected virtual void GHOPLIBIMKP() { }

	// RVA: 0x61ECCEC Offset: 0x61ECCEC VA: 0x61ECCEC
	protected void ELPEOKLBDNK(uint EIECGJDANGA, bool HMEIHEOKNPL, Object APLOHOJKLAG) { }

	// RVA: 0x61ED014 Offset: 0x61ED014 VA: 0x61ED014 Slot: 85
	protected virtual void AGEONHFILAB(bool GPIGNFPBCEJ) { }

	// RVA: 0x61ED5CC Offset: 0x61ED5CC VA: 0x61ED5CC
	protected void CCPNJNDDOHH() { }

	// RVA: 0x61ED6FC Offset: 0x61ED6FC VA: 0x61ED6FC
	protected void NBKBOPAPJLL(ResourceID MLPIHDEEMBE) { }

	// RVA: 0x61ED980 Offset: 0x61ED980 VA: 0x61ED980 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x61E8AB8 Offset: 0x61E8AB8 VA: 0x61E8AB8
	public bool GetFinalVisibility(bool GHMMMAJPKIH = false) { }

	// RVA: 0x61EDC08 Offset: 0x61EDC08 VA: 0x61EDC08 Slot: 86
	public virtual void OnCameraCullingMaskChanged() { }

	// RVA: 0x61EDDB8 Offset: 0x61EDDB8 VA: 0x61EDDB8 Slot: 49
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x61EDE1C Offset: 0x61EDE1C VA: 0x61EDE1C Slot: 50
	public Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x61EDE80 Offset: 0x61EDE80 VA: 0x61EDE80 Slot: 51
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x61EE010 Offset: 0x61EE010 VA: 0x61EE010 Slot: 52
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x61EE080 Offset: 0x61EE080 VA: 0x61EE080 Slot: 53
	public bool IsCameraTrackableEntityAlive() { }

	[IDTag(0)]
	// RVA: 0x61EE0DC Offset: 0x61EE0DC VA: 0x61EE0DC
	public void EnterMovePlatformByID(uint EOPKEGHFIOD, Vector3 BBCGLIMFBBM, Quaternion MDIMKDJGGDP) { }

	[IDTag(1)]
	// RVA: 0x61EE3E0 Offset: 0x61EE3E0 VA: 0x61EE3E0
	public void EnterMovePlatformByID(uint EOPKEGHFIOD, Vector3 BBCGLIMFBBM) { }

	[IDTag(2)]
	// RVA: 0x61EE658 Offset: 0x61EE658 VA: 0x61EE658
	public void EnterMovePlatformByID(uint EOPKEGHFIOD) { }

	[IDTag(0)]
	// RVA: 0x61EE854 Offset: 0x61EE854 VA: 0x61EE854
	public void EnterMovePlatform(LevelMovePlatform MAEONEFOLLK, Vector3 BBCGLIMFBBM, Quaternion MDIMKDJGGDP) { }

	[IDTag(1)]
	// RVA: 0x61EEA64 Offset: 0x61EEA64 VA: 0x61EEA64
	public void EnterMovePlatform(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x61EEC04 Offset: 0x61EEC04 VA: 0x61EEC04
	public void TryEnterMovePlatform(GameObject CCPIDIPIAJB) { }

	// RVA: 0x61EECDC Offset: 0x61EECDC VA: 0x61EECDC Slot: 87
	protected virtual void BABLANCDJAL() { }

	// RVA: 0x61EEDE0 Offset: 0x61EEDE0 VA: 0x61EEDE0 Slot: 88
	public virtual string GetBotAgentRuntimeData() { }

	// RVA: 0x61E4580 Offset: 0x61E4580 VA: 0x61E4580
	protected void .ctor() { }

	// RVA: 0x61EEE68 Offset: 0x61EEE68 VA: 0x61EEE68
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x61EEE70 Offset: 0x61EEE70 VA: 0x61EEE70
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x61EEE78 Offset: 0x61EEE78 VA: 0x61EEE78
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x61EEE80 Offset: 0x61EEE80 VA: 0x61EEE80
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x61EEE88 Offset: 0x61EEE88 VA: 0x61EEE88
	public void <>iFixBaseProxy_OnRecycleClearData() { }

	// RVA: 0x61EEE90 Offset: 0x61EEE90 VA: 0x61EEE90
	public void <>iFixBaseProxy_InitEntityInfo() { }

	// RVA: 0x61EEE98 Offset: 0x61EEE98 VA: 0x61EEE98
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }
}
