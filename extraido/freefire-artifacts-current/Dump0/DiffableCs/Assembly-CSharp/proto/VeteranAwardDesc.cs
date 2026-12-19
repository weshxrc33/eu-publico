// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranAwardDesc // TypeDefIndex: 10312
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EAttendance.VeteranAwardType type; // 0x14
	[ProtoMember(3)]
	public uint term_id; // 0x18
	[ProtoMember(4)]
	public uint sort_id; // 0x1C
	[ProtoMember(6)]
	public uint activeness_cdt; // 0x20
	[ProtoMember(7)]
	public AwardDesc award; // 0x28
	[ProtoMember(8, IsPacked = true)]
	public uint[] leave_days; // 0x30
	private bool m_IsClaimed; // 0x38

	// Properties
	public bool IsClaimed { get; }

	// Methods

	// RVA: 0x3DC1AE8 Offset: 0x3DC1AE8 VA: 0x3DC1AE8
	public void .ctor() { }

	// RVA: 0x3DC1B10 Offset: 0x3DC1B10 VA: 0x3DC1B10
	private void OnConstructor() { }

	// RVA: 0x3DC1B18 Offset: 0x3DC1B18 VA: 0x3DC1B18
	public bool get_IsClaimed() { }

	// RVA: 0x3DC1B20 Offset: 0x3DC1B20 VA: 0x3DC1B20
	public void SetAwardClaimed() { }
}
