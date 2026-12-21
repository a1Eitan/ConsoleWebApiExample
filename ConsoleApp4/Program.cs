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
            try
            {
                Todo t = null;
                Console.WriteLine(t.Id);
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine( $"t is null: {ex.Message}");
            }
                        
                        // יצירת מופע של המחלקה Service
                        Service service = new Service();
            
                        /*
                        #region Getters Services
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
                        #endregion
                    }
                }
            }
            */
                        #region Post Services
                        // יצירת מופע של Todo חדש
                        Todo newTodo = new Todo
                        {
                            UserId = 1,
                            TitleTodo = "Learn C#",
                            Completed = false
                        };
                        // קריאה לפעולה CreateTodo כדי לשלוח את המשימה החדשה ל-API
            ServiceResponse<Todo> response = await service.CreateTodo(newTodo);
            // בדיקה אם הפעולה הצליחה והדפסת פרטי המשימה שנוצרה או הודעת שגיאה
            if (response.IsSuccess)
            {
                Console.WriteLine($"Created Todo: Id: {response.Data.Id}, Title: {response.Data.TitleTodo}, Completed: {response.Data.Completed}");
            }
            else
            {
                Console.WriteLine($"Failed to create todo. Error: {response.ErrorMessage}");
            }
            #endregion
        }
    }
}