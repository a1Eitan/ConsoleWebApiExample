// מייבא טיפוסים בסיסיים של .NET לשימוש במחלקות השירות.
using System;
// מייבא טיפוסים של אוספים, כגון רשימת משימות מסוג List<T>.
using System.Collections.Generic;
// מייבא את מתקן הסידור והפירוש של נתוני JSON.
using System.Text.Json;

namespace ConsoleApp4
{
    /// <summary>מייצג תשובה אחידה מפעולת שירות ומכיל נתונים, הצלחה והודעת שגיאה.</summary>
    /// <typeparam name="T">סוג הנתון המוחזר בהצלחה מפעולת השירות.</typeparam>
    public class ServiceResponse<T>
    {
        /// <summary>הנתון המוחזר מפעולת השירות; הערך יהיה null בעת כישלון.</summary>
        public T Data { get; set; }

        /// <summary>מציין אם פעולת השירות הסתיימה בהצלחה.</summary>
        public bool IsSuccess { get; set; }

        /// <summary>מכיל הודעת שגיאה מפעולה שנכשלה, או null בהצלחה.</summary>
        public string ErrorMessage { get; set; }
    }

    /// <summary>מספק פעולות HTTP אסינכרוניות לשליפה ויצירה של משימות ופוסטים.</summary>
    public class Service
    {
        /// <summary>כתובת הבסיס של ה-API שאליה נשלחות כל הבקשות.</summary>
        const string baseUrl = "https://jsonplaceholder.typicode.com";

        /// <summary>לקוח HTTP המשמש לשליחת בקשות GET ו-POST.</summary>
        private HttpClient _httpClient;

        /// <summary>הגדרות JSON המשמשות לסידור נתונים ולפירוש תגובות רשת.</summary>
        private JsonSerializerOptions _jsonOptions;

        /// <summary>מאתחל את לקוח HTTP ואת אפשרויות סדרת JSON של השירות.</summary>
        public Service()
        {
            // יוצר לקוח HTTP חדש לשימוש בפעולות המחלקה.
            _httpClient = new HttpClient();
            // קובע את כתובת הבסיס של הלקוח בהתאם לכתובת ה-API.
            _httpClient.BaseAddress = new Uri(baseUrl);

            // מגדיר הגדרות JSON ברירת מחדל המתאימות לנתוני רשת.
            // JsonSerializerDefaults.Web מאפשר שמות ושמירת מידע בפורמט JSON נפוץ ליישומי אינטרנט.
            _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        }

