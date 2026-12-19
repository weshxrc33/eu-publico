// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class OnPlayerInteractNpcContext : IEventContext // TypeDefIndex: 12240
{

	// Fields
	public readonly bool StartInteract; // 0x10
	public readonly Entity Npc; // 0x18
	public readonly bool HasNpc; // 0x20
	public readonly OFLGNGMACJC InteractType; // 0x24
	public readonly bool HasInteractType; // 0x28

	// Methods

	// RVA: 0x534C68C Offset: 0x534C68C VA: 0x534C68C
	public void .ctor(bool startInteract) { }

	// RVA: 0x534C6D4 Offset: 0x534C6D4 VA: 0x534C6D4
	public void .ctor(bool startInteract, Entity npc) { }

	// RVA: 0x534C72C Offset: 0x534C72C VA: 0x534C72C
	public void .ctor(bool startInteract, Entity npc, OFLGNGMACJC interactType) { }
}
