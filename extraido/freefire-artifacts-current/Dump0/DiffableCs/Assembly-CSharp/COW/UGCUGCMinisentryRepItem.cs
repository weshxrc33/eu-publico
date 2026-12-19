// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCUGCMinisentryRepItem // TypeDefIndex: 14155
{

	// Fields
	public const int PROP_ID_TEAMID = -2507000;
	public const int PROP_ID_HP = -2507001;
	public const int PROP_ID_MAXHP = -2507002;
	public const int PROP_ID_ATTACK = -2507003;
	public const int PROP_ID_ATTACKINTERVAL = -2507004;
	public const int PROP_ID_ATTACKRANGE = -2507005;
	public const int PROP_ID_DEFENSE = -2507006;
	public const int PROP_ID_TARGET = -2507007;
	public const int PROP_ID_ROT_ANGLES = -2507008;
	public const int PROP_ID_STATUS = -2507009;
	public const int PROP_ID_OBJECTID = -2507010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTeamIDChangeEvent; // 0x18
	public Action<int> OnMaxHPChangeEvent; // 0x20
	public Action<int> OnTargetChangeEvent; // 0x28
	public Action<int> OnRot_AnglesChangeEvent; // 0x30
	public Action<int> OnStatusChangeEvent; // 0x38
	public Action<int> OnObjectIDChangeEvent; // 0x40
	[CompilerGenerated]
	private int <TeamID>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <MaxHP>k__BackingField; // 0x4C
	[CompilerGenerated]
	private int <Target>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <Rot_Angles>k__BackingField; // 0x54
	[CompilerGenerated]
	private int <Status>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <ObjectID>k__BackingField; // 0x5C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x60

	// Properties
	public int TeamID { get; set; }
	public int MaxHP { get; set; }
	public int Target { get; set; }
	public int Rot_Angles { get; set; }
	public int Status { get; set; }
	public int ObjectID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AF6CC Offset: 0x77AF6CC VA: 0x77AF6CC
	public int get_TeamID() { }

	[CompilerGenerated]
	// RVA: 0x77AF6D4 Offset: 0x77AF6D4 VA: 0x77AF6D4
	private void set_TeamID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF6DC Offset: 0x77AF6DC VA: 0x77AF6DC
	public int get_MaxHP() { }

	[CompilerGenerated]
	// RVA: 0x77AF6E4 Offset: 0x77AF6E4 VA: 0x77AF6E4
	private void set_MaxHP(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF6EC Offset: 0x77AF6EC VA: 0x77AF6EC
	public int get_Target() { }

	[CompilerGenerated]
	// RVA: 0x77AF6F4 Offset: 0x77AF6F4 VA: 0x77AF6F4
	private void set_Target(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF6FC Offset: 0x77AF6FC VA: 0x77AF6FC
	public int get_Rot_Angles() { }

	[CompilerGenerated]
	// RVA: 0x77AF704 Offset: 0x77AF704 VA: 0x77AF704
	private void set_Rot_Angles(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF70C Offset: 0x77AF70C VA: 0x77AF70C
	public int get_Status() { }

	[CompilerGenerated]
	// RVA: 0x77AF714 Offset: 0x77AF714 VA: 0x77AF714
	private void set_Status(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF71C Offset: 0x77AF71C VA: 0x77AF71C
	public int get_ObjectID() { }

	[CompilerGenerated]
	// RVA: 0x77AF724 Offset: 0x77AF724 VA: 0x77AF724
	private void set_ObjectID(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AF72C Offset: 0x77AF72C VA: 0x77AF72C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AF734 Offset: 0x77AF734 VA: 0x77AF734
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AF73C Offset: 0x77AF73C VA: 0x77AF73C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77AF95C Offset: 0x77AF95C VA: 0x77AF95C
	public void OnDestroy() { }

	// RVA: 0x77AFAA4 Offset: 0x77AFAA4 VA: 0x77AFAA4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
