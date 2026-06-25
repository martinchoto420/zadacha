using System;
using System.Collections.Generic;
using System.Linq;

class Raft
{
    static void Main()
    {
        
        string[] firstLine = Console.ReadLine().Split(' ');

        int N = int.Parse(firstLine[0]);
        int K = int.Parse(firstLine[1]);

        string[] secondLine = Console.ReadLine().Split(' ');
        int[] weights = new int[N];
        
        long sumWeights = 0;
        int maxWeight = 0;

        for (int i = 0; i < N; i++)
        {
            weights[i] = int.Parse(secondLine[i]);
            sumWeights += weights[i];
            if (weights[i] > maxWeight)
            {
                maxWeight = weights[i];
            }
        }
        Array.Sort(weights);
        Array.Reverse(weights);


        long low = maxWeight;
        long high = sumWeights;
        long ans = high;

        while (low <= high)
        {
            long mid = low + (high - low) / 2;

            if (CanTransport(mid, N, K, weights))
            {
                ans = mid;   
                high = mid - 1;   
            }
            else
            {
                low = mid + 1;
            }
        }

        Console.WriteLine(ans);
    }

    static bool CanTransport(long C, int N, int K, int[] weights)
    {
        bool[] visited = new bool[N];
        int totalTransported = 0;

        for (int i = 0; i < K; i++)
        {
            long currentCapacity = C;

            for (int j = 0; j < N; j++)
            {
                if (!visited[j] && weights[j] <= currentCapacity)
                {
                    visited[j] = true;
                    currentCapacity -= weights[j];
                    totalTransported++;
                }
            }
            if (totalTransported == N)
            {
                return true;
            }
        }

        return totalTransported == N;
    }
}