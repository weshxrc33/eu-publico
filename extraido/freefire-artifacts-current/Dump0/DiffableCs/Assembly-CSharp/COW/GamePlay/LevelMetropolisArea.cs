// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
public class LevelMetropolisArea : BaseLevelObject // TypeDefIndex: 36005
{

	// Fields
	public uint AreaID; // 0x138
	public List<LevelMetropolisPoint> PointList; // 0x140
	private ALIHCGMOHJG FGBIKCMGDJC; // 0x148
	private int JFNJLJIJGOK; // 0x14C
	private int BPEMLAEIIIA; // 0x150
	private uint NFDBEOBPDBM; // 0x154
	private uint FNEFPIKGBJP; // 0x158
	private CDAICPPPCLK CBDIMICLONF; // 0x160
	private KICJLIHIJGL NOBCMHHJDEG; // 0x168
	private bool EMFMICFECFJ; // 0x16C
	private bool HBHONNPLKLF; // 0x16D
	private CJGKLJNBDFI KPCJMPGNIMB; // 0x170

	// Properties
	public ALIHCGMOHJG KMGBCFAFDIO { get; set; }
	public int OPBDOADPCJC { get; set; }
	public int HDNMFDMNJOF { get; set; }
	public uint ICBHEIOFGCJ { get; set; }
	public uint LPBJPAOFCJJ { get; set; }
	public CDAICPPPCLK IPMHJAACANI { get; }
	public KICJLIHIJGL OAMPCCCNAMO { get; set; }
	public bool DGELDDDEEHG { get; }
	public bool JEMCIKDLGCC { get; }
	public CJGKLJNBDFI JOFHKNDHGJH { get; }

	// Methods

	// RVA: 0x6600C00 Offset: 0x6600C00 VA: 0x6600C00
	public ALIHCGMOHJG get_State() { }

	// RVA: 0x6600C60 Offset: 0x6600C60 VA: 0x6600C60
	protected void JCAGBEOKJFH(ALIHCGMOHJG JMBIHKHIHFF) { }

	// RVA: 0x6600CC8 Offset: 0x6600CC8 VA: 0x6600CC8
	public int get_TotalTime() { }

	// RVA: 0x6600D28 Offset: 0x6600D28 VA: 0x6600D28
	protected void CADNKBLFKNJ(int JMBIHKHIHFF) { }

	// RVA: 0x6600D90 Offset: 0x6600D90 VA: 0x6600D90
	public int get_StateEndTime() { }

	// RVA: 0x6600DF0 Offset: 0x6600DF0 VA: 0x6600DF0
	protected void BJCGJNPLCNE(int JMBIHKHIHFF) { }

	// RVA: 0x6600E58 Offset: 0x6600E58 VA: 0x6600E58
	public uint get_CurrentPlayerCount() { }

	// RVA: 0x6600EB8 Offset: 0x6600EB8 VA: 0x6600EB8
	protected void LGKJOIFKBFL(uint JMBIHKHIHFF) { }

	// RVA: 0x6600F20 Offset: 0x6600F20 VA: 0x6600F20
	public uint get_CurrentGameID() { }

	// RVA: 0x6600F78 Offset: 0x6600F78 VA: 0x6600F78
	protected void IAHBDHFFEOL(uint JMBIHKHIHFF) { }

	// RVA: 0x6600FE0 Offset: 0x6600FE0 VA: 0x6600FE0
	public CDAICPPPCLK get_Config() { }

	// RVA: 0x6601040 Offset: 0x6601040 VA: 0x6601040
	public KICJLIHIJGL get_AreaType() { }

	// RVA: 0x66010A0 Offset: 0x66010A0 VA: 0x66010A0
	protected void OEEBHEKJBJM(KICJLIHIJGL JMBIHKHIHFF) { }

	// RVA: 0x6601108 Offset: 0x6601108 VA: 0x6601108
	public bool get_ShowInMap() { }

	// RVA: 0x66011AC Offset: 0x66011AC VA: 0x66011AC
	public bool get_IsOpen() { }

	// RVA: 0x6601204 Offset: 0x6601204 VA: 0x6601204
	public CJGKLJNBDFI get_MiniGame() { }

	// RVA: 0x660125C Offset: 0x660125C VA: 0x660125C
	public bool CheckPointStartAction(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6601368 Offset: 0x6601368 VA: 0x6601368
	public void LocalPlayerEnterArea() { }

	// RVA: 0x6601418 Offset: 0x6601418 VA: 0x6601418
	public void LocalPlayerExitArea() { }

	// RVA: 0x6601484 Offset: 0x6601484 VA: 0x6601484
	public void HandleCountChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x660155C Offset: 0x660155C VA: 0x660155C
	public void ShowMetropolisPoint(bool NKJBGGDEANL) { }

	// RVA: 0x660164C Offset: 0x660164C VA: 0x660164C
	public LevelMetropolisPoint GetGuidePointByType(Vector3 PHFPHJEIPCC, OFOEAAKAHBH IHKFDCBKBBE) { }

	// RVA: 0x6601858 Offset: 0x6601858 VA: 0x6601858
	protected void PIMAPJDCBCP(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6601A94 Offset: 0x6601A94 VA: 0x6601A94
	protected void IGDIELBMJKD(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6601B30 Offset: 0x6601B30 VA: 0x6601B30
	protected void ACFMEMJJDFM(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6601C64 Offset: 0x6601C64 VA: 0x6601C64
	protected void CGKHDCOHNKP(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6601D3C Offset: 0x6601D3C VA: 0x6601D3C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6601DC4 Offset: 0x6601DC4 VA: 0x6601DC4 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6601FDC Offset: 0x6601FDC VA: 0x6601FDC Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x660203C Offset: 0x660203C VA: 0x660203C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6602604 Offset: 0x6602604 VA: 0x6602604 Slot: 89
	protected virtual bool BOGEFEFJBCP(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6602670 Offset: 0x6602670 VA: 0x6602670 Slot: 90
	protected virtual void DBLPCAGMKFA() { }

	// RVA: 0x66026CC Offset: 0x66026CC VA: 0x66026CC Slot: 91
	protected virtual void IDKPOCNLJIH() { }

	// RVA: 0x6602720 Offset: 0x6602720 VA: 0x6602720 Slot: 92
	protected virtual void PIJMOPAHGLJ() { }

	// RVA: 0x6602774 Offset: 0x6602774 VA: 0x6602774 Slot: 93
	protected virtual void DCKLGEHAHHD(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x66027EC Offset: 0x66027EC VA: 0x66027EC Slot: 94
	protected virtual void JDFKEEEHMGD(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6602864 Offset: 0x6602864 VA: 0x6602864 Slot: 95
	protected virtual void NGJKALEJEML(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x66028DC Offset: 0x66028DC VA: 0x66028DC Slot: 96
	protected virtual void MLKIBOHEIGO(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x6602954 Offset: 0x6602954 VA: 0x6602954
	public void .ctor() { }

	// RVA: 0x66029E0 Offset: 0x66029E0 VA: 0x66029E0
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x66029E8 Offset: 0x66029E8 VA: 0x66029E8
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x66029F0 Offset: 0x66029F0 VA: 0x66029F0
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }
}
