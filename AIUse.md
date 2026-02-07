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


- 


---

### AI Provided Sources
Sources for any assistance received by AI:

| Subject                       | Link to reading resources                                                                   |
|-------------------------------|---------------------------------------------------------------------------------------------|
| How to set auto generated ID  | https://learn.microsoft.com/en-us/dotnet/api/system.guid.newguid?view=net-10.0              |
| Add to list in abstract class | https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1?view=net-10.0 |
| Keyword assistance            | https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/protected       |


---
