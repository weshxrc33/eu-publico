// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IRoomParamsBase // TypeDefIndex: 23336
{

	// Properties
	public abstract JJPFICKGFLK ParamData { get; set; }
	public abstract Dictionary<string, string> LocDict { get; }

	// Methods

	//  Slot: 0
	public abstract JJPFICKGFLK get_ParamData();

	//  Slot: 1
	public abstract void set_ParamData(JJPFICKGFLK value);

	//  Slot: 2
	public abstract Dictionary<string, string> get_LocDict();

	//  Slot: 3
	public abstract void SetViewData(JJPFICKGFLK data, Dictionary<string, string> dict);

	//  Slot: 4
	public abstract void RefreshLocKey();

	//  Slot: 5
	public abstract void Close();

	//  Slot: 6
	public abstract string GetRoomParamsLoc(string key, string defaultText = "");
}
