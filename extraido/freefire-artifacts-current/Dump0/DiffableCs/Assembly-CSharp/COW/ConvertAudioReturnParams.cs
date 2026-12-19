// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ConvertAudioReturnParams // TypeDefIndex: 14271
{

	// Fields
	public string Base64String; // 0x10
	public byte[] AudioBytes; // 0x18
	public int AudioSize; // 0x20
	public ConvertBase64ThreadErrorCode Status; // 0x24

	// Methods

	// RVA: 0x77E261C Offset: 0x77E261C VA: 0x77E261C
	public void .ctor() { }

	// RVA: 0x77E2624 Offset: 0x77E2624 VA: 0x77E2624
	public void .ctor(string base64String, ConvertBase64ThreadErrorCode status) { }
}
