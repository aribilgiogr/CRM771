using Utils.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using MiniExcelLibs;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Utils.Helpers
{
    public static class DataImporters
    {
        public static async Task<ReplyWithData<IEnumerable<T>>> FromCsvAsync<T>(Stream stream, CancellationToken cancellationToken = default)
        {
            try
            {
                using var reader = new StreamReader(stream);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
                var records = new List<T>();
                await foreach (T record in csv.GetRecordsAsync<T>())
                {
                    records.Add(record);
                }
                return ReplyWithData<IEnumerable<T>>.Success(records);
            }
            catch (Exception ex)
            {
                return ReplyWithData<IEnumerable<T>>.Fail(ex.Message);
            }
        }

        public static async Task<ReplyWithData<IEnumerable<T>>> FromExcelAsync<T>(Stream stream) where T : class, new()
        {
            try
            {
                var records = await stream.QueryAsync<T>();
                if (records != null)
                {
                    return ReplyWithData<IEnumerable<T>>.Success(records);
                }
                return ReplyWithData<IEnumerable<T>>.Fail();
            }
            catch (Exception ex)
            {
                return ReplyWithData<IEnumerable<T>>.Fail(ex.Message);
            }
        }

        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            Converters = { new JsonStringEnumConverter() }
        };

        public static async Task<ReplyWithData<IEnumerable<T>>> FromJsonArrayAsync<T>(Stream stream) where T : class
        {
            try
            {
                var records = await JsonSerializer.DeserializeAsync<IEnumerable<T>>(stream, options);
                if (records != null)
                {
                    return ReplyWithData<IEnumerable<T>>.Success(records);
                }
                return ReplyWithData<IEnumerable<T>>.Fail();
            }
            catch (Exception ex)
            {
                return ReplyWithData<IEnumerable<T>>.Fail(ex.Message);
            }
        }

        public static async Task<ReplyWithData<T>> FromJsonAsync<T>(Stream stream) where T : class
        {
            try
            {
                var record = await JsonSerializer.DeserializeAsync<T>(stream, options);
                if (record != null)
                {
                    return ReplyWithData<T>.Success(record);
                }
                return ReplyWithData<T>.Fail();
            }
            catch (Exception ex)
            {
                return ReplyWithData<T>.Fail(ex.Message);
            }
        }
    }
}
