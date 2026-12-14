# Dung base image Windows Server Core cai san IIS + .NET Framework 4.8 (tuong thich .NET 4.7.2)
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2022

# Thu muc mac dinh cua IIS tren Windows container
WORKDIR /inetpub/wwwroot

# Copy toan bo ma nguon web da duoc MSBuild publish vao thu muc chay cua IIS
COPY ./publish/ .