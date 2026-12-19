// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameplayAffixEventData // TypeDefIndex: 24877
{

	// Fields
	[CompilerGenerated]
	private ulong <StartTime>k__BackingField; // 0x10
	[CompilerGenerated]
	private ulong <EndTime>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint[] <LobbyDisplayAffixes>k__BackingField; // 0x20
	[CompilerGenerated]
	private uint <EventOpenId>k__BackingField; // 0x28

	// Properties
	public ulong StartTime { get; set; }
	public ulong EndTime { get; set; }
	public uint[] LobbyDisplayAffixes { get; set; }
	public uint EventOpenId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45409FC Offset: 0x45409FC VA: 0x45409FC
	public ulong get_StartTime() { }

	[CompilerGenerated]
	// RVA: 0x4540A04 Offset: 0x4540A04 VA: 0x4540A04
	private void set_StartTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4540A0C Offset: 0x4540A0C VA: 0x4540A0C
	public ulong get_EndTime() { }

	[CompilerGenerated]
	// RVA: 0x4540A14 Offset: 0x4540A14 VA: 0x4540A14
	private void set_EndTime(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x4540A1C Offset: 0x4540A1C VA: 0x4540A1C
	public uint[] get_LobbyDisplayAffixes() { }

	[CompilerGenerated]
	// RVA: 0x4540A24 Offset: 0x4540A24 VA: 0x4540A24
	private void set_LobbyDisplayAffixes(uint[] value) { }

	[CompilerGenerated]
	// RVA: 0x4540A2C Offset: 0x4540A2C VA: 0x4540A2C
	public uint get_EventOpenId() { }

	[CompilerGenerated]
	// RVA: 0x4540A34 Offset: 0x4540A34 VA: 0x4540A34
	private void set_EventOpenId(uint value) { }

	// RVA: 0x4540A3C Offset: 0x4540A3C VA: 0x4540A3C
	public void .ctor(GameplayAffixDesc desc) { }

	// RVA: 0x4540BC4 Offset: 0x4540BC4 VA: 0x4540BC4
	public static int SortByStartTime(GameplayAffixEventData eventDataA, GameplayAffixEventData eventDataB) { }
}