        // ----------------------------------- הפעולות מהשאלות ----------------------------------------------
        public async Task<List<User>> GetUsersAsync()
        {
            HttpResponseMessage response = await _httpClient.GetAsync("/users");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                List<User> users = JsonSerializer.Deserialize<List<User>>(json, _jsonOptions);
                return users;
            }
            else
            {
                throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
            }
        }
        public async Task<User> GetUserByIdAsync(int id)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"/users/{id}");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                User user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
                return user;
            }
            else
            {
                throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
            }
        }
        public async Task<string> DeleteUserByIdAsync(int id)
        {
            using HttpResponseMessage response = await _httpClient.DeleteAsync($"/users/{id}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }


        /// <summary>מבצע בקשת GET ומחזיר את כל משימות Todo מה-API.</summary>
        /// <returns>רשימת משימות המתקבלת מה-API, או null אם הבקשה נכשלה.</returns>
        public async Task<List<Todo>> GetTodosAsync()
        {
            // מגן על שליחת הבקשה ופירוש התגובה מפני חריגות שלא נדרש לזרוק למעלה.
            try
            {
                // שולח בקשת GET לנתיב המשימות וממתין לתגובה.
                HttpResponseMessage response = await _httpClient.GetAsync("/Todos");

                // בודק שהתגובה מהשרת מציינת הצלחה.
                if (response.IsSuccessStatusCode)
                {
                    // קורא את תוכן התגובה כמחרוזת JSON.
                    string json = await response.Content.ReadAsStringAsync();
                    // מפרש את המחרוזת לרשימה של אובייקטים מסוג Todo.
                    List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(json, _jsonOptions);
                    // מחזיר את הרשימה המפורשת לקריאה שמחוץ לשירות.
                    return todos;
                }
                // כאשר התגובה אינה מוצלחת, יוצר חריגה הכוללת את קוד המצב ופרטיו.
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
                }
            }
            // תופס חריגות של רשת, HTTP או פירוש JSON ומסיים את הפעולה במצב כישלון.
            catch (Exception ex)
            {
                // מציג את הודעת החריגה במסוף כדי לתעד את הכישלון.
                Console.WriteLine(ex.Message);

                // מחזיר null כדי לציין שהשליפה לא הצליחה.
                return null;
            }
        }

        /// <summary>מבצע בקשת GET ומחזיר פוסט בודד לפי מזהה.</summary>
        /// <param name="id">המזהה המספרי של הפוסט המבוקש.</param>
        /// <returns>אובייקט Post המתקבל מה-API, או null אם הבקשה נכשלה.</returns>
        public async Task<Post> GetPostsByIdAsync(int id)
        {
            // מגן על הבקשה, קריאת התגובה ופירוש JSON מפני חריגות.
            try
            {
                // שולח בקשת GET לנתיב הפוסט ומתבונן במזהה שסופק.
                HttpResponseMessage response = await _httpClient.GetAsync($"/posts/{id}");

                // בודק אם קוד המצב מציין שהבקשה הצליחה.
                if (response.IsSuccessStatusCode)
                {
                    // קורא את גוף התגובה כמחרוזת JSON.
                    string json = await response.Content.ReadAsStringAsync();
                    // מפרש את JSON לאובייקט Post.
                    Post post = JsonSerializer.Deserialize<Post>(json, _jsonOptions);
                    // מחזיר את הפוסט שהתפרש לקורא הפעולה.
                    return post;
                }
                // יוצר חריגה מפורטת כשקוד המצב אינו מציין הצלחה.
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
                }
            }
            // תופס כל חריגה אפשרית במהלך שליפת הפוסט.
            catch (Exception ex)
            {
                // מדפיס את ההודעה של החריגה למסוף.
                Console.WriteLine(ex.Message);
                // מחזיר null כדי לסמן שלא התקבל פוסט תקין.
                return null;
            }
        }

        /// <summary>יוצר משימת Todo חדשה באמצעות בקשת POST ומחזיר תוצאת פעולה אחידה.</summary>
        /// <param name="todo">פרטי המשימה החדשה שנשלחים ל-API.</param>
        /// <returns>תשובה הכוללת את המשימה שנוצרה או הודעת שגיאה מפורטת.</returns>
        public async Task<ServiceResponse<Todo>> CreateTodo(Todo todo)
        {
            // מסדר את אובייקט המשימה לנתוני JSON בהתאם להגדרות השירות.
            string json = JsonSerializer.Serialize(todo, _jsonOptions);
            // בונה תוכן HTTP מסוג JSON לקודד UTF-8 עבור גוף בקשת POST.
            StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            // מגן על שליחת הבקשה ופירוש התגובה מפני חריגות.
            try
            {
                // שולח את תוכן המשימה לנתיב ומשתמש בבקשת POST.
                HttpResponseMessage response = await _httpClient.PostAsync("/Todos", content);

                // בודק אם השרת אישר את יצירת המשימה.
                if (response.IsSuccessStatusCode)
                {
                    // קורא את תוכן התגובה לאחר יצירת המשימה.
                    string responseContent = await response.Content.ReadAsStringAsync();
                    // מפרש את התגובה לאובייקט Todo שכולל את המזהה שנוצר.
                    todo = JsonSerializer.Deserialize<Todo>(responseContent, _jsonOptions);

                    // מחזיר תשובת הצלחה ובתוכה את המשימה המפורשת.
                    return new ServiceResponse<Todo>
                    {
                        // מציב את המשימה המפורשת בשדה הנתונים של התגובה.
                        Data = todo,
                        // מסמן שהפעולה הצליחה.
                        IsSuccess = true,
                        // אין הודעת שגיאה כאשר הפעולה הצליחה.
                        ErrorMessage = null
                    };
                }
                // מטפל בתגובה שלא הצליחה לפי קוד המצב שהוחזר.
                else
                {
                    // מחזיר תשובת כישלון עם קוד המצב והטקסט המתאים לו.
                    return new ServiceResponse<Todo>
                    {
                        // אין נתון משימה בהצלחה מלאה בעת כישלון.
                        Data = null,
                        // מסמן שהפעולה לא הצליחה.
                        IsSuccess = false,
                        // בונה הודעת שגיאה המכילה קוד מספרי ומצב HTTP.
                        ErrorMessage = $"Error:{((int)response.StatusCode)}- {response.StatusCode}"
                    };
                }
            }
            // תופס חריגה שעלולה להתרחש בשליחה או בפירוש התגובה.
            catch (Exception ex)
            {
                // מחזיר תשובת כישלון שמכילה את הודעת החריגה.
                return new ServiceResponse<Todo>
                {
                    // אין נתונים זמינים כאשר התהליך נכשל.
                    Data = null,
                    // מסמן שהפעולה נכשלה.
                    IsSuccess = false,
                    // מעביר את הודעת החריגה למבקש לצורך הצגה או רישום.
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
