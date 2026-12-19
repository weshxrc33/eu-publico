// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public interface IExtension // TypeDefIndex: 43471
{

	// Methods

	//  Slot: 0
	public abstract Stream BeginAppend();

	//  Slot: 1
	public abstract void EndAppend(Stream stream, bool commit);

	//  Slot: 2
	public abstract Stream BeginQuery();

	//  Slot: 3
	public abstract void EndQuery(Stream stream);
}
