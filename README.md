# MassTransit Advanced App 🚀

یک پروژه‌ی پیشرفته با استفاده از **MassTransit**, **Serilog**, **Elasticsearch**, **Kibana** و **ASP.NET Core Web API** با هدف نمایش معماری Microservice-like در سطح حرفه‌ای برای توسعه‌دهندگان .NET.

## 🧰 تکنولوژی‌های استفاده‌شده

- [.NET 9](https://dotnet.microsoft.com/)
- [MassTransit](https://masstransit-project.com/)
- [RabbitMQ (InMemory/Test Queue)](https://www.rabbitmq.com/)
- [Serilog](https://serilog.net/)
- [Elasticsearch + Kibana](https://www.elastic.co/)
- [Docker](https://www.docker.com/)
- [Swagger / OpenAPI](https://swagger.io/)
- [AutoMapper](https://automapper.org/)
- [MediatR](https://github.com/jbogard/MediatR) *(در صورت استفاده)*

## 🗂 ساختار پروژه

```
MassTransitAdvancedApp/
│
├── Consumers/                  # مصرف‌کننده‌های MassTransit
│   ├── OrderSubmittedConsumer.cs
│   └── UserCreatedConsumer.cs
│
├── Contracts/                 # اینترفیس‌های پیام‌ها
│   ├── IOrderSubmitted.cs
│   └── IUserCreated.cs
│
├── Messages/                 # مدل‌های پیام واقعی
│   ├── OrderSubmitted.cs
│   └── UserCreated.cs
│
├── Controllers/              # Web API Controllers
│   └── OrdersController.cs
│
├── Logging/                  # پیکربندی Serilog
│   └── LoggingConfiguration.cs
│
├── docker-compose.yml        # اجرای Elasticsearch + Kibana
├── Program.cs
├── appsettings.json
└── README.md
```

## ⚙️ راه‌اندازی پروژه

### پیش‌نیازها

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- اتصال اینترنت (برای بار اول)

### ۱. اجرای Elasticsearch و Kibana

```bash
docker-compose up -d
```

پس از چند ثانیه:

- Kibana UI: http://localhost:5601
- Elasticsearch: http://localhost:9200

### ۲. اجرای برنامه

```bash
dotnet build
dotnet run
```

API در: `http://localhost:5000`

### ۳. ارسال درخواست تستی

**POST /api/orders**

```json
{
  "orderId": "8e67fa7b-7f11-4d3f-bd68-f25b6a4973ab",
  "timestamp": "2025-07-20T17:00:00Z"
}
```

## 📝 لاگ‌ها

- مسیر ذخیره لاگ‌ها: `Logs/log-.txt`
- لاگ‌ها همچنین به Elasticsearch ارسال می‌شوند.
- Kibana داشبورد: http://localhost:5601

## 🐳 docker-compose.yml

```yaml
version: '3.7'

services:
  elasticsearch:
    image: docker.elastic.co/elasticsearch/elasticsearch:7.17.9
    container_name: elasticsearch
    environment:
      - discovery.type=single-node
      - xpack.security.enabled=false
    ports:
      - "9200:9200"

  kibana:
    image: docker.elastic.co/kibana/kibana:7.17.9
    container_name: kibana
    environment:
      - ELASTICSEARCH_HOSTS=http://elasticsearch:9200
    ports:
      - "5601:5601"
    depends_on:
      - elasticsearch
```

## ✅ TODO

- [ ] افزودن RabbitMQ به‌جای InMemory
- [ ] ساخت داشبورد آماده در Kibana
- [ ] افزودن Unit Test
- [ ] اضافه‌کردن Authorization با JWT

## 🤝 مشارکت

اگر علاقه‌مند به توسعه یا بهبود این پروژه هستید، pull request ارسال کنید یا issue ثبت نمایید.

## 📄 License

MIT License © 2025 Esmaeil Haddadian