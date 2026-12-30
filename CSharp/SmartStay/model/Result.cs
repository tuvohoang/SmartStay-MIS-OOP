using System;

namespace SmartStay.Models
{
    /// <summary>
    /// Result Pattern: gói kết quả thành công/thất bại tường minh cho các thao tác nghiệp vụ.
    /// </summary>
    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public T Value { get; }
        public string Error { get; }

        private Result(bool isSuccess, T value, string error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error ?? string.Empty;
        }

        public static Result<T> Ok(T value) => new Result<T>(true, value, string.Empty);

        public static Result<T> Fail(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
                throw new ArgumentException("Thông báo lỗi không được để trống.", nameof(error));
            return new Result<T>(false, default(T), error);
        }

        public override string ToString() =>
            IsSuccess ? $"[OK] {Value}" : $"[LỖI NGHIỆP VỤ] {Error}";
    }
}
