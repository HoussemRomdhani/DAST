## SQL Injection

### SQL Injection example
 ```csharp
     public Book? GetBook(string title)
     {
         string query = "SELECT Id, Title FROM Books WHERE Title = '" + title + "'";
         using (SqlConnection conn = new(connectionString))
         using (SqlCommand cmd = new(query, conn))
         {
             conn.Open();
             SqlDataReader reader = cmd.ExecuteReader();
             if (reader.Read())
             {
                   return new Book
                   {
                      Id = reader.GetInt32(0),
                      Title = reader.GetString(1)
                    };
               }
               else
               {
                 return null;
               }
            }
      }
 ```

### Use Parameterized Queries

 ```csharp
     public Book? GetBook(string title)
     {
        string query = "SELECT Id, Title FROM Books WHERE Title = @Title";
        using (SqlConnection conn = new(connectionString))
        using (SqlCommand cmd = new(query, conn))
        {
           cmd.Parameters.AddWithValue("@Title", title);
           conn.Open();
           SqlDataReader reader = cmd.ExecuteReader();
           if (reader.Read())
           {
              return new Book
              {
                 Id = reader.GetInt32(0),
                 Title = reader.GetString(1)
               };
             }
             else
             {
               return null;
             }
           }
      }
 ```
        