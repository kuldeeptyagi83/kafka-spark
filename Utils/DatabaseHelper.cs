using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using MTIDriverAppTestAutomation.Utils;

public static class DatabaseHelper
{
    // ✅ Get all active Standard Conditions
    public static List<Condition> GetActiveConditions(string connStr)
    {
        int actualFleetId = ConfigManager.Instance.GetIntProperty("Setup.fleetID");
        
        string query = $@"
            SELECT top(1)
                Conditions.ConditionID,
                Conditions.Alias,
                Conditions.Name
            FROM tblFleetCondition
            LEFT OUTER JOIN Conditions
                ON tblFleetCondition.ConditionID = Conditions.ConditionID
            WHERE
                (FleetID = {actualFleetId})
                AND (Conditions.Disabled = 0)
                AND (Conditions.ConditionType NOT IN (1,4))
        ";

        return FetchConditions(connStr, query, "Standard Conditions");
    }

    // ✅ Get all active Extended Conditions
    public static List<Condition> GetActiveExtendedConditions(string connStr)
    {
        int actualFleetId = ConfigManager.Instance.GetIntProperty("Setup.fleetID");
        
        string query = $@"
            SELECT top(1)
                ExtendedConditions.ConditionID,
                ExtendedConditions.Alias,
                ExtendedConditions.Name
            FROM ExtendedConditions
            RIGHT OUTER JOIN tblFleetCondition
                ON ExtendedConditions.ConditionID = tblFleetCondition.ConditionID
            WHERE
                (FleetID = {actualFleetId})
                AND (ExtendedConditions.Disabled = 0)
                AND (ExtendedConditions.ConditionType NOT IN (1,4))
        ";

        return FetchConditions(connStr, query, "Extended Conditions");
    }

    // ✅ Shared fetch method
    private static List<Condition> FetchConditions(string connStr, string query, string label)
    {
        var conditions = new List<Condition>();

        using (var conn = new SqlConnection(connStr))
        using (var cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var condition = new Condition
                    {
                        ID = reader.GetInt32(0),
                        Alias = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Name = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
                    };

                    conditions.Add(condition);
                }
            }
        }

        return conditions;
    }
}

public class Condition
{
    public int ID { get; set; }
    public string Alias { get; set; }
    public string Name { get; set; }
}