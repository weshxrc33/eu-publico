// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EHippoInventory // TypeDefIndex: 1901
{

	// Methods

	// RVA: 0x2209A1C Offset: 0x2209A1C VA: 0x2209A1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1900
{

	// Fields
	public int value__; // 0x0
	public const EHippoInventory.Proto Proto_NONE = 0;
	public const EHippoInventory.Proto Proto_UPDATE_NTF = 1;
	public const EHippoInventory.Proto Proto_IN_GAMESERVER_NTF = 2;
}
