# RedLife Home Charger

Зарядник для аккумулятора появляется в гараже в точке, выбранной владельцем мода. Никаких горячих клавиш или меню: зарядник размещается автоматически при загрузке игрового мира.

**[Скачать готовый мод v0.3.0](https://github.com/outbrakunion-lang/RedLife-HomeCharger/releases/download/v0.3.0/RedLifeHomeCharger-0.3.0.zip)**

## Установка

1. Установите [BepInEx 6 Unity IL2CPP для Windows x64, сборка be.793](https://builds.bepinex.dev/projects/bepinex_be) в папку Red Life.
2. При необходимости скачайте [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) и поместите ZIP в `Red Life/BepInEx/unity-libs/6000.3.23.zip` без распаковки.
3. Из архива релиза скопируйте `RedLifeHomeCharger.dll` в `Red Life/BepInEx/plugins/RedLifeHomeCharger/`.
4. Запустите игру и загрузите мир. Зарядник появится в сохранённой точке гаража.

Проверенная среда сборки: Windows x64, Red Life на Unity 6000.3.23f1, BepInEx 6.0.0-be.793. Другие версии игры не проверены.

## Удаление

Удалите `BepInEx/plugins/RedLifeHomeCharger/RedLifeHomeCharger.dll`. Файл `BepInEx/config/local.redlife.homecharger.cfg` использовался предыдущими версиями и больше не нужен.

## Проверка и ограничения

Код v0.3.0 собран без ошибок и установлен локально. Появление зарядника и зарядка аккумулятора после перехода на фиксированное размещение **ещё не проверены в игре**. Поэтому релиз отмечен как предварительный. Мод не изменяет игровые сохранения напрямую.

В репозитории есть [исходник](src/Plugin.cs), [история изменений](CHANGELOG.md), [отчёт о проверке](TEST-REPORT.md) и [English README](README.en.md). В готовый архив не входят игровые DLL и BepInEx.

Лицензия кода: [MIT](LICENSE).
