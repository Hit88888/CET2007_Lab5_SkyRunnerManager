using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Copies results.json into the "backups" folder, and restores it from a backup.
/// </summary>
public class BackupService
{
    private string dataFile;
    private string backupFolder;

    public BackupService(string dataFile, string backupFolder)
    {
        this.dataFile = dataFile;
        this.backupFolder = backupFolder;
    }

    // ------------------------------------------------------------ Task 5
    /// <summary>
    /// Copies the data file into the backup folder with the date and time in its name.
    /// Returns the backup's path.
    /// </summary>
    public string CreateBackup()
    {
        Directory.CreateDirectory(backupFolder);
        string name = "results_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
        string path = Path.Combine(backupFolder, name);
        File.Copy(dataFile, path);
        Logger.GetInstance().Log("Created backup " + path);
        return path;
    }

    public bool Restore(string backupPath)
    {
        try
        {
            string json = File.ReadAllText(backupPath);
            List<Player> check = JsonSerializer.Deserialize<List<Player>>(json);
            if (check == null)
                return false;
        }
        catch (JsonException ex)
        {
            Logger.GetInstance().Log("Backup refused (invalid JSON): " + ex.Message);
            return false;
        }

        File.Copy(backupPath, dataFile, true);
        Logger.GetInstance().Log("Restored from " + backupPath);
        return true;
    }

    /// <summary>
    /// Replaces the data file with a backup, but only if the backup holds valid player JSON.
    /// Returns false (and changes nothing) if it does not.
    /// </summary>
    public bool Restore(string backupPath)
    {
        return false;   // TODO (Task 5)
    }

    // ------------------------------------------------------------ Given
    /// <summary>All backups, newest first.</summary>
    public List<string> ListBackups()
    {
        if (!Directory.Exists(backupFolder))
            return new List<string>();
        string[] files = Directory.GetFiles(backupFolder, "results_*.json");
        Array.Sort(files);
        Array.Reverse(files);
        return new List<string>(files);
    }
}
