using NUnit.Framework;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

public static class EnemyCsvReader
{
    public static List<EnemyStats> Read(string filePath)
    {
        List<EnemyStats> enemies = new List<EnemyStats>();
        using var reader = new StreamReader(filePath);

        reader.ReadLine(); // Skip the header line

        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();

            if (string.IsNullOrWhiteSpace(line))
            {
                continue; // Skip empty lines
            }

            string[] collums = line.Split(',');
            UnityEngine.Debug.LogWarning(line);
            UnityEngine.Debug.LogWarning("collums:" + collums.Length);
            string enemyName = collums[0].Trim();

            float health = float.Parse(collums[1].Trim(), CultureInfo.InvariantCulture);
            float speed = float.Parse(collums[2].Trim(), CultureInfo.InvariantCulture);
            float damage = float.Parse(collums[3].Trim(), CultureInfo.InvariantCulture);
            float attackDistance = float.Parse(collums[4].Trim(), CultureInfo.InvariantCulture);

            EnemyType enemyType = Enum.Parse<EnemyType>(collums[5]);

            EnemyStats enemyStats = new EnemyStats(enemyType, enemyName, health, speed, damage, attackDistance);
            enemies.Add(enemyStats);

        }

        return enemies;
    }

    

}



