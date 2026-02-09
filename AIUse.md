# AI Use for this project

---

In this section I will be documenting AI usage for this project.

How I will use AI in this project:  
* learning tool
* Explain terminology, methods and concepts
* Turn code examples into learning lessons
* Ask for readable, credible sources for whichever subject it assists me with

I will not include any fancy AI code that I don't understand (and all code is written manually).

---

## AI Assistance
- Syntax help (chaotic if statements to switch, and such things)
  - Converting some larger if blocks to ternaries (syntax help)


- Help with explaining protected setters in abstract class Media  
  (_Used public getters and protected setters  
  I.e., Class Book is allowed to modfy fields
  External code (i.e., Program.cs) is not allowed to to modify_)


- Suggestion accepted -> Interface to handle which User classes are allowed to use 
  the AddMedia() method.


- Asked for suggestions for the fields and properies of abstract base 
  class User: Got a bit lost and needed a little nudge. I had used protected properties,  
  and asked if this was not a good idea and why.  
  Recieved a nice repetition lesson in how the different keywords work,  
  and it sparked my memory which allowed me to change them to public with getters (some with 
  private setters) instead.
  This also gave me clarity for how to set up the list of borrowed media (private readonly, 
  IReadOnlyList, public property controlled exposure) to avoid caller modification.


- Got help with cleaning up the constructor in base class:  
  I was initializing the list twice.
  I was had redundant constructor bodies in the concrete classes


- Ran into namespace collision - asked for how to change namespaces without breaking things.


- Asked it to explain why we use "this." when Property and parameter have the same name.
  Needed some help setting up the Loan class, but used it as a learning lesson. (No code is copies
  and concepts have been thoroughly explained to me)


- Needed help when implementing the menu system - creation of many helper methods with explanation of
  the whys and hows.
  I had also written the logic wrong in the AddNewUserMenu helper where I passed strings where the method
  expected a User object. Also went from using an enum for media types to a simple  
  switch instead. I had also forgotten to call the logic method, so it did not work.


- Had a lesson in where logic belongs and where user input belongs
  (Logic in Library, input in the helpers)


- Helped set up a Pause() helper to avoid reverting back to menu until user explicitly 
  wants to.


- Received an explanation of why media creation needed their own helpers due to unique fields 
  and the required parameters (main logic handles data, not inputs)


- Quick lesson in how tuples could be used in this assignment to reduce the amount
  of boilerplate (GetCommonMediaFields)


- Asked for advice about what exceptions to throw and when (list of suggestions further down)



---

### AI Provided Sources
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

### AI Provided Exception Overview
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

