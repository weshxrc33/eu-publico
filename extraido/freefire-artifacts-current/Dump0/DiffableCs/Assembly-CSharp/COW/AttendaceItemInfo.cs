// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AttendaceItemInfo : IComparable<AttendaceItemInfo> // TypeDefIndex: 25297
{

	// Fields
	[CompilerGenerated]
	private uint <AttendaceItemID>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <SignState>k__BackingField; // 0x14
	private List<AwardItemInfo> m_AwardInfoList; // 0x18

	// Properties
	public uint AttendaceItemID { get; set; }
	public bool Signed { get; set; }
	public uint SignState { get; set; }
	public List<AwardItemInfo> AwardInfoList { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4658E68 Offset: 0x4658E68 VA: 0x4658E68
	public uint get_AttendaceItemID() { }

	[CompilerGenerated]
	// RVA: 0x4658E70 Offset: 0x4658E70 VA: 0x4658E70
	private void set_AttendaceItemID(uint value) { }

	// RVA: 0x4658E78 Offset: 0x4658E78 VA: 0x4658E78
	public bool get_Signed() { }

	// RVA: 0x4658ED8 Offset: 0x4658ED8 VA: 0x4658ED8
	public void set_Signed(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4658F64 Offset: 0x4658F64 VA: 0x4658F64
	public uint get_SignState() { }

	[CompilerGenerated]
	// RVA: 0x4658F6C Offset: 0x4658F6C VA: 0x4658F6C
	public void set_SignState(uint value) { }

	// RVA: 0x4658F74 Offset: 0x4658F74 VA: 0x4658F74
	public List<AwardItemInfo> get_AwardInfoList() { }

	[IDTag(0)]
	// RVA: 0x4658FCC Offset: 0x4658FCC VA: 0x4658FCC
	public static AttendaceItemInfo op_Implicit(AttendanceItem item) { }

	[IDTag(1)]
	// RVA: 0x46592B8 Offset: 0x46592B8 VA: 0x46592B8
	public static AttendaceItemInfo op_Implicit(NewPlayerRewardItem item) { }

	// RVA: 0x4659520 Offset: 0x4659520 VA: 0x4659520 Slot: 4
	public int CompareTo(AttendaceItemInfo other) { }

	// RVA: 0x465922C Offset: 0x465922C VA: 0x465922C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAttendanceSignState // TypeDefIndex: 25296
{

	// Fields
	public int value__; // 0x0
	public const AttendaceItemInfo.EAttendanceSignState UnSigned = 0;
	public const AttendaceItemInfo.EAttendanceSignState Signed = 1;
	public const AttendaceItemInfo.EAttendanceSignState NeedSign = 2;
	public const AttendaceItemInfo.EAttendanceSignState Claimed = 3;
}
