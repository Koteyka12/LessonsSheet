using LessonsSheet.Context.Interfaces;
using LessonsSheet.Entities;
using LessonsSheet.Tests.SQLiteTestContext;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LessonsSheet.Tests
{
    [TestClass]
    public class DataBaseCRUDTests
    {
        private static IContextFactory mContextFactory = null;
        private static IContext mContext = null;

        //
        // Чтобы не мусорить, все однотипные тесты ведутся на таблице с кабинетами
        //

        [ClassInitialize]
        public static void DataBaseCRUDTestsInitialize(TestContext context) 
        {
            mContextFactory = new TestSQLiteContextFactory();
            mContext = mContextFactory.GetContext();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            // очистка мусора
            mContext.DetachAll();
            
            var cabinetsEntries = mContext.GetAllEntities<Cabinet>();
            foreach(Cabinet cabinet in cabinetsEntries)
            {
                mContext.RemoveEntity<Cabinet>(cabinet);
            }
            mContext.SaveChangesAndDetach();
        }

        #region Create (Добавление)
        [TestMethod]
        public void AddAndGetEntity_Simple_Successful() // По сути, проверяет и Create, и Read. Не красиво, но лучшего пока не придумал.
        {
            // arrange
            var entityId = Guid.NewGuid();
            string shortname = "3-25";
            string fullname = "Видимо, Хогвартс";
            var cabinet = new Cabinet()
            {
                Id = entityId,
                ShortName = shortname,
                FullName = fullname
            };

            // act
            mContext.AddEntity<Cabinet>(cabinet);
            mContext.SaveChanges();

            // assert
            var recievedEntity = mContext.GetEntity<Cabinet>(entityId);
            Assert.IsTrue(recievedEntity.ShortName == shortname && recievedEntity.FullName == fullname);
        }
        #endregion

        #region Read (Получение)
        //public void GetEntity_Simple_Successful() // Не имеет смысла, пока эта проверка является аналогичной проверке на создание
        //{
        //    // arrange


        //    // act


        //    // assert

        //}
        #endregion

        #region Update (Обновление)
        [TestMethod]
        public void UpdateEntity_Simple_Successful()
        {
            // arrange
            var entityId = Guid.NewGuid();
            string shortname = "кк5";
            string oldfullname = "Бла-бла-бла";
            string newfullname = "Компьютерный уезд";
            var cabinet = new Cabinet()
            {
                Id = entityId,
                ShortName = shortname,
                FullName = oldfullname
            };
            mContext.AddEntity<Cabinet>(cabinet);
            mContext.SaveChanges();

            // act
            var unchangedEntity = mContext.GetEntity<Cabinet>(entityId);
            unchangedEntity.FullName = newfullname;
            mContext.UpdateEntity<Cabinet>(cabinet);
            mContext.SaveChanges();

            // assert
            var changedEntity = mContext.GetEntity<Cabinet>(entityId);
            Assert.IsTrue(changedEntity.FullName == newfullname);
        }
        #endregion

        #region Delete (Удаление)
        [TestMethod]
        public void RemoveEntityById_Simple_Successful()
        {
            // arrange
            var entityId = Guid.NewGuid();
            string shortname = "кк4";
            string fullname = "К удалению";
            var cabinet = new Cabinet()
            {
                Id = entityId,
                ShortName = shortname,
                FullName = fullname
            };
            mContext.AddEntity<Cabinet>(cabinet);
            mContext.SaveChanges();

            // act
            mContext.RemoveEntity<Cabinet>(entityId);
            mContext.SaveChanges();

            // assert
            Assert.IsFalse(mContext.GetAllEntities<Cabinet>().Any(cab => cab.Id == entityId));
        }

        [TestMethod]
        public void RemoveEntityBySelf_Simple_Successful()
        {
            // arrange
            var entityId = Guid.NewGuid();
            string shortname = "кк3";
            string fullname = "К удалению";
            var cabinet = new Cabinet()
            {
                Id = entityId,
                ShortName = shortname,
                FullName = fullname
            };
            mContext.AddEntity<Cabinet>(cabinet);
            mContext.SaveChanges();

            // act
            var entity = mContext.GetEntity<Cabinet>(entityId);
            mContext.RemoveEntity<Cabinet>(entity);
            mContext.SaveChanges();

            // assert
            Assert.IsFalse(mContext.GetAllEntities<Cabinet>().Any(cab => cab.Id == entityId));
        }
        #endregion
    }
}
