using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Map
{
	private static int errFunc_;

	private static int errLine_;

	private AppData apdat_;

	private Canvas canvas_;

	public const int STEP_X = 20;

	public const int STEP_Y = 10;

	public const int SIZE_W = 40;

	public const int SIZE_H = 19;

	public int viewX_;

	public int viewY_;

	public int viewW_;

	public int viewH_;

	public MapChip[][] mapchips_;

	public int[] modelTable_;

	public Vector buildings_;

	public Vector passageBuildings_;

	public Vector doorBuildings_;

	public bool loading_;

	public bool update_;

	public bool setup_;

	public const int C3TYPE_DEFAULT = 0;

	public const int C3TYPE_FORCE = 1;

	public const int C3TYPE_TERRITORY = 2;

	public const int C3TYPE_SKY = 3;

	public int c3Type_;

	public int c3xi_;

	public int c3yi_;

	public bool c3PriorityIndoor_;

	public static readonly int[][] MERGE_TABLE;

	public const int ONE_STEP_COST = 10;

	public static readonly int NORMAL_ONE_STEP_TIME;

	public int[][] appearPoints_;

	public static readonly int[][] SIDEWALK_DIRECT;

	public Vector exitOutsides_;

	public Vector exitInsides_;

	public int lotLeft_;

	public int lotTop_;

	public int lotRight_;

	public int lotBottom_;

	public int[] combinations_;

	public int enlargeCount_;

	private Vector _doors;

	public const int M_OFFX = 2;

	public const int M_OFFY = 2;

	public const int M_WIDTH_COUNT = 8;

	public const int M_HEIGHT_COUNT = 8;

	public const int E_HEIGHT_COUNT = 8;

	public static readonly int[][][] MAP_INFO;

	public static readonly int[][] MAP_GROUP;

	public static readonly int[][][] MAP_ENLARGE_POS;

	public static readonly int[][][] MAP_ENLARGE_INFO;

	private static Vector _deserializeDoors;

	public Room _room;

	private int[][][] routeMap_;

	private int[][] routeQueue_;

	private int routeQueueIndex_;

	private int routeQueueSize_;

	private int[] getStructRect_tmp;

	public Map(bool boot)
	{
	}

	public void Init(int left, int top, int width, int height)
	{
	}

	private void SetupExitObjects(int left, int top, int width, int height, bool loadgame)
	{
	}

	public void Setup()
	{
	}

	public void Setup(bool loadgame)
	{
	}

	public void UpdateAroundCombination()
	{
	}

	public void UpdateAroundCombination(Room room)
	{
	}

	public void UpdateEntranceLink(bool delay)
	{
	}

	public void UpdateEntranceLinkFlush()
	{
	}

	public int[] LoadMap(string source, int posX, int posY)
	{
		return null;
	}

	public void UpdateViewRange()
	{
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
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

	public void UpdateModelTable()
	{
	}

	public MapChip Build(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip Build(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public MapChip BuildWallDeco(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip BuildWallDeco(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public MapChip BuildMat(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public MapChip SetFloor(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip SetFloor(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public MapChip SetWallLeft(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip SetWallLeft(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public MapChip SetWallUp(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip SetWallUp(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public int GetMergeFrame(int xi, int yi)
	{
		return 0;
	}

	public int GetMergeFloorFrame(int xi, int yi)
	{
		return 0;
	}

	public void Destruct(MapChip chip)
	{
	}

	public void DestructWallDeco(MapChip chip)
	{
	}

	public void DestructMat(MapChip chip)
	{
	}

	public void DestructWall(MapChip chip, int dir)
	{
	}

	public int[][][] GetRouteMapDFS(int xi, int yi, bool lotOnly)
	{
		return null;
	}

	public int[][][] GetRouteMapDFS(int xi, int yi, int max, int[][][] nodeMap, bool lotOnly)
	{
		return null;
	}

	public int[][][] GetRouteMap(int xi, int yi, int lotLeft, int lotTop, int lotRight, int lotBottom, int priorityDir)
	{
		return null;
	}

	public int[][][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int lotLeft, int lotTop, int lotRight, int lotBottom)
	{
		return null;
	}

	public int[][][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int lotLeft, int lotTop, int lotRight, int lotBottom, bool force)
	{
		return null;
	}

	public int[][][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int lotLeft, int lotTop, int lotRight, int lotBottom, int priorityDir)
	{
		return null;
	}

	public int[][][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int lotLeft, int lotTop, int lotRight, int lotBottom, int priorityDir, bool force)
	{
		return null;
	}

	public void SetCheckRoom(Room room)
	{
	}

	private int[][][] _getRouteMap(int xi1, int yi1, int xi2, int yi2, int lotLeft, int lotTop, int lotRight, int lotBottom, int priorityDir)
	{
		return null;
	}

	public bool CheckLot(int xi, int yi)
	{
		return false;
	}

	public bool CheckDataRange(int xi, int yi)
	{
		return false;
	}

	public MapChip GetMapChip(float x, float y)
	{
		return null;
	}

	public void PurchaseLot()
	{
	}

	public int[] GetStructRect(int xi, int yi)
	{
		return null;
	}

	public Building[] GetStructMapChips(uint flag, int xi, int yi)
	{
		return null;
	}

	public Building[] GetStructTypeMapChips(int type, int xi, int yi)
	{
		return null;
	}

	public Building GetStructBuilding(int xi, int yi)
	{
		return null;
	}

	public Building GetWallDecoStructBuilding(int xi, int yi)
	{
		return null;
	}

	public void ResetSideWalk()
	{
	}

	public void UpdateLot(int left, int top, int right, int bottom)
	{
	}

	public void Enlarge(MapGroupData data)
	{
	}

	public Building GetDoor(int xi, int yi, int modelId, int frame)
	{
		return null;
	}
}
