using System.Collections.Generic;
using UnityEngine;


public static class CloudSpawner 
{
    public static List<Vector3> GenerateSpawnPoints(Vector3 origin, int amount, Vector3 areaSize, float minDistBetweenClouds)
    {
        var points = new List<Vector3>();
        int tries = 0;

        while (points.Count < amount && tries++ < amount * 20)
        {
            Vector3 p = origin + new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2),
                Random.Range(-areaSize.y / 2, areaSize.y / 2),
                Random.Range(-areaSize.z / 2, areaSize.z / 2));

            bool tooClose = false;
            foreach (var other in points)
            {
                if ((other - p).sqrMagnitude < minDistBetweenClouds * minDistBetweenClouds)
                { 
                    tooClose = true;
                    break; 
                }
            }

            if (tooClose) 
                continue;

            points.Add(p);
        }
        return points;
    }

    public static Vector3Int RandomCloudSize(Vector3Int minSize, Vector3Int maxSize)
    {
        var rng = new System.Random();
        var size = new Vector3Int(
            rng.Next(minSize.x, maxSize.x + 1),
            rng.Next(minSize.y, maxSize.y + 1),
            rng.Next(minSize.z, maxSize.z + 1)
        );

        return size;
    }

}


