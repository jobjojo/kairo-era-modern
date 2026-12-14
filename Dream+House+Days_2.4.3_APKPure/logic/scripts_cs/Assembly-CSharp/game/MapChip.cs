using data;
using java.io;
using kairo.unity.util;
using main;

namespace game;

public class MapChip
{
	private static AppData apdat_;

	private short[][] underStack_;

	public int xi_;

	public int yi_;

	public int drawX_;

	public int drawY_;

	private int height_;

	public ModelObject modelObj_;

	public ModelObject wallModelObj_;

	public ModelObject matModelObj_;

	public ModelObject leftDoorObj_;

	public ModelObject upDoorObj_;

	public int obstacleDir_;

	public const int OBSTACLE_UP = 1;

	public const int OBSTACLE_RIGHT = 2;

	public const int OBSTACLE_DOWN = 4;

	public const int OBSTACLE_LEFT = 8;

	public const int OBSTACLE_ALL = 15;

	public const int OBSTACLE_NONE = 0;

	public Room room_;

	public Room.Block block_;

	public const int WS_DIR = 0;

	public const int WS_ID = 1;

	public const int WS_FRAME = 2;

	public const int WS_DOOR_SEB = 3;

	public const int WS_DOOR_STATE = 4;

	public const int WS_END = 5;

	public const int WS_DOOR_STATE_CLOSE = -1;

	public const int WS_DOOR_STATE_OPEN = 1;

	public int[] wallUp_;

	public int[] wallLeft_;

	public int roomInfoFlag_;

	public const int ROOMINFO_FLAG_TOP = 1;

	public const int ROOMINFO_FLAG_RIGHT = 2;

	public const int ROOMINFO_FLAG_BOTTOM = 4;

	public const int ROOMINFO_FLAG_LEFT = 8;

	public const int ROOMINFO_FLAG_INDOOR_TOP = 16;

	public const int ROOMINFO_FLAG_INDOOR_RIGHT = 32;

	public const int ROOMINFO_FLAG_INDOOR_BOTTOM = 64;

	public const int ROOMINFO_FLAG_INDOOR_LEFT = 128;

	public const int ROOMINFO_FLAG_CONNECT_ENTRANCE = 256;

	public const int ROOMINFO_FLAG_INDOOR = 512;

	public const int ROOMINFO_FLAG_PASSAGE = 1024;

	public const int ROOMINFO_FLAG_CENTER = 2048;

	public const int POS_UP = 0;

	public const int POS_RIGHT = 1;

	public const int POS_DOWN = 2;

	public const int POS_LEFT = 3;

	public const int POS_CENTER = 4;

	public static readonly int[][] POS;

	public static readonly int[] TALK_POS_LEFT;

	public static readonly int[] TALK_POS_RIGHT;

	private FastVector deserializeBuildings_;

	private const int DESERIALISE_MODEL_BUILDING = 0;

	private const int DESERIALISE_MODEL_SBUILDING = 1;

	private const int DESERIALISE_WALL_BUILDING = 2;

	private const int DESERIALISE_WALL_SBUILDING = 3;

	private const int DESERIALISE_MAT_BUILDING = 4;

	private const int DESERIALISE_MAT_SBUILDING = 5;

	private const int DESERIALISE_UPDOOR_BUILDING = 6;

	private const int DESERIALISE_UPDOOR_SBUILDING = 7;

	private const int DESERIALISE_LEFTDOOR_BUILDING = 8;

	private const int DESERIALISE_LEFTDOOR_SBUILDING = 9;

	public int deserializeRoom_;

	public static readonly string[] POS_TEXT;

	public const int US_ID = 0;

	public const int US_FRAME = 1;

	public const int US_PARENT_ID = 2;

	public const int US_PARENT_XI = 3;

	public const int US_PARENT_YI = 4;

	private static int[] _tmpPosOffset;

	public MapChip()
	{
	}

	public MapChip(int xi, int yi)
	{
	}

