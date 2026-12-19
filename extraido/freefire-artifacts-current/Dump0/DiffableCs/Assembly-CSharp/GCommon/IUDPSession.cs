// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IUDPSession // TypeDefIndex: 39057
{

	// Properties
	public abstract TeaEncTempBuffer EncBuffer { get; }
	public abstract byte[] ZipOutputBuffer { get; }
	public abstract byte[] ZipWorkingBuffer { get; }
	public abstract GZipInputStream GZipInputStream { get; }
	public abstract byte[] DecTempBuffer { get; }
	public abstract TeaDecTempBuffer DecBuffer { get; }
	public abstract byte[] EncTempBuffer { get; }

	// Methods

	//  Slot: 0
	public abstract TeaEncTempBuffer get_EncBuffer();

	//  Slot: 1
	public abstract byte[] get_ZipOutputBuffer();

	//  Slot: 2
	public abstract byte[] get_ZipWorkingBuffer();

	//  Slot: 3
	public abstract GZipInputStream get_GZipInputStream();

	//  Slot: 4
	public abstract byte[] get_DecTempBuffer();

	//  Slot: 5
	public abstract TeaDecTempBuffer get_DecBuffer();

	//  Slot: 6
	public abstract byte[] get_EncTempBuffer();

	//  Slot: 7
	public abstract byte[] GetSecretKey();

	//  Slot: 8
	public abstract int[] GetHeadSecretKey();

	//  Slot: 9
	public abstract byte[] GetProxySecretKey();

	//  Slot: 10
	public abstract byte[] GetPayloadKey(ushort cmd);

	//  Slot: 11
	public abstract byte[] GetFallbackPayloadKey(ushort cmd);

	//  Slot: 12
	public abstract void ConfirmSessionSecretKey();

	//  Slot: 13
	public abstract bool IsCmdCipherActive();

	//  Slot: 14
	public abstract void ConfirmCmdCipher();

	//  Slot: 15
	public abstract uint NextXorNonce();
}
