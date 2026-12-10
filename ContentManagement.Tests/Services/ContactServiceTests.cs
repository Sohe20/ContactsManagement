
using ContactsManagement.Business.Interfaces;
using ContactsManagement.Business.Models;
using ContactsManagement.Business.Services;
using Moq;
using Xunit;
using System.Linq;
using System.Collections.Generic;

namespace ContactsManagement.Tests.Services
{
    public class ContactServiceTests
    {
        private readonly Mock<IContactRepository> _mockRepository;
        private readonly ContactService _contactService;

        public ContactServiceTests()
        {
            _mockRepository = new Mock<IContactRepository>();
            _contactService = new ContactService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllContacts()
        {
            // Arrange
            var contacts = new List<Contact>
            {
                new Contact
                {
                    Id = 1,
                    FirstName = "Ali",
                    PhoneNumber = "09123456789"
                },
                new Contact
                {
                    Id = 2,
                    FirstName = "Reza",
                    PhoneNumber = "09987654321"
                }
            };

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(contacts);

            // Act
            var result = await _contactService.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());

            _mockRepository.Verify(
                r => r.GetAllAsync(),
                Times.Once
            );
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnContact_WhenContactExists()
        {
            // Arrange
            var contact = new Contact
            {
                Id = 1,
                FirstName = "Ali",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(contact);

            // Act
            var result = await _contactService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Ali", result.FirstName);

            _mockRepository.Verify(
                r => r.GetByIdAsync(1),
                Times.Once
            );
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenContactDoesNotExist() 
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Contact)null);

            // Act
            var result = await _contactService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);

            _mockRepository.Verify(
                r => r.GetByIdAsync(99),
                Times.Once
                );



        }


        [Fact]
        public async Task CreateAsync_ShouldCreateContact() 
        {
            // Arrange
            var contact = new Contact
            {
                FirstName = "Mohammad",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync((Contact)null);

            _mockRepository
                .Setup(r => r.CreateAsync(contact))
                .Returns(Task.CompletedTask);

            // Act
            await _contactService.CreateAsync(contact);

            // Assert
            _mockRepository.Verify(
                r => r.GetByPhoneNumberAsync("09123456789"),
                Times.Once
                );


            _mockRepository.Verify(
               r => r.CreateAsync(contact),
               Times.Once
                );
        }



        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenPhoneNumberExists()
        {
            // Arrange
            var contact = new Contact
            {
                FirstName = "Mohammad",
                PhoneNumber = "09123456789"
            };

            var existingContact = new Contact
            {
                Id = 5,
                FirstName = "Ali",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync(existingContact);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _contactService.CreateAsync(contact)
            );

            Assert.Equal(
                "این شماره تلفن قبلاً ثبت شده است.",
                exception.Message
            );

            _mockRepository.Verify(
                r => r.CreateAsync(It.IsAny<Contact>()),
                Times.Never
            );
        }


        [Fact]
        public async Task UpdateAsync_ShouldUpdateContact()
        {
            // Arrange 
            var contact = new Contact
            {
                Id = 1,
                FirstName = "Ali Reza",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync((Contact)null);


            _mockRepository
                .Setup(r => r.UpdateAsync(contact))
                .Returns(Task.CompletedTask);


            // Act
            await _contactService.UpdateAsync(contact);


            // Assert
            _mockRepository.Verify(
                r => r.GetByPhoneNumberAsync("09123456789"),
                Times.Once
            );

            _mockRepository.Verify(
                r => r.UpdateAsync(contact),
                Times.Once
            );
        }



        [Fact]
        public async Task UpdateAsync_ShouldThrowException_WhenPhoneNumberBelongsToAnotherContact()
        {
            // Arrange
            var contact = new Contact
            {
                Id = 1,
                FirstName = "Mohammad",
                PhoneNumber = "09123456789"
            };

            var existingContact = new Contact
            {
                Id = 2,
                FirstName = "Ali",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync(existingContact);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _contactService.UpdateAsync(contact)
            );

            Assert.Equal(
                "این شماره تلفن قبلاً برای مخاطب دیگری ثبت شده است.",
                exception.Message
            );

            _mockRepository.Verify(
                r => r.UpdateAsync(It.IsAny<Contact>()),
                Times.Never
            );
        }




        [Fact]
        public async Task DeleteAsync_ShouldDeleteContact()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            await _contactService.DeleteAsync(1);

            // Assert
            _mockRepository.Verify(
                r => r.DeleteAsync(1),
                Times.Once
            );
        }



        [Fact]
        public async Task SearchAsync_ShouldReturnMatchingContacts()
        {
            // Arrange
            var contacts = new List<Contact>
             {
               new Contact
                  {
                    Id = 1,
                    FirstName = "Ali",
                    PhoneNumber = "09123456789"
                  }
             };

            _mockRepository
                .Setup(r => r.SearchAsync("Ali"))
                .ReturnsAsync(contacts);

            // Act
            var result = await _contactService.SearchAsync("Ali");

            // Assert
            Assert.Single(result);
            Assert.Equal("Ali", result.First().FirstName);

            _mockRepository.Verify(
                r => r.SearchAsync("Ali"),
                Times.Once
            );
        }


        [Fact]
        public async Task CreateAsync_ShouldNormalizePersianDigits()
        {
            // Arrange
            var contact = new Contact
            {
                FirstName = "Mohammad",
                PhoneNumber = "۰۹۱۲۳۴۵۶۷۸۹"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync((Contact)null);

            _mockRepository
                .Setup(r => r.CreateAsync(It.IsAny<Contact>()))
                .Returns(Task.CompletedTask);

            // Act
            await _contactService.CreateAsync(contact);

            // Assert
            Assert.Equal("09123456789", contact.PhoneNumber);

            _mockRepository.Verify(
                r => r.CreateAsync(
                    It.Is<Contact>(c => c.PhoneNumber == "09123456789")
                ),
                Times.Once
            );
        }


        [Fact]
        public async Task GetAllAsync_ShouldReturnThreeContacts()
        {
            var contacts = new List<Contact>
              {
                new Contact { Id = 1, FirstName = "Ali", PhoneNumber = "09123456789" },
                new Contact { Id = 2, FirstName = "Reza", PhoneNumber = "09987654321" }
              };

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(contacts);

            var result = await _contactService.GetAllAsync();

            Assert.Equal(3, result.Count()); // عمداً Failed
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnWrongName()
        {
            var contact = new Contact
            {
                Id = 1,
                FirstName = "Ali",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(contact);

            var result = await _contactService.GetByIdAsync(1);

            Assert.Equal("Reza", result.FirstName); // عمداً Failed
        }


        [Fact]
        public async Task CreateAsync_ShouldHaveWrongPhoneNumber()
        {
            var contact = new Contact
            {
                FirstName = "Ali",
                PhoneNumber = "09123456789"
            };

            _mockRepository
                .Setup(r => r.GetByPhoneNumberAsync("09123456789"))
                .ReturnsAsync((Contact)null);

            _mockRepository
                .Setup(r => r.CreateAsync(It.IsAny<Contact>()))
                .Returns(Task.CompletedTask);

            await _contactService.CreateAsync(contact);

            Assert.Equal("09999999999", contact.PhoneNumber); // عمداً Failed
        }
    }
}