	private void Init(int xi, int yi)
	{
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public ChipModel GetModel(bool building)
	{
		return null;
	}

	public int GetModelId()
	{
		return 0;
	}

	public int GetModelId(bool building)
	{
		return 0;
	}

	public void SetModelId(int id)
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public ChipModel GetWallDecoModel()
	{
		return null;
	}

	public ChipModel GetWallDecoModel(bool building)
	{
		return null;
	}

	public int GetWallDecoModelId()
	{
		return 0;
	}

	public int GetWallDecoModelId(bool building)
	{
		return 0;
	}

	public void SetWallDecoModelId(int id)
	{
	}

	public void SetWallDecoModelId(int id, int frame)
	{
	}

	public int GetWallDecoFrame()
	{
		return 0;
	}

	public int GetWallDecoFrame(bool building)
	{
		return 0;
	}

	public void SetWallDecoFrame(int frame)
	{
	}

	public Building GetWallDecoBuilding()
	{
		return null;
	}

	public Building GetWallDecoBuilding(bool var_struct)
	{
		return null;
	}

	public Building GetWallDecoStructBuilding()
	{
		return null;
	}

	public void SetWallDecoBuilding(Building building)
	{
	}

	public ChipModel GetMatModel()
	{
		return null;
	}

	public ChipModel GetMatModel(bool building)
	{
		return null;
	}

	public int GetMatModelId()
	{
		return 0;
	}

	public int GetMatModelId(bool building)
	{
		return 0;
	}

	public void SetMatModelId(int id)
	{
	}

	public void SetMatModelId(int id, int frame)
	{
	}

	public int GetMatFrame()
	{
		return 0;
	}

	public int GetMatFrame(bool building)
	{
		return 0;
	}

	public void SetMatFrame(int frame)
	{
	}

	public Building GetMatBuilding()
	{
		return null;
	}

	public Building GetMatBuilding(bool var_struct)
	{
		return null;
	}

	public Building GetMatStructBuilding()
	{
		return null;
	}

	public void SetMatBuilding(Building building)
	{
	}

	public ChipModel GetFloorModel()
	{
		return null;
	}

	public ChipModel GetFloorModel(bool structure)
	{
		return null;
	}

	public int GetFloorModelId()
	{
		return 0;
	}

	public int GetFloorModelId(bool structure)
	{
		return 0;
	}

	public int GetFloorModelFrame()
	{
		return 0;
	}

	public int GetFloorModelFrame(bool structure)
	{
		return 0;
	}

	public void SetFloorModelId(int id, int frame)
	{
	}

	public void SetFloorModelId(int id, int frame, bool structure)
	{
	}

	public ChipModel GetWallModel(int dir)
	{
		return null;
	}

	public ChipModel GetWallUpModel()
	{
		return null;
	}

	public ChipModel GetWallLeftModel()
	{
		return null;
	}

	public int GetWallModelId(int dir)
	{
		return 0;
	}

	public int GetWallLeftModelId()
	{
		return 0;
	}

	public int GetWallUpModelId()
	{
		return 0;
	}

	public void SetWallModelId(int dir, int id)
	{
	}

	public void SetWallModelId(int dir, int id, int frame)
	{
	}

	public int GetWallFrame(int dir)
	{
		return 0;
	}

	public void SetDoorState(int dir, int state)
	{
	}

	public void SetDoor(int dir, int id)
	{
	}

	public void SetDoorUpModelId(int id)
	{
	}

	public void SetDoorUpModelId(int id, int frame)
	{
	}

	public void SetDoorLeftModelId(int id)
	{
	}

	public void SetDoorLeftModelId(int id, int frame)
	{
	}

	public bool ExistWall()
	{
		return false;
	}

	public bool ExistDoor()
	{
		return false;
	}

	public bool IsCorner()
	{
		return false;
	}

	public Building GetBuilding()
	{
		return null;
	}

	public Building GetBuilding(bool var_struct)
	{
		return null;
	}

	public void SetBuilding(Building building)
	{
	}

	public int GetFrame()
	{
		return 0;
	}

	public int GetFrame(bool building)
	{
		return 0;
	}

	public void SetFrame(int frame)
	{
	}

	public int GetBuildFrame()
	{
		return 0;
	}

	public void BuildEnd()
	{
	}

	public void BuildEnd(bool skip)
	{
	}

	public void BuildWallDecoEnd()
	{
	}

	public void BuildWallDecoEnd(bool skip)
	{
	}

	public void BuildMatEnd()
	{
	}

	public void BuildMatEnd(bool skip)
	{
	}

	public void SetFloorEnd(bool skip)
	{
	}

	public void SetWallEnd(bool skip)
	{
	}

	public void DestructEnd()
	{
	}

	public void DestructEnd(bool dust)
	{
	}

	public void DestructWallDecoEnd()
	{
	}

	public void DestructWallDecoEnd(bool dust)
	{
	}

	public void DestructMatEnd()
	{
	}

	public void DestructMatEnd(bool dust)
	{
	}

	public void DestructWallEnd(int dir, bool dust)
	{
	}

	public void MergeAround()
	{
	}

	public void MergeFloorAround()
	{
	}

	public void MergeFloorWall(ChipModel model)
	{
	}

	public int GetUpkeep()
	{
		return 0;
	}

	public int GetDestructCost()
	{
		return 0;
	}

	public bool Check(uint flag)
	{
		return false;
	}

	public bool IsConstructing()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void DeserializeFinal()
	{
	}

	public int[] GetCenter()
	{
		return null;
	}

	public int[] GetCenter(int ofsX, int ofsY)
	{
		return null;
	}

	public string GetModelAndBuildingName()
	{
		return null;
	}

	public string GetBuildingName()
	{
		return null;
	}

	public Building GetStructBuilding()
	{
		return null;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void InsertUnderStack(int model, int frame, int parentId, int parentXi, int parentYi, int index)
	{
	}

	public bool CheckEqualUnderStack(int model)
	{
		return false;
	}

	public void AddUnderStack(int model, int frame, int parentId, int parentXi, int parentYi)
	{
	}

	public void RemoveUnderStack(int index)
	{
	}

	public int GetUnderStackSize()
	{
		return 0;
	}

	public short[] GetUnderStack(int index)
	{
		return null;
	}

	public void ClearUnderStack()
	{
	}

	public ChipModel GetUnderStackTopModel()
	{
		return null;
	}

	public short[] GetUnderStackTop()
	{
		return null;
	}

	public void UpdateObstacleDir()
	{
	}

	public void UpdateObstacleDirW()
	{
	}

	public void UpdateHeight()
	{
	}

	public int GetChipType()
	{
		return 0;
	}

	public int GetBrain()
	{
		return 0;
	}

	public int GetBrain(bool bonus)
	{
		return 0;
	}

	public int GetTaste()
	{
		return 0;
	}

	public int GetTaste(bool bonus)
	{
		return 0;
	}

	public int GetMotion()
	{
		return 0;
	}

	public int GetMotion(bool bonus)
	{
		return 0;
	}

	public int GetPopular()
	{
		return 0;
	}

	public int GetPopular(bool bonus)
	{
		return 0;
	}

	public int GetRent()
	{
		return 0;
	}

	public int GetRent(bool bonus)
	{
		return 0;
	}

	public int GetBonusRent()
	{
		return 0;
	}

	public int GetComfortable()
	{
		return 0;
	}

	public int GetComfortable(bool bonus)
	{
		return 0;
	}

	public int GetBonusComfortable()
	{
		return 0;
	}

	public bool CheckRoomInfoFlag(int flag)
	{
		return false;
	}

	public int[] GetStructurePosition(ChipModel model)
	{
		return null;
	}

	public int GetDoorLeftModelId()
	{
		return 0;
	}

	public int GetDoorLeftModelId(bool building)
	{
		return 0;
	}

	public ChipModel GetDoorLeftModel()
	{
		return null;
	}

	public ChipModel GetDoorLeftModel(bool building)
	{
		return null;
	}

	public int GetDoorUpModelId()
	{
		return 0;
	}

	public int GetDoorUpModelId(bool building)
	{
		return 0;
	}

	public ChipModel GetDoorUpModel()
	{
		return null;
	}

	public ChipModel GetDoorUpModel(bool building)
	{
		return null;
	}
}
