// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarTransformData : CSVBaseData // TypeDefIndex: 11
{

	// Fields
	public uint ID; // 0x10
	public ResourceID TransformerResId_1P; // 0x14
	public ResourceID Transformer2ResId_1P; // 0x18
	public ResourceID TransformerResId_3P; // 0x1C
	public ResourceID Transformer2ResId_3P; // 0x20
	public bool isfemale; // 0x24
	public AvatarTransformData.ShowType showType; // 0x28
	public ResourceID TransformVFXIngame1pStep1; // 0x2C
	public ResourceID TransformVFXIngame1pStep2; // 0x30
	public ResourceID TransformVFXIngame3pStep1; // 0x34
	public ResourceID TransformVFXIngame3pStep2; // 0x38

	// Methods

	// RVA: 0x153850C Offset: 0x153850C VA: 0x153850C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x1538518 Offset: 0x1538518 VA: 0x1538518 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x1538890 Offset: 0x1538890 VA: 0x1538890
	public ResourceID GetInGameResourceId(bool isLocalPlayer, uint avatarTransformType = 0) { }

	// RVA: 0x1538A04 Offset: 0x1538A04 VA: 0x1538A04
	public ResourceID GetLobbyResourceId(uint avatarTransformType = 0) { }

	// RVA: 0x1538AB0 Offset: 0x1538AB0 VA: 0x1538AB0
	public ResourceID GetTransformVFXResId(bool isLocalPlayer, uint avatarTransformType) { }

	// RVA: 0x1538C24 Offset: 0x1538C24 VA: 0x1538C24
	public ResourceID GetLobbyTransformVFXResId(uint avatarTransformType) { }

	// RVA: 0x1538CE8 Offset: 0x1538CE8 VA: 0x1538CE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShowType // TypeDefIndex: 10
{

	// Fields
	public int value__; // 0x0
	public const AvatarTransformData.ShowType Normal = 0;
	public const AvatarTransformData.ShowType Collection = 1;
}
