# Development Setup for HTTPS issues

## Если возникают проблемы с HTTPS

### Вариант 1: Использовать HTTP вместо HTTPS (для локальной разработки)

Отредактируйте файл `.env`:
```
REACT_APP_API_URL=http://localhost:7139/api
```

И запустите с переменной NODE_ENV:
```bash
npm start
```

### Вариант 2: Отключить проверку SSL (для разработки)

В `src/api/axios.js` добавьте:
```javascript
process.env.NODE_TLS_REJECT_UNAUTHORIZED = '0';
```

**Не используйте в продакшене!**

### Вариант 3: Использовать самоподписанный сертификат

1. Создайте сертификат (Windows PowerShell с администратором):
```powershell
New-SelfSignedCertificate -DnsName "localhost" -CertStoreLocation "cert:\LocalMachine\My"
```

2. Или используйте мкцерт (кроссплатформа):
```bash
npm install -g mkcert
mkcert localhost
```

## Проверка подключения

Убедитесь, что бэкенд работает:
```bash
# Проверьте доступность
curl -k https://localhost:7139/api/health
# или
# curl http://localhost:7139/api/health
```

## CORS Issues

Если получаете CORS ошибки, убедитесь в Program.cs бэкенда:
```csharp
app.UseCors(x => x
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()
    .SetIsOriginAllowed(origin => true));
```
