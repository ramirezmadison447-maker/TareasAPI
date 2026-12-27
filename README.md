# TareasAPI


This is a REST API built with C# and ASP.NET Core that lets users manage their tasks.
 Data is currently stored in memory.
 
- It returns error messages when data is invalid.
  
- It handles requests for items that don't exist.

- It includes automated xUnit tests that check the API works correctly.

In this project I learned how to organize code into layers.

## How to run 

**Requirements:** .NET 10 SDK

1. Open `TareasAPI.slnx` in Visual Studio.
2. Press **F5** to start the API.


**Without Visual Studio**

-  `dotnet run --project TareasAPI`   starts an app.
-  `dotnet test`    runs the tests.
