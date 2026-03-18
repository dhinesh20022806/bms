FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app

COPY ./src ./src

WORKDIR /app/src/Web

RUN dotnet restore

EXPOSE 5000

CMD ["dotnet", "watch", "run", "--urls=http://0.0.0.0:5000"]