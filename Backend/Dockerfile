FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
CMD ["dotnet","watch","run", "--urls","http://0.0.0.0:8081"]

