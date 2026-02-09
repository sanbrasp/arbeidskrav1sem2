# GOKSTAD ACADEMY

### Backend Programming, Year 1, Oslo
**Course 2 – Object-Oriented Programming**  
**Instructor:** Ali Zedan  
**Assignment 1**  
**Dates:** January 30, 2026 – February 13, 2026

**Allowed resources:**
- All
- Use of AI is permitted (see notes)

**Group work:** No  
**Submission:** Complete C# solution  
**Assessment:** Pass / Fail

---

I asked Copilot to translate the entire task to English to avoid unnecessary confusion.

---

# Library System — Requirement Specification

## Introduction
A modern library system handles not only books but also various types of media such as audiobooks, e‑books, and magazines.  
The system must maintain information security, keep track of loans and returns, and support different user types with different permissions.

In this assignment, you will build an object‑oriented console program demonstrating basic library functionality with a focus on inheritance, abstraction, encapsulation, and security requirements.

---

# Overview
Build a console application that simulates a library system with:

- Different types of media (books, audiobooks, e‑books, magazines)
- Different user roles (regular member, library employee)
- Loan system with dates and deadlines
- Information security and access control

The main purpose is to evaluate your use of object‑oriented principles in a practical context, with emphasis on inheritance, abstraction, and encapsulation.

---

# Functional Requirements

## 1. Media Classes
Create an abstract base class Media with:

- Title (string)
- MediaID (string) – auto-generated, unique identifier
- PublicationYear (int)
- IsLoaned (bool) – whether the media is currently loaned out
- LoanPeriodDays (int) – number of days the media can be borrowed

**Abstract method:**
- ShowInfo() – displays media‑specific information (implemented by all subclasses)

**Concrete media classes inheriting from Media:**

- Book – Author (string), PageCount (int), LoanPeriodDays = 14
- Audiobook – Author (string), Duration (TimeSpan), LoanPeriodDays = 7
- E‑book – Author (string), FileSize (double in MB), LoanPeriodDays = 21
- Magazine – IssueNumber (int), Month (string), LoanPeriodDays = 3

Each class must implement ShowInfo().

---

## 2. User Classes
Create an abstract base class User with:

- UserID (string) – auto-generated, unique
- Name (string)
- Email (string)
- LoanedMedia (List) – list of currently borrowed items

**Abstract method:**
- CanLoan() – returns whether the user may borrow more items

**Concrete user classes:**

- Member – can borrow up to 5 media items simultaneously
- Employee – can borrow up to 10 media items and is allowed to add new media to the system

Implement CanLoan() according to these limits.

---

## 3. Library System
Create a Library class handling:

- MediaRegistry (List) – all available media
- UserRegistry (List) – all registered users
- LoanHistory (List) – log of all loans

**Methods:**

- AddMedia(Media media, User user) – only employees may add media
- RegisterUser(User user) – add new user
- LoanMedia(string mediaID, string userID) – validates and processes loans
- ReturnMedia(string mediaID, string userID) – marks media as returned
- ShowAvailableMedia() – lists all media not currently loaned
- ShowMyLoans(string userID) – lists a user’s active loans with due dates

Errors should be handled gracefully, e.g. attempting to borrow an already‑loaned item, or a member trying to add new media.

---

## 4. Loan System
Create a Loan class with:

- LoanID (string) – auto-generated
- Media (Media) – reference to media item
- User (User) – reference to borrower
- LoanDate (DateTime)
- ExpectedReturnDate (DateTime) – calculated from LoanPeriodDays
- ReturnDate (DateTime?) – null until returned

**Method:**
- IsOverdue() – true if today’s date is past the expected return date and item is not returned

---

# Information Security Requirements
The system must ensure:

- [ ] Access control – only employees may add media
- [ ] Data integrity – IDs must be unique and auto-generated (M001, U001, etc.)
- [ ] Encapsulation – important fields private with controlled access via properties
- [ ] Validation – emails must contain @, publication year must be between 1800–2026
- [ ] Logging – all loan and return operations recorded in LoanHistory

