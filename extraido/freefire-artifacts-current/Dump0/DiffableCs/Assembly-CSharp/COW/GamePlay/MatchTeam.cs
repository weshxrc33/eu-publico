// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class MatchTeam : COWReplicationEntity, MOIBDFMJKDI, IBridgingEntity // TypeDefIndex: 36300
{

	// Fields
	private byte KKCJOEDBBBD; // 0x7C
	private uint FGBAAJNLKAN; // 0x80
	private Dictionary<HMGPJFPFGNN, Player> JFNFNLGEFGD; // 0x88
	private Dictionary<HMGPJFPFGNN, Player> DLAEFFPGHCI; // 0x90
	private Dictionary<HMGPJFPFGNN, MatchTeam.FFHIKBLJNPL> CMAFFIEGODF; // 0x98
	private Dictionary<HMGPJFPFGNN, Player> HDKADNJMHPB; // 0xA0
	private List<HMGPJFPFGNN> MCNEMFPNDFL; // 0xA8
	private byte NEMMFDECEBP; // 0xB0
	private string JANJDCFJMDH; // 0xB8
	private HMGPJFPFGNN PMEJCJGGBFK; // 0xC0
	[CompilerGenerated]
	private string <HKGDPCPPDCJ>k__BackingField; // 0xD8

	// Properties
	public List<HMGPJFPFGNN> DHGOKBCNHBB { get; }
	public HMGPJFPFGNN ECAOPDBCDBI { get; set; }
	public byte ODJBJIGJIKK { get; set; }
	public int COMADEIKPHJ { get; }
	public uint OJLCGCGNHJI { get; set; }
	public Dictionary<HMGPJFPFGNN, Player> DAPMBFHLCNM { get; }
	public Dictionary<HMGPJFPFGNN, Player> AFFONCFGGJG { get; }
	public Dictionary<HMGPJFPFGNN, Player> GOLNKHLGJIN { get; }
	public bool ALFLKNMIGJC { get; }
	public Dictionary<HMGPJFPFGNN, MatchTeam.FFHIKBLJNPL> CMOIMEHMEAN { get; }
	public string NKLFLIILECF { get; set; }

	// Methods

	// RVA: 0x66CC6C8 Offset: 0x66CC6C8 VA: 0x66CC6C8
	public List<HMGPJFPFGNN> get_TeammatePlayerIdBackup() { }

	// RVA: 0x66CC720 Offset: 0x66CC720 VA: 0x66CC720
	public HMGPJFPFGNN get_CurTeamKillPlayerID() { }

	// RVA: 0x66CC78C Offset: 0x66CC78C VA: 0x66CC78C
	public void set_CurTeamKillPlayerID(HMGPJFPFGNN JMBIHKHIHFF) { }

	// RVA: 0x66CC818 Offset: 0x66CC818 VA: 0x66CC818
	public byte get_Score() { }

	// RVA: 0x66CC878 Offset: 0x66CC878 VA: 0x66CC878
	public void set_Score(byte JMBIHKHIHFF) { }

	// RVA: 0x66CC8E0 Offset: 0x66CC8E0 VA: 0x66CC8E0
	public int get_TeammatesCount() { }

	// RVA: 0x66CC974 Offset: 0x66CC974 VA: 0x66CC974
	public uint get_MTeamIndex() { }

	// RVA: 0x66CC9CC Offset: 0x66CC9CC VA: 0x66CC9CC
	public void set_MTeamIndex(uint JMBIHKHIHFF) { }

	// RVA: 0x66CCA2C Offset: 0x66CCA2C VA: 0x66CCA2C
	public Dictionary<HMGPJFPFGNN, Player> get_AliveTeammates() { }

	// RVA: 0x66CCA84 Offset: 0x66CCA84 VA: 0x66CCA84
	public Dictionary<HMGPJFPFGNN, Player> get_UGCAllTeammatesBackup() { }

	// RVA: 0x66CCAE4 Offset: 0x66CCAE4 VA: 0x66CCAE4
	public Dictionary<HMGPJFPFGNN, Player> get_PendingReviveTeammates() { }

	// RVA: 0x66CCB3C Offset: 0x66CCB3C VA: 0x66CCB3C
	public bool get_AllPendingReviveTeammatesCanNotBeBuyRevive() { }

	// RVA: 0x66CCD24 Offset: 0x66CCD24 VA: 0x66CCD24
	public Dictionary<HMGPJFPFGNN, MatchTeam.FFHIKBLJNPL> get_TeamPlayerInfos() { }

	[CompilerGenerated]
	// RVA: 0x66CCD7C Offset: 0x66CCD7C VA: 0x66CCD7C
	public string get_ArchTypeID() { }

	[CompilerGenerated]
	// RVA: 0x66CCD84 Offset: 0x66CCD84 VA: 0x66CCD84
	public void set_ArchTypeID(string JMBIHKHIHFF) { }

	// RVA: 0x66CCD8C Offset: 0x66CCD8C VA: 0x66CCD8C
	public void .ctor() { }

	// RVA: 0x66CCE2C Offset: 0x66CCE2C VA: 0x66CCE2C
	private void LKGCHHBCAPL(uint GCLOLLKELPM) { }

	// RVA: 0x66CD0D0 Offset: 0x66CD0D0 VA: 0x66CD0D0 Slot: 44
	public string UGCEntityID() { }

	// RVA: 0x66CD128 Offset: 0x66CD128 VA: 0x66CD128 Slot: 41
	public string UGCArchTypeID() { }

	// RVA: 0x66CD2E4 Offset: 0x66CD2E4 VA: 0x66CD2E4 Slot: 42
	private bool COW.GamePlay.IUGCBridgingEntity.IsStatic() { }

	// RVA: 0x66CD340 Offset: 0x66CD340 VA: 0x66CD340
	public void SetTeamID(byte MGLNGCPFCNP) { }

	// RVA: 0x66CD468 Offset: 0x66CD468 VA: 0x66CD468
	public byte GetTeamID() { }

	// RVA: 0x66CD4C0 Offset: 0x66CD4C0 VA: 0x66CD4C0
	public bool IsAllDead() { }

	// RVA: 0x66CD554 Offset: 0x66CD554 VA: 0x66CD554
	public bool IsAllRealDead() { }

	// RVA: 0x66CD6C4 Offset: 0x66CD6C4 VA: 0x66CD6C4
	public byte GetFFWSTeamFlag() { }

	// RVA: 0x66CD934 Offset: 0x66CD934 VA: 0x66CD934
	public bool IsAllRealDeadExcept(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x66CDAD8 Offset: 0x66CDAD8 VA: 0x66CDAD8
	public void AddTeammate(Player GMDLNNBJEIN, bool PGDCPPBGBCO = false, MatchTeam.FFHIKBLJNPL JGCLCKHJPPL) { }

	// RVA: 0x66CE5AC Offset: 0x66CE5AC VA: 0x66CE5AC
	public void RemoveTeammate(HMGPJFPFGNN HEMMGKMEMIJ, bool PGDCPPBGBCO = false) { }

	// RVA: 0x66CE7F4 Offset: 0x66CE7F4 VA: 0x66CE7F4
	public void AddPendingReviveTeammate(Player GMDLNNBJEIN) { }

	// RVA: 0x66CE924 Offset: 0x66CE924 VA: 0x66CE924
	public void RemovePendingReviveTeammate(Player GMDLNNBJEIN) { }

	// RVA: 0x66CD630 Offset: 0x66CD630 VA: 0x66CD630
	public bool HasPendingReviveTeammate() { }

	// RVA: 0x66CE9FC Offset: 0x66CE9FC VA: 0x66CE9FC Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x66CEA58 Offset: 0x66CEA58 VA: 0x66CEA58 Slot: 43
	public int BridgingTypeID() { }

	// RVA: 0x66CCF6C Offset: 0x66CCF6C VA: 0x66CCF6C Slot: 45
	public void OnLogicEntityCreated(string GFHCKJJNHMI) { }

	// RVA: 0x66CEAB8 Offset: 0x66CEAB8 VA: 0x66CEAB8 Slot: 46
	public IUGCValue BridgingPropGetter(long NBLFIBFLALM) { }

	// RVA: 0x66CEF8C Offset: 0x66CEF8C VA: 0x66CEF8C Slot: 47
	public bool BridgingPropSetter(long NBLFIBFLALM, UGCSimpleValue JMBIHKHIHFF) { }

	// RVA: 0x66CF008 Offset: 0x66CF008 VA: 0x66CF008 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x66CF0F0 Offset: 0x66CF0F0 VA: 0x66CF0F0 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x66CF154 Offset: 0x66CF154 VA: 0x66CF154 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x66CF230 Offset: 0x66CF230 VA: 0x66CF230
	public void RefreshTeamPlayerStateForChangeTeam() { }

	// RVA: 0x66CF724 Offset: 0x66CF724 VA: 0x66CF724
	public List<Player> GetAvailableForReviveTeammates() { }

	// RVA: 0x66CFA68 Offset: 0x66CFA68 VA: 0x66CFA68
	public int GetAvailableForReviveTeammatesCount() { }

	// RVA: 0x66CFAEC Offset: 0x66CFAEC VA: 0x66CFAEC
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x66CFAF4 Offset: 0x66CFAF4 VA: 0x66CFAF4
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x66CFAFC Offset: 0x66CFAFC VA: 0x66CFAFC
	public bool <>iFixBaseProxy_Recycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FFHIKBLJNPL // TypeDefIndex: 36299
{

	// Fields
	public ulong KDCEAHJEKMD; // 0x10
	public HMGPJFPFGNN HMGPJFPFGNN; // 0x18
	public string HLBIIMCAOHA; // 0x30
	public string LOGFDDECAEF; // 0x38
	public int PHCNIJNIOBJ; // 0x40
	public uint GGJCHPHDIMG; // 0x44
	public bool PCIPABIBHMN; // 0x48
	public uint PFACJNNEKFP; // 0x4C
	public BadgeInfoInGame ENCOAIEFAAI; // 0x50

	// Methods

	// RVA: 0x66CE5A4 Offset: 0x66CE5A4 VA: 0x66CE5A4
	public void .ctor() { }
}
