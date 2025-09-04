using JobStats.Api.Models;

namespace JobStats.api.Services
{
    public class AppService
    {
        private readonly string _connection;

        public AppService(string connection)
        {
            _connection = connection;
        }

        //gets all the applications in the database
        public async Task<List<Application>> getAllApplications()
        {
            var applications = new List<Application>();                     //list for the applications in the db

            using var connection = new MySqlConnection(_connection);        // creates the MySql connection
            await connection.OpenAsync();                                   // opens the connection

            string sql = "SELECT * FROM APPLICATIONS";                      // select all from the application in the db
            using var command = new MySqlCommand(sql, connection);          // creates the command to execute in the db
            using var reader = await command.ExecuteReaderAsync();          // executes the command and obtains the info into a reader that can be iterated

            while (await reader.ReadAsync())                                // while there's info being iterated
            {
                // creates the app and adds its properties
                Application app = new Application();
                app.id = Convert.ToInt32(reader["ID"]);
                app.company = reader["COMPANY"].ToString();
                app.position = reader["POSITION"].ToString();
                app.applicationDate = Convert.ToDateTime(reader["APPLICATION_DATE"]);
                app.status = reader["STATE"].ToString();
                app.comments = reader["COMMENTS"].ToString();                               

                // adds the app to the list of applications
                applications.Add(app);
            }

            // returns the list of applications in the db
            return applications;
        }
    }
}