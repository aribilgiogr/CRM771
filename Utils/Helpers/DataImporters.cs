using System;
using System.Collections.Generic;
using System.Text;
using Utils.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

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
    }
}
