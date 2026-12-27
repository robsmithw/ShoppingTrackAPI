FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /ShoppingTrackAPI

COPY /ShoppingTrackAPI/*.csproj ./
RUN dotnet restore ShoppingTrackAPI.csproj

COPY /ShoppingTrackAPI/ ./
RUN dotnet publish ShoppingTrackAPI.csproj -c Release -o out --no-restore
# RUN if [ "$ASP_ENV" = "dev" ] ; \
#     then dotnet publish -c Debug -o out; \
#     else dotnet publish -c Release -o out; \
#     fi 

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /ShoppingTrackAPI
# .NET 8+ images listen on 8080 by default; keep the API on port 80 as before.
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80
COPY --from=build-env /ShoppingTrackAPI/out .
RUN chmod +x ShoppingTrackAPI.dll

ENTRYPOINT ["dotnet", "ShoppingTrackAPI.dll"]