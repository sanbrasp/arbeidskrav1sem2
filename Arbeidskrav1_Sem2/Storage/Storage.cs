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
    private static string UsersFile = Path.Combine(DataFolder, "users.json");
    private static string MediaFile = Path.Combine(DataFolder, "media.json");
    private static string LoansFile = Path.Combine(DataFolder, "loans.json");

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
    /// Save data to UserFile
    /// </summary>
    /// <param name="users"></param>
    public static void SaveUsers(IReadOnlyList<User> users)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            users,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(UsersFile, json);
    }

    /// <summary>
    /// Save data to MediaFile
    /// </summary>
    /// <param name="media"></param>
    public static void SaveMedia(IReadOnlyList<Media> media)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            media, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(MediaFile, json);
    }
    
    /// <summary>
    /// Save data to LoansFile
    /// </summary>
    /// <param name="loans"></param>
    public static void SaveLoans(IReadOnlyList<Loan> loans)
    {
        EnsureDataFolder();
        
        var json = JsonSerializer.Serialize(
            loans, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(LoansFile, json);
    }
    
    // Loading methods

    /// <summary>
    /// Load UserFile
    /// </summary>
    /// <returns></returns>
    public static List<User> LoadUsers()
    {
        if (!File.Exists(UsersFile))
            return new List<User>();
        
        string json = File.ReadAllText(UsersFile);
        
        return JsonSerializer.Deserialize<List<User>>(json) 
            ?? new List<User>();
    }

    /// <summary>
    /// Load MediaFile
    /// </summary>
    /// <returns></returns>
    public static List<Media> LoadMedia()
    {
        if (!File.Exists(MediaFile))
            return new List<Media>();
        
        string json = File.ReadAllText(MediaFile);
        
        return JsonSerializer.Deserialize<List<Media>>(json)
            ?? new List<Media>();
    }

    /// <summary>
    /// Load LoanFile
    /// </summary>
    /// <returns></returns>
    public static List<Loan> LoadLoans()
    {
        if (!File.Exists(LoansFile))
            return new List<Loan>();
        
        string json = File.ReadAllText(LoansFile);
        return JsonSerializer.Deserialize<List<Loan>>(json)
            ?? new List<Loan>();
    }
}