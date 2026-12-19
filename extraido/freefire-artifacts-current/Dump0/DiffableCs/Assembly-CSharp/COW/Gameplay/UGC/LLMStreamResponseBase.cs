// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class LLMStreamResponseBase // TypeDefIndex: 32799
{

	// Fields
	public bool IsFinished; // 0x10
	public long RequestID; // 0x18
	public string ResponseID; // 0x20
	public string PersonaID; // 0x28
	public string DeltaText; // 0x30
	public string AudioURL; // 0x38
	public List<string> Actions; // 0x40
	public NNMNFMPCOIH GIError; // 0x48
	public List<int> GIWarnings; // 0x50

	// Methods

	// RVA: 0x57468D4 Offset: 0x57468D4 VA: 0x57468D4
	public int RetrieveUGCErrorCode() { }

	// RVA: 0x57469AC Offset: 0x57469AC VA: 0x57469AC
	public void .ctor() { }
}
