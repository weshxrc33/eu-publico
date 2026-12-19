// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComVisible(true)]
[Serializable]
public class StrongNameKeyPair : ISerializable, IDeserializationCallback // TypeDefIndex: 41099
{

	// Fields
	private byte[] _publicKey; // 0x10
	private string _keyPairContainer; // 0x18
	private bool _keyPairExported; // 0x20
	private byte[] _keyPairArray; // 0x28
	private RSA _rsa; // 0x30

	// Properties
	public byte[] PublicKey { get; }

	// Methods

	// RVA: 0x8A8D8AC Offset: 0x8A8D8AC VA: 0x8A8D8AC
	public void .ctor(byte[] keyPairArray) { }

	// RVA: 0x8A8DBB4 Offset: 0x8A8DBB4 VA: 0x8A8DBB4
	public void .ctor(FileStream keyPairFile) { }

	// RVA: 0x8A8DCD4 Offset: 0x8A8DCD4 VA: 0x8A8DCD4
	public void .ctor(string keyPairContainer) { }

	// RVA: 0x8A8DD5C Offset: 0x8A8DD5C VA: 0x8A8DD5C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A8DF8C Offset: 0x8A8DF8C VA: 0x8A8DF8C Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A8E104 Offset: 0x8A8E104 VA: 0x8A8E104 Slot: 5
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8A8DABC Offset: 0x8A8DABC VA: 0x8A8DABC
	private RSA GetRSA() { }

	// RVA: 0x8A8D930 Offset: 0x8A8D930 VA: 0x8A8D930
	private void LoadKey(byte[] key) { }

	// RVA: 0x8A8E108 Offset: 0x8A8E108 VA: 0x8A8E108
	public byte[] get_PublicKey() { }

	// RVA: 0x8A8E35C Offset: 0x8A8E35C VA: 0x8A8E35C
	internal StrongName StrongName() { }
}
