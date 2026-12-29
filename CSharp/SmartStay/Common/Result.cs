using System;

namespace SmartStay.Common
{
    /// <summary>
    /// Value Object đóng gói kết quả thực thi nghiệp vụ (thành công hoặc lỗi tường minh),
    /// giúp xử lý lỗi sạch sẽ mà không lạm dụng Exception cho các quy tắc kiểm tra thông thường.
    /// </summary>
    public struct Result<T>
    {
        public bool IsSuccess { get; }
        public T Value { get; }
        public string Error { get; }

        private Result(bool isSuccess, T value, string error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Ok(T value) => new Result<T>(true, value, null);

        public static Result<T> Fail(string error) =>
            new Result<T>(false, default(T), string.IsNullOrWhiteSpace(error) ? "Lỗi nghiệp vụ không xác định." : error);

        public override string ToString() =>
            IsSuccess ? $"[OK] {Value}" : $"[FAIL] {Error}";
    }
}
