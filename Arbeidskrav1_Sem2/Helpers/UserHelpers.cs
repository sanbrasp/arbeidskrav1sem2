// using Arbeidskrav1_Sem2.Users;
// using Arbeidskrav1_Sem2.LibraryAndMedia;
//
// namespace Arbeidskrav1_Sem2.Helpers;
//
// public class UserHelpers
// {
//     static void FindUserId()
//     {
//         var users = library.UserRegistry;
//         Console.WriteLine("== Available Users ==");
//         for (int i = 0; i < users.Count; i++)
//         {
//             Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
//         }
//         int choice = InputHelpers.ReadInt("== Choose user: ==\n") - 1;
//         User selectedUser = users[choice];
//         
//         string userId = selectedUser.UserID;
//     }
// }