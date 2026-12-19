// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[CLSCompliant(false)]
[ComVisible(true)]
[Serializable]
public class ConstructionCall : MethodCall, IConstructionCallMessage, IMessage, IMethodCallMessage, IMethodMessage // TypeDefIndex: 40689
{

	// Fields
	private IActivator _activator; // 0x68
	private object[] _activationAttributes; // 0x70
	private IList _contextProperties; // 0x78
	private Type _activationType; // 0x80
	private string _activationTypeName; // 0x88
	private bool _isContextOk; // 0x90
	private RemotingProxy _sourceProxy; // 0x98

	// Properties
	internal bool IsContextOk { get; set; }
	public Type ActivationType { get; }
	public string ActivationTypeName { get; }
	public IActivator Activator { get; set; }
	public object[] CallSiteActivationAttributes { get; }
	public IList ContextProperties { get; }
	public override IDictionary Properties { get; }
	internal RemotingProxy SourceProxy { get; set; }

	// Methods

	// RVA: 0x8A0B8F4 Offset: 0x8A0B8F4 VA: 0x8A0B8F4
	internal void .ctor(Type type) { }

	// RVA: 0x8A23708 Offset: 0x8A23708 VA: 0x8A23708
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A237E4 Offset: 0x8A237E4 VA: 0x8A237E4 Slot: 22
	internal override void InitDictionary() { }

	// RVA: 0x8A23A0C Offset: 0x8A23A0C VA: 0x8A23A0C
	internal bool get_IsContextOk() { }

	// RVA: 0x8A23A14 Offset: 0x8A23A14 VA: 0x8A23A14
	internal void set_IsContextOk(bool value) { }

	// RVA: 0x8A23A1C Offset: 0x8A23A1C VA: 0x8A23A1C Slot: 24
	public Type get_ActivationType() { }

	// RVA: 0x8A23B3C Offset: 0x8A23B3C VA: 0x8A23B3C Slot: 25
	public string get_ActivationTypeName() { }

	// RVA: 0x8A23B44 Offset: 0x8A23B44 VA: 0x8A23B44 Slot: 26
	public IActivator get_Activator() { }

	// RVA: 0x8A23B4C Offset: 0x8A23B4C VA: 0x8A23B4C Slot: 27
	public void set_Activator(IActivator value) { }

	// RVA: 0x8A23B54 Offset: 0x8A23B54 VA: 0x8A23B54 Slot: 28
	public object[] get_CallSiteActivationAttributes() { }

	// RVA: 0x8A23B5C Offset: 0x8A23B5C VA: 0x8A23B5C
	internal void SetActivationAttributes(object[] attributes) { }

	// RVA: 0x8A23B64 Offset: 0x8A23B64 VA: 0x8A23B64 Slot: 29
	public IList get_ContextProperties() { }

	// RVA: 0x8A23BEC Offset: 0x8A23BEC VA: 0x8A23BEC Slot: 19
	internal override void InitMethodProperty(string key, object value) { }

	// RVA: 0x8A243EC Offset: 0x8A243EC VA: 0x8A243EC Slot: 20
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A24A4C Offset: 0x8A24A4C VA: 0x8A24A4C Slot: 21
	public override IDictionary get_Properties() { }

	// RVA: 0x8A24AEC Offset: 0x8A24AEC VA: 0x8A24AEC
	internal RemotingProxy get_SourceProxy() { }

	// RVA: 0x8A24AF4 Offset: 0x8A24AF4 VA: 0x8A24AF4
	internal void set_SourceProxy(RemotingProxy value) { }
}
