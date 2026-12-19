// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoCostDesc // TypeDefIndex: 10948
{

	// Fields
	[ProtoMember(1)]
	public uint cost_type; // 0x10
	[ProtoMember(2)]
	public uint cost_id; // 0x14
	[ProtoMember(3)]
	public uint cost_amount; // 0x18

	// Methods

	// RVA: 0x40AD00C Offset: 0x40AD00C VA: 0x40AD00C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CostType // TypeDefIndex: 10947
{

	// Fields
	public int value__; // 0x0
	public const HippoCostDesc.CostType CostTypeNone = 0;
	public const HippoCostDesc.CostType CostTypeGems = 1;
	public const HippoCostDesc.CostType CostTypeCoins = 2;
	public const HippoCostDesc.CostType CostTypeItem = 3;
	public const HippoCostDesc.CostType CostTypeHippoMoney = 4;
	public const HippoCostDesc.CostType CostTypeHippoItem = 5;
}
