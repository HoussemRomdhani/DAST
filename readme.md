## 1. SQL Injection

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

### Fix: Use Parameterized Queries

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



 ## 2. Broken Access Control

### Broken Access Control
 ```csharp
    [HttpGet]
    [Route("v0/{userId:int}")]
    public IActionResult GetUser([FromRoute] int userId)
    {
        User? user = userRepository.GetUser(userId);

        return user != null ? Ok(user) : NotFound();
    }

 ```

### Fix

 ```csharp
    [HttpGet]
    [Route("{userId:int}")]
    public IActionResult GetUser1([FromRoute] int userId)
    {
        var userIdConnectedUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdConnectedUser != userId.ToString())
        {
            return Unauthorized();
        }

        User? user = userRepository.GetUser(userId);

        return user != null ? Ok(user) : NotFound();
    }
 ```

 ## 3. Using weak hashing algorithms

### Storing passwords using weak hashing algorithms like MD5 or SHA1
 ```csharp
    [HttpPost]
    [Route("v0")]
    public IActionResult CreateAccount([FromBody] AccountCreationRequest request)
    {
        using (MD5 md5 = MD5.Create())
        {
            byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            User user = new()
            {
                Email = request.Email,
                PasswordHash = Convert.ToBase64String(hash)
            };

            userRepository.CreateUser(user);
        }

        return Ok();
    }
 ```

### Fix: Use a strong hashing algorithm like PBKDF2, BCrypt, or Argon2

 ```csharp
    [HttpPost]
    public IActionResult CreateAccount2([FromBody] AccountCreationRequest request)
    {
        User user = new()
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };
        userRepository.CreateUser(user);

        return Ok();
    }
 ```


## 4. Hardcoded credentials

### Hardcoded database password in connectionString

 ```csharp
      string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=admin;Database=bookStore";
      builder.Services.AddSingleton(new BookRepository(connectionString));
 ```

### Fix: Use environment variables or secret management tools

 ```csharp
   builder.Services.AddSingleton(new BookRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));
 ```


## 5. Insecure Design

###  Brute-force attacks

 ```csharp
    [HttpPost]
    [Route("v0/login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        User? user = userRepository.GetUser(request.Email, request.Password);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok();
    }
 ```

### Fix:  Implement rate limiting

 ```csharp
    [HttpPost]
    [Route("login")]
    [EnableRateLimiting("login_policy")]
    public IActionResult Login2([FromBody] LoginRequest request)
    {
        User? user = userRepository.GetUser(request.Email, request.Password);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok();
    }
 ```