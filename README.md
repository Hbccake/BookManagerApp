# BookManagerApp

An app for managing books. List books by author or genre, or get the information on each book where you can edit/remove books or add your own books.  
Check inventory in each shop and move books between shops if you wish. You can also remove any amount of books from the shops inventory or add books from the list of books in the database. 
Missing a book from the list? Just go to the book tab and add all the books you want, then just return to the inventory and add selected quantity to your shop.

### To get started:
First you will need *Visual Studio* and *SQL Server Management Studio (SSMS)* installed on your computer.
Then follow the steps below:

1. Clone the project, then open the .slnx file in *Visual studio*

2. In the BookManagerApp folder there is a folder called 'Database', there you will find a (.bak) file with the database.
 
3. Copy the .bak file to a folder in your C:/ drive. (My suggestion is to make a folder called backup where you can save your database files ex C:\Backup)  
Then open *SQL Server Management Studio* and connect to your server with *Windows Authentication* and make sure you click *Trust Server Certificate*  
Once you're connected right click on Databases and select *Restore Database*. In the window that opens choose *Device*, click on the three dots and then *Add* from there you just find your folder and select the .bak file.
Once you select your .bak file just click ok all the way until you have the database restored. (You may have to right click on *Databases* and select refresh before you can see it).
When you've done that you can continue to *Visual Studio*

5. In the Solution explorer, right click on the project *BookManagerApp* and select *Manage User Secrets* In the window that opens you will need to copy/paste the following:

> {
> 
>  "Server": "ServerName",
> 
> "Database": "DatabaseName"
> 
> }


Then you replace "ServerName" with your servername and "DatabaseName" with the name of the database and save the file as usersecret.json (or whatever name you want the .json file to have).

After that you are good to go and can run the program in *Visual Studio* by pressing F5 or (Ctrl+F5)






