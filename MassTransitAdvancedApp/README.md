
# MassTransit Advanced Messaging App (.NET 9)

This project is an advanced implementation of a microservices-style messaging system using **MassTransit**, **RabbitMQ**, **Serilog**, **Elasticsearch**, and **Kibana**, built with **.NET 9**.

## 🔧 Tech Stack

- [.NET 9](https://dotnet.microsoft.com/)
- [MassTransit](https://masstransit.io/)
- [RabbitMQ](https://www.rabbitmq.com/)
- [Serilog](https://serilog.net/)
- [Elasticsearch](https://www.elastic.co/elasticsearch/)
- [Kibana](https://www.elastic.co/kibana/)
- Docker (for Elastic Stack)

## 📁 Project Structure

```
MassTransitAdvancedApp/
├── Consumers/
│   ├── OrderSubmittedConsumer.cs

├── Program.cs
├── appsettings.json
└── README.md
```

## 🚀 How It Works

- **Producers** send messages to queues.
- **Consumers** receive and handle those messages.
- All activity is logged using **Serilog**.
- Logs are shipped to **Elasticsearch** and visualized in **Kibana**.

## ▶️ How to Run

### 1. Clone the repository

```bash
git clone https://github.com/EsmaeilHaddadian/MassTransitAdvancedApp.git
cd MassTransitAdvancedApp
```

### 2. Start Elasticsearch & Kibana (Optional)

Make sure Docker is running and then:

```bash
docker load -i elasticsearch_image.tar
docker load -i kibana_image.tar

docker run -d --name elastic -p 9200:9200 -e "discovery.type=single-node" elasticsearch:8.x
docker run -d --name kibana -p 5601:5601 --link elastic elasticsearch:8.x
```

Or use `docker-compose.yml` if available.

### 3. Run the Application

You can run it via Visual Studio or CLI:

```bash
dotnet run --project MassTransitAdvancedApp.csproj
```

## 📬 Sample APIs

If you have the API version included:

### POST `/api/orders`

```json
{
  "orderId": "7d5c104e-8466-4ea3-b8f9-cc548bd088e5",
  "timestamp": "2025-07-20T17:00:00"
}
```


## 🧪 Testing

- Inspect logs printed in the console.
- View real-time logs and analytics in **Kibana** at:  
  [http://localhost:5601](http://localhost:5601)

## 🛠 Troubleshooting

- 🔒 **File locked error**: Close all running Visual Studio processes.
- 🐳 **Docker network issues**: Check virtualization settings (BIOS → Virtualization Technology).
- ❌ **ECONNREFUSED**: Ensure the app is actually running at `localhost:5000`.

## 📄 License

MIT License. Free to use and modify.

## 👤 Author

Esmaeil Haddadian  
.NET Developer  
📧 Esmaeil.haddadian@gmail.com
