// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
public interface ISurrogateSelector // TypeDefIndex: 40734
{

	// Methods

	//  Slot: 0
	public abstract ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector);
}
