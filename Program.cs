using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Implementations;
using LibraryApp.Services.Interfaces;
using LibraryApp.Settings;

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();
        var emailSettings = new EmailSettings();

        IEmailService emailService = new EmailService(emailSettings);
        IUserService userService = new UserService(context, emailService);
        IBookService bookService = new BookService(context);
        IAuthorService authorService = new AuthorService(context);
        ICategoryService categoryService = new CategoryService(context);
        IBorrowService borrowService = new BorrowService(context);

        User? currentUser = null;

        while (currentUser == null)
        {
            Console.Clear();
            Console.WriteLine("=== LIBRARY APP ===");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    currentUser = Login(userService);
                    break;
                case "2":
                    currentUser = Register(userService);
                    break;
                case "3":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    break;
            }
        }

        while (currentUser != null)
        {
            Console.Clear();
            Console.WriteLine($"=== Welcome {currentUser.FirstName} ===");
            Console.WriteLine("1. Book Operations");
            Console.WriteLine("2. Author Operations");
            Console.WriteLine("3. Category Operations");
            Console.WriteLine("4. Borrow Operations");
            Console.WriteLine("5. User Management");
            Console.WriteLine("6. Logout");
            Console.Write("Select: ");

            var mainChoice = Console.ReadLine();

            switch (mainChoice)
            {
                case "1":
                    BookOperations(bookService, authorService, categoryService);
                    break;
                case "2":
                    AuthorOperations(authorService);
                    break;
                case "3":
                    CategoryOperations(categoryService);
                    break;
                case "4":
                    BorrowOperations(borrowService, bookService, currentUser.Id);
                    break;
                case "5":
                    UserManagement(userService, currentUser.Id);
                    break;
                case "6":
                    currentUser = null;
                    Console.WriteLine("Logged out successfully!");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static User? Login(IUserService userService)
    {
        try
        {
            Console.Clear();
            Console.WriteLine("=== LOGIN ===");
            Console.Write("Username: ");
            var username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            var password = Console.ReadLine() ?? "";

            var user = userService.Login(username, password);
            Console.WriteLine($"Welcome {user.FirstName}!");
            Console.ReadKey();
            return user;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.ReadKey();
            return null;
        }
    }

    static User? Register(IUserService userService)
    {
        try
        {
            Console.Clear();
            Console.WriteLine("=== REGISTER ===");
            Console.Write("First Name: ");
            var firstName = Console.ReadLine() ?? "";
            Console.Write("Last Name: ");
            var lastName = Console.ReadLine() ?? "";
            Console.Write("Username: ");
            var username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            var password = Console.ReadLine() ?? "";
            Console.Write("Email: ");
            var email = Console.ReadLine() ?? "";

            var user = userService.RegisterUser(firstName, lastName, username, password, email);

            Console.WriteLine("Registration successful! Please check your email for OTP.");
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine("=== EMAIL VERIFICATION ===");
            Console.Write("Enter OTP code from email: ");
            var otp = Console.ReadLine() ?? "";

            if (userService.VerifyEmail(email, otp))
            {
                Console.WriteLine("Email verified successfully! You can now login.");
            }
            else
            {
                Console.WriteLine("Invalid OTP code!");
            }
            Console.ReadKey();

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.ReadKey();
            return null;
        }
    }

    static void BookOperations(IBookService bookService, IAuthorService authorService, ICategoryService categoryService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BOOK OPERATIONS ===");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. View All Books");
            Console.WriteLine("3. Update Book");
            Console.WriteLine("4. Delete Book");
            Console.WriteLine("5. View Book by ID");
            Console.WriteLine("6. Search Books");
            Console.WriteLine("7. Back to Main Menu");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var authors = authorService.GetAllAuthors();
                    if (authors.Count == 0)
                    {
                        Console.WriteLine("No authors found! Create author first.");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("Available Authors:");
                    foreach (var author in authors)
                    {
                        Console.WriteLine($"ID: {author.Id}, Name: {author.FirstName} {author.LastName}");
                    }

                    var categories = categoryService.GetAllCategories();
                    if (categories.Count == 0)
                    {
                        Console.WriteLine("No categories found! Create category first.");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("Available Categories:");
                    foreach (var category in categories)
                    {
                        Console.WriteLine($"ID: {category.Id}, Name: {category.CategoryName}");
                    }

                    Console.Write("Book Title: ");
                    var title = Console.ReadLine() ?? "";
                    Console.Write("Author ID: ");
                    var authorId = int.TryParse(Console.ReadLine(), out int aId) ? aId : 0;
                    Console.Write("Category ID: ");
                    var categoryId = int.TryParse(Console.ReadLine(), out int cId) ? cId : 0;

                    var book = new Book { Title = title, AuthorId = authorId, CategoryId = categoryId };
                    var addedBook = bookService.AddBook(book);
                    Console.WriteLine($"Book added! ID: {addedBook.Id}");
                    break;

                case "2":
                    var books = bookService.GetAllBooks();
                    if (books.Count == 0)
                    {
                        Console.WriteLine("No books found!");
                    }
                    else
                    {
                        Console.WriteLine("All Books:");
                        foreach (var bookss in books)
                        {
                            Console.WriteLine($"ID: {bookss.Id}, Title: {bookss.Title}, AuthorID: {bookss.AuthorId}, CategoryID: {bookss.CategoryId}");
                        }
                    }
                    break;

                case "3":
                    Console.Write("Enter Book ID to update: ");
                    if (!int.TryParse(Console.ReadLine(), out int updateId) || updateId <= 0)
                    {
                        Console.WriteLine("Invalid Book ID!");
                        break;
                    }

                    var existingBook = bookService.GetBookById(updateId);
                    if (existingBook == null)
                    {
                        Console.WriteLine("Book not found!");
                        break;
                    }

                    Console.Write($"New Title (current: {existingBook.Title}): ");
                    var newTitle = Console.ReadLine() ?? existingBook.Title;
                    Console.Write($"New Author ID (current: {existingBook.AuthorId}): ");
                    var newAuthorId = int.TryParse(Console.ReadLine(), out int newAId) ? newAId : existingBook.AuthorId;
                    Console.Write($"New Category ID (current: {existingBook.CategoryId}): ");
                    var newCategoryId = int.TryParse(Console.ReadLine(), out int newCId) ? newCId : existingBook.CategoryId;

                    var updatedBook = new Book
                    {
                        Id = updateId,
                        Title = newTitle,
                        AuthorId = newAuthorId,
                        CategoryId = newCategoryId
                    };

                    var result = bookService.UpdateBook(updatedBook);
                    if (result != null)
                        Console.WriteLine("Book updated successfully!");
                    else
                        Console.WriteLine("Update failed!");
                    break;

                case "4":
                    Console.Write("Enter Book ID to delete: ");
                    if (!int.TryParse(Console.ReadLine(), out int deleteId) || deleteId <= 0)
                    {
                        Console.WriteLine("Invalid Book ID!");
                        break;
                    }

                    var isDeleted = bookService.DeleteBook(deleteId);
                    if (isDeleted)
                        Console.WriteLine("Book deleted successfully!");
                    else
                        Console.WriteLine("Book not found!");
                    break;

                case "5":
                    Console.Write("Enter Book ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int viewId) || viewId <= 0)
                    {
                        Console.WriteLine("Invalid Book ID!");
                        break;
                    }

                    var viewBook = bookService.GetBookById(viewId);
                    if (viewBook != null)
                    {
                        Console.WriteLine($"ID: {viewBook.Id}");
                        Console.WriteLine($"Title: {viewBook.Title}");
                        Console.WriteLine($"Author ID: {viewBook.AuthorId}");
                        Console.WriteLine($"Category ID: {viewBook.CategoryId}");
                    }
                    else
                    {
                        Console.WriteLine("Book not found!");
                    }
                    break;

                case "6":
                    Console.Write("Enter search term: ");
                    var searchTerm = Console.ReadLine() ?? "";
                    var foundBooks = bookService.GetAllBooks()
                        .Where(b => b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (foundBooks.Count == 0)
                    {
                        Console.WriteLine("No books found!");
                    }
                    else
                    {
                        Console.WriteLine("Found Books:");
                        foreach (var bookss in foundBooks)
                        {
                            Console.WriteLine($"ID: {bookss.Id}, Title: {bookss.Title}");
                        }
                    }
                    break;

                case "7":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.ReadKey();
        }
    }

    static void AuthorOperations(IAuthorService authorService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUTHOR OPERATIONS ===");
            Console.WriteLine("1. Add Author");
            Console.WriteLine("2. View All Authors");
            Console.WriteLine("3. Update Author");
            Console.WriteLine("4. Delete Author");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("First Name: ");
                    var firstName = Console.ReadLine() ?? "";
                    Console.Write("Last Name: ");
                    var lastName = Console.ReadLine() ?? "";

                    var author = new Author { FirstName = firstName, LastName = lastName };
                    var addedAuthor = authorService.AddAuthor(author);
                    Console.WriteLine($"Author added! ID: {addedAuthor.Id}");
                    break;

                case "2":
                    var authors = authorService.GetAllAuthors();
                    if (authors.Count == 0)
                    {
                        Console.WriteLine("No authors found!");
                    }
                    else
                    {
                        Console.WriteLine("All Authors:");
                        foreach (var auth in authors)
                        {
                            Console.WriteLine($"ID: {auth.Id}, Name: {auth.FirstName} {auth.LastName}");
                        }
                    }
                    break;

                case "3":
                    Console.Write("Enter Author ID to update: ");
                    if (!int.TryParse(Console.ReadLine(), out int updateId) || updateId <= 0)
                    {
                        Console.WriteLine("Invalid Author ID!");
                        break;
                    }

                    var existingAuthor = authorService.GetAuthorById(updateId);
                    if (existingAuthor == null)
                    {
                        Console.WriteLine("Author not found!");
                        break;
                    }

                    Console.Write($"New First Name (current: {existingAuthor.FirstName}): ");
                    var newFirstName = Console.ReadLine() ?? existingAuthor.FirstName;
                    Console.Write($"New Last Name (current: {existingAuthor.LastName}): ");
                    var newLastName = Console.ReadLine() ?? existingAuthor.LastName;

                    var updatedAuthor = new Author
                    {
                        Id = updateId,
                        FirstName = newFirstName,
                        LastName = newLastName
                    };

                    var result = authorService.UpdateAuthor(updatedAuthor);
                    if (result != null)
                        Console.WriteLine("Author updated successfully!");
                    else
                        Console.WriteLine("Update failed!");
                    break;

                case "4":
                    Console.Write("Enter Author ID to delete: ");
                    if (!int.TryParse(Console.ReadLine(), out int deleteId) || deleteId <= 0)
                    {
                        Console.WriteLine("Invalid Author ID!");
                        break;
                    }

                    var isDeleted = authorService.DeleteAuthor(deleteId);
                    if (isDeleted)
                        Console.WriteLine("Author deleted successfully!");
                    else
                        Console.WriteLine("Author not found!");
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.ReadKey();
        }
    }

    static void CategoryOperations(ICategoryService categoryService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CATEGORY OPERATIONS ===");
            Console.WriteLine("1. Add Category");
            Console.WriteLine("2. View All Categories");
            Console.WriteLine("3. Update Category");
            Console.WriteLine("4. Delete Category");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Category Name: ");
                    var categoryName = Console.ReadLine() ?? "";

                    var category = new Category { CategoryName = categoryName };
                    var addedCategory = categoryService.AddCategory(category);
                    Console.WriteLine($"Category added! ID: {addedCategory.Id}");
                    break;

                case "2":
                    var categories = categoryService.GetAllCategories();
                    if (categories.Count == 0)
                    {
                        Console.WriteLine("No categories found!");
                    }
                    else
                    {
                        Console.WriteLine("All Categories:");
                        foreach (var cat in categories)
                        {
                            Console.WriteLine($"ID: {cat.Id}, Name: {cat.CategoryName}");
                        }
                    }
                    break;

                case "3":
                    Console.Write("Enter Category ID to update: ");
                    if (!int.TryParse(Console.ReadLine(), out int updateId) || updateId <= 0)
                    {
                        Console.WriteLine("Invalid Category ID!");
                        break;
                    }

                    var existingCategory = categoryService.GetCategoryById(updateId);
                    if (existingCategory == null)
                    {
                        Console.WriteLine("Category not found!");
                        break;
                    }

                    Console.Write($"New Category Name (current: {existingCategory.CategoryName}): ");
                    var newName = Console.ReadLine() ?? existingCategory.CategoryName;

                    var updatedCategory = new Category
                    {
                        Id = updateId,
                        CategoryName = newName
                    };

                    var result = categoryService.UpdateCategory(updatedCategory);
                    if (result != null)
                        Console.WriteLine("Category updated successfully!");
                    else
                        Console.WriteLine("Update failed!");
                    break;

                case "4":
                    Console.Write("Enter Category ID to delete: ");
                    if (!int.TryParse(Console.ReadLine(), out int deleteId) || deleteId <= 0)
                    {
                        Console.WriteLine("Invalid Category ID!");
                        break;
                    }

                    var isDeleted = categoryService.DeleteCategory(deleteId);
                    if (isDeleted)
                        Console.WriteLine("Category deleted successfully!");
                    else
                        Console.WriteLine("Category not found!");
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.ReadKey();
        }
    }

    static void BorrowOperations(IBorrowService borrowService, IBookService bookService, int userId)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== BORROW OPERATIONS ===");
            Console.WriteLine("1. Borrow Book");
            Console.WriteLine("2. Return Book");
            Console.WriteLine("3. View My Borrows");
            Console.WriteLine("4. View All Borrows");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var books = bookService.GetAllBooks();
                    if (books.Count == 0)
                    {
                        Console.WriteLine("No books available!");
                        break;
                    }

                    Console.WriteLine("Available Books:");
                    foreach (var book in books)
                    {
                        Console.WriteLine($"ID: {book.Id}, Title: {book.Title}");
                    }

                    Console.Write("Enter Book ID to borrow: ");
                    if (!int.TryParse(Console.ReadLine(), out int bookId) || bookId <= 0)
                    {
                        Console.WriteLine("Invalid Book ID!");
                        break;
                    }

                    var borrow = borrowService.BorrowBook(bookId, userId);
                    Console.WriteLine($"Book borrowed! Borrow ID: {borrow.Id}");
                    break;

                case "2":
                    Console.Write("Enter Borrow ID to return: ");
                    if (!int.TryParse(Console.ReadLine(), out int borrowId) || borrowId <= 0)
                    {
                        Console.WriteLine("Invalid Borrow ID!");
                        break;
                    }

                    var returned = borrowService.ReturnBook(borrowId);
                    if (returned != null)
                        Console.WriteLine("Book returned successfully!");
                    else
                        Console.WriteLine("Borrow not found!");
                    break;

                case "3":
                    var userBorrows = borrowService.GetBorrowsByUserId(userId);
                    if (userBorrows.Count == 0)
                    {
                        Console.WriteLine("No borrows found!");
                    }
                    else
                    {
                        Console.WriteLine("Your Borrows:");
                        foreach (var borrowItem in userBorrows)
                        {
                            var status = borrowItem.ReturnDate == null ? "Active" : "Returned";
                            Console.WriteLine($"ID: {borrowItem.Id}, Book ID: {borrowItem.BookId}, Status: {status}, Date: {borrowItem.BorrowDate}");
                        }
                    }
                    break;

                case "4":
                    var allBorrows = borrowService.GetAllBorrows();
                    if (allBorrows.Count == 0)
                    {
                        Console.WriteLine("No borrows found!");
                    }
                    else
                    {
                        Console.WriteLine("All Borrows:");
                        foreach (var borrowItem in allBorrows)
                        {
                            var status = borrowItem.ReturnDate == null ? "Active" : "Returned";
                            Console.WriteLine($"ID: {borrowItem.Id}, User ID: {borrowItem.UserId}, Book ID: {borrowItem.BookId}, Status: {status}");
                        }
                    }
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.ReadKey();
        }
    }

    static void UserManagement(IUserService userService, int currentUserId)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== USER MANAGEMENT ===");
            Console.WriteLine("1. View All Users");
            Console.WriteLine("2. View My Profile");
            Console.WriteLine("3. Update My Profile");
            Console.WriteLine("4. Back to Main Menu");
            Console.Write("Select: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var users = userService.GetAllUsers();
                    if (users.Count == 0)
                    {
                        Console.WriteLine("No users found!");
                    }
                    else
                    {
                        Console.WriteLine("All Users:");
                        foreach (var userss in users)
                        {
                            Console.WriteLine($"ID: {userss.Id}, Name: {userss.FirstName} {userss.LastName}, Email: {userss.Email}, Verified: {userss.IsEmailVerified}");
                        }
                    }
                    break;

                case "2":
                    var user = userService.GetUserById(currentUserId);
                    if (user != null)
                    {
                        Console.WriteLine("Your Profile:");
                        Console.WriteLine($"ID: {user.Id}");
                        Console.WriteLine($"Name: {user.FirstName} {user.LastName}");
                        Console.WriteLine($"Username: {user.Username}");
                        Console.WriteLine($"Email: {user.Email}");
                        Console.WriteLine($"Email Verified: {user.IsEmailVerified}");
                    }
                    else
                    {
                        Console.WriteLine("User not found!");
                    }
                    break;

                case "3":
                    var currentUser = userService.GetUserById(currentUserId);
                    if (currentUser == null)
                    {
                        Console.WriteLine("User not found!");
                        break;
                    }

                    Console.Write($"New First Name (current: {currentUser.FirstName}): ");
                    var newFirstName = Console.ReadLine() ?? currentUser.FirstName;
                    Console.Write($"New Last Name (current: {currentUser.LastName}): ");
                    var newLastName = Console.ReadLine() ?? currentUser.LastName;
                    Console.Write($"New Email (current: {currentUser.Email}): ");
                    var newEmail = Console.ReadLine() ?? currentUser.Email;

                    var updatedUser = new User
                    {
                        Id = currentUserId,
                        FirstName = newFirstName,
                        LastName = newLastName,
                        Email = newEmail,
                        Username = currentUser.Username,
                        PasswordHash = currentUser.PasswordHash
                    };

                    var result = userService.UpdateUser(updatedUser);
                    if (result != null)
                        Console.WriteLine("Profile updated successfully!");
                    else
                        Console.WriteLine("Update failed!");
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.ReadKey();
        }
    }
}