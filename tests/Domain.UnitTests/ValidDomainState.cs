namespace Domain.UnitTests
{
    public class ValidDomainState
    {
        [Fact]
        public void Assert_SuccessfulRequestLifecycle_ReturnTrue()
        {
            var draftResult = EquipmentRequest.CreateDraft("DC1","ET2", 5, "comment");
            
            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;
            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);

            var submitResult = request.Submit();
            Assert.True(submitResult.IsSuccess);
            submitResult = request.Submit();
            Assert.False(submitResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);

            var processingResult = request.StartProcessing();
            Assert.True(processingResult.IsSuccess);
            Assert.Equal(RequestStatus.Processing, request.Status);

            var summary = "request suceeded !";
            var succeededResult = request.MarkSucceeded("   "+summary+"   ");
            Assert.True(succeededResult.IsSuccess);
            Assert.Equal(summary, request.ResultSummary);
            Assert.Equal(RequestStatus.Succeeded, request.Status);
        }

        [Fact]
        public void Assert_FailedRequestLifecycle_ReturnTrue()
        {
            var draftResult = EquipmentRequest.CreateDraft("DC2", "ET3", 50, "comment");

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;
            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);

            var submitResult = request.Submit();
            Assert.True(submitResult.IsSuccess);
            submitResult = request.Submit();
            Assert.False(submitResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);

            var processingResult = request.StartProcessing();
            Assert.True(processingResult.IsSuccess);
            Assert.Equal(RequestStatus.Processing, request.Status);

            var reason = "Error RD01102";
            var failedResult = request.MarkFailed("   " + reason+ "   ");
            Assert.True(failedResult.IsSuccess);
            Assert.Equal(reason, request.FailureReason);
            Assert.Equal(RequestStatus.Failed, request.Status);
        }

        [Fact]
        public void Assert_IfDraftEditable_ReturnsTrue()
        {
            string dataCenter = "DC9  ";
            string equiomentType = "  ET1";
            int quantity = 30;
            string comment = "  newComment  ";
            var draftResult = EquipmentRequest.CreateDraft("DC3", "ET12", 85, null);

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;
            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);
            var updateResult = request.UpdateDraft(dataCenter,equiomentType,quantity,comment);
            Assert.True(updateResult.IsSuccess);
            Assert.Equal(dataCenter.Trim(), request.DataCenter);
            Assert.Equal(equiomentType.Trim(), request.EquipmentType);
            Assert.Equal(quantity, request.Quantity);
            Assert.Equal(comment.Trim(), request.Comment);
        }

        [Fact]
        public void Assert_IfSubmittedEditable_ReturnsFalse()
        {
            string submittedUpdateErrorMessage = "Only requests in a draft state can be updated.";
            string inputDataCenter = "DC4";
            string inputEquipmentType = "ET31B2";
            int inputQuantity = 50;
            string? inputComment = null;

            var draftResult = EquipmentRequest.CreateDraft(inputDataCenter, inputEquipmentType, inputQuantity, inputComment);

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;

            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);
            
            var submitResult = request.Submit();
            Assert.True(submitResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);

            var submittedUpdate = request.UpdateDraft("DC4", "ET1PQ236", 5, "newComment");

            Assert.False(submittedUpdate.IsSuccess);
            Assert.Equal(DomainResult.InvalidState, submittedUpdate.ErrorCode);
            Assert.Equal(submittedUpdateErrorMessage, submittedUpdate.ErrorMessage);
            Assert.Equal(inputDataCenter.Trim(), request.DataCenter);
            Assert.Equal(inputEquipmentType.Trim(), request.EquipmentType);
            Assert.Equal(inputQuantity, request.Quantity);
            Assert.Equal(inputComment, request.Comment);
        }

        [Fact]
        public void CreateDraft_WhenQuantityIsZero_ReturnsValidationFailed()
        {
            var draftResult = EquipmentRequest.CreateDraft("Test_DC1", "Test_ET1", 0, "comment01");

            Assert.False(draftResult.IsSuccess);
            Assert.Null(draftResult.Value);
            Assert.Equal(DomainResult.ValidationFailed, draftResult.ErrorCode);
            Assert.Equal("The quantity can't be negative or zero.", draftResult.ErrorMessage);
        }

        [Fact]
        public void MarkFailed_WhenReasonIsWhitespace_ReturnsValidationFailedAndKeepsProcessingState()
        {
            var draftResult = EquipmentRequest.CreateDraft("DC2", "ET3", 10, null);
            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;
            Assert.True(request.Submit().IsSuccess);
            Assert.True(request.StartProcessing().IsSuccess);

            var failedResult = request.MarkFailed("   ");

            Assert.False(failedResult.IsSuccess);
            Assert.Equal(DomainResult.ValidationFailed, failedResult.ErrorCode);
            Assert.False(string.IsNullOrWhiteSpace(failedResult.ErrorMessage));
            Assert.Equal(RequestStatus.Processing, request.Status);
            Assert.Null(request.FailureReason);
        }

        [Fact]
        public void StartProcessing_WhenInDraftState_ReturnsInvalidStateAndKeepsDraftState()
        {
            var draftResult = EquipmentRequest.CreateDraft("DC15", "ET3KK8995", 15, null);
            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;
            Assert.Equal(RequestStatus.Draft, request.Status);

            var processingResult = request.StartProcessing();

            Assert.False(processingResult.IsSuccess);
            Assert.Equal(DomainResult.InvalidState, processingResult.ErrorCode);
            Assert.Equal("Only requests in a submitted state can be processed.", processingResult.ErrorMessage);
            Assert.Equal(RequestStatus.Draft, request.Status);
        }

        [Fact]
        public void Assert_IfDeletableDraftRequest_ReturnsTrue()
        {
            var draftResult= EquipmentRequest.CreateDraft("DC11", "ET99CA5", 250, null);

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;

            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);

            var deletedResult = request.EnsureCanDelete();

            Assert.True(deletedResult.IsSuccess);
        }

        [Fact]
        public void Assert_IfDeletableSubmittedRequest_ReturnsFalse()
        {
            string submittedDeletionErrorMessage = "Only requests in a draft state can be deleted.";
            var draftResult = EquipmentRequest.CreateDraft("DC15", "ET3KK8995", 15, null);

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;

            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);

            var submittedResult = request.Submit();

            Assert.True(submittedResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);

            var submittedDeletionResult = request.EnsureCanDelete();
            Assert.False(submittedDeletionResult.IsSuccess);
            Assert.Equal(DomainResult.InvalidState, submittedDeletionResult.ErrorCode);
            Assert.Equal(submittedDeletionErrorMessage, submittedDeletionResult.ErrorMessage);
        }

        [Fact]
        public void Assert_IfRequestChangesStatesCorrectly_ReturnsTrue()
        {
            string submitSubmittedRequestErrorMessage = "Only requests in a draft state can be submitted.";
            string processProcessingRequestErrorMessage = "Only requests in a submitted state can be processed.";
            string succeedSucceededRequestErrorMessage = "Only requests in a processing state can be marked as succeeded.";
            string failedSucceededRequestErrorMessage = "Only requests in a processing state can be marked as failed.";

            var draftResult = EquipmentRequest.CreateDraft("DC15", "ET3KK8995", 15, null);

            Assert.True(draftResult.IsSuccess);

            var request = draftResult.Value!;

            Assert.NotEqual(Guid.Empty, request.Id);
            Assert.Equal(RequestStatus.Draft, request.Status);

            var submittedDraftResult = request.Submit();

            Assert.True(submittedDraftResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);

            var submittedSubmittedResult = request.Submit();

            Assert.False(submittedSubmittedResult.IsSuccess);
            Assert.Equal(RequestStatus.Submitted, request.Status);
            Assert.Equal(DomainResult.InvalidState, submittedSubmittedResult.ErrorCode);
            Assert.Equal(submitSubmittedRequestErrorMessage, submittedSubmittedResult.ErrorMessage);


            var processedSubmittedRequest = request.StartProcessing();

            Assert.True(processedSubmittedRequest.IsSuccess);
            Assert.Equal(RequestStatus.Processing, request.Status);

            var procesProcessingRequest = request.StartProcessing();

            Assert.False(procesProcessingRequest.IsSuccess);
            Assert.Equal(RequestStatus.Processing, request.Status);
            Assert.Equal(DomainResult.InvalidState, procesProcessingRequest.ErrorCode);
            Assert.Equal(processProcessingRequestErrorMessage, procesProcessingRequest.ErrorMessage);

            var succeededProcessedRequest = request.MarkSucceeded();

            Assert.True(succeededProcessedRequest.IsSuccess);
            Assert.Equal(RequestStatus.Succeeded, request.Status);

            var succeedSucceededRequest = request.MarkSucceeded();

            Assert.False(succeedSucceededRequest.IsSuccess);
            Assert.Equal(RequestStatus.Succeeded, request.Status);
            Assert.Equal(DomainResult.InvalidState, succeedSucceededRequest.ErrorCode);
            Assert.Equal(succeedSucceededRequestErrorMessage, succeedSucceededRequest.ErrorMessage);

            var failedSucceededRequest = request.MarkFailed("Reason991");

            Assert.False(failedSucceededRequest.IsSuccess);
            Assert.Equal(RequestStatus.Succeeded, request.Status);
            Assert.Equal(DomainResult.InvalidState, failedSucceededRequest.ErrorCode);
            Assert.Equal(failedSucceededRequestErrorMessage, failedSucceededRequest.ErrorMessage);
        }

        [Fact]
        public void Assert_IfInvalidRequestCreated_Returnsfalse()
        {

            string dataCenterErrorMessage = "Data center type can't be empty.";
            string equipmentTypeErrorMessage = "Equipment type can't be empty.";
            string quantityErrorMessage = "The quantity can't be negative or zero.";
            string dataAndTypeErrorMessage = "A request can't be processed. Verify your request input data center and equipment types one more time, please.";
            string dataAndQuantityErrorMessage = "A request can't be processed. Verify your request input data center type and quantity one more time, please.";
            string equipmentAndQuantityErrorMessage = "A request can't be processed. Verify your request input equipment type and quantity one more time, please.";
            string allErrorMessage = "A request can't be processed. Verify your request input date one more time, please.";

            var invalidDraftRequest_1 = EquipmentRequest.CreateDraft("Test_DC1", "Test_ET1", -5, "comment01");
            var invalidDraftRequest_2 = EquipmentRequest.CreateDraft("   ", "Test_ET2", 5, "comment01");
            var invalidDraftRequest_3 = EquipmentRequest.CreateDraft("Test_DC3", "   ", 10, "comment01");
            var invalidDraftRequest_4 = EquipmentRequest.CreateDraft("   ", "   ", 11, " ");
            var invalidDraftRequest_5 = EquipmentRequest.CreateDraft("   ", "Test_ET5", -12, " ");
            var invalidDraftRequest_6 = EquipmentRequest.CreateDraft("Test_DC6", "   ", -13, " ");
            var invalidDraftRequest_7 = EquipmentRequest.CreateDraft("   ", "   ", -11, " ");

            Assert.False(invalidDraftRequest_1.IsSuccess);
            Assert.False(invalidDraftRequest_2.IsSuccess);
            Assert.False(invalidDraftRequest_3.IsSuccess);
            Assert.False(invalidDraftRequest_4.IsSuccess);
            Assert.False(invalidDraftRequest_5.IsSuccess);
            Assert.False(invalidDraftRequest_6.IsSuccess);
            Assert.False(invalidDraftRequest_7.IsSuccess);

            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_1.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_2.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_3.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_4.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_5.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_6.ErrorCode);
            Assert.Equal(DomainResult.ValidationFailed, invalidDraftRequest_7.ErrorCode);


            Assert.Equal(quantityErrorMessage, invalidDraftRequest_1.ErrorMessage);
            Assert.Equal(dataCenterErrorMessage, invalidDraftRequest_2.ErrorMessage);
            Assert.Equal(equipmentTypeErrorMessage, invalidDraftRequest_3.ErrorMessage);
            Assert.Equal(dataAndTypeErrorMessage, invalidDraftRequest_4.ErrorMessage);
            Assert.Equal(dataAndQuantityErrorMessage, invalidDraftRequest_5.ErrorMessage);
            Assert.Equal(equipmentAndQuantityErrorMessage, invalidDraftRequest_6.ErrorMessage);
            Assert.Equal(allErrorMessage, invalidDraftRequest_7.ErrorMessage);

        }
    }
}
