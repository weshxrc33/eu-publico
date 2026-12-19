// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
public interface ISerializationSurrogate // TypeDefIndex: 40733
{

	// Methods

	//  Slot: 0
	public abstract void GetObjectData(object obj, SerializationInfo info, StreamingContext context);

	//  Slot: 1
	public abstract object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);
}
