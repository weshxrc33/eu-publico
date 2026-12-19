// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCUser // TypeDefIndex: 38405
{

	// Methods

	//  Slot: 0
	public abstract bool SendData(uint cmd, IUDPMessageSerializer msg, byte sendOption);

	//  Slot: 1
	public abstract bool SendBytes(uint cmd, byte[] data, byte sendOption);

	//  Slot: 2
	public abstract uint GetProtoPlayerID();

	//  Slot: 3
	public abstract ulong GetUserID();
}
