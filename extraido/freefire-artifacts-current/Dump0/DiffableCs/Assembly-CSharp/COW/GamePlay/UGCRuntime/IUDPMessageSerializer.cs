// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUDPMessageSerializer // TypeDefIndex: 38581
{

	// Methods

	//  Slot: 0
	public abstract byte[] Serialize(IMsgPool msgPool);

	//  Slot: 1
	public abstract byte[] Unserialize(byte[] data);

	//  Slot: 2
	public abstract Tuple2<byte[], bool> UnserializeChecked(byte[] data);
}
