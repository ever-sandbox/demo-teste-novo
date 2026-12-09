# web-portal (Angular). Contexto do build = raiz do repositório (convenção do Hermes).
FROM node:26.14.0-bookworm-slim AS build
WORKDIR /src
COPY apps/frontend/web-portal/package.json apps/frontend/web-portal/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY apps/frontend/web-portal/angular.json apps/frontend/web-portal/tsconfig.json apps/frontend/web-portal/tsconfig.app.json ./
COPY apps/frontend/web-portal/src src
RUN npm test
RUN npm run build

FROM nginxinc/nginx-unprivileged:1.31.7-alpine
COPY apps/frontend/web-portal/docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist/web-portal/browser /usr/share/nginx/html
USER 101
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
  CMD ["wget", "-q", "-O", "/dev/null", "http://127.0.0.1:8080/health"]
