using System.Collections.Generic;
using UnityEngine;

public class BountyBoard
{
    readonly List<BountyRequest> requests = new List<BountyRequest>();
    int idCounter = 0;

    public IReadOnlyList<BountyRequest> Requests => requests;

    public void PostRequest(BountyRequest req)
    {
        req.AssignBoardData(idCounter++);
        requests.Add(req);
    }

    public int GetLastSeenRequestIndex(int lastSeenId)
    {
        int index = -1;
        for(int i = requests.Count -1; i >= 0; i--)
        {
            if (requests[i].Id <= lastSeenId)
            {
                return index;
            }
            index = i;
        }
        return index;
    }

    public void RemoveRequest(BountyRequest request) => requests.Remove(request);
}
