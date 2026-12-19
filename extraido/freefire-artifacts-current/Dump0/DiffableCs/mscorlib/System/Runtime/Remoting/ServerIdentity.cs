// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal abstract class ServerIdentity : Identity // TypeDefIndex: 40601
{

	// Fields
	protected Type _objectType; // 0x48
	protected MarshalByRefObject _serverObject; // 0x50
	protected IMessageSink _serverSink; // 0x58
	protected Context _context; // 0x60
	protected Lease _lease; // 0x68

	// Properties
	public Type ObjectType { get; }
	public Lease Lease { get; }
	public Context Context { get; set; }

	// Methods

	// RVA: 0x8A06880 Offset: 0x8A06880 VA: 0x8A06880
	public void .ctor(string objectUri, Context context, Type objectType) { }

	// RVA: 0x8A068E4 Offset: 0x8A068E4 VA: 0x8A068E4
	public Type get_ObjectType() { }

	// RVA: 0x8A03C5C Offset: 0x8A03C5C VA: 0x8A03C5C
	public void StartTrackingLifetime(ILease lease) { }

	// RVA: 0x8A068EC Offset: 0x8A068EC VA: 0x8A068EC Slot: 5
	public virtual void OnLifetimeExpired() { }

	// RVA: 0x8A069B8 Offset: 0x8A069B8 VA: 0x8A069B8 Slot: 4
	public override ObjRef CreateObjRef(Type requestedType) { }

	// RVA: 0x8A05A50 Offset: 0x8A05A50 VA: 0x8A05A50
	public void AttachServerObject(MarshalByRefObject serverObject, Context context) { }

	// RVA: 0x8A06BDC Offset: 0x8A06BDC VA: 0x8A06BDC
	public Lease get_Lease() { }

	// RVA: 0x8A06BE4 Offset: 0x8A06BE4 VA: 0x8A06BE4
	public Context get_Context() { }

	// RVA: 0x8A06BEC Offset: 0x8A06BEC VA: 0x8A06BEC
	public void set_Context(Context value) { }

	//  Slot: 6
	public abstract IMessage SyncObjectProcessMessage(IMessage msg);

	//  Slot: 7
	public abstract IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink);

	// RVA: 0x8A068F0 Offset: 0x8A068F0 VA: 0x8A068F0
	protected void DisposeServerObject() { }
}
