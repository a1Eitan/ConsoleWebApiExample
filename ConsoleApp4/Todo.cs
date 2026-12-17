using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp4
{
    public class Todo
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string? TitleTodo { get; set; }
        public bool Completed { get; set; }

        /// <summary>
        /// Gets or sets the details of the todo item.
        /// </summary>
        [JsonIgnore]
        public string Details { get; set; }
    }
}
