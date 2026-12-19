// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelRevivePoint : BaseLevelObject, IQuickChatLevelObject // TypeDefIndex: 35818
{

	// Fields
	public GameObject m_Collider; // 0x138
	public GameObject ControlZoneFenceTrans; // 0x140
	public Collider m_ReviveInteractCollider; // 0x148
	public GameObject m_LaserTrans; // 0x150
	public Color[] ActivatedStateColorArray; // 0x158
	public Color[] SoloActivatedStateColorArray; // 0x160
	public Color[] CapturedStateColorArray; // 0x168
	public Color[] CoolDownStateColorArray; // 0x170
	public GameObject GroundRevivePos; // 0x178
	public bool IsSoloRevivePoint; // 0x180
	private byte OHNNFBPNAKN; // 0x181
	private bool ILDHCENEBGD; // 0x182
	private Color[] DILNFMJBJBN; // 0x188
	public GameObject VFXPillarTrans; // 0x190
	public GameObject SheleterParent; // 0x198
	private NMHIEAHICLI GMJMNINMBGJ; // 0x1A0
	private CCFJENOCBDF FGBIKCMGDJC; // 0x1A8
	private uint EMECFILJEFD; // 0x1AC
	private GameObject ILBNBBMJPOE; // 0x1B0
	private int IHOJJHEHGPN; // 0x1B8
	private bool ALIJPPKAKGB; // 0x1BC
	public bool m_IsReadyToDestroy; // 0x1BD
	private Dictionary<HMGPJFPFGNN, byte> IICJFGBCFAI; // 0x1C0
	private VisualInstanceHolder BEDNONONLJP; // 0x1C8
	private VisualInstanceHolder LDONBALJGAC; // 0x1D0
	private VisualInstanceHolder OAEBPJFPFBA; // 0x1D8
	private VisualInstanceHolder IFDEKMBEKMF; // 0x1E0
	private Animation CNKBMPHBKEK; // 0x1E8
	private VisualInstanceHolder DIHOPBOJLGF; // 0x1F0
	private VisualInstanceHolder IGKNPPECMDP; // 0x1F8
	private VisualInstanceHolder HMEFJCBDHLJ; // 0x200
	private VisualInstanceHolder MGMFLEKCIOA; // 0x208
	private VisualInstanceHolder DIHGNBAKNHN; // 0x210
	private VisualInstanceHolder CBANACDMCFD; // 0x218
	private VisualInstanceHolder KCGFMHADOFB; // 0x220
	private VisualInstanceHolder FLNFJPMLJND; // 0x228
	private VisualInstanceHolder LOLEFHPAANP; // 0x230
	private VisualInstanceHolder ODBMBJAKEOE; // 0x238
	private bool IAFLBCDKLAN; // 0x240
	private bool NDNEEDPBIFM; // 0x241
	private HashSet<LevelSummonedCoffin> AMFCAJMFEGA; // 0x248
	private FadeEffect NEFJGNIBNKA; // 0x250

	// Properties
	public CCFJENOCBDF KMGBCFAFDIO { get; }
	public int AEEBEMDACDF { get; }
	public bool JKMILLEANME { get; }
	private bool JBBBAIGGCNI { get; }

	// Methods

	// RVA: 0x653852C Offset: 0x653852C VA: 0x653852C
	public CCFJENOCBDF get_State() { }

	// RVA: 0x6538584 Offset: 0x6538584 VA: 0x6538584
	public int get_Time() { }

	// RVA: 0x65385DC Offset: 0x65385DC VA: 0x65385DC
	public bool get_IsAdvanced() { }

	// RVA: 0x6538634 Offset: 0x6538634 VA: 0x6538634 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6538EC0 Offset: 0x6538EC0 VA: 0x6538EC0
	public ResourceID GetActivityIconRes() { }

	// RVA: 0x6538F84 Offset: 0x6538F84 VA: 0x6538F84
	public bool UseActivityIconResWhenSolo() { }

	[IteratorStateMachine]
	// RVA: 0x6538E0C Offset: 0x6538E0C VA: 0x6538E0C
	private IEnumerator BDPIMIEODJP() { }

	// RVA: 0x6538C28 Offset: 0x6538C28 VA: 0x6538C28
	private void JFIGDOOEAMF() { }

	// RVA: 0x6538FE8 Offset: 0x6538FE8 VA: 0x6538FE8
	private void PJPAONNJCLI() { }

	// RVA: 0x65391CC Offset: 0x65391CC VA: 0x65391CC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6539254 Offset: 0x6539254 VA: 0x6539254
	private void OLCEDCEFNAI() { }

	// RVA: 0x65395A8 Offset: 0x65395A8 VA: 0x65395A8
	public void ChangeModelRes(NMHIEAHICLI DHOAGPPIFPJ) { }

	// RVA: 0x6539DE0 Offset: 0x6539DE0 VA: 0x6539DE0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6539E68 Offset: 0x6539E68 VA: 0x6539E68 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6539EC8 Offset: 0x6539EC8 VA: 0x6539EC8 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x653A3C4 Offset: 0x653A3C4 VA: 0x653A3C4 Slot: 35
	protected override void OnPRIInitialized() { }

	// RVA: 0x653962C Offset: 0x653962C VA: 0x653962C
	private void EMEIFGFFEGC(bool OOCIHJNAGLN = false) { }

	// RVA: 0x653B588 Offset: 0x653B588 VA: 0x653B588
	private void ADDOPLAGIIN() { }

	// RVA: 0x653B6C8 Offset: 0x653B6C8 VA: 0x653B6C8 Slot: 90
	protected virtual void KGJLOKKKJCL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x653AED0 Offset: 0x653AED0 VA: 0x653AED0
	private void JCCEGMFBCLL(bool EFOAPKBHKGO) { }

	// RVA: 0x653B7C8 Offset: 0x653B7C8 VA: 0x653B7C8 Slot: 91
	protected virtual void MBMGPIDDCMD(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x653C0A4 Offset: 0x653C0A4 VA: 0x653C0A4 Slot: 92
	protected virtual void AKOLCICMECC(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x653C248 Offset: 0x653C248 VA: 0x653C248
	public bool CanCapture() { }

	// RVA: 0x653B524 Offset: 0x653B524 VA: 0x653B524
	private bool DDJDHNKDLEH() { }

	// RVA: 0x653B668 Offset: 0x653B668 VA: 0x653B668
	private bool OFIJECAGNFA() { }

	// RVA: 0x653C2B4 Offset: 0x653C2B4 VA: 0x653C2B4
	private bool NKIHELJNDBC() { }

	// RVA: 0x653C314 Offset: 0x653C314 VA: 0x653C314
	private bool LOKJDFJMCJD(Collider IOKLCGOOKLO) { }

	// RVA: 0x653C50C Offset: 0x653C50C VA: 0x653C50C
	public void OnTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x653C95C Offset: 0x653C95C VA: 0x653C95C
	public void OnTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x653C604 Offset: 0x653C604 VA: 0x653C604
	private void HDNFJIGJOHB() { }

	// RVA: 0x653CA54 Offset: 0x653CA54 VA: 0x653CA54
	private void EGADFLFHDEF() { }

	// RVA: 0x653CCFC Offset: 0x653CCFC VA: 0x653CCFC Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x653AB54 Offset: 0x653AB54 VA: 0x653AB54
	private void OBABJEAJHLF(bool EFOAPKBHKGO) { }

	// RVA: 0x653B0A8 Offset: 0x653B0A8 VA: 0x653B0A8
	private void LEFLFHBGMCN(bool EFOAPKBHKGO) { }

	// RVA: 0x653D1B8 Offset: 0x653D1B8 VA: 0x653D1B8
	private void AMNMHIACOCM(bool EFOAPKBHKGO, ResourceID DHOAGPPIFPJ, ref VisualInstanceHolder GIDHJFGDCJK) { }

	// RVA: 0x65394CC Offset: 0x65394CC VA: 0x65394CC
	private void FLBPPMJGHFB() { }

	// RVA: 0x653B21C Offset: 0x653B21C VA: 0x653B21C
	private void LGEHIPGDCLP(bool EFOAPKBHKGO) { }

	// RVA: 0x653D394 Offset: 0x653D394 VA: 0x653D394
	private void MDMFJBAHNBI(bool EFOAPKBHKGO) { }

	// RVA: 0x653D540 Offset: 0x653D540 VA: 0x653D540
	private void CNCHFMGJLLN(bool EFOAPKBHKGO) { }

	// RVA: 0x653D6EC Offset: 0x653D6EC VA: 0x653D6EC
	private void OFHKDODBNBE(bool EFOAPKBHKGO) { }

	[IDTag(1)]
	// RVA: 0x653CFA8 Offset: 0x653CFA8 VA: 0x653CFA8
	private void JFINDBBGHED() { }

	[IDTag(0)]
	// RVA: 0x653D898 Offset: 0x653D898 VA: 0x653D898
	private void JFINDBBGHED(Color[] GDIILIALDNG) { }

	// RVA: 0x6538A4C Offset: 0x6538A4C VA: 0x6538A4C
	private void LECKMPPOIKC(bool EFOAPKBHKGO) { }

	// RVA: 0x653DBF4 Offset: 0x653DBF4 VA: 0x653DBF4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x653DD68 Offset: 0x653DD68 VA: 0x653DD68 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x653A430 Offset: 0x653A430 VA: 0x653A430
	public void TryApplyPOIMissionCompletedState() { }

	// RVA: 0x653DDD4 Offset: 0x653DDD4 VA: 0x653DDD4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x653DEDC Offset: 0x653DEDC VA: 0x653DEDC
	public void PrepareForDestroy() { }

	// RVA: 0x653DF44 Offset: 0x653DF44 VA: 0x653DF44
	public bool IsMultiTeamInTrigger() { }

	// RVA: 0x653E0CC Offset: 0x653E0CC VA: 0x653E0CC Slot: 89
	public bool IsInChargeTrigger() { }

	// RVA: 0x653E244 Offset: 0x653E244 VA: 0x653E244
	public int TeammateCountInTrigger(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x653E428 Offset: 0x653E428 VA: 0x653E428
	public void OnAddPlayer(uint FOJGBPIKPAM) { }

	// RVA: 0x653E5B4 Offset: 0x653E5B4 VA: 0x653E5B4
	public void OnRemovePlayer(uint FOJGBPIKPAM) { }

	// RVA: 0x653E70C Offset: 0x653E70C VA: 0x653E70C
	public void OnSyncTriggerPlayers(List<uint> ENCHKGNIGJG) { }

	// RVA: 0x653EB28 Offset: 0x653EB28 VA: 0x653EB28
	private void OACJJNCEFAN(ObserverSwitchContext HKMMKMOFEBN) { }

	// RVA: 0x653ED64 Offset: 0x653ED64 VA: 0x653ED64
	private void JDPBPBDMNOM(UiSpectatorSelfAndTeammateInfoToggleContext HKMMKMOFEBN) { }

	// RVA: 0x653EE88 Offset: 0x653EE88 VA: 0x653EE88
	private bool BDDDHINNOCA(ulong HNAJKPLCCDD) { }

	// RVA: 0x653F070 Offset: 0x653F070 VA: 0x653F070
	private void OHMMNPDOPHC(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x653EC4C Offset: 0x653EC4C VA: 0x653EC4C
	private void BPMAMNAKECI(ulong PJNPMDCNNCA) { }

	// RVA: 0x6539B20 Offset: 0x6539B20 VA: 0x6539B20
	public void ReplaceShelterModel() { }

	// RVA: 0x653F0F0 Offset: 0x653F0F0 VA: 0x653F0F0
	public void RegisterSummonedCoffin(LevelSummonedCoffin NAPOFHJGOJH) { }

	// RVA: 0x653F1F0 Offset: 0x653F1F0 VA: 0x653F1F0
	public void UnRegisterSummonedCoffin(LevelSummonedCoffin NAPOFHJGOJH) { }

	// RVA: 0x653F2A8 Offset: 0x653F2A8 VA: 0x653F2A8
	private void KNIOIAKGACO(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x653F940 Offset: 0x653F940 VA: 0x653F940
	private void LNGDAIJAJAH(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x653FA48 Offset: 0x653FA48 VA: 0x653FA48
	public float GetCoffinRatio() { }

	// RVA: 0x653A528 Offset: 0x653A528 VA: 0x653A528
	private void HLAJBLEGDDB(CCFJENOCBDF HKFDKOHDDEG) { }

	// RVA: 0x653FB70 Offset: 0x653FB70 VA: 0x653FB70
	private bool FJAMDGMEMEG() { }

	// RVA: 0x653FC78 Offset: 0x653FC78 VA: 0x653FC78
	private void POFFPFKHAAH(CCFJENOCBDF HKFDKOHDDEG) { }

	// RVA: 0x65400B0 Offset: 0x65400B0 VA: 0x65400B0
	private void PPFBEIIPINE(GameObject APDNDLCPIGF) { }

	// RVA: 0x653944C Offset: 0x653944C VA: 0x653944C
	private void MFKMKCNGKJD() { }

	// RVA: 0x653F60C Offset: 0x653F60C VA: 0x653F60C
	private void AKLMGHMDNNF(CCFJENOCBDF HKFDKOHDDEG, float BBPCBKGLLGJ) { }

	// RVA: 0x65401F4 Offset: 0x65401F4 VA: 0x65401F4
	private void GPMLFBIAFJJ(GameObject APDNDLCPIGF) { }

	// RVA: 0x6540320 Offset: 0x6540320 VA: 0x6540320
	private void GOLPAIMNFCL(GameObject APDNDLCPIGF) { }

	// RVA: 0x6540450 Offset: 0x6540450 VA: 0x6540450
	private void ABNOODGNKAD(GameObject APDNDLCPIGF) { }

	// RVA: 0x6540580 Offset: 0x6540580 VA: 0x6540580 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x6540654 Offset: 0x6540654 VA: 0x6540654
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6540718 Offset: 0x6540718 VA: 0x6540718
	private void JBGJMBPNEBC(GameObject APDNDLCPIGF) { }

	// RVA: 0x654071C Offset: 0x654071C VA: 0x654071C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6540724 Offset: 0x6540724 VA: 0x6540724
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x654072C Offset: 0x654072C VA: 0x654072C
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6540734 Offset: 0x6540734 VA: 0x6540734
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x654073C Offset: 0x654073C VA: 0x654073C
	public void <>iFixBaseProxy_OnPRIInitialized() { }

	// RVA: 0x6540744 Offset: 0x6540744 VA: 0x6540744
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x654074C Offset: 0x654074C VA: 0x654074C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6540754 Offset: 0x6540754 VA: 0x6540754
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x654075C Offset: 0x654075C VA: 0x654075C
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x6540764 Offset: 0x6540764 VA: 0x6540764
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GJPECKOOFAP // TypeDefIndex: 35816
{

	// Fields
	public VisualInstanceHolder OIPBDOAIJLN; // 0x10

	// Methods

	// RVA: 0x654076C Offset: 0x654076C VA: 0x654076C
	public void .ctor() { }

	// RVA: 0x6540774 Offset: 0x6540774 VA: 0x6540774
	internal void LHJJIBLDFPI() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HHOEGIFLLLM : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35817
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelRevivePoint GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x65407B8 Offset: 0x65407B8 VA: 0x65407B8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x65407E4 Offset: 0x65407E4 VA: 0x65407E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x65407E8 Offset: 0x65407E8 VA: 0x65407E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6540908 Offset: 0x6540908 VA: 0x6540908 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6540910 Offset: 0x6540910 VA: 0x6540910 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6540950 Offset: 0x6540950 VA: 0x6540950 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
