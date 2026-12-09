# catalogo-api (Java 21, Maven). Contexto do build = raiz do repositório (convenção do Hermes).
FROM maven:3-eclipse-temurin-27 AS build
WORKDIR /src
COPY apps/backend/catalogo/api/pom.xml .
COPY apps/backend/catalogo/api/src src
RUN mvn -q -B package

FROM eclipse-temurin:24.0.2_12-jre-noble
WORKDIR /app
COPY --from=build /src/target/app.jar app.jar
USER 1000
ENV PORT=8081
EXPOSE 8081
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD ["java", "-jar", "app.jar", "--saude"]
ENTRYPOINT ["java", "-jar", "app.jar"]
