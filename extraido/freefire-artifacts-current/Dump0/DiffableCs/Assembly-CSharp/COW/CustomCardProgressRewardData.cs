// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomCardProgressRewardData // TypeDefIndex: 24694
{

	// Fields
	[CompilerGenerated]
	private uint <id>k__BackingField; // 0x10
	[CompilerGenerated]
	private uint <condition_num>k__BackingField; // 0x14
	public List<AwardDesc> awards; // 0x18
	private uint cdn_id; // 0x20
	private uint open_cdn_id; // 0x24
	private string open_effect_fbx; // 0x28
	[CompilerGenerated]
	private byte <State>k__BackingField; // 0x30

	// Properties
	public uint id { get; set; }
	public uint condition_num { get; set; }
	public byte State { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x44AC114 Offset: 0x44AC114 VA: 0x44AC114
	public uint get_id() { }

	[CompilerGenerated]
	// RVA: 0x44AC11C Offset: 0x44AC11C VA: 0x44AC11C
	private void set_id(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC124 Offset: 0x44AC124 VA: 0x44AC124
	public uint get_condition_num() { }

	[CompilerGenerated]
	// RVA: 0x44AC12C Offset: 0x44AC12C VA: 0x44AC12C
	private void set_condition_num(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44AC134 Offset: 0x44AC134 VA: 0x44AC134
	public byte get_State() { }

	[CompilerGenerated]
	// RVA: 0x44AC13C Offset: 0x44AC13C VA: 0x44AC13C
	private void set_State(byte value) { }

	// RVA: 0x44AC144 Offset: 0x44AC144 VA: 0x44AC144
	public static CustomCardProgressRewardData op_Implicit(CustomCardProgressDesc item) { }

	// RVA: 0x44AC21C Offset: 0x44AC21C VA: 0x44AC21C
	public uint GetCdnUrl() { }

	// RVA: 0x44AC290 Offset: 0x44AC290 VA: 0x44AC290
	public ResourceID GetEffectResourceID() { }

	// RVA: 0x44AC3FC Offset: 0x44AC3FC VA: 0x44AC3FC
	public void SetFloor(uint floor) { }

	// RVA: 0x44AC488 Offset: 0x44AC488 VA: 0x44AC488
	public bool SetState(uint id) { }

	// RVA: 0x44AC214 Offset: 0x44AC214 VA: 0x44AC214
	public void .ctor() { }
}
