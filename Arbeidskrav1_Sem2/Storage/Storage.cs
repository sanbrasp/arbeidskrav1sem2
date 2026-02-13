using System.Text.Json;
using Arbeidskrav1_Sem2.LibraryAndMedia;
using Arbeidskrav1_Sem2.Users;

namespace Arbeidskrav1_Sem2.Storage;

/// <summary>
/// Handles file I/O data saving and loading
/// (Users, Media, Loans) to JSON files inside Data directory.
/// </summary>
public static class Storage
{
    private static readonly string ProjectRoot =
        Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
    private static readonly string DataFolder = Path.Combine(ProjectRoot, "Data");
    private static readonly string _usersFile = Path.Combine(DataFolder, "users.json");
    private static readonly string _mediaFile = Path.Combine(DataFolder, "media.json");
    private static readonly string _loansFile = Path.Combine(DataFolder, "loans.json");

    /// <summary>
    /// Ensures that Data directory exists
    /// or will be created if not exist
    /// </summary>
    private static void EnsureDataFolder()
    {
        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);
    }
    
    // Saving methods

    /// <summary>
    /// Saves all registered users to users.json file
    /// </summary>
    /// <param name="users">List of users to serialize</param>
    public static void SaveUsers(IReadOnlyList<User> users)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            users,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_usersFile, json);
    }

    /// <summary>
    /// Saves all registered media to media.json file
    /// </summary>
    /// <param name="media">List of media to serialize</param>
    public static void SaveMedia(IReadOnlyList<Media> media)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            media, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_mediaFile, json);
    }
    
    /// <summary>
    /// Save all registered loans to loans.json file
    /// </summary>
    /// <param name="loans">List of loan records to serialize</param>
    public static void SaveLoans(IReadOnlyList<Loan> loans)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            loans, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_loansFile, json);
    }
    
    
    //=====================
    // Loading methods
    //=====================

    /// <summary>
    /// Load UserFile
    /// </summary>
    /// <returns></returns>
    public static List<User> LoadUsers()
    {
        if (!File.Exists(_usersFile))
            return new List<User>();
        
        string json = File.ReadAllText(_usersFile);
        
        return JsonSerializer.Deserialize<List<User>>(json) 
            ?? new List<User>();
    }

    /// <summary>
    /// Load MediaFile
    /// </summary>
    /// <returns></returns>
    public static List<Media> LoadMedia()
    {
        if (!File.Exists(_mediaFile))
            return new List<Media>();
        
        string json = File.ReadAllText(_mediaFile);
        
        return JsonSerializer.Deserialize<List<Media>>(json)
            ?? new List<Media>();
    }

    /// <summary>
    /// Load LoanFile
    /// </summary>
    /// <returns></returns>
    public static List<Loan> LoadLoans()
    {
        if (!File.Exists(_loansFile))
            return new List<Loan>();
        
        string json = File.ReadAllText(_loansFile);
        return JsonSerializer.Deserialize<List<Loan>>(json)
            ?? new List<Loan>();
    }
}