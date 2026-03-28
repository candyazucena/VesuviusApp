using System;
using VesuviusApp.Server.Data;

namespace VesuviusApp.Server.Repositories
{
    public class BoxRepository
    {
        private readonly AppDbContext _dbContext;
        public BoxRepository(AppDbContext dbContext) => _dbContext = dbContext;
        //public EitherAsync<DbException, Guid> Create(Box entity) =>
        //    TryAsync(_dbContext.AddAsync(entity))
        //        .Map(ToGuid)
        //        .ToEither()
        //        .BindLeft(error => EitherAsync<DbException, Guid>
        //            .Left(new Exception(error, $"Error while creating box: {error.Message}")));

        //public EitherAsync<DbException, Option<Box>> FindById(Guid id) =>
        //    TryAsync(_dbContext.Box.FirstOrDefaultAsync(x => x.Id == id))
        //        .Map(Optional)
        //        .ToEither()
        //        .BindLeft(error => EitherAsync<DbException, Option<Box>>
        //            .Left(new DbException(error, $"Error while creating box: {error.Message}")));

        private static Guid ToGuid<T>(T idObj) => idObj is Guid id ? id : Guid.Empty;
    }
}