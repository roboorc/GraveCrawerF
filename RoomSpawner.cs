using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSpawner : MonoBehaviour {
    public Vector2 pathfindPosition;
    public enum RoomStat { unused, mazestart, mazeend, starter, tunnler, ender };
    public bool finished;
    public RoomStat myRoomStat = RoomStat.unused;
    public int roomID;
    public int doorCount = 0;
    public GameObject[] wall;
    public GameObject FogOfWar;
    public int[] spawnWalltype;
    public int[] connectRoom;
    private MapSpawner mapSpawner;
    private MapTemplate MapTemplate;
    private DoorInfo doorInfo;
    private Transform player;
    private PlayerControll playerControll;
    private Transform startPoint;
    private Enemymovement[] enemyInRoom;
    public int preRoomID;
    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerControll = player.GetComponent<PlayerControll>();
        playerControll.installRoomID(this, roomID);
        for (int i = 0; i < connectRoom.Length; i++)
        {
            spawnWalltype[i] = -1;
            connectRoom[i] = -1;
        }
        MapTemplate = GameObject.FindGameObjectWithTag("MapTemplate").GetComponent<MapTemplate>();
        mapSpawner = GameObject.FindGameObjectWithTag("MapSpawner").GetComponent<MapSpawner>();
        mapSpawner.InstallMap(roomID, this);
    }
    public void SetNearRoom(int wallId, int roomId)
    {
        connectRoom[wallId] = roomId;
    }
    public void SealRoomConnection(int roomId, int wallType)
    {
        for(int i = 0; i < connectRoom.Length; i++)
        {
            if(wallType == 6 && connectRoom[i] != roomId && spawnWalltype[i] == -1)
            {
                spawnWalltype[i] = 2;
            }
            else if(connectRoom[i] == roomId)
            {
                spawnWalltype[i] = wallType;
            }
        }
    }
    public void SpawnRoom()
    {
        if (myRoomStat == RoomStat.unused)
        {
            Instantiate(MapTemplate.Room_NONE[Random.Range(0, MapTemplate.Room_NONE.Length)], transform.position, transform.rotation, transform);
        }
        else if(spawnWalltype[0] >= 3)//w open
        {
            if(spawnWalltype[1] >= 3)//d
            {
                if (spawnWalltype[2] >= 3)//s
                {
                    if (spawnWalltype[3] >= 3)//wdsa insure
                    {
                        Transform room = Instantiate(MapTemplate.Room_WDSA[Random.Range(0, MapTemplate.Room_WDSA.Length)], transform.position, transform.rotation, transform);
                        doorInfo = room.GetComponent<DoorInfo>();
                    }
                    else//wds insure
                    {
                        Transform room = Instantiate(MapTemplate.Room_WDS[Random.Range(0, MapTemplate.Room_WDS.Length)], transform.position, transform.rotation, transform);
                        doorInfo = room.GetComponent<DoorInfo>();
                    }
                }
                else if(spawnWalltype[3] >= 3)//wda insure
                {
                    Transform room = Instantiate(MapTemplate.Room_WDA[Random.Range(0, MapTemplate.Room_WDA.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
                else//wd insure
                {
                    Transform room = Instantiate(MapTemplate.Room_WD[Random.Range(0, MapTemplate.Room_WD.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
            }
            else if (spawnWalltype[2] >= 3)//ws
            {
                if (spawnWalltype[3] >= 3)//wsa insure
                {
                    Transform room = Instantiate(MapTemplate.Room_WSA[Random.Range(0, MapTemplate.Room_WSA.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
                else//ws insure
                {
                    Transform room = Instantiate(MapTemplate.Room_WS[Random.Range(0, MapTemplate.Room_WS.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
            }
            else if (spawnWalltype[3] >= 3)//wa insure
            {
                Transform room = Instantiate(MapTemplate.Room_WA[Random.Range(0, MapTemplate.Room_WA.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
            else//w insure
            {
                Transform room = Instantiate(MapTemplate.Room_W[Random.Range(0, MapTemplate.Room_W.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
        }
        else if (spawnWalltype[1] >= 3)//d
        {
            if (spawnWalltype[2] >= 3)//ds
            {
                if (spawnWalltype[3] >= 3)//dsa insure
                {
                    Transform room = Instantiate(MapTemplate.Room_DSA[Random.Range(0, MapTemplate.Room_DSA.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
                else//ds insure
                {
                    Transform room = Instantiate(MapTemplate.Room_DS[Random.Range(0, MapTemplate.Room_DS.Length)], transform.position, transform.rotation, transform);
                    doorInfo = room.GetComponent<DoorInfo>();
                }
            }
            else if (spawnWalltype[3] >= 3)//da insure
            {
                Transform room = Instantiate(MapTemplate.Room_DA[Random.Range(0, MapTemplate.Room_DA.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
            else//d insure
            {
                Transform room = Instantiate(MapTemplate.Room_D[Random.Range(0, MapTemplate.Room_D.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
        }
        else if (spawnWalltype[2] >= 3)//s
        {
            if (spawnWalltype[3] >= 3)//sa insure
            {
                Transform room = Instantiate(MapTemplate.Room_SA[Random.Range(0, MapTemplate.Room_SA.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
            else//s insure
            {
                Transform room = Instantiate(MapTemplate.Room_S[Random.Range(0, MapTemplate.Room_S.Length)], transform.position, transform.rotation, transform);
                doorInfo = room.GetComponent<DoorInfo>();
            }
        }
        else//a
        {
            Transform room = Instantiate(MapTemplate.Room_A[Random.Range(0, MapTemplate.Room_A.Length)], transform.position, transform.rotation, transform);
            doorInfo = room.GetComponent<DoorInfo>();
        }
        for(int i = 0; i < connectRoom.Length; i++)
        {
            if(myRoomStat != RoomStat.unused)
            {
                WallAndDoor wallInfo;
                switch (spawnWalltype[i])
                {
                    case 1:
                        Instantiate(doorInfo.GetWall(i), wall[i].transform.position, wall[i].transform.rotation, transform);
                        break;
                    case 2:
                        //Unbreakablewall
                        Instantiate(doorInfo.GetUnWall(i), wall[i].transform.position, wall[i].transform.rotation, transform);
                        break;
                    case 3:
                        wallInfo = Instantiate(doorInfo.GetUnDoor(i), wall[i].transform.position, wall[i].transform.rotation, transform).GetComponent<WallAndDoor>();
                        wallInfo.WriteConnectRoom(roomID, connectRoom[i]);
                        doorCount++;
                        //Unbreakabledoor
                        break;
                    case 4:
                        wallInfo = Instantiate(doorInfo.GetDoor(i), wall[i].transform.position, wall[i].transform.rotation, transform).GetComponent<WallAndDoor>();
                        wallInfo.WriteConnectRoom(roomID, connectRoom[i]);
                        doorCount++;
                        //breakabledoor
                        break;
                    case 5:
                        //endDoor
                        wallInfo = Instantiate(doorInfo.GetUnLock(i), wall[i].transform.position, wall[i].transform.rotation, transform).GetComponent<WallAndDoor>();
                        wallInfo.WriteConnectRoom(roomID, connectRoom[i]);
                        doorCount++;
                        break;
                    case 6:
                        //lockDoor
                        wallInfo = Instantiate(doorInfo.GetLock(i), wall[i].transform.position, wall[i].transform.rotation, transform).GetComponent<WallAndDoor>();
                        wallInfo.WriteConnectRoom(roomID, connectRoom[i]);
                        doorCount++;
                        break;
                    case -1:
                        Instantiate(doorInfo.GetVoid(), wall[i].transform.position, wall[i].transform.rotation, transform);
                        break;
                    case 7:
                        //noSpawn, door
                        break;
                    case 0:
                        //noSpawn, wall
                        break;
                }
            }
        }
        if (myRoomStat != RoomStat.unused)
        {
            GameObject.FindGameObjectWithTag("MapPathFind").GetComponent<MapPathFind>().DoorCount(doorCount);
            doorInfo.RoomSetting(myRoomStat);
        }
        if (myRoomStat == RoomStat.mazestart)
        {
            startPoint = GameObject.FindGameObjectWithTag("StartPoint").transform;
            playerControll.SetRoomID(roomID);
            player.position = startPoint.position;
        }
        enemyInRoom = GetComponentsInChildren<Enemymovement>();
        foreach(Enemymovement enemy in enemyInRoom)
        {
            enemy.myroom = this;
        }
    }
    public void CallToArm()
    {
        foreach (Enemymovement enemy in enemyInRoom)
        {
            if(enemy != null)
            {
                enemy.isInBattle = true;
            }
        }
    }
    public void OpenFogOfWar()
    {
        Destroy(FogOfWar);
    }
    public List<int> CheckFogOfWar()
    {
        OpenFogOfWar();
        List<int> nearRoom = new List<int>();
        for (int i = 0; i < spawnWalltype.Length; i++)
        {
            if(spawnWalltype[i] >= 3)
            {
                nearRoom.Add(connectRoom[i]);
            }
            else
            {
                nearRoom.Add(-1);
            }
        }

        return nearRoom;
    }
}
