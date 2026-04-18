# File-Based Task Manager (C#)

A simple console application built in C# that allows users to manage tasks using a text file for storage.

This project focuses on practicing **structured exception handling**, **file I/O**, and **basic input validation**—key skills for junior developers.

---

## 🚀 Features

* Add new tasks
* View saved tasks
* Persistent storage using a `.txt` file
* Basic error handling with `try-catch`
* Input validation for safer execution

---

## 🧠 Concepts Demonstrated

* Structured Exception Handling (`try`, `catch`)
* Handling common file-related exceptions:

  * `IOException`
  * `UnauthorizedAccessException`
* Preventing errors using validation (`File.Exists`, `TryParse`)
* File operations:

  * `File.AppendAllText`
  * `File.ReadAllLines`
* Clean and simple console UI

---

## 📂 How It Works

* Tasks are stored in a file called `tasks.txt`
* Each task is written on a new line
* The application reads from and writes to this file during runtime

---

## ▶️ How to Run

1. Clone the repository:

   ```
   git clone https://github.com/your-username/FileBasedTaskManager.git
   ```

2. Open the project in Visual Studio or any C# IDE

3. Run the application

---

## ⚠️ Error Handling

The app handles common runtime issues such as:

* Missing files
* File access permissions
* General I/O errors

---

## 🔧 Future Improvements

* Delete tasks
* Edit tasks
* Add task indexing
* Improve user input validation
* Store tasks in JSON instead of plain text

---

## 📘 Purpose

This project was built as part of learning C# and .NET, with a focus on writing safe and reliable code using exception handling.

---

## 👤 Author

Gheorghe Lucian Ciuraru
