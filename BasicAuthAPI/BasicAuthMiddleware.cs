using System.Net.Http.Headers;
using System.Text;

public class BasicAuthMiddleware : IMiddleware
{
   public async Task InvokeAsync( HttpContext context, RequestDelegate next )
   {
      if ( !context.Request.Headers.ContainsKey( "Authorization" ) )
      {
         context.Response.StatusCode = 401; // Unauthorized
         await context.Response.WriteAsync( "Authorization header missing." );
         return;
      }

      var authHeader = AuthenticationHeaderValue.Parse( context.Request.Headers[ "Authorization" ] );
      var credentials = Encoding.UTF8.GetString( Convert.FromBase64String( authHeader.Parameter ) ).Split( ':' );
      var username = credentials[ 0 ];
      var password = credentials[ 1 ];

      // Validate username and password (hardcoded for simplicity)
      if ( username != "a" || password != "a" )
      {
         context.Response.StatusCode = 401; // Unauthorized
         await context.Response.WriteAsync( "Invalid username or password." );
         return;
      }

      await next( context );
   }
}