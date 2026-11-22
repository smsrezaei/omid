using Dapper;
using Infrastructure.Contracts.DapperRepository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
/*
namespace Repository.ELearning.DapperRepository.Wallet;

public class UserWalletDapperRepository : IUserWalletDapperRepository
{
    private readonly IELearningUnitOfWork _eLearningUnitOfWork;
    private readonly IConfiguration _configuration;
    private readonly ILogger<UserWalletDapperRepository> _logger;
    private readonly string _connectionString;
    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    public UserWalletDapperRepository(IELearningUnitOfWork eLearningUnitOfWork, IConfiguration configuration, ILogger<UserWalletDapperRepository> logger)
    {
        _eLearningUnitOfWork = eLearningUnitOfWork;
        _configuration = configuration;
        _logger = logger;
        _connectionString = _configuration.GetConnectionString("elearningConnection");
    }

    public async Task<List<WalletTransactionReportDto>> GetUserWalletTransactionReport(long accountId)
    {
        var sqlCommand = @"
                SELECT [Document].Id, [Document].ParentId, [Document].DocumentName , [Transaction].Credit, [Transaction].Debit ,  [DocumentType].PhysicalLogical , [Document].[DARYAFT_PARDAKHT],

			                SUM (				
									CASE WHEN [Document].[DARYAFT_PARDAKHT] = 0 THEN [Transaction].Debit  - [Transaction].Credit
									ELSE - [Transaction].Debit - [Transaction].Credit END ) OVER (ORDER BY [Document].Id)
									  AS BALANCE

                              FROM [Wallet].[Document]
                              join [Wallet].[Transaction] on [Document].Id = [Transaction].DocumentId 
                              join [Wallet].[DocumentType] on [Document].DocumentTypeId = [DocumentType] .Id
                              where [Transaction].AccountId= @Id --and [DocumentType].PhysicalLogical = 0
                              order by [Document].Id 
                            ";
        _logger.LogInformation(sqlCommand);
        var parameters = new DynamicParameters();
        parameters.Add("Id", accountId, DbType.Int64, ParameterDirection.Input);
        using (var connection = this.CreateConnection())
        {
            var result = await connection.QueryAsync<WalletTransactionReportDto>(sqlCommand, parameters, commandType: CommandType.Text);
            return result.ToList();
        }
    }
    public async Task<List<WalletTransactionReportDto>> GetRealUserWalletTransactionReport(long accountId)
    {
        var sqlCommand = @"
                SELECT [Document].Id, [Document].ParentId, [Document].DocumentName , [Transaction].Credit, [Transaction].Debit ,  [DocumentType].PhysicalLogical , [Document].[DARYAFT_PARDAKHT],

			                SUM (				
									CASE WHEN [Document].[DARYAFT_PARDAKHT] = 0 THEN [Transaction].Debit  - [Transaction].Credit
									ELSE - [Transaction].Debit - [Transaction].Credit END ) OVER (ORDER BY [Document].Id)
									  AS BALANCE

                              FROM [Wallet].[Document]
                              join [Wallet].[Transaction] on [Document].Id = [Transaction].DocumentId 
                              join [Wallet].[DocumentType] on [Document].DocumentTypeId = [DocumentType] .Id
                              where [Transaction].AccountId= @Id and [DocumentType].PhysicalLogical = 0
                              order by [Document].Id 
                            ";
        _logger.LogInformation(sqlCommand);
        var parameters = new DynamicParameters();
        parameters.Add("Id", accountId, DbType.Int64, ParameterDirection.Input);
        using (var connection = this.CreateConnection())
        {
            var result = await connection.QueryAsync<WalletTransactionReportDto>(sqlCommand, parameters, commandType: CommandType.Text);
            return result.ToList();
        }
    }
}
*/