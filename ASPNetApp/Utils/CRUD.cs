using ASPNetApp.Models;


namespace ASPNetApp.Utils
{
    public class CRUD
    {
        static List<Debtor> users = new List<Debtor>
{
    new() { Id = Guid.NewGuid().ToString(), Name = "Tom", Debt = 100 },
    new() { Id = Guid.NewGuid().ToString(), Name = "Joe", Debt = 500 },
    new() { Id = Guid.NewGuid().ToString(), Name = "Sam", Debt = 100 }
};
        // получение всех пользователей
        public static async Task GetAllDebtor(HttpResponse response)
        {
            await response.WriteAsJsonAsync(users);
        }
        // получение одного пользователя по id
        public static async Task GetDebtor(string? id, HttpResponse response)
        {
            // получаем пользователя по id
            Debtor? user = users.FirstOrDefault((u) => u.Id == id);
            // если пользователь найден, отправляем его
            if (user != null)
                await response.WriteAsJsonAsync(user);
            // если не найден, отправляем статусный код и сообщение об ошибке
            else
            {
                response.StatusCode = 404;
                await response.WriteAsJsonAsync(new { message = "Пользователь не найден" });
            }
        }

        public static async Task DeleteDebtor(string? id, HttpResponse response)
        {
            // получаем пользователя по id
            Debtor? user = users.FirstOrDefault((u) => u.Id == id);
            // если пользователь найден, удаляем его
            if (user != null)
            {
                users.Remove(user);
                await response.WriteAsJsonAsync(user);
            }
            // если не найден, отправляем статусный код и сообщение об ошибке
            else
            {
                response.StatusCode = 404;
                await response.WriteAsJsonAsync(new { message = "Пользователь не найден" });
            }
        }

        public static async Task CreateDebtor(HttpResponse response, HttpRequest request)
        {
            try
            {
                var now = DateOnly.FromDateTime(DateTime.Now);
                // получаем данные пользователя
                var user = await request.ReadFromJsonAsync<Debtor>();
                if (user != null)
                {
                    // устанавливаем id для нового пользователя
                    user.Id = Guid.NewGuid().ToString();
                    user.Date = now;
                    // добавляем пользователя в список
                    users.Add(user);
                    await response.WriteAsJsonAsync(user);
                }
                else
                {
                    throw new Exception("Некорректные данные");
                }
            }
            catch (Exception)
            {
                response.StatusCode = 400;
                await response.WriteAsJsonAsync(new { message = "Некорректные данные" });
            }
        }

        public static async Task UpdateDebtor(HttpResponse response, HttpRequest request)
        {
            try
            {
                // получаем данные пользователя
                Debtor? userData = await request.ReadFromJsonAsync<Debtor>();
                if (userData != null)
                {
                    // получаем пользователя по id
                    var user = users.FirstOrDefault(u => u.Id == userData.Id);
                    // если пользователь найден, изменяем его данные и отправляем обратно клиенту
                    if (user != null)
                    {
                        user.Debt = userData.Debt;
                        user.Name = userData.Name;
                        await response.WriteAsJsonAsync(user);
                    }
                    else
                    {
                        response.StatusCode = 404;
                        await response.WriteAsJsonAsync(new { message = "Пользователь не найден" });
                    }
                }
                else
                {
                    throw new Exception("Некорректные данные");
                }
            }
            catch (Exception)
            {
                response.StatusCode = 400;
                await response.WriteAsJsonAsync(new { message = "Некорректные данные" });
            }
        }
    }
}
