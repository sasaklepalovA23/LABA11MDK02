using Microsoft.VisualStudio.TestTools.UnitTesting;
using LABA11MDK02;

namespace LABA11MDK02.Test
{
    [TestClass] // Атрибут, который говорит VS, что этот класс содержит тесты
    public class TrainManagerTests
    {
        // Этот метод будет тестировать добавление и поиск поезда
        [TestMethod]
        public void TestAddAndFind()
        {
            // 1. Подготовка (Arrange)
            // Создаем "пульт управления" для тестов
            var manager = new TrainManager();
            var train = new Train("Казань", 777, DateTime.Now);

            // 2. Действие (Act)
            // Добавляем поезд
            manager.AddTrain(train);

            // 3. Проверка (Assert)
            // Проверяем, что поиск существующего номера возвращает поезд
            Assert.AreEqual(train.TrainNumber, manager.FindByNumber(777).TrainNumber);

            // Проверяем, что поиск несуществующего номера возвращает null
            Assert.IsNull(manager.FindByNumber(999));
        }

        // Этот метод будет тестировать сортировку по пункту назначения
        [TestMethod]
        public void TestSortByDestination()
        {
            var manager = new TrainManager();

            manager.AddTrain(new Train("Б", 100, DateTime.Now));
            manager.AddTrain(new Train("А", 200, DateTime.Now));

            manager.SortByDestination(); // Сортируем по алфавиту: А потом Б

            var firstTrain = manager.GetAllTrains()[0];
            Assert.AreEqual("А", firstTrain.Destination); // Проверка 1: Первый город - "А"

            // Теперь сортируем по номеру
            manager.SortByNumber();

            // ВАЖНО: Обновляем переменную, чтобы она снова указывала на первый элемент
            firstTrain = manager.GetAllTrains()[0];

            Assert.AreEqual(100, firstTrain.TrainNumber); // Проверка 2: Теперь первый номер - 100
        }
    }
}