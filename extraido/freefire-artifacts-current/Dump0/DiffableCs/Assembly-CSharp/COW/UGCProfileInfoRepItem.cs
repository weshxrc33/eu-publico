// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCProfileInfoRepItem // TypeDefIndex: 14090
{

	// Fields
	public const int PROP_ID_ACCOUNTID = -326000;
	public const int PROP_ID_HEADID = -326001;
	public const int PROP_ID_BANNERID = -326002;
	public const int PROP_ID_PINID = -326003;
	public const int PROP_ID_NICKNAME = -326004;
	public const int PROP_ID_BRRANK = -326005;
	public const int PROP_ID_BRPEAKRANK = -326006;
	public const int PROP_ID_CSRANK = -326007;
	public const int PROP_ID_CSPEAKRANK = -326008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnAccountIDChangeEvent; // 0x18
	public Action<string> OnHeadIDChangeEvent; // 0x20
	public Action<string> OnBannerIDChangeEvent; // 0x28
	public Action<string> OnPinIDChangeEvent; // 0x30
	public Action<string> OnNickNameChangeEvent; // 0x38
	public Action<int> OnBRRankChangeEvent; // 0x40
	public Action<int> OnBRPeakRankChangeEvent; // 0x48
	public Action<int> OnCSRankChangeEvent; // 0x50
	public Action<int> OnCSPeakRankChangeEvent; // 0x58
	[CompilerGenerated]
	private string <AccountID>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <HeadID>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <BannerID>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <PinID>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <NickName>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <BRRank>k__BackingField; // 0x88
	[CompilerGenerated]
	private int <BRPeakRank>k__BackingField; // 0x8C
	[CompilerGenerated]
	private int <CSRank>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <CSPeakRank>k__BackingField; // 0x94
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public string AccountID { get; set; }
	public string HeadID { get; set; }
	public string BannerID { get; set; }
	public string PinID { get; set; }
	public string NickName { get; set; }
	public int BRRank { get; set; }
	public int BRPeakRank { get; set; }
	public int CSRank { get; set; }
	public int CSPeakRank { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7795358 Offset: 0x7795358 VA: 0x7795358
	public string get_AccountID() { }

	[CompilerGenerated]
	// RVA: 0x7795360 Offset: 0x7795360 VA: 0x7795360
	private void set_AccountID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795368 Offset: 0x7795368 VA: 0x7795368
	public string get_HeadID() { }

	[CompilerGenerated]
	// RVA: 0x7795370 Offset: 0x7795370 VA: 0x7795370
	private void set_HeadID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795378 Offset: 0x7795378 VA: 0x7795378
	public string get_BannerID() { }

	[CompilerGenerated]
	// RVA: 0x7795380 Offset: 0x7795380 VA: 0x7795380
	private void set_BannerID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795388 Offset: 0x7795388 VA: 0x7795388
	public string get_PinID() { }

	[CompilerGenerated]
	// RVA: 0x7795390 Offset: 0x7795390 VA: 0x7795390
	private void set_PinID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7795398 Offset: 0x7795398 VA: 0x7795398
	public string get_NickName() { }

	[CompilerGenerated]
	// RVA: 0x77953A0 Offset: 0x77953A0 VA: 0x77953A0
	private void set_NickName(string value) { }

	[CompilerGenerated]
	// RVA: 0x77953A8 Offset: 0x77953A8 VA: 0x77953A8
	public int get_BRRank() { }

	[CompilerGenerated]
	// RVA: 0x77953B0 Offset: 0x77953B0 VA: 0x77953B0
	private void set_BRRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x77953B8 Offset: 0x77953B8 VA: 0x77953B8
	public int get_BRPeakRank() { }

	[CompilerGenerated]
	// RVA: 0x77953C0 Offset: 0x77953C0 VA: 0x77953C0
	private void set_BRPeakRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x77953C8 Offset: 0x77953C8 VA: 0x77953C8
	public int get_CSRank() { }

	[CompilerGenerated]
	// RVA: 0x77953D0 Offset: 0x77953D0 VA: 0x77953D0
	private void set_CSRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x77953D8 Offset: 0x77953D8 VA: 0x77953D8
	public int get_CSPeakRank() { }

	[CompilerGenerated]
	// RVA: 0x77953E0 Offset: 0x77953E0 VA: 0x77953E0
	private void set_CSPeakRank(int value) { }

	[CompilerGenerated]
	// RVA: 0x77953E8 Offset: 0x77953E8 VA: 0x77953E8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77953F0 Offset: 0x77953F0 VA: 0x77953F0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77953F8 Offset: 0x77953F8 VA: 0x77953F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77956D4 Offset: 0x77956D4 VA: 0x77956D4
	public void OnDestroy() { }

	// RVA: 0x779584C Offset: 0x779584C VA: 0x779584C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
