// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IHippoCrisisBackPackItemUIData // TypeDefIndex: 26148
{

	// Properties
	public abstract ulong UniqueId { get; }
	public abstract uint Itemid { get; }
	public abstract MLCCIBBAOAN ItemType { get; }
	public abstract Nullable<uint> Durability { get; set; }
	public abstract bool IsEnergyWeapon { get; }
	public abstract Nullable<uint> AmmoNum { get; set; }
	public abstract Nullable<uint> AmmoCapacity { get; }
	public abstract uint Num { get; set; }
	public abstract uint TotalWeight { get; }
	public abstract uint TotalValue { get; }
	public abstract uint TotalBuyPrice { get; }
	public abstract List<IHippoCrisisBackPackItemUIData> Attachments { get; }

	// Methods

	//  Slot: 0
	public abstract ulong get_UniqueId();

	//  Slot: 1
	public abstract uint get_Itemid();

	//  Slot: 2
	public abstract MLCCIBBAOAN get_ItemType();

	//  Slot: 3
	public abstract Nullable<uint> get_Durability();

	//  Slot: 4
	public abstract void set_Durability(Nullable<uint> value);

	//  Slot: 5
	public abstract bool get_IsEnergyWeapon();

	//  Slot: 6
	public abstract Nullable<uint> get_AmmoNum();

	//  Slot: 7
	public abstract void set_AmmoNum(Nullable<uint> value);

	//  Slot: 8
	public abstract Nullable<uint> get_AmmoCapacity();

	//  Slot: 9
	public abstract uint get_Num();

	//  Slot: 10
	public abstract void set_Num(uint value);

	//  Slot: 11
	public abstract uint get_TotalWeight();

	//  Slot: 12
	public abstract uint get_TotalValue();

	//  Slot: 13
	public abstract uint get_TotalBuyPrice();

	//  Slot: 14
	public abstract List<IHippoCrisisBackPackItemUIData> get_Attachments();
}
