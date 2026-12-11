using TasksManager.Shared.Common;
using TasksManager.Shared.Extensions;
using System.ComponentModel;

namespace TasksManager.UnitTests.Common
{
    public class ResponseTests
    {
        [Fact]
        public void Ok_CarriesTheValue_With200ByDefault()
        {
            var response = Response<string>.Ok("hello");

            Assert.True(response.Success);
            Assert.Equal(200, response.Code);
            Assert.Equal("hello", response.Data);
            Assert.Equal(string.Empty, response.Message);
        }

        [Fact]
        public void Ok_AcceptsACustomCode()
        {
            Assert.Equal(201, Response<int>.Ok(1, 201).Code);
        }

        [Fact]
        public void Error_CarriesTheMessage_AndNoData()
        {
            var response = Response<string>.Error("Not allowed.", 403);

            Assert.False(response.Success);
            Assert.Equal(403, response.Code);
            Assert.Equal("Not allowed.", response.Message);
            Assert.Null(response.Data);
        }

        [Fact]
        public void Error_Defaults_To500()
        {
            Assert.Equal(500, Response<bool>.Error("boom").Code);
        }

        [Fact]
        public void ImplicitConversion_WrapsAValueAsSuccess()
        {
            Response<int> response = 42;

            Assert.True(response.Success);
            Assert.Equal(42, response.Data);
        }
    }

    public class ResultTests
    {
        [Fact]
        public void Ok_IsSuccessful()
        {
            var result = Result.Ok();

            Assert.True(result.Success);
            Assert.Equal(string.Empty, result.Message);
        }

        [Fact]
        public void Error_KeepsTheMessage()
        {
            var result = Result.Error("bad");

            Assert.False(result.Success);
            Assert.Equal("bad", result.Message);
        }

        [Fact]
        public void GenericOk_CarriesTheData()
        {
            var result = Result<string>.Ok("x");

            Assert.True(result.Success);
            Assert.Equal("x", result.Data);
        }

        [Fact]
        public void GenericError_HasNoData()
        {
            var result = Result<string>.Error("bad");

            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal("bad", result.Message);
        }

        [Fact]
        public void ImplicitConversion_WrapsAValueAsSuccess()
        {
            Result<int> result = 7;

            Assert.True(result.Success);
            Assert.Equal(7, result.Data);
        }
    }

    public class EnumExtensionsTests
    {
        private enum Sample
        {
            [Description("Friendly text")] WithDescription,
            WithoutDescription,
        }

        [Fact]
        public void ToDescription_UsesTheDescriptionAttribute() =>
            Assert.Equal("Friendly text", Sample.WithDescription.ToDescription());

        [Fact]
        public void ToDescription_FallsBackToTheName() =>
            Assert.Equal("WithoutDescription", Sample.WithoutDescription.ToDescription());
    }
}
