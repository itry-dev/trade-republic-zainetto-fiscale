using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.Imports;

public sealed record ImportRequest(Platform Platform, string FileName, Stream Content);
