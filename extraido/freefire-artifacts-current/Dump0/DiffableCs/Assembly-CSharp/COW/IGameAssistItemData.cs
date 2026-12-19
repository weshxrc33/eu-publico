// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IGameAssistItemData // TypeDefIndex: 26041
{

	// Properties
	public abstract ulong Assist_Id { get; set; }
	public abstract ELobbyAssistDataType SubType { get; set; }
	public abstract bool NeedHideLine { get; set; }
	public abstract bool HasRead { get; set; }

	// Methods

	//  Slot: 0
	public abstract ulong get_Assist_Id();

	//  Slot: 1
	public abstract void set_Assist_Id(ulong value);

	//  Slot: 2
	public abstract ELobbyAssistDataType get_SubType();

	//  Slot: 3
	public abstract void set_SubType(ELobbyAssistDataType value);

	//  Slot: 4
	public abstract bool get_NeedHideLine();

	//  Slot: 5
	public abstract void set_NeedHideLine(bool value);

	//  Slot: 6
	public abstract bool get_HasRead();

	//  Slot: 7
	public abstract void set_HasRead(bool value);

	//  Slot: 8
	public abstract bool CheckCanAddToList();

	//  Slot: 9
	public abstract bool CheckAssistStateIsFit(bool checkNewMessage);

	//  Slot: 10
	public abstract void AddDataToViewList(uint index, List<IGameAssistItemData> list);
}
