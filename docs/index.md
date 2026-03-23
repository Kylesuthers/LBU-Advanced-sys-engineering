# 🎯 BOOSE System Overview

Welcome to the **behind-the-scenes** of the BOOSE interpreter 🚀  
This page gives a clear and structured overview of:

- 🧩 Core system components  
- 🧪 Unit testing coverage  
- ⚙️ Custom command architecture  

---

## 🧩 Core System Components

These are the main building blocks of the BOOSE interpreter.

### 🧠 Execution & Parsing
- **MyParser** – Reads and interprets BOOSE commands  
- **MyStoredProgram** – Stores and executes commands  
- **AppCommandFactory** – Creates command objects dynamically  

---

### 🔄 Control Flow
- **MyIf** – Conditional branching  
- **MyWhile** – Looping based on conditions  
- **MyFor** – Iterative looping with steps  
- **MyFlow** – Handles execution flow and skipping  

---

### 🧮 Variables & Expressions
- **MyVariables** – Stores variable values  
- **MyVariable** – Base variable structure  
- **MyInt** – Integer variable type  
- **MyReal** – Decimal variable type  
- **MyExpressions** – Evaluates mathematical expressions  
- **MyAssign** – Assigns values to variables  

---

### 📦 Arrays
- **MyArray** – Array structure for storing values  
- **MyPoke** – Writes values into arrays  
- **MyPeek** – Reads values from arrays  

---

### 🎨 Drawing Commands
- **AppCanvas** – Rendering surface  
- **MyMoveTo** – Moves drawing position  
- **MyDrawTo** – Draws lines  
- **MyCircle** – Draws circles  
- **MyRect** – Draws rectangles  
- **MyTri** – Draws triangles  
- **MyPenColour** – Sets drawing colour  

---

### ⚙️ Methods & Output
- **MyMethod** – Defines reusable commands  
- **MyCall** – Calls methods  
- **MyWrite** – Outputs values  

---

## 🧪 Unit Testing Coverage

The project includes a comprehensive suite of unit tests to ensure reliability and correctness.

---

### 🎯 Core System Tests
- **MyParserTests**
- **MyStoredProgramTests**
- **MyCommandFactoryTests**

---

### 🔄 Control Flow Tests
- **MyIfTests**
- **MyWhileTests**
- **MyForTests**

---

### 🧮 Variable & Expression Tests
- **MyVariablesTests**
- **MyExpressionsTests**
- **MyAssignTests**
- **MyIntTests**
- **MyRealTests**

---

### 📦 Array Tests
- **MyArrayTests**
- **MyPokeTests**
- **MyPeekTests**

---

### 🎨 Drawing Tests
- **MyAppCanvasTests**
- **MyMoveToTests**
- **MyDrawToTests**
- **MyCircleTests**
- **MyRectTests**
- **MyTriTests**
- **MyPenColourTests**

---

### ⚙️ Advanced Features
- **MyMethodTests**
- **MyCallTests**
- **MyWriteTests**

---

## 🚀 Why This Matters

This structure demonstrates:

✔ Clear separation of concerns  
✔ Modular design  
✔ Test-driven development approach  
✔ Strong validation of core interpreter logic  

---

## 🎉 Fun Fact

The BOOSE interpreter acts like a **mini programming language engine**, combining:

- parsing  
- execution  
- rendering  
- and logic  

…all into one system ✨

---

## 🔗 Explore More

Use the sidebar to dive deeper into:
- 📖 API documentation  
- 🧪 Test implementations  
- 🚀 Getting started guide  

---

💡 *Tip: Try editing a command or adding a new one — then rebuild DocFX to see it appear in the API instantly!*

## 🖼️ BOOSE Drawing Output 🖼️


**PLEASE CLICK ON THE IMAGE TO ENLARGE!** 

These examples demonstrate how BOOSE commands are rendered on the custom `AppCanvas`.

---

### 🎯 Restricted Drawing Output 🎯
<img src="images/my1restrictedDrawing.png" width="650" alt="Restricted drawing output"/>

---

### 🎯 Unrestricted Drawing Output 🎯
<img src="images/My1unrestrictedDrawing.png" width="650" alt="Unrestricted drawing output"/>

---


## 📚 Additional Resources 📚
- [Getting Started Guide](getting-started.md)
- [Introduction](introduction.md)

---

*Use the sidebar to navigate through guides, tests, and API documentation.*
