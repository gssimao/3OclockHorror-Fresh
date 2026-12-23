using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="transferState", menuName = "FSM/States/Transfer", order = 4)] //make object creatable
public class transferState : abstractFSMState
{
    /**
    * Transfer State
    * 
    * In this state, the Blind Creep will attempt to transfer rooms. 
    * First, she will look at the player's room, finding it in her list if it's there.
    * Then she will form a list of nearby rooms, assuming at least one is adjacent. If so, she will teleport there.
    * If she finds nothing, her timers will reset and she will stay in her current room.
    * In either case, she will resume idling. 
    **/
    List<room> Rooms = new List<room>();
    room ChosenRoom;

    public override void OnEnable() //Ovveride on enable, set state to idle
    {
        base.OnEnable();
        StateType = FSMStateType.TRANSFER;
    }
    public override bool enterState() //Enter state, once entered set duration to 0
    {
        enteredState = base.enterState();

        executor.changeRoomList();

        ChooseRoom();
        
        return enteredState;
    }

    public override void updateState() //Update state, check if we have been going too long at this point?
    {
        connectedPatrolPoint entrance = ChosenRoom != null ? ChosenRoom.getEntrancePoint() : null;
        if (enteredState && ChosenRoom != null && entrance != null)
        {
            Debug.Log("Room chosen. Room: " + ChosenRoom.name);
            //Enter new chosen room.
            executor.transform.position = entrance.gameObject.transform.position;
            executor.curPoint = entrance;
            executor.pTime = 0f;
            executor.myRoom = ChosenRoom;
            fsm.enterState(FSMStateType.IDLE);
        }
        else
        {
            //Stay in current room, reset.
            Debug.Log("Room not selected. Resetting.");
            fsm.enterState(FSMStateType.IDLE);
            executor.pTime = 0f;
        }
    }

    public override bool exitState() //Exit the state
    {
        base.exitState();
        return true;
    }

    public void ChooseRoom()
    {
        if (Rooms == null)
            Rooms = new List<room>();
        Rooms.Clear();
        ChosenRoom = null;

        if (executor == null || executor.rooms == null || executor.rooms.rows == null || player == null)
        {
            Debug.Log("Player not found, staying in room.");
            return;
        }

        int pRow = 0;
        int pCol = 0;
        bool pfound = false;

        for (int i = 0; i < executor.rooms.rows.Length; i++)
        { 
            if (executor.rooms.rows[i].row == null)
                continue;
            for (int j = 0; j < executor.rooms.rows[i].row.Length; j++)
            {
                if (executor.rooms.rows[i].row[j] == player.myRoom)
                {
                    pRow = i;
                    pCol = j;
                    pfound = true;

                    Debug.Log("Row: " + pRow.ToString() + " Col: " + pCol.ToString() + " - Room Name: " + executor.rooms.rows[i].row[j].getName());
                }
            }
        }

        if (!pfound)
        {
            Debug.Log("Player not found, staying in room.");
            return;
        }

        TryAddNeighbor(pRow - 1, pCol);
        TryAddNeighbor(pRow + 1, pCol);
        TryAddNeighbor(pRow, pCol - 1);
        TryAddNeighbor(pRow, pCol + 1);

        List<room> candidates = new List<room>();
        foreach (room neighbor in Rooms)
        {
            if (neighbor != null && neighbor != player.myRoom && neighbor != executor.myRoom)
                candidates.Add(neighbor);
            if (neighbor != null)
                Debug.Log("Room Name: " + neighbor.getName());
        }

        if (candidates.Count == 0)
        {
            Debug.Log("No room chosen. Resetting.");
            ChosenRoom = null;
            return;
        }

        ChosenRoom = candidates[Random.Range(0, candidates.Count)];
    }

    void TryAddNeighbor(int row, int col)
    {
        if (row < 0 || row >= executor.rooms.rows.Length)
            return;
        if (executor.rooms.rows[row].row == null)
            return;
        if (col < 0 || col >= executor.rooms.rows[row].row.Length)
            return;
        room neighbor = executor.rooms.rows[row].row[col];
        if (neighbor != null)
            Rooms.Add(neighbor);
    }
}
