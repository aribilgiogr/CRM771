namespace Utils.Models
{
    public class ReplyWithData<T>
    {
        public bool IsSuccess { get; }
        public IEnumerable<string>? Errors { get; }
        public T? Data { get; }

        public ReplyWithData(bool isSuccess, IEnumerable<string>? errors = null, T? data = default)
        {
            IsSuccess = isSuccess;
            Errors = errors;
            Data = data;
        }

        public static ReplyWithData<T> Success(T? data) => new(true, null, data);
        public static ReplyWithData<T> Fail() => new(false);
        public static ReplyWithData<T> Fail(string error) => new(false, [error]);
        public static ReplyWithData<T> Fail(IEnumerable<string> errors) => new(false, errors);
    }
}
