// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public sealed class OperatingSystem : ISerializable, ICloneable // TypeDefIndex: 40114
{

	// Fields
	private readonly Version _version; // 0x10
	private readonly PlatformID _platform; // 0x18
	private readonly string _servicePack; // 0x20
	private string _versionString; // 0x28

	// Properties
	public PlatformID Platform { get; }
	public string VersionString { get; }

	// Methods

	// RVA: 0x8B9513C Offset: 0x8B9513C VA: 0x8B9513C
	public void .ctor(PlatformID platform, Version version) { }

	// RVA: 0x8B95144 Offset: 0x8B95144 VA: 0x8B95144
	internal void .ctor(PlatformID platform, Version version, string servicePack) { }

	// RVA: 0x8B9529C Offset: 0x8B9529C VA: 0x8B9529C Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B952D8 Offset: 0x8B952D8 VA: 0x8B952D8
	public PlatformID get_Platform() { }

	// RVA: 0x8B952E0 Offset: 0x8B952E0 VA: 0x8B952E0 Slot: 5
	public object Clone() { }

	// RVA: 0x8B95358 Offset: 0x8B95358 VA: 0x8B95358 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B9535C Offset: 0x8B9535C VA: 0x8B9535C
	public string get_VersionString() { }
}
