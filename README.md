# ARBEIDSKRAV 1
Operational Backend Programming - C# and concepts (semester 2, 2026)


**Author**:  
Sandra N. Brattli-Aspvik

---

## Table of Contents

<details>

<br>

- [About](#about)
- [Acknowledgements](#acknowledgements)
- [Setup](#setup)
- [Project Structure](#project-structure)
- [Task Solutions](#task-solutions)
- [Task Notes](#task-notes)
    - [Task 1](#task-1-media-class)
    - [Task 2](#task-2-user-class)
    - [Task 3](#task-3---library-class)
    - [Task 4](#task-4---loan-class)
    - [Sub Classes](#sub-classes)
      - [Media Sub Classes](#media-sub-classes)
        - [Book](#book)
        - [AudioBook](#audiobook)
        - [EBook](#ebook)
        - [Journal](#journal)
      - [User Sub Classes](#user-sub-classes)
        - [Member](#member)
        - [Employee](#employee)
      - [Storage](#storage)
      - [Input Helpers](#input-helpers)
      - [Enums](#enum)
      - [MenuActions](#menu-actions)
- [Design Decisions](#design-decisions)
- [Reflections](#reflections)
- [Summary](#summary)
- [Sources](#sources)
- [Resources / Tools](#resources--tools)
- [Exceptions Cheat Sheet](#exception-cheat-sheet)
- [License](#license)

</details>

---

# About
This coursework program represents a basic library system.  
The goal of this project was to demonstrate OOP Programming, encapsulation,  
inheritance, abstraction, polymorphism, error handling, and as a bonus:  
basic file I/O.

The system allows the following:
* Register new users, type Member or Employee. Operation only allowed by employee.
* Register new media, type Book, AudioBook, EBook or Journal. Op only allowed by employee
* Borrowing and returning media.
* Tracking loan history and current loans
* Showing available media (not borrowed)
* Showing a user's loan history (current and historical)
* Persisting data between runs using JSON.

---

# Acknowledgements
AI has been used as a learning tool during this project.  
It is documented in a separate file found here: [AIUse.md](AIUse.md)  
_(markdown links in this document may not work if you are using Rider_)  
Used mostly for conceptual conversations, explanations of concepts, but also for  
help with some of the code (setup, how to, resources, debugging, crash courses).  

While AI has been used, it has been used responsibly, and when asking for help during challenging  
parts of the assignment, the AI has been instructed to explain any suggestions to a degree where the  
author of this project has understood "why" and "how".  
It has also been asked to produce 10-15 question quizzes after every new feature implemented to make sure  
learning had happened and stuck around.  

Forums, books and existing examples from lectures and Thursday task assistance have been used during the  
process of this project.  
Existing code (i.e., helper methods) have been used in this project.

_**ALL**_ code has been written manually.

---

[🏚️ Back to top](#table-of-contents)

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

[🏚️ Back to top](#table-of-contents)

---

# Project Structure

```text
Arbeidskrav1_Sem2/
│
├── Data/
│   ├── loans.json
│   ├── media.json
│   └── users.json 
│
├── Docs/
│   ├── Arbeidskrav1_BibliotekSystem.pdf
│   ├── TaskBreakdown.md
│   └── TaskInEnglish.md
│
├── Enums/
│   └── UserType.cs
│
├── Helpers/
│   └── InputHelpers.cs
│
├── Library/
│   ├── AudioBook.cs
│   ├── Book.cs
│   ├── EBook.cs
│   ├── Journal.cs
│   ├── Library.cs
│   ├── Loan.cs
│   └── Media.cs
│   
├── Storage/
│   └── Storage.cs
│   
├──  UI/
│   └── MenuActions.cs
│   
├──  User/
│   ├── Employee.cs
│   ├── Member.cs
│   └── User.cs
│
└── Program.cs

```

---

[🏚️ Back to top](#table-of-contents)

---

# Task Solutions
[Task 1 -  Media](Arbeidskrav1_Sem2/Library/Media.cs)  
[Book](Arbeidskrav1_Sem2/Library/Book.cs)  
[AudioBook](Arbeidskrav1_Sem2/Library/AudioBook.cs)  
[EBook](Arbeidskrav1_Sem2/Library/EBook.cs)  
[Journal](Arbeidskrav1_Sem2/Library/Journal.cs)  

[Task 2 - User](Arbeidskrav1_Sem2/User/User.cs)  
[Member](Arbeidskrav1_Sem2/User/Member.cs)  
[Employee](Arbeidskrav1_Sem2/User/Employee.cs)  

[Task 3 - Library](Arbeidskrav1_Sem2/Library/Library.cs)

[Task 4 - Loan](Arbeidskrav1_Sem2/Library/Loan.cs)

---

[🏚️ Back to top](#table-of-contents)

---

# Task Notes
## Task 1 Media Class
[Media Class](Arbeidskrav1_Sem2/Library/Media.cs)

- Using System.Text.Json.Serialization in order to be able to save data to Json files, store,  
  and load them back into the program.

| Property/Field                   | Encapsulation                                                                                        |
|----------------------------------|------------------------------------------------------------------------------------------------------|
| ```public string MediaID```      | public getter, ID is auto generated by using Guid, private setter for JSON Include                   |
| ```public string Title```        | public getter, private setter for JSON Include                                                       |
| ```public string Author```       | public getter, private setter for JSON Include                                                       |
| ```public int YearPublished```   | public getter, private setter for JSON Include                                                       |
| ```public bool IsBorrowed```     | public getter and private setter for JSON Include                                                    |
| ```public int LoanPeriodDays```  | public getter and protected init. Media has subclasses where the LoanPeriodDays vary. + JSON Include |

* Auto-generated unique ID using Guid
* Encapsulated properties ⇒ no backing fields, private setters
* Abstraction => ShowInfo()
* Borrow/Return state
* Input validation handled by [InputHelpers.cs](Arbeidskrav1_Sem2/Helpers/InputHelpers.cs)


**Constructor**  

Parameters for all Media types: title, author, yearpublished.  
Initializes:  
Title,  
Author,  
YearPublished,  
MediaID (Guid),  
IsBorrowed = false,  
LoanPeriodDays = 0.


**Methods**

- ```public abstract string ShowInfo()```
- ```public void MarkAsBorrowed()```  
- ```public void MarkAsReturned()```


```csharp
[JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
[JsonDerivedType(typeof(AudioBook), typeDiscriminator: "audiobook")]
[JsonDerivedType(typeof(EBook), typeDiscriminator: "ebook")]
[JsonDerivedType(typeof(Journal), typeDiscriminator: "journal")]

public abstract class Media
{
    // Properties
    [JsonInclude]
    public string MediaId { get; private set; }
    [JsonInclude]
    public string Title { get; private set; }
    [JsonInclude]
    public string Author { get; private set; } // Added because media should have an author
    [JsonInclude]
    public int YearPublished { get; private set; }
    [JsonInclude]
    public bool IsBorrowed { get; private set; }
    [JsonInclude]
    public int LoanPeriodDays { get; protected init; }
    
    // Constructor
    protected Media(string title, string author, int yearpublished)
    {
        Title = title;
        Author = author;
        YearPublished = yearpublished;
        MediaId = Guid.NewGuid().ToString();
        IsBorrowed = false;
        LoanPeriodDays = 0;
    }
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

[🏚️ Back to top](#table-of-contents)

---

## Task 2 User Class
[User Class](Arbeidskrav1_Sem2/User/User.cs)

- Using System.Text.Json.Serialization for saving to file, and loading.

| Property/Field                                                     | Encapsulation                                                                               |
|--------------------------------------------------------------------|---------------------------------------------------------------------------------------------|
| ```public string UserID```                                         | public getter. Auto generated ID (Guid) like in Media class, private setter for JsonInclude |
| ```public string Name```                                           | public getter, private setter for JsonInclude                                               |
| ```public string Email```                                          | public getter, private setter for JsonInclude                                               |
| ```public List<string> BorrowedMediaIds```                         | public getter, privvate setter for JsonInclude                                              |
| ```private readonly List<Media> _borrowedMedia```                  | Exposed with IReadOnlyList. Ignored by JsonInclude                                          |
| ```public IReadOnlyList<Media> BorrowedMedia => _borrowedMedia```  | public IReadOnlyList                                                                        |

* Auto-generated ID using Guid
* Encapsulation allows get but not random set
* Private list exposed as IReadOnlyList
* Abstraction: CanBorrowMedia()
* Methods: Borrow() and Return()
* Subclasses: Member, Employee. Member: max 5 active loans. Employee: max 10 active loans.
* Input validation handled by [IputHelpers](Arbeidskrav1_Sem2/Helpers/InputHelpers.cs)


**Constructor**  

Parameters: name and email for all User subclasses.  
UserID is auto generated.  


**Methods**  

- ```public abstract bool CanBorrowMedia()```
- ```public void Borrow(Media media)``` - adds media to _borrowedMedia.
- ```public void Return(Media media)``` - removes media from _borrowedMedia.
- ```public void RestoreBorrowedMediaReferences``` -- restores references during Json loading


```csharp
[JsonDerivedType(typeof(Member), typeDiscriminator: "member")]
[JsonDerivedType(typeof(Employee), typeDiscriminator: "employee")]

public abstract class User
{
    [JsonInclude]
    public string UserID { get; private set; }
    [JsonInclude]
    public string Name { get; private set; }
    [JsonInclude]
    public string Email { get; private set; }
    
    private readonly List<Media> _borrowedMedia = new();
    public IReadOnlyList<Media> BorrowedMedia => _borrowedMedia;
    
    protected User(string name, string email)
    {
        UserID = Guid.NewGuid().ToString();
        Name = name;
        Email = email;
    }
```

Abstract method:
```csharp
public abstract bool CanBorrowMedia();
```

Concrete classes that inherit from base class User:  
(```Employee``` originally implemented interface IMediaRegistrar,  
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
        return BorrowedMedia.Count is >= 0 and < 5;
    }
    
// Employee
public override bool CanBorrowMedia()
    {
        return BorrowedMedia.Count is >= 0 and < 10;
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

## Task 3 - Library Class
[Library Class](Arbeidskrav1_Sem2/Library/Library.cs)

| Property/Field                                                    | Encapsulation           |
|-------------------------------------------------------------------|-------------------------|
| ```private readonly List<Media> _mediaRegistry```                 | private readonly List   |
| ```private readonly List<User> _userRegistry```                   | private readonly List   |
| ```private readonly List<Loan> _loanRegistry```                   | private readonly List   |
| ```public IReadOnlyList<Media> MediaRegistry => _mediaRegistry``` | exposed public readonly |
| ```public IReadOnlyList<User> UserRegistry => _userRegistry```    | exposed public readonly |
| ```public IReadOnlyList<Loan> LoanRegistry => _loanRegistry```    | exposed public readonly |

* Media registry
* User registry
* Loan registry
* Borrowing and returning
* Access control
* File I/O
* Input validation handled by [InputHelpers](Arbeidskrav1_Sem2/Helpers/InputHelpers.cs)
* Rebuilding references after loading JSON

**File I/O and Reference Rebuilding**  
On startup the constructor:
- loads users, media and loans from Json
- Re-links Loan.User and Loan.Media to the objects in the registries
- Marks active loans as borrowed
- Rebuilds each user's BorrowedMedia list from the active loans

System is restart safe and consistent.

**Constructor**  
Added during implementation of file I/O.  
Initializes  
_mediaRegistry,  
_userRegistry,  
_loanRegistry  
Loads any existing data from JSON files  
Reconnects references after loading data from JSON files, calls User.RestoreBorrowedMediaReferences  


**Methods**

- ```Public void AddNewMedia(User user, Media media)```   
  checks if the actor is an Employee or not - 
  if not -> Stops the rest of execution. If Employee -> allows code to execute.  
  Employee is then allowed to choose which media type to create.
  Helper method handles choice validation.  
  Helper tuple gathers CommonMediaFields.  
  The program prints a successful message when media is added.  
  New media is added to _mediaRegistry  
  New media is added to persistent file storage  
  A helper function handles the media creation itself (CreateBook, CreateAudioBook, etc)


- ```Public void AddNewUser(User actor, string name, string email, UserType type)```    
  Checks if actor is not an Employee. If not, throws and stops the rest of the code.  
  Allows Employee to choose which user type to create - and input user data.
  Helper function handles choice validation.
  Saves to _userRegistry and file I/O.  
  Prints successful message if user was created successfully.


- ```Public void BorrowMedia(string mediaId, string userId)```  
  Finds users and userId, media and mediaId, and checks if media is borrowed.  
  Prints available users and available media.  
  Helper method handles choice validation.
  If media is already borrowed => prints a message that it is unavaliable  
  Checks user type and CanBorrowMedia => (Member up to 5 medias, Employee up to 10)    
  Prints a message if user cannot borrow more.  
  Marks the media as borrowed using a helper method that allows for IsBorrowed to be manupulated.    
  Adds the borrowed media to the LoanRegistry.  
  Uses the user.Borrow(media) method due to encapsulation (cannot use Add)  
  Saves data to Json (Storage.Storage.SaveUsers/SaveMedia/SaveLoans)  
  Prints a message saying who successfully borrowed what media.


- ```Public void ReturnMedia(string mediaid, string userid)```  
  Implements the same find-user and find-media from MediaRegistry like BorrowMedia    
  Checks if media is NOT borrowed => prints a message if it is.    
  Checks if loan.User.UserID == user.UserID && loan.Media.MediaID == media.MediaID and ReturnDate == null  
  => if not, prints a message informing that the user is not borrowing this media.  
  If media is in the list, marks the media as returned, updates Returned status,  
  and saves/updates the Json files with the new information.  
  Prints a message saying who returned what media.


- ```public void ShowAvailableMedia()```  
  Shows all available media in the MediaRegistry where IsBorrowed = false.  
  (uses .ToList to be able to do a Count on the items)  
  Checks if available.Count == 0 => prints a message about no media being available  
  Does not show any media that has IsBorrowed = true, as those are not available.
  (Ideally I would want to see these as well with expected return date)


- ```public void ShowUserLoans(string userid)```  
  Finds user and loan history  
  Checks if loan.User.UserID == user.UserID and ReturnDate is not null  
  Orders by Descending IsOverdue, so that finding any overdue media is easy  
  Then orders by ExpectedReturnDate.   
  Checks if loans.Count == 0 => prints message saying user has no loan history  
  Uses a foreach to list the titles that the user is borrowing or has borrowed.  
  Implements if statements for Status: Returned, Overdue and Active. These append  
  to the print so the user knows what status any loans have, and days left on active loans.


- ```public void ShowUsers()``` (Added off spec initially for testing but nice to have)  
  Uses a foreach to loop through all users in UserRegistry, prints their info.  
  Useful if we need to check a user's info.


I wanted to add a method to remove media and users as well, but due to time limitations I decided against it.  
With more time I would have implemented these as well as they are a natural addition.

Class that handles media and users.

```csharp
public class Library
{
    private readonly List<Media> _mediaRegistry;
    private readonly List<User> _userRegistry;
    private readonly List<Loan> _loanRegistry;

    public IReadOnlyList<Media> MediaRegistry => _mediaRegistry;
    public IReadOnlyList<User> UserRegistry => _userRegistry;
    public IReadOnlyList<Loan> LoanRegistry => _loanRegistry;

    // Added constructor for implementation of file I/O:
    public Library()
    {
        _mediaRegistry = Storage.Storage.LoadMedia();
        _userRegistry = Storage.Storage.LoadUsers();
        _loanRegistry = Storage.Storage.LoadLoans();
        
        // Fix references so the data loads correctly:
        foreach (var loan in LoanRegistry.Where((l => l.ReturnDate == null)))
        {
            var actualUser = _userRegistry
                .FirstOrDefault(u => u.UserID == loan.User.UserID);
            var actualMedia = _mediaRegistry
                .FirstOrDefault(m => m.MediaId == loan.Media.MediaId);
            // Re-link user reference if found:
            if (actualUser is not null)
            {
                loan.User = actualUser;
            }
            // Re-link media reference, restore status, if found:
            if (actualMedia is not null)
            {
                loan.Media = actualMedia;
                actualMedia.MarkAsBorrowed();
                
                if (actualUser is not null && !actualUser.BorrowedMedia.Contains(actualMedia))
                {
                    actualUser.Borrow(actualMedia);
                }
            }
        }
    }
```

Lists:  
* ```MediaRegistry (List<Media>)``` -- All available media
* ```UserRegistry (List<User>)``` -- All registered users
* ```LoanHistory (List<LoanRecord>)``` -- All loans

Methods:  
* ```AddMedia(Media media, User user)``` -- Only employees can add new media 
* ```AddNewUser(User actor, string name, string email, UserType type)``` -- Only employee, register new user
* ```BorrowMedia(string mediaID, string userID)``` -- Check if user can borrow, update status
* ```ReturnMedia(string mediaID, string userID)``` -- Mark media as returned
* ```ShowAvailableMedia()``` -- Show all available media (not loaned out)
* ```ShowUserLoans(string userID)``` -- Show user's active loans with overdue date
* (added off-spec) ```ShowUsers``` -- Shows all registered users

### System should:
- Properly handle errors:  
  user tries to borrow unavailable book, member tries to add media

The system handles the above.

---

[🏚️ Back to top](#table-of-contents)

---

## Task 4 - Loan Class
[LoanRecord Class](Arbeidskrav1_Sem2/Library/LoanRecord.cs)

| Property/Field                           | Encapsulation                                                                           |
|------------------------------------------|-----------------------------------------------------------------------------------------|
| ```public string UserId```               | public getter, private setter, added for Json ID references                             |
| ```public string MediaId```              | public getter, private setter, added for Json ID references                             |
| ```public string LoanId```               | public getter, private setter for JsonInclude                                           |
| ```public Media media```                 | public getter, internal setter, JsonIgnore                                              |
| ```public User user```                   | reference to User objects, internal setter, JsonIgnore                                  |
| ```public DateTime LoanDate```           | public get, private set for JsonInclude                                                 |
| ```public DateTime ExpectedReturnDate``` | public get, private set for JsonInclude                                                 |
| ```public DateTime? ReturnDate```        | public get, ? because there might not be a return date yet, private set for JsonInclude |

* Auto-generated unique ID using Guid
* User reference
* Media reference
* LoanDate
* ExpectedReturnDate
* ReturnDate
* IsOverDue()

Persistence with JSON.


**Constructor**:

```csharp
public Loan()
{
    // no body, used by Json
}
```

**Constructor**

Paramteres: User user, Media media    
Initializes  
LoanId (Guid),  
this.User (to avoid ambiguos names)   
this.Media (as above, chose to keep these as I had issue without them)    
LoanDate = DateTime.Now;  
ExpectedReturnDate = LoanDate.AddDays(media.LoanPeriodDays)  


**Methods**  

- ```public bool IsOverdue()```  
  Checks if return date != null, if so, return false (already returned)  
  Uses a variable 'overdue' that stores DateTime.Now > ExpectedReturnDate (which qualifies as overdue)  
  and then return overdue (initially had some Console.WriteLine here that I removed as I am trying to keep  
  system logic clean and keep prints in the menu system instead - I might forget to fix some of that)  


- ```public void SetReturnDate```  
  Allows return date to be set outside of Loan class


```csharp
public class Loan
{
    [JsonInclude]
    public string LoanId { get; private set; } // Auto generated
    [JsonInclude]
    public Media Media { get; internal set; }
    [JsonInclude]
    public User User { get; internal set; }
    [JsonInclude]
    public DateTime LoanDate { get; private set; }
    [JsonInclude]
    public DateTime ExpectedReturnDate { get; private set; }
    [JsonInclude]
    public DateTime? ReturnDate { get; private set; }
    
    public Loan(User user, Media media)
    { 
        LoanId = Guid.NewGuid().ToString();
        this.User = user;
        this.Media = media;
        LoanDate = DateTime.Now;
        ExpectedReturnDate = LoanDate.AddDays(media.LoanPeriodDays);
    }
```

Methods:
```csharp
public bool IsOverdue()
    {
        if (ReturnDate != null)
            return false;
        
        bool overdue = DateTime.Now > ExpectedReturnDate;
        
        return overdue;
    }
    
public void SetReturnDate()
    {
        ReturnDate = DateTime.Now;
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

### Sub Classes
Subclasses that inherit from the base classes Media and User

#### Media Sub Classes
#### Book
Represents a Media of the type Book

| Property/Field                  | Encapsulation               |
|---------------------------------|-----------------------------|
| ```public int NumberOfPages```  | public get, unique to Book  |


**Constructor**  
Parameters: title, author, numberofpages, yearpublished  
Inherits from base: title, author, yearpublished  
Initializes NumberOfPages  
LoanPeriodDays = 14;  

**Methods**

- ```public override string ShowInfo()```  
  Returns a string of information about the media:  
  Title, Author, Published Year, Number of Pages, Loan Period Days.

```csharp
public class Book : Media
{
    public int NumberOfPages { get; }
    
    public Book(string title, string author, int numberofpages, int yearpublished) 
        : base(title, author, yearpublished)
    {
        NumberOfPages = numberofpages;
        LoanPeriodDays = 14;
    }
```

---

[🏚️ Back to top](#table-of-contents)

---


#### AudioBook
Represents a media of type AudioBook

| Property/Field                | Encapsulation                    |
|-------------------------------|----------------------------------|
| ```public double Duration```  | public get, unique to AudioBook  |


**Constructor**  
Parameters: title, author, yearpublished, duration    
Inherits from base: title, author, yearpublished  
Initalizes Duration and LoanPeriodDays = 7  


**Methods**  

- ```public override string ShowInfo()```  
  The same as Book's override string. + Duration

```csharp
public class AudioBook : Media
{
    public double Duration { get; }
    
    public AudioBook(string title, string author, int yearpublished, double duration) 
        : base(title, author, yearpublished)
    {
        Duration = duration;
        LoanPeriodDays = 7;
    }
```

---

[🏚️ Back to top](#table-of-contents)

----

#### EBook
Represents a media of type EBook  

| Property/Field                | Encapsulation                |
|-------------------------------|------------------------------|
| ```public double FileSize```  | public get, unique to EBook  |


**Constructor**  
Parameters: title, author, yearpublished, filesize    
Inherits from base: title, author, yearpublished   
Initializes FileSize = filesize and LoanPeriodDays = 21  


**Methods**  

- ```public override string ShowInfo()```  
  The same as Book and AudioBook + Filesize

```csharp
public class EBook : Media
{
    public double FileSize { get; }
    
    public EBook(string title, string author, int yearpublished, double filesize) 
        : base(title, author, yearpublished)
    {
        FileSize = filesize;
        LoanPeriodDays = 21;
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

#### Journal
Represents a media of the type Journal  

| Property/Field               | Encapsulation                  |
|------------------------------|--------------------------------|
| ```public int IssueNumber``` | public get, unique to Journal  |
| ```public string Month```    | public get, unique to Journal  |


**Constructor**  
Parameters: title, author, issuenumber, month, yearpublished  
Inherits from base: title, author, yearpublished  
Initalizes IssueNumber = issuenumber,  
Month = month, and LoanPeriodDays = 3  


**Methods**  
- ```public override string ShowInfo()```  
  The same as the other media types, + Issue Number and Month


```csharp
public class Journal : Media
{
    public int IssueNumber { get; }
    public string Month { get; }
    
    public Journal(string title, string author, int issuenumber, string month, int yearpublished) 
        : base(title, author, yearpublished)
    {
        IssueNumber = issuenumber;
        Month = month;
        LoanPeriodDays = 3;
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

#### User Sub Classes
Subclasses that inherit from the base class User
#### Member
Represents a user of type Member

Has no unique properties.

**Constructor**  
Parameters: name and email  
Does not have a body


**Methods**  

- ```public override CanBorrowMedia()```  
  Uses a switch statement to check if the Member can borrow more media.  
  If less than (should probably not be possible) or equal to 0 => true,  
  if greater than (should also probably not be possible) or equal to 5 => false  
  Default: BorrowedMedia.Count >= 0


```csharp
public class Member : User
{
    public Member(string name, string email) 
        : base(name, email)
    {
        // No need for body here
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

#### Employee
Represents a User of type Employee

Has no unique properties.

**Constructor**  
Parameters: name, email  
Does not have a body  


**Methods**  

- ```public override bool CanBorrowMedia()```  
  Does the same as CanBorrowMedia for Member, except the confinements are  
  \>=0 && BorrowedMedia.Count < 10;

```csharp
public class Employee : User
{
    public Employee(string name, string email)
        : base(name, email)
    {
        // No need for body here
    }
```

---

## Storage
Static utility class that handles file I/O to JSON

| Property/Field                                    | About                                                          |
|---------------------------------------------------|----------------------------------------------------------------|
| private static readonly string ProjectRoot = .... | Root folder, resolved by walking up from the runtime directory |
| private static readonly string DataFolder = ....  | Absolute path to the Data directory in the project             |
| private static readonly string _usersFile         | Full path to users.json                                        |
| private static readonly string _mediaFile         | Full path to media.json                                        |
| private static readonly string _loansFile         | Full path to loans.json                                        |

Readonly as these should not be changed for this specific project.

No constructor, static class not to be instantiated.


**Methods**  
- ```private static void EnsureDataFolder``` -- Ensures folder exists, if not, creates it
- ```public static void SaveUser``` -- Saves data to the user file
- ```public static void SaveMedia``` -- Saves data to media file
- ```public static void SaveLoans``` -- Saves data to loans file
- ```public static List<User> LoadUsers()``` -- Loads the user file after startup, new list if empty
- ```public static List<Media> LoadMedia()``` -- Loads the media file, like with users above
- ```public static List<Loan> LoadLoans()``` -- Loads the loan file after startup, like above

```csharp
public static class Storage
{
    private static readonly string ProjectRoot =
        Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
    private static readonly string DataFolder = Path.Combine(ProjectRoot, "Data");
    private static readonly string _usersFile = Path.Combine(DataFolder, "users.json");
    private static readonly string _mediaFile = Path.Combine(DataFolder, "media.json");
    private static readonly string _loansFile = Path.Combine(DataFolder, "loans.json");
}
```

---

[🏚️ Back to top](#table-of-contents)

---

[🏚️ Back to top](#table-of-contents)

---

## Input Helpers
A set of helper methods to keep code cleaner and tidier, and handle input validation in a centralized way.

* ```public static int ReadInt()``` -- Read positive integers, refuse invalid input
* ```public static double ReadDouble()``` -- Read positive double, refuse invalid input, allow '.' and ',' decimal separators
* ```public static string ReadRequiredString()``` -- Reads and validates a string, refuses null or whitespace
* ```public static string ReadEmailAddress()``` -- Very basic email validation, only demands that '@' is included
* ```public static int ReadMenuChoice``` -- Validates choice input for menus, uses min and max
* ```public static int ReadMonth``` -- Validates month, accepts 1 - 12 (was string originally, thought int made more sense)

All helpers use while loops to avoid the user being kicked back to menu for invalid inputs

**Example: ReadMonth**
```csharp
/// <summary>
    /// Reads and validates an int
    /// input for month, 1 - 12.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int ReadMonth(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            
            if (value >= 1 && value <= 12)
                return value;

            Console.WriteLine("Invalid month. Choose between 1 and 12.");
        }
    }
```

---

[🏚️ Back to top](#table-of-contents)

---

## Enum
I chose to use an enum for UserType during this assignment.

```csharp
namespace Arbeidskrav1_Sem2.Enums;

public enum UserType
{
    Member,
    Employee
}
```

It is fairly self-explanatory, so I don't have much info to add.

---

[🏚️ Back to top](#table-of-contents)

---

## Menu Actions
The system that handles menu actions.

```csharp
/// <summary>
/// Static class holding methods for
/// menu actions.
/// </summary>
public static class MenuActions
```

**Methods**  
- ```public static void Pause()``` - Adds a pause after execution, allowing user to read before pressing enter to go back
- ```public static void BorrowMediaMenu``` - Handles implementation of backend logic for use in menu
- ```public static void ShowUserLoansMenu``` - Handles implementation of backend logic for use in menu
- ```public static void ReturnMediaMenu``` - Handles implementation of backend logic for use in menu
- ```public static void AddNewMediaMenu``` - Handles implementation of backend logic for use in menu
- ```private static (string title, string author, int yearpublished) GetCommonFields()``` - Helper tuple to get common
  fields for all media types, reducing typing
- ```AddNewUserMenu``` - Handles implementation of backend logic for use in menu

**Extra helpers using GetCommonMediaFields and creating Media objects**    
- ```private static Book CreateBook()``` - Creates a new Book
- ```private static AudioBook CreateAudioBook()``` - Creates a new AudioBook
- ```private static EBook CreateEBook()``` - Creates a new EBook
- ```private static Journal CreateJournal()``` - Creates a new Journal


**Example: BorrowMediaMenu**  
Parameters:  
- Library library (Created in Program.cs before the menu)
```csharp
public static void BorrowMediaMenu(Library library)
```
- Loops through UserRegistry to find all registered users. They are displayed with this:
```csharp
var users = library.UserRegistry;
for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {users[i].Name} ({users[i].GetType().Name})");
        }
```
- The program then reads the choice input from the user:
```csharp
int choice = InputHelpers.ReadMenuChoice("== Choose user: ==\n", 1, users.Count);
```
- The choice is validated by the helper method ReadMenuChoice.

- It then finds all available media, where !IsBorrowed using .ToList so we can do a Count.  
- Validates if availableMedia.Count == 0
```csharp
Console.WriteLine("== Media Available To Borrow ==");
        if (availableMedia.Count == 0)
        {
            Console.WriteLine("No media available to borrow at this time.");
            Pause();
            return;
```
- It then loops through the available media and prints title and type.
```csharp
for (int i = 0; i < availableMedia.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {availableMedia[i].Title} ({availableMedia[i].GetType().Name})");
        }
```
- A variable is created for mediaChoice, and validated with helper method ReadMenuChoice.

- Creates a string for ```mediaId``` and ```userId``` to satisfy Library.BorrowMedia's parameter requirements.  

Calls library.BorrowMedia(mediaId, userId) using the object "library".

Trying to use helper methods where useful, however I might have forgotten to use them in some places during  
the writing of this assignment.


**Exmaple: CreateBook()**  
```csharp
private static Book CreateBook()
    {
        // Collects metadata required by all media types:
        var (title, author, yearpublished) = GetCommonMediaFields();
        
        // Prompts the user for number of pages (property unique to Book class)
        // Uses InputHelpers.ReadInt to validate page input:
        int pages = InputHelpers.ReadInt("Enter number of pages: ");
        
        // Constructs and returns an initialized Book object:
        return new Book(title, author, pages, yearpublished);
    }
```

* Object creation is intentionally isolated
* UI gathers data and input, domain model does not
* Reusability because common fields are handled in a shared helper
* Handles subclass specific properties (Like number of pages for Book)


---

[🏚️ Back to top](#table-of-contents)

---

## Design Decisions
 **GUID for IDs**  
- They guarantee uniqueness
- They simplify persistence
- They avoid the need for counters and tracking of them
- They satisfy the requirement for auto-generated unique IDs

**LoanRegistry vs BorrowedMedia as source**  
- BorrowedMedia is rebuilt from LoanHistory on startup, but LoanRegistry is truth source
- Prevents inconsistencies after restart

**Separation of logic**  
- Library handles system logic
- MenuActions handles UI
- Storage handles file I/O
- InputHelpers handle input validation

**Public getters, private/internal setters**  
I chose auto-properties with private/internal setters instead of traditional private backing fields.  
This was intentional based on several factors:  
- Read up on how encapsulation is still preserved: private/internal setters prevent mutation while allowing 
  controlled updates where allowed and during JSON deserialization.
- Field is effectively private - only getter is exposed publicly, mutation is restricted by private/internal setter
- I have read that this is idiomatic and modern, and should not put sensitive data at risk
- Better compatibility with JSON serialization: System.Text.Json works naturally with auto-properties and private/internal
  setters. Simplifies persistance and less error-prone.

I am familiar with traditional backing fields, but chose auto-properties here because there is less boilerplate.  
The assignment's encapsulation requirements should be met.
```csharp
// Example:
private string _mediaId;
public string MediaId => _mediaId;
```

---

[🏚️ Back to top](#table-of-contents)

---

## Reflections
### How did it go?  
Generally I feel like it went surprisingly well.  
I was worried I'd forget everything I've read and practiced, but it seems that two  
things are true:  
1. I'm having an easier time learning C# than I did with learning Python, and  
2. The weekly tasks for this semester are really good and well-designed to teach us the subjects of the week

All in all I am pleased.  

I wish I didn't have to ask AI for any help, but I experienced that during this 'Arbeidskrav' I had to ask it  
for a lot less. The conceptual conversations > "how do I even set up this method??", and I have become much better  
at really using it for its teaching abilities. Improved prompts.

---

### What went well?  
The creation of the base classes and subclasses went very smoothly. I needed some help with Library and Loan  
simply because I wasn't familiar with how to reference objects and properly create lists.  
I created most of the "skeleton" of this project before I really ran into any challenges.  

I remembered a lot of what I have learned about concepts - encapsulation, fields, methods, abstraction, inheritance,  
interfaces, polymorphism (although this I had to refresh). It felt like a lot of things were going very well.

An additional bonus is the amount of learning I've been able to do during this assignment, which compliments  
what I already knew very well. 

---

### What could've gone better?  
I am still having some issues when it comes to breaking down the assignments properly.  
Often I can find myself overwhelmed by the text, to which my response is often to just get started and read up as I go.  
Fortunately, it seemed that my default work-mode fits quite well with what the task instructed:  
- Split it up into parts  
- Create the "skeleton" first  
- Make sure everything works before adding features and menus

I will keep practicing how to break the assignments down into nice, bite-sized parts.

I could also have simplified my own workload if I had used Actions in the menu and calling the existing methods there.  
However I did not learn this until Thursday evening, mere hours before handing in this assignment.  
I have spent so much time writing this, figuring things out, implementing, and debugging, to just leave 
it out of the project in the end.

---

### Which challenges did you face?
* Library and Loan classes - Learning how to reference existing objects, and using lists properly
* Some confusion with properties and constructors
* Namespace collisions!
* Encapsulation - forgetting about encapsulation and wondering why I'm not able to manipulate the data.
* Creating helper methods in order to use my methods in the menu system
* Implementing file I/O for saving states (probably the most time-consuming challenge)
* Syntax errors, missing ;s, and stray }s.
* Language confusion!
* Working too hard for too long and forgetting basics
* Time limit


**Details**

* Referencing existing objects:  
I was not sure how to reference existing objects from the Loan class, nor how to set up the lists in the Library class.
However, this was just a matter of seeing some examples and having the logic explained. 

* Properties and constructors  
As I have been spending most of my waking hours working on this assignment, I tend to see things that aren't there 
and miss things that _are_. This led to some confusion about the fields and properties I had already created, so I ended
up doing some things over until I decided to take a break and come back to it the next day, only to find that I had done
things correctly from the beginning. This was a valuable refresher when it comes to fields and properties and how 
they work together.

* Namespace collision:
I had some namespace collisions where the directory, namespace AND class had the same names. This led to some issue 
when I tried to call a class and instead got an error about it being a namespace and therefore not usable.  
This gave me the chance to learn how to properly rename namespaces without breaking the entire code.

* Encapsulation amnesia:  
Due to the same reason as the fields/properties confusion, I also forgot about my encapsulation a few times and 
was left to wonder why I wasn't able to make the changes I was trying to do - encapsulation was correct, I just forgot
that it was even there. Again, good lesson.

* Helper methods for menu system:  
I was very confused about how to wire my menu system to the various methods - at that point I only had the methods in the
first main classes, like Library: I had to have a few conceptual conversations with AI to have this explained to me in 
a way that I would be able to comprehend. I realized I had to do _something_ as I wouldn't be able to just send a method 
with parameters User user or userId right into the menu. It was absolutely a very useful learning experience when 
I finally connected the dots and saw how I could achieve what I wanted without breaking my encapsulation or changing anything
in my classes.

* I/O:  
The implementation of file saving was a hard nut to crack, and I had to ask for quite a lot of help to understand it.  
It was a thorough process of "Why is this not working?", to reading up on the whys and hows, to then implementing it, and 
then testing, and getting different errors every time, leading me to loop back to "why is this not working?" again.  
I had a lot of fun while learning how to do this.  
This has been the most time-consuming part of the assignment, and I am not sure I'd choose to do things like this  
again with such a short time-limit (at least not when learning by doing).  
The methods and searches for media ids, user ids and loan ids had to be fixed several times, and I had to add 
extra fields in order to be able to match loans to the correct media and users.  
At the time of writing this, everything seems to work after several restarts and testing.  
_AI_ has been utilized a lot during debugging - for finding errors and finding out how to fix them, 
and why fix would work (learning lessons, no copied code that I don't understand)

* Syntax:  
Of course, I ran into some of the most common problems: the stray }s and missing ;s.

* Language confusion:  
And then it was the language confusion.  
We learn terminology in English, and are told to code in English, but then we recieve assigments in Norwegian, using
Norwegian terminology that only sometimes faintly resembles the actual terminology. This has led to several 
misunderstandings during this assignment where I've realized I have misinterpreted a Norwegian word for something else, 
which of course has led to the code not acting entirely as expected.  
I usually feed the entire set of assignments (weekly and arbeidskrav) to Copilot and say "Translate this into proper
English", and usually use that to reference what needs to be done next - but I unfortunately glanced over at the 
Norwegian assignment a few times while working - and that caused problems.  
I realize that this is probably intentional, as we most likely will encounter this when we go out to work. However, 
it is my personal opinion that we should be allowed to learn and get comfortable with the programming language first, 
and when we are somewhat steady there we could graduate into "decode this Norwenglish assignment" territory.  
This is not an enormous problem, but still something I thought I should mention as it did affect my workflow.

* Workload:  
I have run into several situations where I eventually have realized that I've had a full stop with basic things that I 
really know - example: I had some trouble writing the input logic and implementing it where it 
belonged. And when taking a break and coming back to it, had several facepalm-experiences. 

* Time Limit:  
I experienced tremendous time-stress during this assignment due to only having 2 weeks to complete it.  
From last semester I was used to having 3 weeks per 'arbeidskrav' - and initially though we had 3 weeks 
this semester as well. In addition to that, life in general has contributed to making the time-limit feel too short, 
because a lot of unforseen things have happened during the span of these two weeks that usually aren't happening 
very often.

---

### What did you learn?
- Lambda in C# ```var item = list.FirstOrDefault(x => x.Property == value);```
- Json in C#, setting up local data storage, loading and persistence
- Referencing existing objects where I'd normally place properties or fields in a class
- Polymorphism
- Abstraction
- Inheritance when it comes to Constructors
- Wiring a menu system
- Changing namespace name without breaking project
- Changing file name and locations without breaking project
- Gained more confidence about rebuilding entire blocks of code to improve them without fear of irreparable damage
- The usefulness of base classes
- Helper functions - static classes that are never intended to be instantiated (and cannot)
- More practice with interfaces (while not used in this project's end result)
- More practice with enums (one of which is used in this project's end result)
- A lot of practice with encapsulation and finding ways to expose data and manipulate it through access control
- Setting up rules that prohibit unauthorized operations (Employee can add users and media, not Member)
- Practice setting up switch statements
- Practice using ternary operators
- Learning about keeping business logic separated from presentation logic (Rules of system - Library, Loan, Media, etc.  
  Things that interacts with users - Console.WriteLine, input validation, prompts, etc)
  (_However_, I am aware that I have left some stray WriteLines here and there in the backend core logic. I will work on 
  reducing this for future projects)
- A lot of practice tinkering with validation rules to make them work how I intended
- Practice in how to sort a list by properties and use thenby, ascending, descending, and ToList.
- Usefulness of .ToList (i.e., to perform a count on items filtered from a list)


---

## Summary
All in all I liked this assignment. I learned so much and was able to use what I had already learned while solving it.  
Since I used to work at a library, I have tried to hold back on all the changes I'd like to add. The only two off-spec
changes I decided to keep are "All media HAS an author" and "ShowUsers()", as I think all media deserves to have an 
author. It's also handy to be able to pull up the list of registered users both during testing but also in general (
for instance if you need a user's Guid or look up their email address and such).

I have worked tirelessly on this assignment, and all in all I am pleased with the outcome.

However, as previously mentioned, I would probably have not tried to implement file I/O if I had known how time-consuming 
the debugging and tinkering would be. That being said, it was a very valuable learning lesson that will surely help me 
later down the road.

I fear that I have probably done a bit of over-thinking about this assignment, which led it to be quite overwhelming at times, 
and my stubbornness is what kept me from dropping the entire file I/O.  
I realize I have complicated things that I could have solved in an easier way, but regardless of that I have learned a lot, 
and I am looking forward to feedback on this assignment.

---

[🏚️ Back to top](#table-of-contents)

---

## Sources
- Course lectures
- Weekly tasks
- Microsoft documentation (microsoft learn)
- AI discussions

**AI Provided Sources**  

Sources for any assistance received (conceptual and otherwise) by AI:

| Subject                                | Link to reading resources                                                                                         |
|----------------------------------------|-------------------------------------------------------------------------------------------------------------------|
| How to set auto generated ID           | https://learn.microsoft.com/en-us/dotnet/api/system.guid.newguid?view=net-10.0                                    |
| Add to list in abstract class          | https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0                      |
| Keyword Assistance                     | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/protected                             |
| Auto Properties                        | https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/auto-implemented-properties |
| Init setters                           | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-9.0/init                      |
| Access Modifiers                       | https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/access-modifiers            |
| Constructors                           | https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors                |
| Inheritance                            | https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance                          |
| Pattern Matching                       | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns                             |
| Exceptions and Handling                | https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/                                          |
| Immutable types and props              | https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability                     |
| IReadOnlyList<T> Interface             | https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1?view=net-10.0             |
| JSON Serialization and Deserialization | https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview                         |
| Polymorphism                           | https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/polymorphism                         |
| Polymorphism                           | https://www.geeksforgeeks.org/c-sharp/polymorphism-in-c-sharp/                                                    |
| Polymorphism                           | https://www.w3schools.com/cs/cs_polymorphism.php                                                                  |
| Abstract Classes                       | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/abstract                              |
| Abstract Classes                       | https://www.programiz.com/csharp-programming/abstract-class                                                       |
| .NET Dependency Injection              | https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview                            |
| CLI Menu in C#                         | https://engineerhammer.com/posts/csharp-cli-menu/                                                                 |
| AppContext.BaseDirectory (working dir) | https://learn.microsoft.com/dotnet/api/system.appcontext.basedirectory                                            |
| Path.Combine Method (safe paths)       | https://learn.microsoft.com/dotnet/api/system.io.path.combine                                                     |
| Directory.CreateDirectory Method       | https://learn.microsoft.com/dotnet/api/system.io.directory.createdirectory                                        |
| File.WriteAllText Method               | https://learn.microsoft.com/dotnet/api/system.io.file.writealltext                                                |
| Best Practices for Exceptions          | https://learn.microsoft.com/en-us/dotnet/standard/exceptions/best-practices-for-exceptions                        |

---

## Exception Cheat Sheet
**AI-Provided Exception Overview**

**My prompt for this:**  
```text
Is there anywhere I can find a list of the most common exceptions? 
I don't know them by heart and often end up just using "throw new Exception("Some exception text here")"
```

**Copilot Reply:**

_(...snipped off the irrelevant filler sentences...)_

**Argument Exception**  
When the caller passes a bad argument.

| Exception                   | When to use                                        |
|-----------------------------|----------------------------------------------------|
| ArgumentException           | Generic "your argument is invalid"                 |
| ArgumentNullException       | A required parameter was null                      |
| ArgumentOutOfRangeException | Value is outside allowes range(e.g., negative age) |


**Invalid Operation Exception**  
When the object's state makes the operation invalid.

| Exception                 | When to use                                                                    |
|---------------------------|--------------------------------------------------------------------------------|
| InvalidOperationException | Operation doesn't make sense (e.g., borrowing a book that is already borrowed) |


**Null Reference Exception**

| Exception              | When to use                    |
|------------------------|--------------------------------|
| NullReferenceException | You tried to use a null object |


**Format and Parsing Exception**

| Exception         | When to use                                                     |
|-------------------|-----------------------------------------------------------------|
| FormatException   | Input is the wrong format (e.g., "abc" when expecting a number) |
| OverFlowException | Number too large or too small for the type                      |


**Index Exception**

| Exception                | When to use                |
|--------------------------|----------------------------|
| IndexOutOfRangeException | Index outside array bounds |
| KeyNotFoundException     | Dictionary key missing     |


**IO Exception**

| Exception                   | When to use               |
|-----------------------------|---------------------------|
| IOException                 | General file/stream error |
| FileNotFoundException       | File missing              |
| DirectoryNotFoundException  | Directory missing         |
| UnauthorizedAccessException | No permission             |


**Not Implemented Exception**

| Exception               | When to use                                         |
|-------------------------|-----------------------------------------------------|
| NotImplementedException | You haven’t written the method yet                  |
| NotSupportedException   | The method exists but is intentionally unsupported  |


**Suggestions for the library system**

| Situation                   | Exception to throw                                             |
|-----------------------------|----------------------------------------------------------------|
| User not found              | ```KeyNotFoundException``` or ```InvalidOperationException```  |
| Media not found             | ```KeyNotFoundException```                                     |
| Media already borrowed      | ```InvalidOperationException```                                |
| User reached borrow limit   | ```InvalidOperationException```                                |
| Null input (email, ID, etc) | ```ArgumentNullException```                                    |
| Empty or invalid ID         | ```ArgumentException```                                        |


---

[🏚️ Back to top](#table-of-contents)

---

## Tools
- .NET
- JetBrains Rider
- Git
- JSON Serialization

---

[🏚️ Back to top](#table-of-contents)

---

## License
[MIT](#license)

---
