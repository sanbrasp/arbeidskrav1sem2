# AI Use Documentation

**Operational Backend Programming - C#**

**Author**  
Sandra N. Brattli-Aspvik

---

## Document Purpose
This document explains how AI tools were used during development.  
The author has aimed for academic integrity and transparency to avoid plagiarism concerns
regarding this assignment.

All code is written manually by the author.  
AI was used as a learning assistant, not as a code generator.

---

## How AI Was Used

Primarily AI was used to:

- Explain and help me understand concepts I was unsure about (instead of searching obscure forums)
- Help me debug issues I could not solve by myself after trying
- Ask "why" and "how" questions to deepen my own understanding and learning
- Validate my own reasoning to reality check if my thoughts were correct
- Get explanations of C# features, OOP principles and file I/O (a lot of debugging with explanations)
- Get help breaking down complex problems
- Reality check (get feedback) on my code
- Generate quizzes to test my understanding and learning after every new feature implementation
- Language suggestions: academic phrasing, alternative phrasing, translations of assignment texts.

AI was not used to write this assignment.  
It was used like a source for information, much like a book, a forum, a study group or a tutor.  
I always attempted to solve any issues myself before turning to AI.

The goal was learning - not code-copying.

---

## Conceptual Explanations

AI was asked to explain:

- Polymorphism concepts
- Encapsulation concepts
- Abstract classes
- How constructors work in inheritance
- How to rebuild object references after JSON deserialization
- Why comparing object references fails after loading from file
- How to separate business logic from UI logic

These helped me understand _why_ something worked - or didn't work.

---

## Debugging Assistance

I asked AI to help diagnose issues like:

- Loan history not appearing after restart
- BorrowedMedia not syncing correctly
- Reference mismatches after JSON load
- Incorrect filtering in ShowUserLoans (used BorrowedMedia instead of LoanRegistry)
- Problem with ReturnMedia logic
- File I/O behavior
- Encapsulation mistakes

I provided my own code after attempting to solve problems myself.  
During assistance I asked for explanations for everything that was unclear to me.  
AI did not write the code in the final result - however, some is reused (manually typed) after reviewing, getting a
learning lesson out of it, understanding it, and implementing it.  
This helped me understand what I had to fix, why, and how.  

I would not have been able to solve the JSON file I/O issues without AI assistance, so it must be well 
documented that AI was used actively during the debugging and fixing process.  
Regardless of that, all code is written manually, and any bugfixes or suggestions have been explained and understood 
before implementation.

---

## Code Review and Improvement  

I asked AI to:

- Review my BorrowMedia and ReturnMedia logic when the program did not act as expected
- Suggest safer patterns, like ID-based comparisons
- Help ensure that my validation helpers were doing what I thought they were doing
- Help ensure that my constructor rebuilt references safely and properly

All code, as previously stated, was reviewed and rewritten by myself.

---

## Documentation Suggestions

Asked AI for suggestions for:

- Readme.md structure (what to include, formatting, more academic wording)
- AIUse.md structure (like Readme.md)

---

## Learning Reinforcement  

After implementing new features, I asked AI to generate:

- 10-15 question quizzes

This was helpful because I was able to test what I had learned.

---

## Examples of Prompts Used

```text
“Why is my LoanHistory empty after restart even though the JSON file contains data?”

“Explain why comparing objects after JSON deserialization fails.”

“How do I rebuild BorrowedMedia from LoanHistory safely?”

“Why does ReturnMedia fail when comparing references?”

“Explain polymorphism in the context of CanBorrowMedia().”

“Help me understand how to structure my README.md.”

“Why is my menu system unable to call methods with parameters?”

“Explain how to separate business logic from UI logic.”

“Why does JSON deserialization create new object instances?”

“Help me understand how to fix this bug — don’t write the code, explain the concept.”
```

The prompts during debugging (for example the file I/O are quite long as they contain code and errors, JSON file contents
and code logic).

---

## Things I Learned From AI Assistance

AI helped me understand things like:

- How JSON deserialization works internally
- Why object references broke after loading from file (mismatch in id due to new instances)
- How to rebuild references safely
- How to use ID based comparisons to avoid mismatches
- How to design a restart-safe system
- How to apply polymorphism correctly after too many hours of strain and not being able to see straight
- How to structure a clean OOP project
- How to debug systematically
- How to validate input safely
- How to separate logic layers

The lessons improved my confidence and understanding significantly -  
they made me less scared to entirely refactor large portions of code without fearing 
not being able to rebuild it and make things work again.

---

## Academic Integrity Statement

I confirm that:
- All code in this project is written manually by me - but might be influenced or affected by AI suggestions
- AI was used as a learning assistand, not a code generator
- I understand and can explain the code in this project
- I have documented my AI use transparently and honestly to the best of my efforts

---
