# Task Breakdown
Breaking down the task to find out exactly what it is asking for

---

## Description
**What should the system do?:**
* Create users of two type: Member and Employee
* Allow Employee to: Add new users, add new media
* Display info about medias and available media
* Display info about registered users
* Display a list of media for specific user
* Loan out media
* Return media
* Check if a user is allowed to borrow more media
* Allow user to exit the program

---

## To do
* [ ] ~~All functions work as intended~~
* [ ] ~~Validation where needed (inputs: name, email (must contain @))~~
* [ ] ~~Error handling~~
* [ ] ~~Employee can add new media and new users (choose from menu)~~
* [ ] ~~mediaId and userId - autogen and unique (using Guid)~~
* [ ] ~~Check if IDs are supposed to renew at every runtime (they are not)~~
* [ ] ~~Properly implement LoanHistory~~
* [ ] ~~Clean up business logic and remove any prints and such that only belong in MenuActions~~
* [ ] ~~Check if Guid is ok to use~~
* [ ] ~~Make Loan create loan object when loaning out media~~
* [ ] ~~Actually save data to LoanRegistry~~
* [ ] ~~ReturnDate must update! Must also log~~
* [ ] ~~DueDate not shown in UserLoans~~
* [ ] ~~Doesn't check IsOverdue anywhere, fix!~~
* [ ] ~~BorrowMedia should use CanBorrowMedia!~~
* [ ] ~~ShowAvailableMedia isn't using ShowInfo - fix!~~
* [ ] ~~ShowUserLoans is not using Loan objects. Fix.~~
* [ ] ~~ShowUserLoans is missing duedate~~
* [ ] ~~ReturnMedia is not acting like it is supposed to - does not update returndate and LoanHistory~~
* [ ] ~~LoanHistory file I/O - always empty because nothing is ever added, FIX!~~
* [ ] ~~Make LoanRegistry work properly with json loading!~~
* [ ] ~~Add ALL the XMLs~~

**Steps**  
1. [ ] ~~Create the basic framework and classes, make sure they work.~~
2. [ ] ~~Implement more functionality (while loop - exit, counters)~~
3. [ ] ~~Add features (menu system)~~
4. [ ] ~~Add final touches (remove unused directives, refine prints, etc)~~
5. [ ] ~~Clean up warnings: some have been left ignored~~
6. [ ] ~~Finalize documentation (Readme, AIUse)~~
7. [ ] ~~Final check. Everything seems to work perfectly!~~

