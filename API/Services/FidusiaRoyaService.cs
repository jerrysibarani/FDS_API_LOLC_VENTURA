using API.Data;
using API.Helpers;
using API.IServices;
using API.Models;
using API.Models.Params;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API.Services
{
    public class FidusiaRoyaService(
        AppDbContext DBContext
    ) : IFidusiaRoyaService
    {

        private readonly AppDbContext _dbContext = DBContext;

        public async Task<bool> StatusAhuRoya(Principal UserCurrent, ParamRoya Param, CancellationToken cancellationToken = default)
        {
            var joinedResults = _dbContext.FidusiaRoya.Where(x => x.ID.Equals(Param.ID) ).AsQueryable();

            if (UserCurrent.UserType == ConstantaData.INTERNAL)
            {
                joinedResults = joinedResults.Where(x => x.CLIENT_CODE == UserCurrent.ClientCode);
            }

            var result = await joinedResults.FirstOrDefaultAsync(cancellationToken);

            if (result == null)
            {
                return false;
            }
            else
            {
                
                result.ISAHU = true;
                result.ISCERTIFICATE = true;
                result.MODIFIED_BY = UserCurrent.Email;
                result.MODIFIED_DATE = DateTime.UtcNow;
                result.NO_REGISTRASI = Param.NO_REGISTRASI;
                result.URL_DOWNLOAD = Param.URL_DOWNLOAD;
                result.STATUS = Param.MESSAGES;
                _dbContext.FidusiaRoya.Update(result);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _dbContext.ChangeTracker.Clear();
                return true;
            }
        }


        public async Task<bool> StatusAhuRoyaFail(Principal UserCurrent, ParamRoya Param, CancellationToken cancellationToken = default)
        {
            var joinedResults = _dbContext.FidusiaRoya.Where(x => x.ID.Equals(Param.ID)).AsQueryable();

            if (UserCurrent.UserType == ConstantaData.INTERNAL)
            {
                joinedResults = joinedResults.Where(x => x.CLIENT_CODE == UserCurrent.ClientCode);
            }

            var result = await joinedResults.FirstOrDefaultAsync(cancellationToken);

            if (result == null)
            {
                return false;
            }
            else
            {
                result.ISAHU = false;
                result.ISCERTIFICATE = false;
                result.MODIFIED_BY = UserCurrent.Email;
                result.MODIFIED_DATE = DateTime.UtcNow;
                result.STATUS = Param.MESSAGES;
                _dbContext.FidusiaRoya.Update(result);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _dbContext.ChangeTracker.Clear();
                return true;
            }
        }

    }
}
