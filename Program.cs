//*****************************************************************************
//** 3620. Network Recovery Pathways                                leetcode **
//*****************************************************************************

int findMaxPathScore(int** edges, int edgesSize, int* edgesColSize, bool* online, int onlineSize, long long k)
{
    int n = onlineSize;
    int i;
    int maxCost = 0;

    int* head = (int*)malloc(sizeof(int) * n);
    int* to = (int*)malloc(sizeof(int) * edgesSize);
    int* next = (int*)malloc(sizeof(int) * edgesSize);
    int* cost = (int*)malloc(sizeof(int) * edgesSize);
    int* indeg = (int*)calloc(n, sizeof(int));
    int* topo = (int*)malloc(sizeof(int) * n);
    int* queue = (int*)malloc(sizeof(int) * n);

    for (i = 0; i < n; i++)
    {
        head[i] = -1;
    }

    for (i = 0; i < edgesSize; i++)
    {
        int u = edges[i][0];
        int v = edges[i][1];
        int c = edges[i][2];

        to[i] = v;
        cost[i] = c;
        next[i] = head[u];
        head[u] = i;

        indeg[v]++;

        if (c > maxCost)
        {
            maxCost = c;
        }
    }

    int front = 0;
    int back = 0;
    int topoSize = 0;

    for (i = 0; i < n; i++)
    {
        if (indeg[i] == 0)
        {
            queue[back++] = i;
        }
    }

    while (front < back)
    {
        int u = queue[front++];
        topo[topoSize++] = u;

        for (i = head[u]; i != -1; i = next[i])
        {
            int v = to[i];

            indeg[v]--;

            if (indeg[v] == 0)
            {
                queue[back++] = v;
            }
        }
    }

    long long* dist = (long long*)malloc(sizeof(long long) * n);

    int left = 0;
    int right = maxCost;
    int retVal = -1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        int ok = 0;

        for (i = 0; i < n; i++)
        {
            dist[i] = LLONG_MAX / 4;
        }

        dist[0] = 0;

        for (i = 0; i < topoSize; i++)
        {
            int u = topo[i];

            if (dist[u] > k || !online[u])
            {
                continue;
            }

            for (int e = head[u]; e != -1; e = next[e])
            {
                int v = to[e];

                if (!online[v])
                {
                    continue;
                }

                if (cost[e] < mid)
                {
                    continue;
                }

                if (dist[u] + cost[e] < dist[v])
                {
                    dist[v] = dist[u] + cost[e];
                }
            }
        }

        if (dist[n - 1] <= k)
        {
            ok = 1;
        }

        if (ok)
        {
            retVal = mid;
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }

    free(head);
    free(to);
    free(next);
    free(cost);
    free(indeg);
    free(topo);
    free(queue);
    free(dist);

    return retVal;
}