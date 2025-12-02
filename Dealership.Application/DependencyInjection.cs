using Dealership.Application.Core;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Dealership.Application
{
    public static class DependencyInjection
    {
        // Метод розширення для IServiceCollection
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // 1. Додавання MediatR
            // Реєструємо всі обробники команд та запитів (Handlers) із поточної збірки
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });

            // 2. Додавання FluentValidation
            // Реєструємо всі валідатори (наприклад, CreateCarCommandValidator) у поточній збірці.
            // Примітка: Для цього методу потрібен пакет FluentValidation.DependencyInjectionExtensions.
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // 3. Додавання Pipeline Behavior для автоматичної валідації
            // Реєструємо наш ValidationBehavior. Він буде запускатися для кожного IRequest 
            // перед викликом відповідного Handler'а. 
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}