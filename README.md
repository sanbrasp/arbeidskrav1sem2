# ARBEIDSKRAV 1
Operational Backend Programming

---

**Author**:  
Sandra N Brattli-Aspvik

**2026 - Semester 2**

**Subject**:  
C#, concepts


---

## Table of Contents

<details>

<br>

- [About](#about)
- [Acknowledgements](#acknowledgements)
- [Setup](#setup)
- [Task Solutions](#task-solutions)
- [Task Notes](#task-notes)
    - [Task 1](#task-1-media-class)
    - [Task 2](#task-2-user-class)
    - [Task 3](#task-3---library-class)
    - [Task 4](#task-4---loan-class)
- [Reflections](#reflections)
- [Summary](#summary)
- [Sources](#sources)
- [Resources / Tools](#resources--tools)

</details>

---

# About
This is a collection of mandatory course tasks that will be submitted for grading.  
The work presented here is part of the required coursework for the semester and will be
evaluated as part of the overall grade.

---

# Acknowledgements
TODO: Credits here

---

# Setup
Build the project:
- Verify that .NET is installed (this project uses .NET 10)
> dotnet --version
- Clone repo (if applicable)
> git clone https://gitlab.com/sanbrasp/arbeidskrav1sem2  
> cd <project-folder>
- Restore dependencies
> dotnet restore
- Build and run
> dotnet build
- Run the project
> dotnet run

---

# Task Solutions
I like to keep a list of clickable links to the various task solutions

---

# Task Notes
Notes for the various tasks (AI could be documented here, or in its own file)
## Task 1 Media Class
[Media Class](Arbeidskrav1_Sem2/Library/Media.cs)  

Base class for the concrete media classes.  
Public properties:  
```csharp
public abstract class Media
{
    // Properties
    public string MediaID { get; }
    public string Title { get; protected set; }
    public string Author { get; protected set; } // Added because media should have an author
    public int YearPublished { get; protected set; }
    public bool IsBorrowed { get; protected set; }
    public int LoanPeriodDays { get; protected set; }
```
Abstract method:
```csharp
public abstract string ShowInfo();
```

Concrete classes (inherits from base class Media):
```csharp
public class Book : Media
public class AudioBook : Media
public class EBook : Media
public class Journal : Media
```
Each has their own implementation of the method ShowInfo().  
Example, ```Journal```:
```csharp
public override string ShowInfo()
    {
        return $"Title: {Title}\n" +
               $"Author: {Author}\n" +
               $"Issue number: {IssueNumber}\n" +
               $"Month: {Month}\n" +
               $"Published Year: {YearPublished}\n" +
               $"Load period days: {LoanPeriodDays} days";
```

---

## Task 2 User Class
[User Class](Arbeidskrav1_Sem2/User/User.cs)

Base class for concrete user classes.  
Protected constructor, readonly public list:
```csharp
public abstract class User
{
    public string UserID { get; }
    public string Name { get; private set; }
    public string Email { get; private set; }

    private readonly List<Media> _borrowedMedia = new();
    public IReadOnlyList<Media> BorrowedMedia => _borrowedMedia;
    
    protected User(string name, string email)
    {
        UserID = Guid.NewGuid().ToString();
        Name = name;
        Email = email;
    }
}
```

Abstract method:
```csharp
public abstract bool CanBorrowMedia();
```

Concrete classes that inherit from base class User:  
(```Employee``` originally impleneted interface IMediaRegistrar,  
removed to stay within task spec)
```csharp
public class Employee : User
public class Member : User
```
Each class have their own implementation of method CanBorrowMedia():
```csharp
// Member:
public override bool CanBorrowMedia()
    {
        // Switch statement for cleaner code
        return BorrowedMedia.Count switch
        {
            <= 0 => true,
            >= 5 => false,
            _ => BorrowedMedia.Count >= 0
        };
    }
    
// Employee
public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count switch
        {
            <= 0 => true,
            >= 10 => false,
            _ => BorrowedMedia.Count >= 0
        };
    }
```

---

## Task 3 - Library Class
[Library Class](Arbeidskrav1_Sem2/Library/Library.cs)

Class that handles media and users.

```csharp
public class Library
{
    private readonly List<Media> _mediaRegistry = new();
    private readonly List<User> _userRegistry = new();
    private readonly List<LoanRecord> _loanRegistry = new();

    public IReadOnlyList<Media> MediaRegistry => _mediaRegistry;
    public IReadOnlyList<User> UserRegistry => _userRegistry;
    public IReadOnlyList<LoanRecord> LoanRegistry => _loanRegistry;
}
```

Handles:  
* ```MediaRegistry (List<Media>)``` -- All available media
* ```UserRegistry (List<User>)``` -- All registered users
* ```LoanHistory (List<LoanRecord>)``` -- Logs all loans

Methods:  
* ```AddMedia(Media media, User user)``` -- Only employees can add new media 
* ```AddNewUser(User actor, string name, string email, UserType type)``` -- Register new user
* ```BorrowMedia(string mediaID, string userID)``` -- Check if user can borrow, update status
* ```ReturnMedia(string mediaID, string userID)``` -- Mark media as returned
* ```ShowAvailableMedia()``` -- Show all available media (not loaned out)
* ```ShowMyLoans(string userID)``` -- Show user's active loans with overdue date
* (added) ```ShowUsers``` -- Shows all registered users

### System should:
- Properly handle errors - user tries to borrow unavailable book, member tries to add media

---

## Task 4 - Loan Class
[LoanRecord Class](Arbeidskrav1_Sem2/Library/LoanRecord.cs)

Class that handles loan logs.

```csharp
public class LoanRecord
{
    private string _loanRecordID;
    
    public string User { get; protected set; }
    public DateTime LoanDate { get; }
    public DateTime ReturnBy { get; }
    public DateTime ReturnedDate { get; }
    public Media Media { get; protected set; }
    protected string _user { get; private set; }
}
```
Method:
```csharp
public bool IsLate()
    {
        if (DateTime.Now > ReturnBy)
        {
            Console.WriteLine($"The media is late!");
            return true;
        }

        Console.WriteLine("The media was returned on time.");
        return false;
    }
```

---

## Reflections
### How did it go?  
TODO: Describe overall experience


### What went well?  
TODO: Note on what went exceptionally well


### What could've gone better?  
TODO: Note what could have gone better


### Which challenges did you face?
* Library and Loan classes - Learning how to reference existing objects, and using lists properly
* Some confusion with properties and constructors
* Namespace collisions!
* Encapsulation - forgetting about encapsulation and wondering why I'm not able to manipulate the data.
* Creating helper functions in order to use my methods in the menu system
* Implementing file I/O for saving states
* Syntax errors, missing ;s, and stray }s.


### What did you learn?
- Lambda in C#! ```var item = list.FirstOrDefault(x => x.Property == value);```
- 


---

## Summary
A brief summary

---

## Sources
List sources used when solving tasks, creating readmes and documentations, finding info, etc

[Auto generating IDs](https://learn.microsoft.com/en-us/dotnet/api/system.guid.newguid?view=net-10.0)  
[Lists](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0)  
[Keywords](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/protected)  



---

## Resources / Tools
Any extras that should be documented

---

## Lisence
If applicable

---
