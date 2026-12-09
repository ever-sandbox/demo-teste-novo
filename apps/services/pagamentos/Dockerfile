# pagamentos (Java 21, Maven). Contexto do build = raiz do repositório (convenção do Hermes).
FROM maven:3.10.2-eclipse-temurin-21 AS build
WORKDIR /src
COPY apps/services/pagamentos/pom.xml .
COPY apps/services/pagamentos/src src
RUN mvn -q -B package

FROM eclipse-temurin:21.0.13_9-jre-noble
WORKDIR /app
COPY --from=build /src/target/app.jar app.jar
USER 1000
ENV PORT=8083
EXPOSE 8083
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD ["java", "-jar", "app.jar", "--saude"]
ENTRYPOINT ["java", "-jar", "app.jar"]
