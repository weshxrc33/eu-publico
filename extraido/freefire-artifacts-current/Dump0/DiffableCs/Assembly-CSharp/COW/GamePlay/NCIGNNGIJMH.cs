// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public interface NCIGNNGIJMH // TypeDefIndex: 37745
{

	// Properties
	public abstract List<OPJEOINDGDG> EPAMOFFLNNA { get; }
	public abstract Vector2 JPCACDOGELD { get; set; }
	public abstract UISprite ENPEBGBJBIH { get; }
	public abstract Transform FIMDKGLMHEN { get; }
	public abstract GDCLMKBOCKI IJHJHNOOADM { get; }
	public abstract BoxCollider DDIDPHIEIOO { get; }

	// Methods

	//  Slot: 0
	public abstract List<OPJEOINDGDG> get_ItemsList();

	//  Slot: 1
	public abstract Vector2 get_Size();

	//  Slot: 2
	public abstract void set_Size(Vector2 JMBIHKHIHFF);

	//  Slot: 3
	public abstract UISprite get_HeadBG();

	//  Slot: 4
	public abstract Transform get_Tran();

	//  Slot: 5
	public abstract GDCLMKBOCKI get_BelongBodyBlock();

	//  Slot: 6
	public abstract BoxCollider get_HeaderCollider();

	//  Slot: 7
	public abstract void UpdateColorAndBG(Color JDPIDLHGDGB);

	//  Slot: 8
	public abstract void UpdateDepth(int LJKCJHPAIOI = 1);

	//  Slot: 9
	public abstract void UpdateHeaderSize();
}
