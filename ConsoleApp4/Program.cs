using System.Text.Json;
namespace ConsoleApp4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region דוגמאות של סידור ופירוש של נתונים בפורמט JSON
            //Todo task = new Todo
            //{
            //    UserId = 1,
            //    Id = 1,
            //    TitleTodo = "Buy groceries",
            //    Completed = true,
            //   // Details = "Milk, eggs, bread"
            //};
            //JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            //string json= JsonSerializer.Serialize(task,options);
            //Console.WriteLine(json);

            //Todo t2 = JsonSerializer.Deserialize<Todo>(json,options);
            //Console.WriteLine(t2.Id);
            //Console.WriteLine(t2.TitleTodo);
            //Console.WriteLine(t2.Completed);
            #endregion
           
            
            // יצירת מופע של המחלקה Service
            Service service = new Service();
            // קריאה לפעולה GetTodosAsync כדי לקבל את רשימת המשימות Todo
            List<Todo> todos = await service.GetTodosAsync();
            // בדיקה אם הרשימה שהתקבלה היא null (כלומר, לא התקבלה רשימת משימות)
            if (todos==null)
            {
                Console.WriteLine("Failed to retrieve todos.");
                return;
            }
            // הדפסת פרטי כל משימה ברשימת המשימות שהתקבלה
            foreach (Todo t in todos.Where(t=>t.Completed==false))
                Console.WriteLine($"Id: {t.Id}, Title: {t.TitleTodo}, Completed: {t.Completed}");

            Console.WriteLine("------------------------------------------");
            Post p = await service.GetPostsByIdAsync(3);
            Console.WriteLine($"Id: {p.Id}, Title: {p.Title}, Body: {p.Body}");
        }
    }
}
