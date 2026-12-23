// מייבא את מערכת JSON לצורך דוגמאות הסידור והפירוש של נתונים שהוגדרו בקובץ.
using System.Text.Json;

// מרחב השמות ConsoleApp4 מכיל את מחלקות האפליקציה של פרויקט הקונסול.
namespace ConsoleApp4
{

    internal class Program
    {

        static async Task Main(string[] args)
        {
            // אזור הדוגמה מציג דוגמאות מוכנות לסידור ושליפה של נתוני Todo באמצעות JSON.
            #region דוגמאות של סידור ופירוש של נתונים בפורמט JSON
            Todo task = new Todo // מגדיר משתנה Todo חדש לשימוש בדוגמת הסידור.
            { // פותח את מאתחל האובייקט של המשימה.
                UserId = 1, // קובע את מזהה המשתמש המשויך למשימה.
                Id = 1, // קובע את מזהה המשימה.
                TitleTodo = "Buy groceries", // קובע את כותרת המשימה.
                Completed = true, // קובע שהמשימה הושלמה.
                Details = "Milk, eggs, bread" // שדה פרטים שלא הוגדר כרגע בדוגמה.
            }; // סוגר את מאתחל האובייקט ומשלים את יצירת המשימה.
            JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web); // מגדיר אפשרויות JSON המתאימות לנתוני רשת.
            string json = JsonSerializer.Serialize(task, options); // מסדר את אובייקט המשימה למחרוזת JSON.
            Console.WriteLine(json); // מדפיס את מחרוזת JSON לדוגמה.

            Todo t2 = JsonSerializer.Deserialize<Todo>(json, options); // מפרש את מחרוזת JSON חזרה לאובייקט Todo.
            Console.WriteLine(t2.Id); // מדפיס את מזהה המשימה שהתפרשה.
            Console.WriteLine(t2.TitleTodo); // מדפיס את כותרת המשימה שהתפרשה.
            Console.WriteLine(t2.Completed); // מדפיס את מצב ההשלמה של המשימה שהתפרשה.
            #endregion // סוגר את אזור דוגמאות JSON.


            // ----------------------------------- כל הבדיקות של המשימה ----------------------------------------------
            List<User> users = await new Service().GetUsersAsync();
            Console.WriteLine("Users:");
            foreach (User u in users)
            {
                Console.WriteLine($"Id: {u.Id}, Name: {u.Name}, Username: {u.Username}, Email: {u.Email}");
            }
            User user = await new Service().GetUserByIdAsync(1);
            Console.WriteLine($"User with id 1: {user.Name}");
            Console.WriteLine(await new Service().DeleteUserByIdAsync(1));


            // יוצר מופע של מחלקת השירות לצורך שליחת בקשות ל-API.
            Service service = new Service();


            // אזור הפעולות הממתינות לשימוש עבור שליפת רשומות מה-API.
            #region Getters Services
            // קורא לפעולת השירות וממתין לקבלת רשימת המשימות.
            List<Todo> todos = await service.GetTodosAsync();
            // בודק שהרשימה התקבלה ולא הוחזרה כערך null.
            if (todos == null)
            {
                // מודיע שהשליפה נכשלה ורשימת משימות לא התקבלה.
                Console.WriteLine("Failed to retrieve todos.");
                // מפסיק את הריצה הנוכחית כדי למנוע עיבוד רשימה ריקה.
                return;
            }
            // עובר על המשימות שלא הושלמו ומציג את פרטיהן.
            foreach (Todo t in todos.Where(t => t.Completed == false))
                // מדפיס את מזהה המשימה, הכותרת ומצב ההשלמה שלה.
                Console.WriteLine($"Id: {t.Id}, Title: {t.TitleTodo}, Completed: {t.Completed}");

            // מדפיס קו הפרדה לפני הצגת הפוסט הבא.
            Console.WriteLine("------------------------------------------");
            // מבקש את הפוסט שמספר המזהה שלו הוא 3.
            Post p = await service.GetPostsByIdAsync(3);
            // מדפיס את פרטי הפוסט שהתפרש מה-API.
            Console.WriteLine($"Id: {p.Id}, Title: {p.Title}, Body: {p.Body}");
            #endregion // סוגר את אזור פעולות השליפה.




            // אזור הפעולות שיוצר משימה חדשה ושולח אותה ל-API.
            #region Post Services
            // יוצר מופע Todo חדש ומאתחל את כל ערכי התצורה הדרושים לשליחה.
            Todo newTodo = new Todo
            {
                // קובע את מזהה המשתמש שיוצר את המשימה.
                UserId = 1,
                // קובע את כותרת המשימה החדשה.
                TitleTodo = "Learn C#",
                // קובע שהמשימה החדשה טרם הושלמה.
                Completed = false
            };

            // שולח את המשימה החדשה לשירות וממתין לתגובת השירות.
            ServiceResponse<Todo> response = await service.CreateTodo(newTodo);

            // בודק בדגל התגובה אם יצירת המשימה הסתיימה בהצלחה.
            if (response.IsSuccess)
            {
                // מדפיס את הנתונים של המשימה שנוצרה בתגובה מה-API.
                Console.WriteLine($"Created Todo: Id: {response.Data.Id}, Title: {response.Data.TitleTodo}, Completed: {response.Data.Completed}");
            }
            else
            {
                // מדפיס הודעת כישלון ואת פירוט השגיאה שהוחזר.
                Console.WriteLine($"Failed to create todo. Error: {response.ErrorMessage}");
            }
            #endregion // סוגר את אזור פעולות יצירת המשימה.
        }
    }
}
