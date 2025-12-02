using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dealership.Application.Core
{
    // Клас Error для стандартизації повідомлень про помилки
    public record Error(string Code, string Message)
    {
        public static readonly Error None = new(string.Empty, string.Empty);
        public static readonly Error NullValue = new("Error.NullValue", "A null value was provided.");
        public static readonly Error NotFound = new("Error.NotFound", "The requested entity was not found.");
        public static readonly Error InvalidOperation = new("Error.InvalidOperation", "The operation cannot be executed in the current state.");
        public static readonly Error Validation = new("Error.Validation", "Validation failed.");
    }

    // Базовий клас Result для операцій, що не повертають значення (void)
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }

        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
            {
                // Це має бути Internal Exception, а не помилка, яку ми повертаємо користувачу
                throw new ArgumentException("Invalid error state.", nameof(error));
            }

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, Error.None);
        public static Result Failure(Error error) => new(false, error);
    }

    // Клас Result<TValue> для операцій, що повертають значення
    public class Result<TValue> : Result
    {
        private readonly TValue? _value;

        public Result(TValue? value, bool isSuccess, Error error) : base(isSuccess, error)
        {
            _value = value;
        }

        public TValue Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("The value of a failure result can not be accessed.");

        public static Result<TValue> Success(TValue value) => new(value, true, Error.None);
        public static new Result<TValue> Failure(Error error) => new(default, false, error);
        public static implicit operator Result<TValue>(TValue value) => Success(value);
    }
}
