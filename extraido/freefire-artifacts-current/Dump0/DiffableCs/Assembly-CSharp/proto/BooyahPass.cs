// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahPass // TypeDefIndex: 7216
{

	// Methods

	// RVA: 0x3A8E108 Offset: 0x3A8E108 VA: 0x3A8E108
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BPUnlockStatus // TypeDefIndex: 7215
{

	// Fields
	public int value__; // 0x0
	public const BooyahPass.BPUnlockStatus Status_FREE = 0;
	public const BooyahPass.BPUnlockStatus Status_PP1_SINGLE = 1;
	public const BooyahPass.BPUnlockStatus Status_PP1_DUO = 2;
	public const BooyahPass.BPUnlockStatus Status_PP2_SINGLE = 3;
	public const BooyahPass.BPUnlockStatus Status_PP2_DUO = 4;
}
