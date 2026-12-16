using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public sealed class DomainResult<T> : DomainResult
    {
        public T? Value { get; }
        private DomainResult(bool state, T? value, string? errorCode, string? errorMessage) : base(state, errorCode, errorMessage) => this.Value = value;
        public static DomainResult<T> Success(T value) => new(true, value, null, null);
        public static new DomainResult<T> Failure(string errorCode, string errorMessage) => new(false, default, errorCode, errorMessage);
    }
}
