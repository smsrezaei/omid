using Dapper;
using Infrastructure.Contracts.DapperRepository;
using Infrastructure.Shared.Dto.Search;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.ECommerce.DapperRepository.Search;

public class SearchDapperrepository : ISearchDapperRepository
{

    private readonly IConfiguration _configuration;
    private readonly ILogger<SearchDapperrepository> _logger;
    private readonly string _connectionString;
    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    public SearchDapperrepository(IConfiguration configuration, ILogger<SearchDapperrepository> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _connectionString = _configuration.GetConnectionString("BiConnection");
    }

    public async Task<List<SearchResponseDto>> GetSearchItems(string searchText)
    {
        var sqlCommand = @"
					SELECT Name,Id,N'دوره' Type FROM [Bi].[Course]
                    WHERE FREETEXT(Name,@SearchText) or FREETEXT(Description,@SearchText)  or FREETEXT(CourseOverview,@SearchText)
                    UNION
                    SELECT Name,Id,N'درس' Type FROM [Bi].[Lesson]
					WHERE FREETEXT(Name,@SearchText) or FREETEXT(Description,@SearchText) or FREETEXT(Summary,@SearchText) ";
        _logger.LogInformation(sqlCommand);
        var parameters = new DynamicParameters();
        parameters.Add("SearchText", searchText, DbType.String, ParameterDirection.Input);
        using (var connection = this.CreateConnection())
        {
            var result = await connection.QueryAsync<SearchResponseDto>(sqlCommand, parameters, commandType: CommandType.Text);
            return result.ToList();
        }
    }

    public async Task<List<SearchResponseDto>> GetLessonSearch(string searchText, long categoryCategoryId, string sortOrder)
    {
        var sqlCommand = @$"

            --DECLARE @SearchText NVARCHAR(50) = N'خط';
            --DECLARE @CategoryCategoryId BIGINT = 0;
            --DECLARE @SortOrder NVARCHAR(50)  = N'VIEW'; -- N'NEWER' N'LIKE' N'OLDER'

			--DROP TABLE ##TCategoryPath

			IF OBJECT_ID('tempdb..##TCategoryPath') IS NULL
			BEGIN
				CREATE TABLE ##TCategoryPath (Id bigint,ChildId bigint,ChildName nvarchar(max),ParentId bigint,ParentName nvarchar(max), ParentNames nvarchar(max),SeoUrlSlug nvarchar(max) null,IsActive bit,[path] bigint,hierarchy_level int,row_num bigint)
				INSERT INTO ##TCategoryPath EXEC [P_GetCategoryPath]
			END

			SET @SearchText ='""*'+@SearchText+'*""' ;

			SELECT 
				[Lesson].[Id]
				,[Lesson].[Name]
				,COUNT([LessonUserWatchStatistic].[Id]) AS ViewCount
				,[Lesson].CreatedDate
				,SUM(CASE WHEN [Like].LikeDislike = 0 THEN 1 WHEN [Like].LikeDislike = 1 THEN -1  ELSE 0 END) AS LikeCount
				,[CourseCategory].[CategoryCategoryId]
				,T.ChildName + ' ' + T.ParentNames  AS [Path]
				,[Lesson].PictureUrl
				,[Lesson].Duration
				,SUBSTRING([Lesson].Summary,0,255) AS Summary
				,[Lesson].SortOrder
				,[Lesson].SeoUrlSlug
				 ,[lesson].FriendlyToken
				,N'درس' as [Type]
			FROM [Bi].[Lesson]
				LEFT JOIN [Observation].[LessonUserWatchStatistic] on [Lesson].[Id] = [LessonUserWatchStatistic].[LessonId]
				LEFT JOIN [Bi].[Like] on [Lesson].Id  = [Like].LikeEntityId and [Like].[LikeEntityTypeId] = 2

				JOIN [Bi].[CourseChapterLesson] ON [Lesson].[Id]  = [CourseChapterLesson].[LessonId]
				JOIN [Bi].[CourseChapter] ON [CourseChapterLesson].[ChapterId] = [CourseChapter].[Id]
				JOIN [Bi].[Course] ON [CourseChapter].[CourseId] =[Course].[Id]
				JOIN [Bi].[CourseCategory] ON [Course].[Id] = [CourseCategory].[CourseId]
				JOIN ##TCategoryPath T ON [CourseCategory].CategoryCategoryId = T.Id AND T.hierarchy_level = 2 AND T.row_num = 1
				WHERE [Lesson].[IsActive] = 1 AND T.IsActive = 1 AND
					(CONTAINS([Lesson].[Name],@SearchText) 
					or CONTAINS([Lesson].[Description],@SearchText) 
					--or CONTAINS([Lesson].[Summary],@SearchText) --FREETEXT
					)
					AND (@CategoryCategoryId = 0  OR [CourseCategory].[CategoryCategoryId]  = @CategoryCategoryId)
		
				GROUP BY 
					[Lesson].[Id]
					,[Lesson].[Name]
					,[Lesson].CreatedDate
					,[CourseCategory].[CategoryCategoryId]
					,T.ParentNames 
					,T.ChildName
					,[Lesson].PictureUrl
					,[Lesson].Duration
					,[Lesson].Summary
					,[Lesson].SortOrder
					,[Lesson].SeoUrlSlug
					,[lesson].FriendlyToken

				ORDER BY CASE WHEN @SortOrder = N'VIEW' THEN COUNT([LessonUserWatchStatistic].[Id]) END DESC ,
							CASE WHEN @SortOrder = N'NEWER' THEN [Lesson].[CreatedDate] END DESC ,
							CASE WHEN @SortOrder = N'LIKE' THEN SUM(CASE WHEN [Like].LikeDislike = 0 THEN 1 WHEN [Like].LikeDislike = 1 THEN -1  ELSE 0 END) END DESC,
							CASE WHEN @SortOrder = N'OLDER' THEN [Lesson].[CreatedDate] END ASC ,
							[Lesson].[Id] DESC
            ";
        _logger.LogInformation(sqlCommand);
        var parameters = new DynamicParameters();
        parameters.Add("@SearchText", searchText, DbType.String, ParameterDirection.Input);
        parameters.Add("@CategoryCategoryId", categoryCategoryId, DbType.Int64, ParameterDirection.Input);
        parameters.Add("@SortOrder", sortOrder, DbType.String, ParameterDirection.Input);
        using (var connection = this.CreateConnection())
        {
            var result = await connection.QueryAsync<SearchResponseDto>(sqlCommand, parameters, commandType: CommandType.Text);
            return result.ToList();
        }
    }

}
