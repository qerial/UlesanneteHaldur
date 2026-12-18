using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Identity.Client;
using Ulesannete.ApplicationServices.Services;
using Ulesannete.Core.Domain;
using Ulesannete.Core.Dto;
using Ulesannete.Core.ServiceInterface;
using Ulesannete.Data;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Xml;



namespace HaldurxUnit
{
    public class HaldurTest : TestBase
    {

        [Fact]
        public async Task Should_ReturnNotNull_WhenCreateHaldur()
        {
            //Arrange
            var dto = MockHaldurData();

            //Act 
            var result = await Svc<IHaldurServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task Should_ReturnNull_WhenRequiredAreaIsUpdatedToNull()
        {
            //Arrange
            var dto = MockHaldurData();

            //Act
            dto.Subject = null;
            var updateHaldur = await Svc<IHaldurServices>().Update(dto);

            //Assert
            Assert.Null(updateHaldur);
        }


        private HaldurDto MockHaldurData()
        {
            return new HaldurDto
            {
                HomeworkAssignments = "Write An Essay",
                Subject = "English",
                Date = DateTime.Now
            };
        }

    }
}
