$(document).ready(function () {
    bindGarages();
    bindGaragesEndUser();
    var isValidated = true;
    $(document).on('click', '#btnSaveGarage', function (event) {
        validateEditCountFields();
        if (isValidated) {
            if (window.FormData !== undefined) {
                var file = $('#FileUploadGarageImage').get(0).files;
                var garageDetails = new FormData;
                garageDetails.append('Name', $('#txtName').val());
                garageDetails.append('Type', $('#txtType').val());
                garageDetails.append('Address', $('#txtAddress').val());
                garageDetails.append('pincode', $('#txtPincode').val());
                garageDetails.append('MobileNumber', $('#txtMobile').val());
                garageDetails.append('TwitterLink', $('#txtTwitterLink').val());
                garageDetails.append('FacebookLink', $('#txtFacebookLink').val());
                garageDetails.append('LinkedInLink', $('#txtLinkedInLink').val());
                garageDetails.append('InstagramLink', $('#txtInstagramLink').val());
                garageDetails.append('CreatedBy', $('#txtCreatedBy').val());
                garageDetails.append('CreatedOn', $('#txtCreatedOn').val());
                garageDetails.append('File', file[0]);
                $.ajax({
                    async: true,
                    type: 'POST',
                    url: '/AdminConfig/addNewGarage',
                    data: garageDetails,
                    processData: false,
                    contentType: false,
                    success: function (data) {
                        if (data.toLowerCase() != 'error') {
                            alert('Garage added successfully.');
                            //bindDynamicServiceCount();
                            clearModalValues();
                            $("#btnCloseEditCountModel").trigger("click");
                            bindGarages();
                        }
                        else {
                            alert('Error occured contact system administrator!');
                        }
                    },
                    error: function (err, xhr) {
                        alert('Error occured contact system administrator!');
                    }
                });
            } else {
                alert('FormData is not supported.');
            }
        }
    });

    $(document).on('click', '#btnUpdateGarage', function (event) {
        debugger
        validateEditCountFields();
        if (isValidated) {
            if (window.FormData !== undefined) {
                var garageDetails = new FormData;
                garageDetails.append('ID', $("#txtName").attr("garageid"));
                garageDetails.append('Name', $('#txtName').val());
                garageDetails.append('Type', $('#txtType').val());
                garageDetails.append('Address', $('#txtAddress').val());
                garageDetails.append('pincode', $('#txtPincode').val());
                garageDetails.append('MobileNumber', $('#txtMobile').val());
                garageDetails.append('TwitterLink', $('#txtTwitterLink').val());
                garageDetails.append('FacebookLink', $('#txtFacebookLink').val());
                garageDetails.append('LinkedInLink', $('#txtLinkedInLink').val());
                garageDetails.append('InstagramLink', $('#txtInstagramLink').val());
                $.ajax({
                    async: true,
                    type: 'POST',
                    url: '/AdminConfig/updateGarage',
                    data: garageDetails,
                    processData: false,
                    contentType: false,
                    success: function (data) {
                        if (data.toLowerCase() != 'error') {
                            alert('Garage updated successfully.');
                            //bindDynamicServiceCount();
                            clearModalValues();
                            $("#btnCloseEditCountModel").trigger("click");
                            bindGarages();
                        }
                        else {
                            alert('Error occured contact system administrator!');
                        }
                    },
                    error: function (err, xhr) {
                        alert('Error occured contact system administrator!');
                    }
                });
            } else {
                alert('FormData is not supported.');
            }
        }
    });

    function validateEditCountFields() {
        isValidated = true;
        if ($('#txtName').val().trim() == '') {
            $('#divValidateName').show('slow');
            isValidated = false;
        }
        else {
            $('#divValidateName').hide('slow');
        }
        if ($('#txtType').val().trim() == '') {
            $('#divValidateType').show('slow');
            isValidated = false;
        }
        else {
            $('#divValidateType').hide('slow');
        }
        if ($('#txtAddress').val().trim() == '') {
            $('#divValidateAddress').show('slow');
            isValidated = false;
        }
        else {
            $('#divValidateAddress').hide('slow');
        }
        if ($('#txtPincode').val().trim() == '') {
            $('#divValidatePincode').show('slow');
            isValidated = false;
        }
        else {
            $('#divValidatePincode').hide('slow');
        }
        if ($('#txtMobile').val().trim() == '') {
            $('#divValidateMobile').show('slow');
            isValidated = false;
        }
        else {
            $('#divValidateMobile').hide('slow');
        }

        var fileInput = $("#FileUploadGarageImage")[0];

        // Check if any file is selected
        //if (fileInput.files.length === 0) {
        //    $('#divValidateFile').show('slow');
        //    isValidated = false;
        //}
        //else {
        //    $('#divValidateFile').hide('slow');
        //}
    }

    function clearModalValues() {
        $('#txtName').val('');
        $('#txtType').val('');
        $('#txtAddress').val('');
        $('#txtPincode').val('');
        $('#txtTwitterLink').val('');
        $('#txtFacebookLink').val('');
        $('#txtLinkedInLink').val('');
        $('#txtInstagramLink').val('');
        $('#txtMobile').val('');
        $('#divValidateName').hide('slow');
        $('#divValidateType').hide('slow');
        $('#divValidateAddress').hide('slow');
        $('#divValidatePincode').hide('slow');
        $('#divValidateMobile').hide('slow');
        $('#divValidateFile').hide('slow');    
        $("#FileUploadGarageImage").val('');
    }
    function bindGarages() {
        $.ajax({
            url: '/AdminConfig/bindGarages',
            method: 'GET',
            async: false,
            success: function (data, status, jqXHR) {
                
                if ($('#divGarageList').length > 0) {
                    $('#divGarageList').empty();
                    $('#divGarageList').append(data);
                }
            },
            error: function (jqXHR, status, err) {

            }
        });
    }
    function bindGaragesEndUser() {
        $.ajax({
            url: '/AdminConfig/bindGaragesEndUser',
            method: 'GET',
            async: false,
            success: function (data, status, jqXHR) {
                $('#divGarageListEndUser').empty();
                $('#divGarageListEndUser').append(data);
            },
            error: function (jqXHR, status, err) {

            }
        });
    }

    $('.btnEditGarage').click(function () {
        $('#FileUploadGarageImage').hide();
        $('#btnSaveGarage').hide();
        $('#btnUpdateGarage').show();
        clearModalValues();
        var data = new FormData;
        var garageID = $(this).attr('garageID');
        data.append('ID', parseInt(garageID));
        $.ajax({
            async: true,
            type: 'POST',
            dataType: 'JSON',
            url: '/AdminConfig/getGarageByID',
            data: data,
            processData: false,
            contentType: false,
            success: function (data) {
                
                var garageDetail = $.parseJSON(data);
                $('#txtName').val(garageDetail.Name);
                $("#txtName").attr("garageid", garageID);
                $('#txtType').val(garageDetail.Type);
                $('#txtAddress').val(garageDetail.Address);
                $('#txtPincode').val(garageDetail.Pincode);
                $('#txtTwitterLink').val(garageDetail.TwitterLink);
                $('#txtFacebookLink').val(garageDetail.FacebookLink);
                $('#txtLinkedInLink').val(garageDetail.LinkedInLink);
                $('#txtInstagramLink').val(garageDetail.InstagramLink);
                $('#txtMobile').val(garageDetail.MobileNumber);
            },
            error: function (jqXHR, status, err) {

            }
        });
        $('#modalAddEditGarage').modal('toggle');
        return false
    });
    
    $('#btnAddNewGarage').click(function () {
        clearModalValues();
        $('#FileUploadGarageImage').show();
        $('#btnSaveGarage').show();
        $('#btnUpdateGarage').hide();
    });
    $('#txtSearchGarage').keyup(function () {
        if ($(this).val() == '') {
            bindGaragesEndUser();  
        }
        else {
            var data = new FormData;
            //data.append('Pincode', parseInt($(this).val()));
            data.append('Address', $(this).val());
            $.ajax({
                async: true,
                type: 'POST',
                dataType: 'JSON',
                url: '/AdminConfig/searchGaragesByPincode',
                data: data,
                processData: false,
                contentType: false,
                success: function (data, status, jqXHR) {
                    if (data != '') {
                        $('#divGarageListEndUser').empty();
                        $('#divGarageListEndUser').append(data);
                    }
                    else {
                        $('#divGarageListEndUser').empty();
                        $('#divGarageListEndUser').append('<h6>Garage not found for your Pincode</h6>');
                    }
                },
                error: function (jqXHR, status, err) {

                }
            });
        }
    });
});