// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiEmoteAnimEndContext : IEventContext // TypeDefIndex: 12253
{

	// Fields
	public static readonly UiEmoteAnimEndContext Empty; // 0x0
	public readonly uint GroupEmoteID; // 0x10
	public readonly UIAnimedAvatar Avatar; // 0x18
	public readonly bool HasAvatar; // 0x20
	public readonly bool Freeze; // 0x21
	public readonly bool HasFreeze; // 0x22

	// Methods

	// RVA: 0x534CD0C Offset: 0x534CD0C VA: 0x534CD0C
	public void .ctor() { }

	// RVA: 0x534CD4C Offset: 0x534CD4C VA: 0x534CD4C
	public void .ctor(uint groupEmoteID, UIAnimedAvatar avatar) { }

	// RVA: 0x534CDA0 Offset: 0x534CDA0 VA: 0x534CDA0
	public void .ctor(uint groupEmoteID, UIAnimedAvatar avatar, bool freeze) { }

	// RVA: 0x534CDFC Offset: 0x534CDFC VA: 0x534CDFC
	private static void .cctor() { }
}
