FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY CinemaBooking.Domain/*.csproj CinemaBooking.Domain/
COPY CinemaBooking.Application/*.csproj CinemaBooking.Application/
COPY CinemaBooking.Infrastructure/*.csproj CinemaBooking.Infrastructure/
COPY CinemaBooking.Api/*.csproj CinemaBooking.Api/
RUN dotnet restore CinemaBooking.Api/CinemaBooking.Api.csproj

COPY CinemaBooking.Domain/ CinemaBooking.Domain/
COPY CinemaBooking.Application/ CinemaBooking.Application/
COPY CinemaBooking.Infrastructure/ CinemaBooking.Infrastructure/
COPY CinemaBooking.Api/ CinemaBooking.Api/

RUN dotnet publish CinemaBooking.Api/CinemaBooking.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CinemaBooking.Api.dll"]
