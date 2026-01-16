using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Other
{
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public string? Msg { get; set; }
        public T? Result { get; set; }

        public static ApiResult<T> Success(T result)
        {
            return new ApiResult<T>
            {
                IsSuccess = true,
                Result = result,
                Msg = "操作成功"
            };
        }

        public static ApiResult<T> Error(string message)
        {
            return new ApiResult<T>
            {
                IsSuccess = false,
                Msg = message,
                Result = default(T)
            };
        }
    }

    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public string? Msg { get; set; }
        public object? Result { get; set; }
    }
}
