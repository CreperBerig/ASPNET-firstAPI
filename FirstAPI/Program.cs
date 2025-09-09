using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FirstAPI
{
    public class Program
    {


        public static async Task Main(string[] args)
        {
            List<UserBase> users = new List<UserBase>
            {
                new User {Name = "Alice", Age = 30 },
                new User {Name = "Bob", Age = 25 },
                new User {Name = "Charlie", Age = 20 }
            };
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      policy
                                      .WithOrigins("http://127.0.0.1:3000")
                                      .AllowAnyHeader()
                                      .AllowAnyMethod();
                                  });
            });
            var app = builder.Build();

            app.UseCors(MyAllowSpecificOrigins);

            app.MapGet("/api/users", async () => await GetAllUsers(users));
            app.MapGet("/api/users/{id:int}", async (int id) => await GetUserById(users, id));
            app.MapPost("/api/users", async (UserBase userData) => await CreateUser(users, userData));
            app.MapPut("/api/users", async (UserBase userData) => await UpdateUser(users, userData));
            app.MapDelete("/api/users/{id:int}", async (int id) => await DeleteUser(users, id));

            app.MapGet("/", () =>
            {
                var str = new StringBuilder();
                str.Append("<h1>Simple API</h1>" +
                    "<h3>Доступные пашруты: </h3><ul>" +
                    "<li>GET: /api/users</li>" +
                    "<li>GET: /api/users/:id</li>" +
                    "<li>POST: /api/users</li>" +
                    "<li>PUT: /api/users</li>" +
                    "<li>DELETE: /api/users/:id</li>" +
                    "</ul>");
                str.Append("<h1>Данные:</h1>");
                foreach (var user in users)
                {
                    str.Append($"<p>Id: {user.Id}, Name: {user.Name}, Age: {user.Age}</p>");
                }

                return Results.Text(str.ToString(), "text/html", Encoding.UTF8);
            });

            app.Run();
        }

        private static async Task<IResult> GetAllUsers(List<UserBase> users)
        {
            try
            {
                return Results.Json(new ResponseHandler
                {
                    Message = "Данные пользователей успешно получены",
                    Data = users
                }, statusCode: 200);
            }
            catch (Exception ex)
            {
                return Results.Json(new ErrorHandler
                { Message = $"Произошла ошибка при получние данных пользователей {ex.Message}" }, statusCode: 500);
            }
        }
        private static async Task<IResult> GetUserById(List<UserBase> users, int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    return Results.Json(new ResponseHandler
                    {
                        Message = "Данные пользователя успешно получены",
                        Data = user
                    }, statusCode: 200);
                }
                else
                {
                    return Results.Json(new ErrorHandler
                    { Message = "Пользователь не найден" }, statusCode: 404);
                }
            }
            catch (Exception ex)
            {
                return Results.Json(new ErrorHandler
                { Message = $"Произошла ошибка при получние данных пользователя {ex.Message}" }, statusCode: 500);
            }
        }
        private static async Task<IResult> CreateUser(List<UserBase> users, UserBase userData)
        {
            try
            {
                if (userData != null)
                {
                    users.Add(new User { Name = userData.Name, Age = userData.Age});
                    return Results.Json(new ResponseHandler
                    {
                        Message = "Пользователь успешно добавлен",
                        Data = users.Last()
                    }, statusCode: 201);
                }
                else
                {
                    return Results.Json(new ErrorHandler
                    { Message = "Некорректные данные пользователя" }, statusCode: 400);
                }
            }
            catch (Exception ex)
            {
                return Results.Json(new ErrorHandler
                { Message = $"Произошла ошибка при добавление пользователя {ex.Message}" }, statusCode: 500);
            }
        }
        private static async Task<IResult> UpdateUser(List<UserBase> users, UserBase userData)
        {
            try
            {
                if (userData != null)
                {
                    var user = users.FirstOrDefault(u => u.Id == userData.Id);
                    if (user != null)
                    {
                        user.Name = userData.Name;
                        user.Age = userData.Age;
                        return Results.Json(new ResponseHandler
                        {
                            Message = "Данные пользователя успешно обновлены",
                            Data = user
                        }, statusCode: 200);
                    }
                    else
                    {
                        return Results.Json(new ErrorHandler
                        { Message = "Пользователь не найден" }, statusCode: 404);
                    }
                }
                else
                {
                    return Results.Json(new ErrorHandler
                    { Message = "Нет данных о пользователе" }, statusCode: 404);
                }
            }
            catch (Exception ex)
            {
                return Results.Json(new ErrorHandler
                { Message = $"Произошла ошибка при обновление данных пользователя {ex.Message}" }, statusCode: 500);
            }
        }
        private static async Task<IResult> DeleteUser(List<UserBase> users, int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user != null)
                {
                    users.Remove(user);
                    return Results.Json(new ResponseHandler
                    {
                        Message = "Пользователь успешно удален",
                        Data = user
                    }, statusCode: 200);
                }
                else
                {
                    return Results.Json(new ErrorHandler
                    { Message = "Пользователь не найден" }, statusCode: 404);
                }
            }
            catch (Exception ex)
            {
                return Results.Json(new ErrorHandler
                { Message = $"Произошла ошибка при удаление пользователя {ex.Message}" }, statusCode: 500);
            }
        }
    }
}
