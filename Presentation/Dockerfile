#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat
 
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["Presentation/Presentation.csproj", "Presentation/"]
COPY ["CrossCutting/CDNManager/CDNManager.csproj", "CrossCutting/CDNManager/"]
COPY ["CrossCutting/ElasticSearch/ElasticSearch.csproj", "CrossCutting/ElasticSearch/"]
COPY ["Framework/Infrastructure/Infrastructure.csproj", "Framework/Infrastructure/"]
COPY ["Entities/Entities.csproj", "Entities/"]
COPY ["CrossCutting/KavenegarSMSSender/KavenegarSMSSender.csproj", "CrossCutting/KavenegarSMSSender/"]
COPY ["CrossCutting/LoggerService/LoggerService.csproj", "CrossCutting/LoggerService/"]
COPY ["CrossCutting/MagfaSMSSender/MagfaSMSSender.csproj", "CrossCutting/MagfaSMSSender/"]
COPY ["CrossCutting/MailKitEmailSender/MailKitEmailSender.csproj", "CrossCutting/MailKitEmailSender/"]
COPY ["CrossCutting/ParsianPaymentGateway/ParsianPaymentGateway.csproj", "CrossCutting/ParsianPaymentGateway/"]
COPY ["CrossCutting/MellatPaymentGateway/MellatPaymentGateway.csproj", "CrossCutting/MellatPaymentGateway/"]
COPY ["CrossCutting/RabbitMQHelper/RabbitMQHelper.csproj", "CrossCutting/RabbitMQHelper/"]
COPY ["CrossCutting/RedisCache/RedisCache.csproj", "CrossCutting/RedisCache/"]
COPY ["Repository/Repository.csproj", "Repository/"]
COPY ["Entities/Entities.csproj", "Entities/"]
COPY ["Service/Service.csproj", "Service/"]
RUN mkdir -p /usr/local/share/fonts/
COPY ./Presentation/Font/* /usr/local/share/fonts/
COPY nuget.config /src
RUN dotnet restore "Presentation/Presentation.csproj" 
COPY . .
#RUN rm global.json 
WORKDIR "/src/Presentation"
#ENV ASPNETCORE_ENVIRONMENT="Docker"
RUN dotnet build "Presentation.csproj" -c Release -o /app/build -r linux-x64

FROM build AS publish
RUN dotnet publish "Presentation.csproj" -c Release -o /app/publish -r linux-x64

FROM base AS final
RUN mkdir -p /usr/local/share/fonts/
COPY ./Presentation/Font/* /usr/local/share/fonts/
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Presentation.dll"]

#docker build -t Tina .
