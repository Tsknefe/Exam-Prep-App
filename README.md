# Exam Prep App
# 1) Repo’yu klonla
git clone https://github.com/Tsknefe/Exam-Prep-App.git
cd Exam-Prep-App/ExamApp

# 2) PostgreSQL (Docker) – host port 5433
docker run -d --name exam_pg \
  -e POSTGRES_USER=exam \
  -e POSTGRES_PASSWORD=exam \
  -e POSTGRES_DB=examdb \
  -p 5433:5432 postgres:16

# 3) EF migration ve DB update
dotnet tool restore
dotnet restore
dotnet ef database update \
  --project .\Exam.Infrastructure\Exam.Infrastructure.csproj \
  --startup-project .\Exam.Api\Exam.Api.csproj

# 4) API’yi çalıştır
cd .\Exam.Api
dotnet run
# Swagger: http://localhost:5130/swagger
