// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class SerializedGraph : ISerializableValue // TypeDefIndex: 33655
{

	// Fields
	private readonly SimpleSeriMap _data; // 0x10

	// Properties
	public byte Type { get; }

	// Methods

	// RVA: 0x5A1227C Offset: 0x5A1227C VA: 0x5A1227C Slot: 4
	public byte get_Type() { }

	[IDTag(1)]
	// RVA: 0x5A0F21C Offset: 0x5A0F21C VA: 0x5A0F21C
	public bool Add(string key, int value) { }

	[IDTag(0)]
	// RVA: 0x5A12498 Offset: 0x5A12498 VA: 0x5A12498
	public bool Add(string key, string value) { }

	[IDTag(2)]
	// RVA: 0x5A0EEF0 Offset: 0x5A0EEF0 VA: 0x5A0EEF0
	public bool Add(string key, string value, bool ignoreIfNull) { }

	[IDTag(3)]
	// RVA: 0x5A0F094 Offset: 0x5A0F094 VA: 0x5A0F094
	public bool Add(string key, bool value) { }

	[IDTag(5)]
	// RVA: 0x5A0F530 Offset: 0x5A0F530 VA: 0x5A0F530
	public bool Add(string key, float value) { }

	[IDTag(4)]
	// RVA: 0x5A0F39C Offset: 0x5A0F39C VA: 0x5A0F39C
	public bool Add(string key, long value) { }

	[IDTag(6)]
	// RVA: 0x5A0F6F8 Offset: 0x5A0F6F8 VA: 0x5A0F6F8
	public bool Add(string key, Vector3 value) { }

	[IDTag(9)]
	// RVA: 0x5A125B4 Offset: 0x5A125B4 VA: 0x5A125B4
	public bool Add(string key, Vector2 value) { }

	[IDTag(8)]
	// RVA: 0x5A0FB84 Offset: 0x5A0FB84 VA: 0x5A0FB84
	public bool Add(string key, TypeInfo typeInfo) { }

	[IDTag(7)]
	// RVA: 0x5A0FA40 Offset: 0x5A0FA40 VA: 0x5A0FA40
	public bool Add(string key, SerializedGraph value) { }

	[IDTag(10)]
	// RVA: 0x5A127C8 Offset: 0x5A127C8 VA: 0x5A127C8
	public bool Add(string key, SerializedList value) { }

	[IDTag(1)]
	// RVA: 0x5A1287C Offset: 0x5A1287C VA: 0x5A1287C
	public bool Set(string key, int value) { }

	[IDTag(0)]
	// RVA: 0x5A12B80 Offset: 0x5A12B80 VA: 0x5A12B80
	public bool Set(string key, string value) { }

	[IDTag(2)]
	// RVA: 0x5A12C9C Offset: 0x5A12C9C VA: 0x5A12C9C
	public bool Set(string key, bool value) { }

	[IDTag(3)]
	// RVA: 0x5A12D94 Offset: 0x5A12D94 VA: 0x5A12D94
	public bool Set(string key, float value) { }

	[IDTag(4)]
	// RVA: 0x5A12E9C Offset: 0x5A12E9C VA: 0x5A12E9C
	public bool Set(string key, long value) { }

	[IDTag(5)]
	// RVA: 0x5A12F94 Offset: 0x5A12F94 VA: 0x5A12F94
	public bool Set(string key, Vector3 value) { }

	[IDTag(6)]
	// RVA: 0x5A130C0 Offset: 0x5A130C0 VA: 0x5A130C0
	public bool Set(string key, Vector2 value) { }

	[IDTag(7)]
	// RVA: 0x5A131D0 Offset: 0x5A131D0 VA: 0x5A131D0
	public bool Set(string key, TypeInfo typeInfo) { }

	[IDTag(8)]
	// RVA: 0x5A133A8 Offset: 0x5A133A8 VA: 0x5A133A8
	public bool Set(string key, SerializedGraph value) { }

	[IDTag(9)]
	// RVA: 0x5A1345C Offset: 0x5A1345C VA: 0x5A1345C
	public bool Set(string key, SerializedList value) { }

	// RVA: 0x5A0DB14 Offset: 0x5A0DB14 VA: 0x5A0DB14
	public bool TryGetDynamicIntegerValue(string key, out long value) { }

	[IDTag(7)]
	// RVA: 0x5A136A0 Offset: 0x5A136A0 VA: 0x5A136A0
	public bool TryGetValue(string key, out int value) { }

	[IDTag(0)]
	// RVA: 0x5A0D60C Offset: 0x5A0D60C VA: 0x5A0D60C
	public bool TryGetValue(string key, out string value) { }

	[IDTag(2)]
	// RVA: 0x5A0D888 Offset: 0x5A0D888 VA: 0x5A0D888
	public bool TryGetValue(string key, out bool value) { }

	[IDTag(3)]
	// RVA: 0x5A0DF40 Offset: 0x5A0DF40 VA: 0x5A0DF40
	public bool TryGetValue(string key, out float value) { }

	[IDTag(8)]
	// RVA: 0x5A1385C Offset: 0x5A1385C VA: 0x5A1385C
	public bool TryGetValue(string key, out long value) { }

	[IDTag(4)]
	// RVA: 0x5A0E1EC Offset: 0x5A0E1EC VA: 0x5A0E1EC
	public bool TryGetValue(string key, out Vector3 value) { }

	[IDTag(9)]
	// RVA: 0x5A13A18 Offset: 0x5A13A18 VA: 0x5A13A18
	public bool TryGetValue(string key, out Vector2 value) { }

	[IDTag(5)]
	// RVA: 0x5A0E798 Offset: 0x5A0E798 VA: 0x5A0E798
	public bool TryGetValue(string key, out TypeInfo value) { }

	[IDTag(6)]
	// RVA: 0x5A0EC24 Offset: 0x5A0EC24 VA: 0x5A0EC24
	public bool TryGetValue(string key, out SerializedGraph value) { }

	[IDTag(1)]
	// RVA: 0x5A0E4D0 Offset: 0x5A0E4D0 VA: 0x5A0E4D0
	public bool TryGetValue(string key, out SerializedList value) { }

	// RVA: 0x5A0D518 Offset: 0x5A0D518 VA: 0x5A0D518
	public string ToJson() { }

	// RVA: 0x5A13CBC Offset: 0x5A13CBC VA: 0x5A13CBC
	public byte[] ToBytes() { }

	// RVA: 0x5A142C8 Offset: 0x5A142C8 VA: 0x5A142C8
	public void ReadBytes(byte[] bytes) { }

	// RVA: 0x5A13FB8 Offset: 0x5A13FB8 VA: 0x5A13FB8 Slot: 5
	public void Serialize(BinaryWriter writer) { }

	// RVA: 0x5A14574 Offset: 0x5A14574 VA: 0x5A14574 Slot: 6
	public void Deserialize(BinaryReader reader) { }

	// RVA: 0x5A14860 Offset: 0x5A14860 VA: 0x5A14860
	public void LogErrorMissingField(string fieldName) { }

	// RVA: 0x5A14AF4 Offset: 0x5A14AF4 VA: 0x5A14AF4
	public void ReplaceValueRecursively(string key, Action<SerializedGraph, string> handler) { }

	// RVA: 0x5A0F95C Offset: 0x5A0F95C VA: 0x5A0F95C
	public void .ctor() { }
}
