// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EDevice // TypeDefIndex: 7271
{

	// Methods

	// RVA: 0x3A8F1E8 Offset: 0x3A8F1E8 VA: 0x3A8F1E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Quality // TypeDefIndex: 7269
{

	// Fields
	public int value__; // 0x0
	public const EDevice.Quality Quality_LOW = 0;
	public const EDevice.Quality Quality_MEDIUM = 1;
	public const EDevice.Quality Quality_HIGH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 7270
{

	// Fields
	public int value__; // 0x0
	public const EDevice.State State_NONE = 0;
	public const EDevice.State State_OFTEN_USED = 1;
	public const EDevice.State State_RARELY_USED = 2;
	public const EDevice.State State_USING = 3;
	public const EDevice.State State_UNKNOWN = 4;
}
