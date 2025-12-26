using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace UniversityManagement.Core.Extensions
{

    public class ServiceApiAttribute : System.Attribute
    {
        public string ServiceName { get; set; }
    }

    public class ServiceApiMethodAttribute : System.Attribute
    {
        public string HttpMethod { get; set; }
        public string RouteTemplate { get; set; }
    }


    public class ServiceApiGeneratorMiddleware : IMiddleware
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly RequestDelegate _next;
        public ServiceApiGeneratorMiddleware(IServiceProvider serviceProvider, RequestDelegate next)
        {
            _serviceProvider = serviceProvider;
            _next = next;
        }

        public Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            throw new NotImplementedException();
        }

        //public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        //{
        //    // Lấy assembly hiện tại
        //    var assembly = Assembly.GetExecutingAssembly();

        //    // Lấy tất cả các lớp kế thừa từ IAppService
        //    var services = assembly.GetTypes()
        //        .Where(t => t.IsClass && t.GetInterfaces().Contains(typeof(IService)));

        //    // Tạo controller cho mỗi dịch vụ
        //    foreach (var service in services)
        //    {
        //        var controllerName = service.Name + "Controller";
        //        var controllerType = CreateControllerType(service);

        //        // Đăng ký controller với DI container
        //        context.RequestServices.Add(controllerType, Activator.CreateInstance(controllerType));
        //    }

        //    // Tiếp tục xử lý request
        //    await next(context);
        //}

        //private Type CreateControllerType(Type serviceType)
        //{
        //    // Tạo tên lớp controller
        //    var controllerName = serviceType.Name + "Controller";

        //    // Tạo class controller
        //    var controllerClass = new ClassDeclaration(controllerName)
        //    {
        //        Accessibility = Accessibility.Public,
        //        Inheritance = new TypeInheritance(typeof(Controller))
        //    };

        //    // Thêm phương thức hành động cho mỗi phương thức dịch vụ
        //    foreach (var method in serviceType.GetMethods())
        //    {
        //        if (method.IsPublic && !method.IsStatic)
        //        {
        //            var actionName = method.Name.ToLower();
        //            var actionMethod = new MethodDeclaration(actionName, MethodAttributes.Public)
        //            {
        //                ReturnType = typeof(IActionResult),
        //                Parameters = method.GetParameters().Select(p => new ParameterDeclaration(p.Name, p.ParameterType)).ToArray()
        //            };

        //            // Thêm thuộc tính HTTPAttribute cho phương thức hành động
        //            var httpAttribute = GetHttpAttribute(method);
        //            if (httpAttribute != null)
        //            {
        //                actionMethod.Attributes.Add(new AttributeDeclaration(httpAttribute.GetType()));
        //            }

        //            // Thêm body cho phương thức hành động
        //            actionMethod.Statements.Add(new ReturnStatement(new ExpressionStatement(new IdentifierExpression("this"))));

        //            controllerClass.Members.Add(actionMethod);
        //        }
        //    }

        //    return controllerClass.CompileToType();
        //}

        //public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        //{
        //    // Lấy tất cả các service kế thừa IService
        //    var services = _serviceProvider.GetServices<IService>();

        //    // Tạo controller cho mỗi service
        //    foreach (var service in services)
        //    {
        //        var serviceType = service.GetType();
        //        var controllerName = serviceType.Name.Replace("Service", "Controller");

        //        // Tạo instance của controller
        //        var controller = Activator.CreateInstance(typeof(ControllerBase), _serviceProvider);

        //        // Lấy các method của service
        //        var methods = serviceType.GetMethods();

        //        // Tạo action cho mỗi method
        //        foreach (var method in methods)
        //        {
        //            var methodName = method.Name;
        //            var actionName = char.ToLower(methodName[0]) + methodName.Substring(1);

        //            // Tạo action handler
        //            var actionHandler = async (context) =>
        //            {
        //                // Gọi method của service
        //                var result = await (dynamic)method.Invoke(service, context.Request.Query.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));

        //                // Trả về response
        //                context.Response.StatusCode = 200;
        //                await context.Response.WriteJsonAsync(result);
        //            };

        //            // Thêm action vào controller
        //            controller.GetType().GetMethod(actionName).Invoke(controller, new object[] { actionHandler });
        //        }

        //        // Thêm controller vào endpoints
        //        context.Request.Path = new PathString($"/api/{controllerName}");
        //        await context.Next();
        //    }
        //}

        //public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        //{
        //    // Lấy tất cả các service có thuộc tính ServiceApiAttribute
        //    var services = _serviceProvider.GetServices<object>()
        //        .Where(service => service.GetType().GetCustomAttribute<ServiceApiAttribute>() != null);

        //    // Duyệt qua từng service và tạo API cho nó
        //    foreach (var service in services)
        //    {
        //        var serviceType = service.GetType();
        //        var apiMethods = serviceType.GetMethods()
        //            .Where(method => method.GetCustomAttribute<ServiceApiMethodAttribute>() != null);

        //        foreach (var apiMethod in apiMethods)
        //        {
        //            // Tạo endpoint cho API method
        //            var endpoint = new Endpoint(
        //                //httpMethod: apiMethod.GetCustomAttribute<ServiceApiMethodAttribute>().HttpMethod,
        //                routeTemplate: apiMethod.GetCustomAttribute<ServiceApiMethodAttribute>().RouteTemplate,
        //                handler: async (context) =>
        //                {
        //                    // Gọi method của service với các tham số từ request
        //                    var parameters = apiMethod.GetParameters()
        //                        .Select(parameter => context.Request.Query[parameter.Name])
        //                        .ToArray();

        //                    var result = await (dynamic)service.GetType().GetMethod(apiMethod.Name)
        //                        .Invoke(service, parameters);

        //                    // Trả về kết quả cho client
        //                    await context.Response.WriteJsonAsync(result);
        //                });

        //            // Thêm endpoint vào route table
        //            //context.Endpoints.Map(endpoint);
        //            context.SetEndpoint(endpoint);
        //        }
        //    }

        //    // Tiếp tục xử lý request
        //    await _next(context);
        //}

    }
}

