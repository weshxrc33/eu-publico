// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpentipsContext : IEventContext // TypeDefIndex: 12799
{

	// Fields
	public readonly List<string> Lines; // 0x10
	public readonly float PosX; // 0x18
	public readonly float PosY; // 0x1C
	public readonly bool HasPosition; // 0x20
	public readonly List<ResourceID> SpriteResIds; // 0x28
	public readonly bool HasSpriteResIds; // 0x30
	public readonly bool Resize; // 0x31

	// Methods

	// RVA: 0x54FECC0 Offset: 0x54FECC0 VA: 0x54FECC0
	public void .ctor(List<string> lines) { }

	// RVA: 0x54FED14 Offset: 0x54FED14 VA: 0x54FED14
	public void .ctor(List<string> lines, float posX, float posY) { }

	// RVA: 0x54FED7C Offset: 0x54FED7C VA: 0x54FED7C
	public void .ctor(List<string> lines, float posX, float posY, List<ResourceID> spriteResIds) { }

	// RVA: 0x54FEDF0 Offset: 0x54FEDF0 VA: 0x54FEDF0
	public void .ctor(List<string> lines, float posX, float posY, List<ResourceID> spriteResIds, bool resize) { }
}
