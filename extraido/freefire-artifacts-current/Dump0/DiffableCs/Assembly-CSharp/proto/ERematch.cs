// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ERematch // TypeDefIndex: 7417
{

	// Methods

	// RVA: 0x3A92494 Offset: 0x3A92494 VA: 0x3A92494
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 7416
{

	// Fields
	public int value__; // 0x0
	public const ERematch.Status Status_NONE = 0;
	public const ERematch.Status Status_PENDING = 1;
	public const ERematch.Status Status_ACCEPTED = 2;
	public const ERematch.Status Status_QUIT = 3;
}
