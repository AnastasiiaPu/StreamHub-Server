# Use .NET 8 SDK as the base image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dev-env

# Install Node.js 20.x
RUN curl -fsSL https://deb.nodesource.com/setup_20.x | bash - \
    && apt-get install -y nodejs

# Install common development tools
RUN apt-get update && apt-get install -y \
    postgresql-client \
    git \
    curl \
    && rm -rf /var/lib/apt/lists/*

# Set the working directory inside the container
WORKDIR /app

# The default command will keep the container running
CMD ["tail", "-f", "/dev/null"]
