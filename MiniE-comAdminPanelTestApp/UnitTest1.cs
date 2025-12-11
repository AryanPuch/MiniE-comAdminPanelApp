using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniE_comAdminPanelMVCApp;
using MiniE_comAdminPanelMVCApp.Controllers;
using MiniE_comAdminPanelMVCApp.Controllers.WebAPI;
using MiniE_comAdminPanelMVCApp.Data;
using MiniE_comAdminPanelMVCApp.Models;

namespace MiniE_comAdminPanelTestApp
{
    [TestClass]
    public class UnitTest1
    {
        private ApplicationDbContext _context;
        private ProductsApiController _apiController;
        private ProductsController _controller;

        [TestInitialize]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Data Source=DESKTOP-UE5PCAB;Initial Catalog='PROG36944 ASP.NET Fall 2025';Integrated Security=True;Encrypt=True;Trust Server Certificate=True")
                .Options;

            _context = new ApplicationDbContext(options);
        }

        [TestMethod]
        public async Task API_Returns_JSON_List()
        {
            // Arrange
            _apiController = new ProductsApiController(_context);

            // Act
            var result = await _apiController.GetAll();

            // Assert
            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
            var ok = result as OkObjectResult;

            Assert.IsInstanceOfType(ok!.Value, typeof(List<Product>));
        }

        [TestMethod]
        public async Task Admin_List_Returns_View()
        {
            // Arrange
            _controller = new ProductsController(_context);

            // Act
            var result = await _controller.Index() as ViewResult;

            // Assert
            Assert.IsInstanceOfType(result, typeof(ViewResult));
        }
    }
}