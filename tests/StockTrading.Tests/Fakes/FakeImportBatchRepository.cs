using StockTrading.Api.Data.Entities;

namespace StockTrading.Tests.Fakes;

internal sealed class FakeImportBatchRepository() : InMemoryRepository<ImportBatch>((batch, id) => batch.Id = id);
