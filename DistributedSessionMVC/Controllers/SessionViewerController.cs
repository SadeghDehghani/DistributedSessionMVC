using DistributedSessionMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DistributedSessionMVC.Controllers
{

    [Authorize(Roles = "Admin")]
    public class SessionViewerController : Controller
    {
        private readonly IConfiguration _configuration;

        public SessionViewerController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = new List<SessionCacheViewModel>();

            using var conn = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            await conn.OpenAsync();

            var cmd = new SqlCommand(@"
                SELECT 
                    Id,
                    ExpiresAtTime,
                    SlidingExpirationInSeconds,
                    AbsoluteExpiration,
                    DATALENGTH(Value) AS SizeInBytes
                FROM DistributedCaches
                ORDER BY ExpiresAtTime DESC
            ", conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                sessions.Add(new SessionCacheViewModel
                {
                    Id = reader.GetString(0),
                    ExpiresAtTime = reader.IsDBNull(1) ? null : reader.GetDateTimeOffset(1),
                    SlidingExpiration = reader.IsDBNull(2)
                        ? null
                        : TimeSpan.FromSeconds(reader.GetInt64(2)),
                    AbsoluteExpiration = reader.IsDBNull(3) ? null : reader.GetDateTimeOffset(3),
                    SizeInBytes = reader.GetInt64(4)
                });
            }

            return View(sessions);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            using var conn = new SqlConnection(
                _configuration.GetConnectionString("SessionDb")
            );

            await conn.OpenAsync();

            var cmd = new SqlCommand(
                "DELETE FROM DistributedCaches WHERE Id = @id",
                conn
            );

            cmd.Parameters.AddWithValue("@id", id);
            await cmd.ExecuteNonQueryAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}






