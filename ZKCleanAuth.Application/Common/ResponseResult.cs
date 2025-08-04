using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZKCleanAuth.Application.Common
{
    public class ResponseResult<T>
    {
        public bool Success { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public T? Data { get; private set; }

        private ResponseResult(bool success, string message, T? data = default)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ResponseResult<T> SuccessResult(T data, string message = "") =>
            new(true, message, data);

        public static ResponseResult<T> Fail(string message) =>
            new(false, message);
    }
}
