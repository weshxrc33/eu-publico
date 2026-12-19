// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
public class CallbackSet // TypeDefIndex: 43544
{

	// Fields
	private readonly MetaType metaType; // 0x10
	private MethodInfo beforeSerialize; // 0x18
	private MethodInfo afterSerialize; // 0x20
	private MethodInfo beforeDeserialize; // 0x28
	private MethodInfo afterDeserialize; // 0x30

	// Properties
	internal MethodInfo Item { get; }
	public MethodInfo BeforeSerialize { set; }
	public MethodInfo BeforeDeserialize { get; set; }
	public MethodInfo AfterSerialize { set; }
	public MethodInfo AfterDeserialize { set; }
	public bool NonTrivial { get; }

	// Methods

	// RVA: 0x8C47D54 Offset: 0x8C47D54 VA: 0x8C47D54
	internal void .ctor(MetaType metaType) { }

	// RVA: 0x8C3F600 Offset: 0x8C3F600 VA: 0x8C3F600
	internal MethodInfo get_Item(TypeModel.CallbackType callbackType) { }

	// RVA: 0x8C47DD4 Offset: 0x8C47DD4 VA: 0x8C47DD4
	internal static bool CheckCallbackParameters(TypeModel model, MethodInfo method) { }

	// RVA: 0x8C48014 Offset: 0x8C48014 VA: 0x8C48014
	private MethodInfo SanityCheckCallback(TypeModel model, MethodInfo callback) { }

	// RVA: 0x8C41054 Offset: 0x8C41054 VA: 0x8C41054
	internal static Exception CreateInvalidCallbackSignature(MethodInfo method) { }

	// RVA: 0x8C48230 Offset: 0x8C48230 VA: 0x8C48230
	public void set_BeforeSerialize(MethodInfo value) { }

	// RVA: 0x8C41174 Offset: 0x8C41174 VA: 0x8C41174
	public MethodInfo get_BeforeDeserialize() { }

	// RVA: 0x8C4827C Offset: 0x8C4827C VA: 0x8C4827C
	public void set_BeforeDeserialize(MethodInfo value) { }

	// RVA: 0x8C482C0 Offset: 0x8C482C0 VA: 0x8C482C0
	public void set_AfterSerialize(MethodInfo value) { }

	// RVA: 0x8C48304 Offset: 0x8C48304 VA: 0x8C48304
	public void set_AfterDeserialize(MethodInfo value) { }

	// RVA: 0x8C48348 Offset: 0x8C48348 VA: 0x8C48348
	public bool get_NonTrivial() { }
}
