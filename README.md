dotnet ef database update

dotnet user-secrets init

dotnet user-secrets set "Jwt:Key" "f9A!3lPzD*7rQ8vLmB1zXyT4KeWsP0Rq"
dotnet user-secrets set "Jwt:Issuer" "your_app_name"
dotnet user-secrets set "Jwt:Audience" "your_app_name"