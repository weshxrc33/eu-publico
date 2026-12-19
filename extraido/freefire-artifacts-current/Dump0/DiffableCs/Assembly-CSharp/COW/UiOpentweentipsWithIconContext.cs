// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiOpentweentipsWithIconContext : IEventContext // TypeDefIndex: 12800
{

	// Fields
	public readonly string Message; // 0x10
	public string BroadcastKey; // 0x18
	public readonly float Duration; // 0x20
	public readonly ResourceID IconRes; // 0x24
	public readonly ResourceID EffectRes; // 0x28
	public readonly bool HasEffectRes; // 0x2C
	public readonly string TextureRes; // 0x30
	public readonly bool HasTextureRes; // 0x38
	public readonly Color TextColor; // 0x3C
	public readonly bool HasTextColor; // 0x4C

	// Methods

	// RVA: 0x54FEE6C Offset: 0x54FEE6C VA: 0x54FEE6C
	public void .ctor(string message, float duration, ResourceID iconRes) { }

	// RVA: 0x54FEEE8 Offset: 0x54FEEE8 VA: 0x54FEEE8
	public void .ctor(string message, float duration, ResourceID iconRes, ResourceID effectRes) { }

	// RVA: 0x54FEF6C Offset: 0x54FEF6C VA: 0x54FEF6C
	public void .ctor(string message, float duration, ResourceID iconRes, ResourceID effectRes, string textureRes) { }

	// RVA: 0x54FEFFC Offset: 0x54FEFFC VA: 0x54FEFFC
	public void .ctor(string message, float duration, ResourceID iconRes, ResourceID effectRes, string textureRes, Color textColor) { }
}