Use proper access modifiers (private, public, protected) and properties.

---

# Object‑Oriented Programming Requirements

## 1. Encapsulation
- [ ] Private fields with public properties
- [ ] Validate data where needed
- [ ] Use auto-properties where appropriate

## 2. Inheritance
- [ ] Abstract base classes (Media, User)
- [ ] Concrete subclasses
- [ ] Use abstract keyword for abstract methods
- [ ] Use override keyword in subclasses

## 3. Abstraction
- [ ] Abstract methods (ShowInfo(), CanLoan()) in base classes
- [ ] Concrete classes implement their own versions
- [ ] Hide implementation details

## 4. Polymorphism (Optional Bonus)
- [ ] Use base-class references (List, List)
- [ ] Demonstrate handling multiple object types through shared interfaces

---

# Code Quality Guidelines

## Code Complexity
- [ ] Keep methods simple
- [ ] Avoid overly nested logic
- [ ] Use collections effectively
- [ ] Validate user input
- [ ] Avoid hardcoding—use constants/config values

## Code Conventions
- [ ] PascalCase for classes/methods
- [ ] camelCase for private fields
- [ ] Comment all public methods and properties
- [ ] One class per file

---

# Example Console Output
```text
=== Library System ===
1. Show available media
2. Loan media
3. Return media
4. Show my loans
5. Add new media (employees only)
6. Register new user
0. Exit
Enter choice: 1

=== Available Media ===
[M001] Book: '1984' by George Orwell (1949) - 328 pages
[M002] Audiobook: 'Sapiens' by Yuval Harari - 15:17:00
[M003] E-book: 'Clean Code' by Robert Martin - 2.8 MB
[M004] Magazine: 'National Geographic' - Issue 3, March 2026

Enter choice: 2
Enter UserID: U001
Enter MediaID: M001
✓ '1984' has been loaned to Kari Nordmann
Expected return: 13.02.2026

Enter choice: 4
Enter UserID: U001
=== Your Loans ===
[M001] '1984' - Due: 13.02.2026 (13 days remaining)
```

---

## Limitations

Console application only — no GUI  
No database — data stored in memory  
Optional: file I/O storage  

---

## Submission Requirements
- README.md
- Include a basic README.
- Recommended resource: makeareadme.com
  Ideal place to include your AI prompts.
- Version Control
  Git is optional but recommended.
- Delivery

- Submit via MinGA (Moodle)
- One .zip file
- Submission must open correctly
- Ensure no missing or misplaced files

**_The examiner will not repair your solution._**

---

## Assessment
Graded as pass or fail.

---

## Use of AI
AI use is permitted.  
Include all prompts used, either:

- in README.md
- or in a separate .md/.txt/.doc(x) file

Or you may state you did not use AI.  
Lying counts as plagiarism.

---

## Appendix A – Risk Assessment & Project Management
Common risks:

- Time pressure
- Misunderstood requirements
- Technical challenges
- Scope creep

Recommended approach:

- Break the task into smaller parts
- Test continuously
- Commit often (if using Git)
- Start simple, add features later

---

## Appendix B – Tips for Menu Implementation
The menu should be simple. Focus on demonstrating OOP, not UI design.  
Basic structure:

- Use Console.WriteLine() for display
- Use Console.ReadLine() for input
- Validate input with a loop

This is sufficient for the assignment.

```csharp
Console.WriteLine("Available operations:");
Console.WriteLine(" 1. Show media");
Console.WriteLine(" 2. Borrow media");
Console.Write("Choose alternative (1-2): ");
string input = Console.ReadLine();
// For validation, loop:
int GetAvailableOperation(int min, int max)
{
while (true)
{
if (int.TryParse(Console.ReadLine(), out int choice)
&& choice >= min && choice <= max)
{
return choice;
}
Console.Write("Invalid choice. Try again: ");
}
}
```

---

Good luck with the assignment!

---