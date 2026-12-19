// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAIRepItem // TypeDefIndex: 13920
{

	// Fields
	public const int PROP_ID_HP = -68000;
	public const int PROP_ID_HPMAX = -68001;
	public const int PROP_ID_HOSTTEAMENTITY = -68002;
	public const int PROP_ID_SPAWNPOS = -68003;
	public const int PROP_ID_ATTACKDAMAGE = -68004;
	public const int PROP_ID_ATTACKINTERVAL = -68005;
	public const int PROP_ID_ATTACKRANGE = -68006;
	public const int PROP_ID_WANDERRANGE = -68007;
	public const int PROP_ID_DETECTRANGE = -68008;
	public const int PROP_ID_RUNSPEED = -68009;
	public const int PROP_ID_ENABLEDEADDROP = -68010;
	public const int PROP_ID_ISGOD = -68011;
	public const int PROP_ID_INJUREDSCALE = -68012;
	public const int PROP_ID_AITYPE = -68013;
	public const int PROP_ID_CANCHASEENEMY = -68014;
	public const int PROP_ID_ACTIONTYPE = -68015;
	public const int PROP_ID_PATHID = -68016;
	public const int PROP_ID_CHASETARGET = -68017;
	public const int PROP_ID_ATTACKTARGET = -68018;
	public const int PROP_ID_SPAWNPOSVEC3 = -68019;
	public const int PROP_ID_TEAMINDEX = -68020;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTeamIndexChangeEvent; // 0x18
	[CompilerGenerated]
	private int <TeamIndex>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int TeamIndex { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA30D8 Offset: 0x6DA30D8 VA: 0x6DA30D8
	public int get_TeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x6DA30E0 Offset: 0x6DA30E0 VA: 0x6DA30E0
	private void set_TeamIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x6DA30E8 Offset: 0x6DA30E8 VA: 0x6DA30E8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA30F0 Offset: 0x6DA30F0 VA: 0x6DA30F0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA30F8 Offset: 0x6DA30F8 VA: 0x6DA30F8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA3258 Offset: 0x6DA3258 VA: 0x6DA3258
	public void OnDestroy() { }

	// RVA: 0x6DA3350 Offset: 0x6DA3350 VA: 0x6DA3350
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
