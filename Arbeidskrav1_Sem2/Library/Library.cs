// using Arbeidskrav1_Sem2.User;
// using Arbeidskrav1_Sem2.Library;
//
// namespace Arbeidskrav1_Sem2.Library;
//
//
// public class Library
// {
//     protected List<Media> Media = new List<Media>();
//     protected List<User> Users = new List<User>();
//     protected List<LoanRecord> Loans = new List<LoanRecord>();
//
//     public void AddMedia(Media media, User user)
//     {
//         // Code logic
//     }
//
//     public void RegisterNewUser(User user)
//     {
//         // Code logic
//     }
//
//     public void BorrowMedia(string mediaid, string userid)
//     {
//         // check if user can borrow
//         // update status for book
//     }
//
//     public void ReturnMedia(string mediaid, string userid)
//     {
//         // mark media as returned
//         // update status for member's loan list
//     }
//
//     public void ShowAvailableMedia()
//     {
//         // Show all available (not loaned out) media in library
//     }
//
//     public void ShowMyLoans(string userid)
//     {
//         // Show user's active loans with return date
//     }
//     
//     // error handling => borrowing unavailable media, member attempts to add new media
// }