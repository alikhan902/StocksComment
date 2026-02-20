# Быстрый старт фронтенда

## 🚀 Для быстрого запуска выполните одну из команд:

### Windows (PowerShell)
```powershell
.\start-dev.ps1
```

### Windows (Command Prompt)
```cmd
start-dev.bat
```

### macOS/Linux
```bash
chmod +x start-dev.ps1
npm start
```

## 📋 Или выполните вручную:

```bash
cd StocksFront
npm install
npm start
```

## ✅ Что готово:

- [x] Регистрация пользователей
- [x] Авторизация (JWT)
- [x] Управление портфелем
- [x] Защищённые маршруты (PrivateRoute)  
- [x] Обработка ошибок
- [x] Loading states
- [x] Адаптивный дизайн
- [x] API интеграция

## 🔗 Endpoint'ы:

- `POST /account/register` - Регистрация
- `POST /account/login` - Вход
- `GET /portfolio` - Получить портфели (требует токена)

## ⚙️ Конфигурация:

API URL: `https://localhost:7139/api` (см. `.env`)

Измените URL в файле `.env` если бэкенд на другом адресе.

## 🌐 Доступные страницы:

- `/` - Главная
- `/login` - Вход  
- `/register` - Регистрация
- `/portfolio` - Портфель (требует входа)

## 🆘 Возможные проблемы:

### CORS ошибки
Убедитесь, что бэкенд запущен и CORS настроен правильно.

### Ошибка подключения
Проверьте API URL в `.env` файле.

### Port 3000 занят
Используйте другой port: `PORT=3001 npm start`

## 📦 Сборка для продакшена:

```bash
npm run build
```

Готовый код будет в папке `build/`
