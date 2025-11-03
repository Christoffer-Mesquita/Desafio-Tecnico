# EstÃ¡gio 1: Build da aplicaÃ§Ã£o
FROM node:20-alpine AS build
WORKDIR /app

# Copie os arquivos de dependÃªncias
COPY package*.json ./

# Instale todas as dependÃªncias (incluindo devDependencies necessÃ¡rias para o build)
RUN npm ci

# Copie o cÃ³digo fonte
COPY . .

# Build da aplicaÃ§Ã£o
# Não configuramos VITE_API_URL aqui porque o código detecta automaticamente
# que está no navegador e usa URL relativa, deixando o nginx fazer o proxy
RUN npm run build

# EstÃ¡gio 2: Imagem de produÃ§Ã£o com Nginx
FROM nginx:alpine AS production

# Copie os arquivos buildados do estÃ¡gio anterior
COPY --from=build /app/dist /usr/share/nginx/html

# Copie a configuraÃ§Ã£o do nginx
COPY nginx.conf /etc/nginx/nginx.conf

EXPOSE 3000

CMD ["nginx", "-g", "daemon off;"]