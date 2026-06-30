using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJERPBusinessLayer
{

    public class OperationResult
    {
        public bool Success { get; }
        public string Message { get; }
        protected OperationResult(bool Success , string Message)
        {
            this.Success = Success;
            this.Message = Message;

        }

        public static OperationResult Ok(string Message = "")
        {
            return new OperationResult(true , "OK");

        }

        public static OperationResult Fail(string Message)
        {
            return new OperationResult(false,Message);
        }
    }

    public class OperationResult<T> : OperationResult
    {
        public T Data { get; }

        private OperationResult(bool success, string message, T data)
            : base(success, message)
        {
            Data = data;
        }

        public static OperationResult<T> Ok(T data, string message = "")
            => new OperationResult<T>(true, message, data);

        public new static OperationResult<T> Fail(string message)
            => new OperationResult<T>(false, message, default);
    }



}

