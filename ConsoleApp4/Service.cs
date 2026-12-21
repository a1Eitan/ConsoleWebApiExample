using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ConsoleApp4
{
   public class ServiceResponse<T>
    {
        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class Service
    {
        /// <summary>
        /// תכונות :
        /// baseUrl: כתובת הבסיס של ה-API שממנה נשלחים הבקשות.
        /// _httpClient: מופע של HttpClient המשמש לשליחת בקשות HTTP.
        /// _jsonOptions: אפשרויות הסידור של JsonSerializer, שמגדירות את אופן הסידור והפירוש של הנתונים.
        // </summary>
        const string baseUrl = "https://jsonplaceholder.typicode.com";
        private  HttpClient _httpClient;
        private  JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// פעולה בונה של המחלקה Service, שמאתחלת את ה-HttpClient ואת אפשרויות הסידור של JsonSerializer.
        /// </summary>
        public Service()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl);
            // הגדרת אפשרויות הסידור של JsonSerializer
            // JsonSerializerDefaults.Web מאפשרת סידור ופירוש של נתונים בפורמט JSON בצורה שמתאימה ליישומי רשת.

            _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            
        }

        /// <summary>
        /// פעולה אסינכרונית שמבצעת בקשת GET ל-API כדי לקבל רשימת משימות Todo.
        /// </summary>
        /// <returns>רשימת משימות Todo</returns>
        public async Task<List<Todo>> GetTodosAsync()
        {
            try
            {
                // שליחת בקשת GET לנתיב "/Todos" ב-API
                HttpResponseMessage response = await _httpClient.GetAsync("/Todos");
                // בדיקה אם הבקשה הצליחה (סטטוס קוד 200)
                if (response.IsSuccessStatusCode)
                {
                    // קריאת תוכן התגובה כטקסט
                    string json = await response.Content.ReadAsStringAsync();
                    // סידור הנתונים שהתקבלו לפורמט JSON והמרתם לרשימת משימות Todo
                    List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(json, _jsonOptions);
                    // החזרת רשימת המשימות שהתקבלה
                    return todos;
                }
                // אם הבקשה נכשלה, זריקת חריגה עם פרטי השגיאה
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
                }
            }
            /// טיפול בחריגות שמתרחשות במהלך הבקשה או הסידור של הנתונים
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
                return null;
            }
        }

        /// <summary>
        /// פעולה אסינכרונית שמבצעת בקשת GET ל-API כדי לקבל פוסט לפי מזהה.
        /// </summary>
        /// <param name="id">מזהה הפוסט</param>
        /// <returns>הפוסט שהתקבל</returns>
        public async Task<Post> GetPostsByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"/posts/{id}");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    Post post = JsonSerializer.Deserialize<Post>(json, _jsonOptions);
                    return post;
                }
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}- {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<ServiceResponse<Todo>> CreateTodo(Todo todo)
        {
            string json=JsonSerializer.Serialize(todo, _jsonOptions);
            StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync("/Todos", content);
                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    todo = JsonSerializer.Deserialize<Todo>(responseContent, _jsonOptions);
                    return new ServiceResponse<Todo>
                    {
                        Data = todo,
                        IsSuccess = true,
                        ErrorMessage = null
                    };
                }
                else
                {

                  return new ServiceResponse<Todo>
                  {
                      Data = null,
                      IsSuccess = false,
                      ErrorMessage = $"Error:{((int)response.StatusCode)}- {response.StatusCode}"
                  };
                }
            }
            catch(Exception ex)
            {
                return new ServiceResponse<Todo>
                {
                    Data = null,
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
            

        }



    }
}
