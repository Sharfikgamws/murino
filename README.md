# Мурино

Игра на Unity **2021.3.38f1** (Sharfik Games Studio).

## Сборка APK и EXE

Сборка идёт в GitHub Actions (`.github/workflows/build.yml`): Windows (EXE) и Android (APK).
Запуск: вкладка **Actions → Build APK and EXE → Run workflow**.

Один раз нужно добавить секреты репозитория (Settings → Secrets and variables → Actions):

| Секрет | Что это |
|---|---|
| `UNITY_LICENSE` | содержимое файла `.ulf` лицензии Unity (см. [GameCI: activation](https://game-ci.com/docs/github/activation)) |
| `UNITY_EMAIL` | e-mail аккаунта Unity |
| `UNITY_PASSWORD` | пароль аккаунта Unity |

Готовые файлы появятся в **Artifacts** завершённого запуска (`Murino-StandaloneWindows64`, `Murino-Android`).

Примечание: APK собирается без подписи релизного keystore (debug-подпись).
