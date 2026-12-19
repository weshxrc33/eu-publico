// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
public interface FastAccessContainer : IEnumerable // TypeDefIndex: 43537
{

	// Properties
	public abstract object Item { get; }

	// Methods

	//  Slot: 0
	public abstract object get_Item(int index);

	//  Slot: 1
	public abstract int Add(object value);

	//  Slot: 2
	public abstract int IndexOf(RuntimeTypeModel.MatchPredicate predicate, object ctx);
}
