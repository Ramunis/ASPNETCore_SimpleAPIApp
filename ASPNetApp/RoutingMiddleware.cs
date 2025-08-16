using ASPNetApp.Utils;
using System.Text.RegularExpressions;

namespace ASPNetApp
{
    public class RoutingMiddleware
    {
        public RoutingMiddleware(RequestDelegate _)
        {
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var response = context.Response;
            var request = context.Request;
            var path = request.Path;
            //string expressionForNumber = "^/api/users/([0-9]+)$";   // если id представляет число

            // 2e752824-1657-4c7f-844b-6ec2e168e99c
            string expressionForGuid = @"^/api/users/\w{8}-\w{4}-\w{4}-\w{4}-\w{12}$";
            if (path == "/api/users" && request.Method == "GET")
            {
                await CRUD.GetAllDebtor(response);
            }
            else if (Regex.IsMatch(path, expressionForGuid) && request.Method == "GET")
            {
                // получаем id из адреса url
                string? id = path.Value?.Split("/")[3];
                await CRUD.GetDebtor(id, response);
            }
            else if (path == "/api/users" && request.Method == "POST")
            {
                await CRUD.CreateDebtor(response, request);
            }
            else if (path == "/api/users" && request.Method == "PUT")
            {
                await CRUD.UpdateDebtor(response, request);
            }
            else if (Regex.IsMatch(path, expressionForGuid) && request.Method == "DELETE")
            {
                string? id = path.Value?.Split("/")[3];
                await CRUD.DeleteDebtor(id, response);
            }
            else
            {
                response.ContentType = "text/html; charset=utf-8";
                await response.SendFileAsync("html/index.html");
            }
        }
    }
}
